using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace ConstructionAppServer
{
    public class NotificationHub : Hub
    {
        // SignalR sets UserIdentifier using NotificationUserIdProvider.
        // The hub does not authenticate against Access or perform database operations.
        public override async Task OnConnectedAsync()
        {
            if (string.IsNullOrEmpty(Context.UserIdentifier))
            {
                throw new HubException("A valid notification identity is required.");
            }

            await base.OnConnectedAsync();
        }

        // The client calls this only after saving the notification to Access.
        public async Task SendNotification(int notificationId, int recipientId)
        {
            if (string.IsNullOrEmpty(Context.UserIdentifier))
            {
                throw new HubException("A valid notification identity is required.");
            }

            if (notificationId <= 0 || recipientId <= 0)
            {
                throw new HubException("The notification ID and recipient ID must be valid.");
            }

            string recipientUserId = recipientId.ToString(System.Globalization.CultureInfo.InvariantCulture);

            // Deliver to every active connection belonging to this recipient.
            // Offline recipients load the saved notification from Access at login.
            await Clients.User(recipientUserId).SendAsync("ReceiveNotification", notificationId);
        }
    }

    // Identifies the connected user without giving the SignalR server database access.
    public class NotificationUserIdProvider : IUserIdProvider
    {
        private readonly IConfiguration configuration;

        public NotificationUserIdProvider(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string? GetUserId(HubConnectionContext connection)
        {
            string? signingKey = configuration["Notifications:SigningKey"];
            if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32)
            {
                return null;
            }

            HttpContext? httpContext = connection.GetHttpContext();
            if (httpContext == null)
            {
                return null;
            }

            string? token = ReadToken(httpContext.Request);
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            // Token format: user ID . expiry time . signature
            string[] parts = token.Split('.');
            if (parts.Length != 3)
            {
                return null;
            }

            int userId;
            if (!int.TryParse(parts[0], out userId) || userId <= 0)
            {
                return null;
            }

            long expiryTime;
            if (!long.TryParse(parts[1], out expiryTime) || !IsValidExpiry(expiryTime))
            {
                return null;
            }

            string signedContent = parts[0] + "." + parts[1];
            if (!HasValidSignature(signedContent, parts[2], signingKey))
            {
                return null;
            }

            return userId.ToString(CultureInfo.InvariantCulture);
        }

        private static string? ReadToken(HttpRequest request)
        {
            // WebSocket connections can supply the token in the query string.
            string? token = request.Query["access_token"];
            if (!string.IsNullOrEmpty(token))
            {
                return token;
            }

            // Other SignalR transport requests supply a Bearer authorization header.
            string authorization = request.Headers.Authorization.ToString();
            const string bearerPrefix = "Bearer ";
            if (authorization.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return authorization.Substring(bearerPrefix.Length);
            }

            return null;
        }

        private static bool IsValidExpiry(long expiryTime)
        {
            long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            const int maximumLifetimeSeconds = 600;

            return expiryTime >= currentTime && expiryTime <= currentTime + maximumLifetimeSeconds;
        }

        private static bool HasValidSignature(string content, string signature, string signingKey)
        {
            try
            {
                byte[] keyBytes = Encoding.UTF8.GetBytes(signingKey);
                byte[] contentBytes = Encoding.UTF8.GetBytes(content);
                byte[] expectedSignature = HMACSHA256.HashData(keyBytes, contentBytes);
                byte[] suppliedSignature = Convert.FromBase64String(signature);

                // Compare signatures without revealing how many bytes matched.
                return CryptographicOperations.FixedTimeEquals(expectedSignature, suppliedSignature);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}

