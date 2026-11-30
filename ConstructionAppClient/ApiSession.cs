using ConstructionApp.Shared;
using System;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    // Retained for the existing forms. Authentication is entirely client-side.
    public static class ApiSession
    {
        public static User CurrentUser { get; private set; }
        public static SignalRClient Notifications { get; private set; }
        public static DatabaseManager Database => new DatabaseManager();

        public static async Task<bool> SignInAsync(User credentials)
        {
            await SignOutAsync();
            var account = await Task.Run(() => Database.GetAuthenticatedUser(credentials));
            if (account == null) return false;
            await Task.Run(() => Database.EnsureNotificationSchema());
            credentials.userid = account.userid;
            credentials.role = account.role;
            CurrentUser = credentials;
            Notifications = new SignalRClient();
            await Notifications.ConnectAsync();
            return true;
        }

        public static async Task SignOutAsync()
        {
            var notifications = Notifications;
            Notifications = null;
            CurrentUser = null;
            if (notifications != null) await notifications.DisconnectAsync();
        }

        public static User RequireUser()
        {
            return CurrentUser ?? throw new UnauthorizedAccessException("Sign in first.");
        }

        public static User RequireRole(User.Role role)
        {
            User user = RequireUser();
            if (user.role != role) throw new UnauthorizedAccessException("This operation requires the " + role + " role.");
            return user;
        }
    }
}
