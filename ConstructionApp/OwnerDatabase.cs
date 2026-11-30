using System.Data.OleDb;
using ConstructionApp.Shared;

namespace ConstructionAppServer
{
    public class OwnerDatabase
    {
        private readonly DatabaseManager dbmanager;

        public OwnerDatabase(DatabaseManager dbmanager)
        {
            this.dbmanager = dbmanager;
        }

        // Finds the owner for this login. Creates the Owner row the first time.
        public Owner? GetOwner(User user)
        {
            using (OleDbConnection connection = dbmanager.GetConnection())
            {
                connection.Open();

                int userId;
                string username;
                using (OleDbCommand command = new OleDbCommand(
                    "SELECT [UserID], [Username] FROM [UserAccount] WHERE [Username] = ? AND [Password] = ? AND [Role] = ?", connection))
                {
                    command.Parameters.AddWithValue("?", user.username);
                    command.Parameters.AddWithValue("?", user.password);
                    command.Parameters.Add("?", OleDbType.Integer).Value = (int)User.Role.Owner;
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        userId = Convert.ToInt32(reader[0]);
                        username = Convert.ToString(reader[1]) ?? "";
                    }
                }

                int ownerId = GetOrCreateOwnerID(connection, userId);
                return new Owner
                {
                    userid = userId,
                    username = username,
                    role = User.Role.Owner,
                    OwnerID = ownerId
                };
            }
        }

        private static int GetOrCreateOwnerID(OleDbConnection connection, int userId)
        {
            using (OleDbCommand lookup = new OleDbCommand(
                "SELECT [OwnerID] FROM [Owner] WHERE [UserID] = ?", connection))
            {
                lookup.Parameters.Add("?", OleDbType.Integer).Value = userId;
                object? existing = lookup.ExecuteScalar();
                if (existing != null && existing != DBNull.Value)
                    return Convert.ToInt32(existing);
            }
            using (OleDbCommand insert = new OleDbCommand(
                "INSERT INTO [Owner] ([UserID]) VALUES (?)", connection))
            {
                insert.Parameters.Add("?", OleDbType.Integer).Value = userId;
                insert.ExecuteNonQuery();
            }
            using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection))
            {
                return Convert.ToInt32(identity.ExecuteScalar());
            }
        }
    }
}
