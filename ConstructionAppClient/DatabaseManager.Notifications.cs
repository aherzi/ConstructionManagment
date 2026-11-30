using ConstructionApp.Shared;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Linq;

namespace ConstructionAppClient
{
    public partial class DatabaseManager
    {
        private static readonly object NotificationSchemaLock = new object();
        private static string initializedNotificationDatabase;

        public void EnsureNotificationSchema()
        {
            lock (NotificationSchemaLock)
            {
                if (string.Equals(initializedNotificationDatabase, databasePath, StringComparison.OrdinalIgnoreCase)) return;
                using var connection = GetConnection();
                connection.Open();
                bool exists = connection.GetSchema("Tables").Rows.Cast<System.Data.DataRow>()
                    .Any(row => string.Equals(Convert.ToString(row["TABLE_NAME"]), "Notification", StringComparison.OrdinalIgnoreCase));
                if (!exists)
                {
                    connection.Close();
                    if (File.Exists(Path.ChangeExtension(databasePath, ".laccdb")))
                        throw new InvalidOperationException("Close Access and other app instances once so the notification table can be initialized safely.");
                    File.Copy(databasePath, databasePath + ".notification-schema-backup-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".accdb");
                    connection.Open();
                    using var create = new OleDbCommand(
                        "CREATE TABLE [Notification] ([NotificationID] COUNTER CONSTRAINT [PK_Notification] PRIMARY KEY, " +
                        "[SenderID] LONG NOT NULL, [RecipientID] LONG NOT NULL, [Message] TEXT(255) NOT NULL, " +
                        "[DateCreated] DATETIME NOT NULL, [IsRead] BIT NOT NULL)", connection);
                    create.ExecuteNonQuery();
                    create.CommandText = "CREATE INDEX [IX_Notification_Recipient_Unread] ON [Notification] ([RecipientID], [IsRead], [DateCreated])";
                    create.ExecuteNonQuery();
                }
                var columns = connection.GetSchema("Columns", new string[] { null, null, "Notification", null })
                    .Rows.Cast<System.Data.DataRow>().Select(row => Convert.ToString(row["COLUMN_NAME"]));
                string[] required = { "NotificationID", "SenderID", "RecipientID", "Message", "DateCreated", "IsRead" };
                if (required.Except(columns, StringComparer.OrdinalIgnoreCase).Any())
                    throw new InvalidOperationException("The existing Notification table does not match the required notification schema.");
                initializedNotificationDatabase = databasePath;
            }
        }

        private static Notification InsertNotification(OleDbConnection connection, OleDbTransaction transaction,
            int senderId, int recipientId, string message)
        {
            if (senderId <= 0 || recipientId <= 0) throw new InvalidOperationException("A notification requires valid user IDs.");
            var notification = new Notification
            {
                SenderID = senderId, RecipientID = recipientId, Message = message,
                DateCreated = DateTime.UtcNow, IsRead = false
            };
            using (var command = new OleDbCommand(
                "INSERT INTO [Notification] ([SenderID], [RecipientID], [Message], [DateCreated], [IsRead]) VALUES (?, ?, ?, ?, ?)",
                connection, transaction))
            {
                command.Parameters.Add("@Sender", OleDbType.Integer).Value = senderId;
                command.Parameters.Add("@Recipient", OleDbType.Integer).Value = recipientId;
                command.Parameters.Add("@Message", OleDbType.VarWChar, 255).Value = message;
                command.Parameters.Add("@Created", OleDbType.Date).Value = notification.DateCreated;
                command.Parameters.Add("@Read", OleDbType.Boolean).Value = false;
                command.ExecuteNonQuery();
                command.CommandText = "SELECT @@IDENTITY";
                command.Parameters.Clear();
                notification.NotificationID = Convert.ToInt32(command.ExecuteScalar());
            }
            return notification;
        }

        private static void AddSubmissionNotification(OleDbConnection connection, OleDbTransaction transaction,
            ProgressUpdate update, int senderId)
        {
            using (var lookup = new OleDbCommand(
                "SELECT c.[UserID] FROM [Site] AS s INNER JOIN [Contractor] AS c ON s.[ContractorID] = c.[ContractorID] WHERE s.[SiteID] = ?",
                connection, transaction))
            {
                lookup.Parameters.Add("@Site", OleDbType.Integer).Value = update.SiteID;
                object recipient = lookup.ExecuteScalar();
                if (recipient == null || recipient == DBNull.Value) throw new InvalidOperationException("The site has no assigned contractor.");
                update.Notification = InsertNotification(connection, transaction, senderId, Convert.ToInt32(recipient),
                    "A worker submitted a progress update for site " + update.SiteID + ".");
            }
        }

        public List<Notification> GetUnreadNotifications(int recipientId)
        {
            if (ApiSession.RequireUser().userid != recipientId) throw new UnauthorizedAccessException("Invalid recipient.");
            var notifications = new List<Notification>();
            using var connection = GetConnection();
            connection.Open();
            using var command = new OleDbCommand(
                "SELECT [NotificationID], [SenderID], [RecipientID], [Message], [DateCreated], [IsRead] FROM [Notification] " +
                "WHERE [RecipientID] = ? AND [IsRead] = False ORDER BY [DateCreated], [NotificationID]", connection);
            command.Parameters.Add("@Recipient", OleDbType.Integer).Value = recipientId;
            using var reader = command.ExecuteReader();
            while (reader.Read())
                notifications.Add(new Notification
                {
                    NotificationID = Convert.ToInt32(reader["NotificationID"]),
                    SenderID = Convert.ToInt32(reader["SenderID"]), RecipientID = Convert.ToInt32(reader["RecipientID"]),
                    Message = Convert.ToString(reader["Message"]), DateCreated = Convert.ToDateTime(reader["DateCreated"]),
                    IsRead = Convert.ToBoolean(reader["IsRead"])
                });
            return notifications;
        }

        public bool MarkNotificationRead(int notificationId, int recipientId)
        {
            if (ApiSession.RequireUser().userid != recipientId) throw new UnauthorizedAccessException("Invalid recipient.");
            using var connection = GetConnection();
            connection.Open();
            using var command = new OleDbCommand(
                "UPDATE [Notification] SET [IsRead] = True WHERE [NotificationID] = ? AND [RecipientID] = ?", connection);
            command.Parameters.Add("@Notification", OleDbType.Integer).Value = notificationId;
            command.Parameters.Add("@Recipient", OleDbType.Integer).Value = recipientId;
            return command.ExecuteNonQuery() == 1;
        }

        // A conditional update makes concurrent or repeated approvals safe. The status and notification commit together.
        public Notification ReviewProgressUpdate(int updateId, int contractorUserId, bool approve)
        {
            var user = ApiSession.RequireRole(User.Role.Contractor);
            if (user.userid != contractorUserId) throw new UnauthorizedAccessException("Invalid contractor.");
            using var connection = GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            int siteId;
            int ownerUserId = 0;
            using (var lookup = new OleDbCommand(
                "SELECT s.[SiteID], s.[OwnerID] FROM ([ProgressUpdate] AS p INNER JOIN [Site] AS s ON p.[SiteID] = s.[SiteID]) " +
                "INNER JOIN [Contractor] AS c ON s.[ContractorID] = c.[ContractorID] WHERE p.[UpdateID] = ? AND c.[UserID] = ?", connection, transaction))
            {
                lookup.Parameters.Add("@Update", OleDbType.Integer).Value = updateId;
                lookup.Parameters.Add("@Contractor", OleDbType.Integer).Value = contractorUserId;
                using var reader = lookup.ExecuteReader();
                if (!reader.Read()) throw new UnauthorizedAccessException("You can only review updates for your own sites.");
                siteId = Convert.ToInt32(reader["SiteID"]);
            }
            if (approve)
            {
                using var lookup = new OleDbCommand(
                    "SELECT o.[UserID] FROM [Site] AS s INNER JOIN [Owner] AS o ON s.[OwnerID] = o.[OwnerID] WHERE s.[SiteID] = ?", connection, transaction);
                lookup.Parameters.Add("@Site", OleDbType.Integer).Value = siteId;
                object owner = lookup.ExecuteScalar();
                if (owner == null || owner == DBNull.Value) throw new InvalidOperationException("The site has no linked owner account.");
                ownerUserId = Convert.ToInt32(owner);
            }
            using (var command = new OleDbCommand(
                "UPDATE [ProgressUpdate] SET [Status] = ? WHERE [UpdateID] = ? AND [Status] = 'Pending'", connection, transaction))
            {
                command.Parameters.Add("@Status", OleDbType.VarWChar).Value = approve ? "Approved" : "Rejected";
                command.Parameters.Add("@Update", OleDbType.Integer).Value = updateId;
                if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("This update has already been reviewed. Refresh the list.");
            }
            Notification notification = approve ? InsertNotification(connection, transaction, contractorUserId, ownerUserId,
                "Your contractor approved a progress update for site " + siteId + ".") : null;
            transaction.Commit();
            return notification;
        }

        public List<ProgressUpdate> GetProgressUpdates(int siteId)
        {
            User user = ApiSession.RequireUser();
            string query = "SELECT p.[UpdateID], p.[SiteID], p.[PhaseID], p.[WorkerID], p.[Description], p.[DateSubmitted], p.[Status], ph.[PhotoPath] " +
                "FROM ([ProgressUpdate] AS p INNER JOIN [Site] AS s ON p.[SiteID] = s.[SiteID]) LEFT JOIN [ProgressPhoto] AS ph ON p.[UpdateID] = ph.[ProgressUpdateID] " +
                "WHERE p.[SiteID] = ? AND ";
            if (user.role == User.Role.Owner)
                query += "p.[Status] = 'Approved' AND s.[OwnerID] IN (SELECT [OwnerID] FROM [Owner] WHERE [UserID] = ?)";
            else if (user.role == User.Role.Contractor)
                query += "s.[ContractorID] IN (SELECT [ContractorID] FROM [Contractor] WHERE [UserID] = ?)";
            else
                query += "p.[WorkerID] IN (SELECT [WorkerID] FROM [Worker] WHERE [UserID] = ?)";
            query += " ORDER BY p.[DateSubmitted] DESC, p.[UpdateID] DESC";
            using var connection = GetConnection();
            connection.Open();
            using var command = new OleDbCommand(query, connection);
            command.Parameters.Add("@Site", OleDbType.Integer).Value = siteId;
            command.Parameters.Add("@User", OleDbType.Integer).Value = user.userid;
            using var reader = command.ExecuteReader();
            var updates = new List<ProgressUpdate>();
            while (reader.Read()) updates.Add(new ProgressUpdate
            {
                UpdateID = Convert.ToInt32(reader["UpdateID"]), SiteID = siteId,
                PhaseID = Convert.ToInt32(reader["PhaseID"]), WorkerID = Convert.ToInt32(reader["WorkerID"]),
                Description = Convert.ToString(reader["Description"]), DateSubmitted = Convert.ToDateTime(reader["DateSubmitted"]),
                Status = Convert.ToString(reader["Status"]), PhotoPath = Convert.ToString(reader["PhotoPath"])
            });
            return updates;
        }

        public List<Site> GetSitesForUser(User user)
        {
            if (ApiSession.RequireUser().userid != user.userid) throw new UnauthorizedAccessException("Invalid user.");
            if (user.role == User.Role.Contractor)
            {
                var contractor = GetContractor(user);
                return contractor == null ? new List<Site>() : GetContractorSites(contractor.ContractorID);
            }
            if (user.role == User.Role.Worker)
                return GetAssignedSites(user).ConvertAll(s => new Site { SiteID = s.SiteId, SiteName = s.SiteName, Address = s.Address });
            using var connection = GetConnection();
            connection.Open();
            using var command = new OleDbCommand(
                "SELECT s.[SiteID], s.[SiteName], s.[Address] FROM [Site] AS s INNER JOIN [Owner] AS o ON s.[OwnerID] = o.[OwnerID] WHERE o.[UserID] = ?", connection);
            command.Parameters.Add("@User", OleDbType.Integer).Value = user.userid;
            using var reader = command.ExecuteReader();
            var sites = new List<Site>();
            while (reader.Read()) sites.Add(new Site
            {
                SiteID = Convert.ToInt32(reader["SiteID"]), SiteName = Convert.ToString(reader["SiteName"]), Address = Convert.ToString(reader["Address"])
            });
            return sites;
        }
    }
}
