using ConstructionApp.Shared;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    public sealed class SignalRClient
    {
        private readonly User user;
        private HubConnection connection;
        private Timer retryTimer;
        private readonly SemaphoreSlim sync = new SemaphoreSlim(1, 1);
        private bool stopped;
        public event Action UnreadChanged;
        public List<Notification> Unread { get; private set; } = new List<Notification>();
        public bool IsConnected => connection?.State == HubConnectionState.Connected;

        public SignalRClient()
        {
            user = ApiSession.RequireUser();
        }

        private string IdentityToken()
        {
            string key = ClientSettings.NotificationKey;
            if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
                throw new InvalidOperationException("Configure the same NotificationSigningKey (at least 32 characters) on clients and server.");
            string payload = user.userid.ToString(CultureInfo.InvariantCulture) + "." +
                DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
                return payload + "." + Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
        }

        public async Task ConnectAsync()
        {
            if (stopped) return;
            try { await RefreshAsync(); }
            catch (Exception ex) { Trace.TraceWarning("Unread notifications could not be loaded: " + ex.Message); }
            retryTimer = retryTimer ?? new Timer(async _ => await TickAsync(), null, 10000, 10000);
            await TryConnectAsync();
        }

        private async Task TickAsync()
        {
            if (stopped || !await sync.WaitAsync(0)) return;
            try
            {
                // Also catches a notification whose sender could not reach the hub.
                await RefreshAsync();
                await TryConnectAsync();
            }
            catch (Exception ex) { Trace.TraceWarning(ex.ToString()); }
            finally { sync.Release(); }
        }

        private async Task TryConnectAsync()
        {
            try
            {
                if (stopped) return;
                if (connection == null)
                {
                    connection = new HubConnectionBuilder()
                        .WithUrl(ClientSettings.HubUrl, options => options.AccessTokenProvider = () => Task.FromResult(IdentityToken()))
                        .WithAutomaticReconnect().Build();
                    connection.On<int>("ReceiveNotification", async id => await RefreshAsync());
                    connection.Reconnected += async id => await RefreshAsync();
                }
                if (connection.State == HubConnectionState.Disconnected)
                {
                    using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3)))
                        await connection.StartAsync(timeout.Token);
                }
                // Fetch after connecting as well to close the login/connect race.
                if (!stopped) await RefreshAsync();
            }
            catch (Exception ex) { Trace.TraceWarning("Live notifications unavailable: " + ex.Message); }
        }

        public async Task RefreshAsync()
        {
            if (stopped) return;
            var unread = await Task.Run(() => ApiSession.Database.GetUnreadNotifications(user.userid));
            if (stopped) return;
            Unread = unread;
            UnreadChanged?.Invoke();
        }

        public async Task SendAsync(Notification notification)
        {
            if (notification == null || !IsConnected || stopped) return;
            try { await connection.InvokeAsync("SendNotification", notification.NotificationID, notification.RecipientID); }
            catch (Exception ex) { Trace.TraceWarning("Notification is saved; live delivery failed: " + ex.Message); }
        }

        public async Task DisconnectAsync()
        {
            stopped = true;
            retryTimer?.Dispose();
            await sync.WaitAsync();
            try
            {
                if (connection != null) await connection.DisposeAsync();
            }
            catch (Exception ex) { Trace.TraceWarning(ex.ToString()); }
            finally { sync.Release(); }
        }
    }
}


       
