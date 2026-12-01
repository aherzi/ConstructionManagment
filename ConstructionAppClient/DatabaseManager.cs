using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConstructionApp.Shared;
using System.Data.OleDb;
using System.Security.Cryptography.X509Certificates;
using static ConstructionApp.Shared.Phase;
namespace ConstructionAppClient

{

    public partial class DatabaseManager
    {
        private static readonly string[] DefaultPhaseNames =
        {
            "Planning", "Foundation", "Framing", "Roofing", "Plumbing", "Electrical", "Finishing"
        };

        private readonly string databasePath;
        private readonly string photoDirectory;
        public DatabaseManager()
        {
            databasePath = ClientSettings.DatabasePath;
            photoDirectory = ClientSettings.PhotoDirectory;
            if (!File.Exists(databasePath))
                throw new FileNotFoundException("The configured shared Access database was not found.", databasePath);
        }
        public OleDbConnection GetConnection()
        {
            string connectionString = new OleDbConnectionStringBuilder
            {
                Provider = ClientSettings.OleDbProvider,
                DataSource = databasePath
            }.ConnectionString;
            return new OleDbConnection(connectionString);
        }
        public void CloseConnection(OleDbConnection connection)
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
            }
        }
        public User GetAuthenticatedUser(User credentials)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = new OleDbCommand(
                "SELECT [UserID], [Username], [Role] FROM [UserAccount] WHERE [Username] = ? AND [Password] = ?", connection);
            command.Parameters.Add("@Username", OleDbType.VarWChar).Value = credentials.username;
            command.Parameters.Add("@Password", OleDbType.VarWChar).Value = credentials.password;
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new User
            {
                userid = Convert.ToInt32(reader["UserID"]),
                username = Convert.ToString(reader["Username"]) ?? string.Empty,
                role = (User.Role)Convert.ToInt32(reader["Role"])
            };
        }
        public bool UserExists(User user)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM UserAccount WHERE Email = ?";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", user.email);
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        public bool RegisterUser(User user)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                using (OleDbTransaction transaction = connection.BeginTransaction())
                {
                    using (OleDbCommand command = new OleDbCommand(
                        "INSERT INTO UserAccount ([Username], [Password], [Email], [Role]) VALUES (?, ?, ?, ?)", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Username", user.username);
                        command.Parameters.AddWithValue("@Password", user.password);
                        command.Parameters.AddWithValue("@Email", user.email);
                        command.Parameters.Add("@Role", OleDbType.Integer).Value = (int)user.role;
                        if (command.ExecuteNonQuery() != 1) return false;
                    }
                    using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
                    {
                        user.userid = Convert.ToInt32(identity.ExecuteScalar());
                    }
                    if (user.role == User.Role.Contractor)
                    {
                        GetOrCreateContractorID(connection, transaction, user.userid);

                    }
                    else if (user.role == User.Role.Worker)
                    {
                        GetOrCreateWorkerID(connection, transaction, user.userid);
                    }
                    else if (user.role == User.Role.Owner)
                    {
                        GetOrCreateOwnerID(connection, transaction, user.userid);
                    }
                    transaction.Commit();

                    return true;
                }
            }
        }

        private static int GetOrCreateContractorID(OleDbConnection connection, OleDbTransaction transaction, int userId)
        {
            using (OleDbCommand lookup = new OleDbCommand(
                "SELECT [ContractorID] FROM Contractor WHERE [UserID] = ?", connection, transaction))
            {
                lookup.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                object existingId = lookup.ExecuteScalar();
                if (existingId != null && existingId != DBNull.Value)
                    return Convert.ToInt32(existingId);
            }
            using (OleDbCommand insert = new OleDbCommand(
                "INSERT INTO Contractor ([UserID]) VALUES (?)", connection, transaction))
            {
                insert.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                insert.ExecuteNonQuery();
            }
            using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
            {
                return Convert.ToInt32(identity.ExecuteScalar());
            }
        }
        private static int GetOrCreateWorkerID(OleDbConnection connection, OleDbTransaction transaction, int userId)
        {
            using (OleDbCommand lookup = new OleDbCommand(
                "SELECT [WorkerID] FROM Worker WHERE [UserID] = ?", connection, transaction))
            {
                lookup.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                object existingId = lookup.ExecuteScalar();
                if (existingId != null && existingId != DBNull.Value)
                    return Convert.ToInt32(existingId);
            }
            using (OleDbCommand insert = new OleDbCommand(
                "INSERT INTO Worker ([UserID]) VALUES (?)", connection, transaction))
            {
                insert.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                insert.ExecuteNonQuery();
            }
            using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
            {
                return Convert.ToInt32(identity.ExecuteScalar());
            }
        }
        private static int GetOrCreateOwnerID(OleDbConnection connection, OleDbTransaction transaction, int userId)
        {
            using (OleDbCommand lookup = new OleDbCommand(
                "SELECT [OwnerID] FROM [Owner] WHERE [UserID] = ?", connection, transaction))
            {
                lookup.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                object existingId = lookup.ExecuteScalar();
                if (existingId != null && existingId != DBNull.Value)
                    return Convert.ToInt32(existingId);
            }
            using (OleDbCommand insert = new OleDbCommand(
                "INSERT INTO [Owner] ([UserID]) VALUES (?)", connection, transaction))
            {
                insert.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                insert.ExecuteNonQuery();
            }
            using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
            {
                return Convert.ToInt32(identity.ExecuteScalar());
            }
        }

        public List<Owner> GetAllOwners()
        {
            List<Owner> owners = new List<Owner>();
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                const string query = "SELECT o.[OwnerID], u.[UserID], u.[Username] " +
                    "FROM [Owner] AS o INNER JOIN [UserAccount] AS u ON o.[UserID] = u.[UserID] " +
                    "WHERE u.[Role] = ? ORDER BY u.[Username], o.[OwnerID]";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.Add("@Role", OleDbType.Integer).Value = (int)User.Role.Owner;
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            owners.Add(new Owner
                            {
                                OwnerID = Convert.ToInt32(reader["OwnerID"]),
                                userid = Convert.ToInt32(reader["UserID"]),
                                username = Convert.ToString(reader["Username"]),
                                role = User.Role.Owner
                            });
                        }
                    }
                }
            }
            return owners;
        }

        public bool VerifyUser(User user)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM UserAccount WHERE ([Username]=@Username AND [Password]=@Password) ";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", user.username);
                    command.Parameters.AddWithValue("@Password", user.password);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
        public int GetRole(User user)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                string query = "SELECT Role FROM UserAccount WHERE ([Username]=@Username AND [Password]=@Password) ";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", user.username);
                    command.Parameters.AddWithValue("@Password", user.password);
                    int role = Convert.ToInt32(command.ExecuteScalar());
                    return role;
                }
            }

        }
        public Boolean CreateSite(Site site)
        {
            if (site.owner == null || site.owner.OwnerID <= 0)
                throw new ArgumentException("Select a property owner.", nameof(site));
            if (site.contractor == null || site.contractor.ContractorID <= 0)
                throw new ArgumentException("A valid contractor is required.", nameof(site));
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                using (OleDbTransaction transaction = connection.BeginTransaction())
                {
                    using (OleDbCommand ownerLookup = new OleDbCommand(
                        "SELECT COUNT(*) FROM [Owner] AS o INNER JOIN [UserAccount] AS u ON o.[UserID] = u.[UserID] " +
                        "WHERE o.[OwnerID] = ? AND u.[Role] = ?", connection, transaction))
                    {
                        ownerLookup.Parameters.Add("@OwnerID", OleDbType.Integer).Value = site.owner.OwnerID;
                        ownerLookup.Parameters.Add("@Role", OleDbType.Integer).Value = (int)User.Role.Owner;
                        if (Convert.ToInt32(ownerLookup.ExecuteScalar()) == 0)
                            throw new ArgumentException("The selected property owner does not exist.", nameof(site));
                    }
                    string query = "INSERT INTO Site ([ContractorID],[SiteName],[Address],[StartDate],[EstimatedCompletionDate],[Zoning],[Description],[DateCreated],[OwnerID]) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)";
                    using (OleDbCommand command = new OleDbCommand(query, connection, transaction))
                    {
                        command.Parameters.Add("@ContractorID", OleDbType.Integer).Value = site.contractor.ContractorID;
                        command.Parameters.Add("@SiteName", OleDbType.VarWChar).Value = site.SiteName;
                        command.Parameters.Add("@Address", OleDbType.VarWChar).Value = site.Address;
                        command.Parameters.Add("@StartDate", OleDbType.Date).Value = site.StartDate;
                        command.Parameters.Add("@EstimatedCompletionDate", OleDbType.Date).Value = site.EstimatedCompletionDate;
                        command.Parameters.Add("@Zoning", OleDbType.Integer).Value = (int)site.zoning;
                        command.Parameters.Add("@Description", OleDbType.LongVarWChar).Value = site.Description ?? "";
                        command.Parameters.Add("@DateCreated", OleDbType.Date).Value = site.DateCreated;
                        command.Parameters.Add("@OwnerID", OleDbType.Integer).Value = site.owner.OwnerID;
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected != 1)
                            return false;

                        int siteId;
                        using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
                        {
                            siteId = Convert.ToInt32(identity.ExecuteScalar());
                        }
                        AssignDefaultPhases(connection, transaction, siteId);
                        transaction.Commit();
                        site.SiteID = siteId;
                        return true;
                    }
                }
            }
        }
        public Contractor GetContractor(User user)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                using (OleDbTransaction transaction = connection.BeginTransaction())
                {
                    Contractor contractor;
                    using (OleDbCommand command = new OleDbCommand(
                        "SELECT [UserID], [Username] FROM UserAccount WHERE [Username] = ? AND [Password] = ? AND [Role] = ?", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Username", user.username);
                        command.Parameters.AddWithValue("@Password", user.password);
                        command.Parameters.Add("@Role", OleDbType.Integer).Value = (int)User.Role.Contractor;
                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read()) return null;
                            contractor = new Contractor
                            {
                                userid = Convert.ToInt32(reader["UserID"]),
                                username = Convert.ToString(reader["Username"]),
                                role = User.Role.Contractor
                            };
                        }
                    }
                    contractor.ContractorID = GetOrCreateContractorID(connection, transaction, contractor.userid);
                    transaction.Commit();
                    return contractor;
                }
            }
        }
        public Worker GetWorker(int workerId)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();

                string query =
                    "SELECT w.[WorkerID], u.[UserID], u.[Username] " +
                    "FROM [Worker] AS w " +
                    "INNER JOIN [UserAccount] AS u ON w.[UserID] = u.[UserID] " +
                    "WHERE w.[WorkerID] = ? AND u.[Role] = ?";

                using (OleDbCommand command =
                    new OleDbCommand(query, connection))
                {
                    command.Parameters.Add("@WorkerID", OleDbType.Integer)
                        .Value = workerId;
                    command.Parameters.Add("@Role", OleDbType.Integer)
                        .Value = (int)User.Role.Worker;

                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        return new Worker
                        {
                            WorkerID = Convert.ToInt32(reader["WorkerID"]),
                            userid = Convert.ToInt32(reader["UserID"]),
                            username = Convert.ToString(reader["Username"]),
                            role = User.Role.Worker
                        };
                    }
                }
            }
        }
        public bool AssignWorkerToSite(int siteId, int workerId)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();

                string query = "INSERT INTO [AssignedWorker] " + "([WorkerID], [SiteID], [DateAssigned], [AssignmentStatus]) " +
                "VALUES (?, ?, ?, ?)";

                using (OleDbCommand command =
                    new OleDbCommand(query, connection))
                {
                    command.Parameters.Add("@WorkerID", OleDbType.Integer).Value = workerId;

                    command.Parameters.Add("@SiteID", OleDbType.Integer)
                        .Value = siteId;

                    command.Parameters.Add("@DateAssigned", OleDbType.Date)
                        .Value = DateTime.Now;

                    command.Parameters.Add("@AssignmentStatus", OleDbType.VarWChar)
                        .Value = "Assigned";


                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        public List<Site> GetContractorSites(int contractorId)
        {
            var sites = new List<Site>();
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                ValidateSiteColumns(connection);
                using (OleDbCommand command = new OleDbCommand(
                    "SELECT [SiteID], [SiteName], [Address], [StartDate], [EstimatedCompletionDate], [Zoning], [Description], [DateCreated], [OwnerID] FROM [Site] WHERE [ContractorID] = ? ORDER BY [SiteID] DESC", connection))
                {
                    command.Parameters.Add("@ContractorID", OleDbType.Integer).Value = contractorId;
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sites.Add(new Site
                            {
                                SiteID = Convert.ToInt32(reader["SiteID"]),
                                SiteName = Convert.ToString(reader["SiteName"]),
                                Address = Convert.ToString(reader["Address"]),
                                StartDate = reader["StartDate"] == DBNull.Value ? default : Convert.ToDateTime(reader["StartDate"]),
                                EstimatedCompletionDate = Convert.ToDateTime(reader["EstimatedCompletionDate"]),
                                DateCreated = reader["DateCreated"] == DBNull.Value ? default : Convert.ToDateTime(reader["DateCreated"]),
                                zoning = reader["Zoning"] == DBNull.Value ? default : (Site.Zoning)Convert.ToInt32(reader["Zoning"]),
                                Description = Convert.ToString(reader["Description"]),
                                contractor = new Contractor { ContractorID = contractorId },
                                owner = reader["OwnerID"] == DBNull.Value ? null : new Owner { OwnerID = Convert.ToInt32(reader["OwnerID"]) },
                                workers = new List<Worker>()
                            });
                        }
                    }
                }
            }
            return sites;
        }

        private void ValidateSiteColumns(OleDbConnection connection)
        {
            var columns = connection.GetSchema("Columns", new string[] { null, null, "Site", null });
            var actual = columns.Rows.Cast<System.Data.DataRow>()
                .Select(row => Convert.ToString(row["COLUMN_NAME"]) ?? "")
                .ToArray();
            string[] required = { "SiteID", "SiteName", "Address", "StartDate", "EstimatedCompletionDate", "Zoning", "Description", "DateCreated", "ContractorID", "OwnerID" };
            var missing = required.Except(actual, StringComparer.OrdinalIgnoreCase).ToArray();
            if (missing.Length > 0)
            {
                throw new InvalidOperationException(
                    $"The Site table in '{databasePath}' is missing these fields: {string.Join(", ", missing)}. " +
                    $"Actual fields: {string.Join(", ", actual)}.");
            }
        }

        public bool AssignContractorToSite(int siteId, int contractorId)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();

                string query =
                    "UPDATE Site SET ContractorID = ? WHERE SiteID = ?";

                using (OleDbCommand command =
                    new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("?", contractorId);
                    command.Parameters.AddWithValue("?", siteId);

                    return command.ExecuteNonQuery() > 0;
                }
            }

        }
        public List<Worker> GetAllWorkers()
        {
            List<Worker> workers = new List<Worker>();

            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT Worker.WorkerID, UserAccount.Username
            FROM Worker
            INNER JOIN UserAccount
            ON Worker.UserID = UserAccount.UserID";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Worker worker = new Worker
                        {
                            WorkerID = Convert.ToInt32(reader["WorkerID"]),
                            username = reader["Username"].ToString()
                        };

                        workers.Add(worker);
                    }
                }
            }

            return workers;
        }
        public bool AddPhase(Phase phase)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO [SitePhase] ([SiteID],[PhaseID], [Status], [StartDate], [CompletionDate], [EstimatedCompletionDate], [PercentComplete]) VALUES (?, ?, ?, ?, ?, ?,?)";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("?", phase.site.SiteID);
                    command.Parameters.AddWithValue("?", phase.PhaseID);
                    command.Parameters.AddWithValue("?",phase.status ?? "Not Started");

                    command.Parameters.Add("?", OleDbType.Date).Value =
                        (object)phase.StartDate ?? DBNull.Value;

                    command.Parameters.Add("?", OleDbType.Date).Value =
                        (object)phase.CompletionDate ?? DBNull.Value;

                    command.Parameters.Add("?", OleDbType.Date).Value =
                        (object)phase.EstimatedCompletionDate ?? DBNull.Value;

                    command.Parameters.AddWithValue("?", phase.PercentComplete);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdatePhase(Phase phase)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"UPDATE [SitePhase] SET [Status] = ?,[StartDate] = ?,[CompletionDate] = ?,[EstimatedCompletionDate] = ?,[PercentComplete] = ?
                                WHERE [SiteID] = ? AND [PhaseID] = ?";

                using (OleDbCommand command =
                    new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("?",
                        phase.status ?? "Not Started");

                    command.Parameters.Add("?", OleDbType.Date).Value =
                        (object)phase.StartDate ?? DBNull.Value;

                    command.Parameters.Add("?", OleDbType.Date).Value =
                        (object)phase.CompletionDate ?? DBNull.Value;

                    command.Parameters.Add("?", OleDbType.Date).Value =
                        (object)phase.EstimatedCompletionDate ?? DBNull.Value;

                    command.Parameters.AddWithValue("?", phase.PercentComplete);

                    command.Parameters.AddWithValue("?", phase.site.SiteID);
                    command.Parameters.AddWithValue("?", phase.PhaseID);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Phase> GetPhasesBySite(int siteId)
        {
            List<Phase> phases = new List<Phase>();

            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"SELECT p.[PhaseID],
                               p.[PhaseName],
                               p.[Description],
                               sp.[Status],
                               sp.[StartDate],
                               sp.[CompletionDate],
                               sp.[EstimatedCompletionDate],
                               sp.[PercentComplete]
                        FROM [SitePhase] AS sp
                        INNER JOIN [Phase] AS p
                        ON sp.[PhaseID] = p.[PhaseID]
                        WHERE sp.[SiteID] = ?
                        ORDER BY p.[DefaultSequence]";

                using (OleDbCommand command =
                    new OleDbCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@SiteID", OleDbType.Integer).Value = siteId;

                    using (OleDbDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            phases.Add(new Phase
                            {
                                PhaseID = Convert.ToInt32(
                                    reader["PhaseID"]),

                                PhaseName = Convert.ToString(
                                    reader["PhaseName"]),

                                Description = Convert.ToString(
                                    reader["Description"]),

                                status = reader["Status"] == DBNull.Value
                                    ? "Not Started"
                                    : Convert.ToString(reader["Status"]),

                                StartDate = reader["StartDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["StartDate"]),

                                CompletionDate = reader["CompletionDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["CompletionDate"]),

                                EstimatedCompletionDate =
                                    reader["EstimatedCompletionDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        reader["EstimatedCompletionDate"]),

                                PercentComplete =
                                    reader["PercentComplete"] == DBNull.Value
                                    ? 0m
                                    : Convert.ToDecimal(reader["PercentComplete"]),

                                site = new Site
                                {
                                    SiteID = siteId
                                }
                            });
                        }
                    }
                }
            }

            return phases;
        }
        public int AddSite(Site site)
        {
            if (!CreateSite(site))
                throw new InvalidOperationException("Failed to create the site and its default phases.");
            return site.SiteID;
        }

        public List<Site> GetAllSites()
        {
            List<Site> sites = new List<Site>();
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                string query = "SELECT [SiteID], [SiteName], [Address], [OwnerID], [ContractorID], [StartDate] FROM [Site]";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Site site = new Site();
                        site.SiteID = Convert.ToInt32(reader[0]);
                        site.SiteName = reader.IsDBNull(1) ? "" : reader[1].ToString();
                        site.Address = reader.IsDBNull(2) ? "" : reader[2].ToString();
                        site.owner = reader.IsDBNull(3) ? null : new Owner { OwnerID = Convert.ToInt32(reader[3]) };
                        site.contractor = reader.IsDBNull(4) ? null : new Contractor { ContractorID = Convert.ToInt32(reader[4]) };
                        site.StartDate = reader.IsDBNull(5) ? DateTime.Today : Convert.ToDateTime(reader[5]);
                        sites.Add(site);
                    }
                }
            }
            return sites;
        }

        public List<AssignedSite> GetAssignedSites(User user)
        {
            var sites = new List<AssignedSite>();
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                // WorkerID belongs to Worker, not UserAccount. Include every assignment status.
                const string query = @"SELECT s.[SiteID], s.[SiteName], s.[Address],
                           a.[DateAssigned], a.[AssignmentStatus]
                    FROM (([Site] AS s
                    INNER JOIN [AssignedWorker] AS a ON s.[SiteID] = a.[SiteID])
                    INNER JOIN [Worker] AS w ON a.[WorkerID] = w.[WorkerID])
                    INNER JOIN [UserAccount] AS u ON w.[UserID] = u.[UserID]
                    WHERE u.[Username] = ? AND u.[Password] = ? AND u.[Role] = ?
                    ORDER BY s.[SiteName], s.[SiteID]";
                using (var command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", user.username);
                    command.Parameters.AddWithValue("@Password", user.password);
                    command.Parameters.AddWithValue("@Role", (int)User.Role.Worker);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sites.Add(new AssignedSite
                            {
                                SiteId = Convert.ToInt32(reader["SiteID"]),
                                SiteName = Convert.ToString(reader["SiteName"]) ?? string.Empty,
                                Address = Convert.ToString(reader["Address"]) ?? string.Empty,
                                DateAssigned = reader["DateAssigned"] == DBNull.Value
                                    ? (DateTime?)null : Convert.ToDateTime(reader["DateAssigned"]),
                                AssignmentStatus = Convert.ToString(reader["AssignmentStatus"]) ?? string.Empty
                            });
                        }
                    }
                }
            }
            return sites;
        }
        public async Task<int> SaveProgressUpdateAsync(ProgressUpdate update, byte[] photo, int senderId)
        {
            string extension = PhotoUpload.GetExtension(photo);
            Directory.CreateDirectory(photoDirectory);
            string photoPath = Path.Combine(photoDirectory, Guid.NewGuid().ToString("N") + extension);
            try
            {
                await Task.Run(() => File.WriteAllBytes(photoPath, photo));
                using var connection = GetConnection();
                connection.Open();
                using var transaction = connection.BeginTransaction();
                int updateId = AddProgressUpdate(connection, transaction, update);
                using (var command = new OleDbCommand(
                    "INSERT INTO [ProgressPhoto] ([ProgressUpdateID], [PhotoPath], [PhotoHash], [UploadedAt]) VALUES (?, ?, ?, ?)",
                    connection, transaction))
                {
                    command.Parameters.Add("@ProgressUpdateID", OleDbType.Integer).Value = updateId;
                    command.Parameters.Add("@PhotoPath", OleDbType.VarWChar).Value = photoPath;
                    command.Parameters.Add("@PhotoHash", OleDbType.VarWChar).Value = PhotoUpload.GetHash(photo);
                    command.Parameters.Add("@UploadedAt", OleDbType.Date).Value = update.DateSubmitted;
                    command.ExecuteNonQuery();
                }
                AddSubmissionNotification(connection, transaction, update, senderId);
                transaction.Commit();
                update.UpdateID = updateId;
                update.PhotoPath = photoPath;
                return updateId;
            }
            catch
            {
                try { File.Delete(photoPath); }
                catch (Exception cleanupError) { System.Diagnostics.Trace.TraceWarning(cleanupError.ToString()); }
                throw;
            }
        }
        public bool IsPhaseInSite(int phaseId, int siteId)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string query = @"SELECT COUNT(*) FROM [SitePhase]
                         WHERE PhaseID = ? AND SiteID = ?";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("PhaseID", phaseId);
                    cmd.Parameters.AddWithValue("SiteID", siteId);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }
        public bool IsWorkerAssigned(int workerid, int siteid)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string query = @"SELECT COUNT(*) FROM [AssignedWorker]
                         WHERE WorkerID = ? AND SiteID = ? AND AssignmentStatus = 'Assigned'";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("WorkerID", workerid);
                    cmd.Parameters.AddWithValue("SiteID", siteid);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }

        }
        public int? GetWorkerIDForUser(int userId)
        {
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                using (var command = new OleDbCommand(
                    "SELECT w.[WorkerID] FROM [Worker] AS w " +
                    "INNER JOIN [UserAccount] AS u ON w.[UserID] = u.[UserID] " +
                    "WHERE w.[UserID] = ? AND u.[Role] = ?", connection))
                {
                    command.Parameters.Add("@UserID", OleDbType.Integer).Value = userId;
                    command.Parameters.Add("@Role", OleDbType.Integer).Value = (int)User.Role.Worker;
                    object workerId = command.ExecuteScalar();
                    return workerId == null || workerId == DBNull.Value
                        ? (int?)null : Convert.ToInt32(workerId);
                }
            }
        }
        public int GetContractorUserID(int siteid)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();
                string query = @"SELECT c.UserID FROM [Site] as s inner join Contractor as c
                          ON c.ContractorID=s.ContractorID WHERE s.SiteID=?";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("SiteID", siteid);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

        }
        public int AddProgressUpdate(ProgressUpdate update)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();
                using var transaction = conn.BeginTransaction();
                int updateId = AddProgressUpdate(conn, transaction, update);
                transaction.Commit();
                return updateId;
            }
        }

        private static int AddProgressUpdate(OleDbConnection conn, OleDbTransaction transaction, ProgressUpdate update)
        {
                string query = @"INSERT INTO ProgressUpdate(WorkerID,SiteID,PhaseID,[Description],DateSubmitted,[Status])
                                VALUES(?, ?, ?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, conn, transaction))
                {
                    cmd.Parameters.Add("WorkerID", OleDbType.Integer).Value = update.WorkerID;
                    cmd.Parameters.Add("SiteID", OleDbType.Integer).Value = update.SiteID;
                    cmd.Parameters.Add("PhaseID", OleDbType.Integer).Value = update.PhaseID;
                    cmd.Parameters.Add("Description", OleDbType.LongVarWChar).Value = update.Description;
                    cmd.Parameters.Add("DateSubmitted", OleDbType.Date).Value = update.DateSubmitted;
                    cmd.Parameters.Add("Status", OleDbType.VarWChar).Value = update.Status;


                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "SELECT @@IDENTITY";
                    cmd.Parameters.Clear();

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }


        }
        public bool AssignDefaultPhases(int siteId)
        {
            if (siteId <= 0)
                throw new ArgumentException("Invalid site ID.", nameof(siteId));
            using (OleDbConnection connection = GetConnection())
            {
                connection.Open();
                using (OleDbTransaction transaction = connection.BeginTransaction())
                {
                    using (var lookup = new OleDbCommand("SELECT COUNT(*) FROM [Site] WHERE [SiteID] = ?", connection, transaction))
                    {
                        lookup.Parameters.Add("@SiteID", OleDbType.Integer).Value = siteId;
                        if (Convert.ToInt32(lookup.ExecuteScalar()) != 1)
                            throw new ArgumentException("The site does not exist.", nameof(siteId));
                    }
                    AssignDefaultPhases(connection, transaction, siteId);
                    transaction.Commit();
                    return true;
                }
            }
        }

        private static void AssignDefaultPhases(OleDbConnection connection, OleDbTransaction transaction, int siteId)
        {
            for (int index = 0; index < DefaultPhaseNames.Length; index++)
            {
                string phaseName = DefaultPhaseNames[index];
                int phaseId;
                using (var lookup = new OleDbCommand(
                    "SELECT TOP 1 [PhaseID] FROM [Phase] WHERE [PhaseName] = ? ORDER BY [PhaseID]", connection, transaction))
                {
                    lookup.Parameters.Add("@PhaseName", OleDbType.VarWChar).Value = phaseName;
                    object existingId = lookup.ExecuteScalar();
                    if (existingId == null || existingId == DBNull.Value)
                    {
                        using (var insert = new OleDbCommand(
                            "INSERT INTO [Phase] ([PhaseName], [Description], [DefaultSequence]) VALUES (?, ?, ?)", connection, transaction))
                        {
                            insert.Parameters.Add("@PhaseName", OleDbType.VarWChar).Value = phaseName;
                            insert.Parameters.Add("@Description", OleDbType.LongVarWChar).Value = phaseName + " construction phase";
                            insert.Parameters.Add("@Sequence", OleDbType.Integer).Value = index + 1;
                            insert.ExecuteNonQuery();
                        }
                        using (var identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
                            phaseId = Convert.ToInt32(identity.ExecuteScalar());
                    }
                    else
                    {
                        phaseId = Convert.ToInt32(existingId);
                        using (var order = new OleDbCommand(
                            "UPDATE [Phase] SET [DefaultSequence] = ? WHERE [PhaseID] = ?", connection, transaction))
                        {
                            order.Parameters.Add("@Sequence", OleDbType.Integer).Value = index + 1;
                            order.Parameters.Add("@PhaseID", OleDbType.Integer).Value = phaseId;
                            order.ExecuteNonQuery();
                        }
                    }
                }
                using (var lookup = new OleDbCommand(
                    "SELECT COUNT(*) FROM [SitePhase] WHERE [SiteID] = ? AND [PhaseID] = ?", connection, transaction))
                {
                    lookup.Parameters.Add("@SiteID", OleDbType.Integer).Value = siteId;
                    lookup.Parameters.Add("@PhaseID", OleDbType.Integer).Value = phaseId;
                    if (Convert.ToInt32(lookup.ExecuteScalar()) > 0)
                        continue;
                }
                using (var insert = new OleDbCommand(
                    "INSERT INTO [SitePhase] ([SiteID], [PhaseID], [Status]) VALUES (?, ?, ?)", connection, transaction))
                {
                    insert.Parameters.Add("@SiteID", OleDbType.Integer).Value = siteId;
                    insert.Parameters.Add("@PhaseID", OleDbType.Integer).Value = phaseId;
                    insert.Parameters.Add("@Status", OleDbType.VarWChar).Value = "Not Started";
                    insert.ExecuteNonQuery();
                }
            }
        }
    }
}



