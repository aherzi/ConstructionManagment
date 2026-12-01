# ConstructionApp

The Windows Forms client owns authentication, business logic, OleDb access, photo storage, and notification persistence. ASP.NET Core hosts only `/notificationHub`. There are no REST controllers, and business operations are never invoked through SignalR.

## Open and run

Open `ConstructionApp/ConstructionApp.slnx` in Visual Studio. The server targets .NET 10, the client targets .NET Framework 4.8, and the shared models target .NET Standard 2.0. Restore the client's `packages.config` dependencies into `ConstructionApp/packages`.

The current configuration uses the existing `ConstructionApp/Construction_Management_DB.accdb` on this computer. Database files are not committed to Git. The client is explicitly built as x64 to match the installed 64-bit Microsoft.ACE.OLEDB.16.0 Access provider. Both Debug and Release disable Prefer 32-bit.

`ConstructionAppClient/App.config` configures `DatabasePath`, `PhotoDirectory`, `OleDbProvider`, and `SignalRHubUrl`. The existing database and photo paths have been retained for this computer. No shared folder is needed for this single-computer setup. If this changes later, every instance must use the same database and photo storage; never give each computer a separate database copy.

Matching local notification identity keys are configured in the ignored files `ConstructionApp/notifications.local.json` and `ConstructionAppClient/NotificationSettings.local.config`. The client configuration file is copied into its output directory during build. For a fresh checkout, run `./Configure-Notifications.ps1` once and rebuild both projects. The server also accepts the `Notifications__SigningKey` environment variable.

Start the server and the client. The client can register users, authenticate, manage construction data, and submit updates while SignalR is unavailable. A failed live connection times out after three seconds; the client retries and checks unread notifications every ten seconds. SignalR transport requests are the only application requests to the server.

## Existing database and notifications

On the first successful login, the client checks the existing database for the `Notification` table. If absent, it backs up that database and creates the table and recipient/unread index. Existing tables and data are preserved. Close Microsoft Access and other application instances for this initial schema change. Later logins reuse the table. The idempotent `ConstructionAppClient/Initialize-NotificationSchema.ps1` script can also initialize it explicitly.

The table contains `NotificationID` (AutoNumber), `SenderID` (Number), `RecipientID` (Number), `Message` (Short Text, 255), `DateCreated` (Date/Time, UTC), and `IsRead` (Yes/No).

Worker submissions save the update, photo metadata, and contractor notification in one OleDb transaction. If any database write fails, they roll back together and the new photo is removed. After commit, the client attempts SignalR delivery. A SignalR failure cannot undo the saved update or lose its notification.

`ProgressUpdateService.ReviewAsync(updateId, approve)` verifies the current contractor owns the site, then changes a pending update to Approved or Rejected. Approval and the owner's notification commit in one transaction. The conditional status update prevents repeated approvals from generating duplicate notifications. Rejection does not notify the owner.

`DatabaseManager.GetProgressUpdates(siteId)` filters results by the signed-in user: contractors see their sites' updates, workers see their own, and owners see only Approved updates on their own sites.

The Notifications button on the current worker and contractor dashboards opens the unread inbox. Login, reconnect, and periodic refresh all query persisted unread notifications. Viewing a notification does not mark it read. Only the explicit **Mark selected as read** action changes `IsRead`, with the recipient ID included in the update condition.

Owner login and the contractor review screen remain unfinished, as requested. Their future UI can use the client-side retrieval and approval services above. Uncompiled owner/phase form sources, duplicate models, unused helpers, and the old API client wrappers have been removed. Current forms call UserService, SiteService, PhaseService, and ProgressUpdateService directly.

## SignalR identity

After authenticating against Access, the client signs a short-lived notification identity containing the account's `UserID`. The hub validates it without querying the database and uses SignalR's user routing, including multiple connections per user. Only saved notification IDs cross the hub; recipients read their unread records from Access. Signing keys are machine-local and excluded from Git.

This architecture trusts the installed desktop client and its local configuration. Users with direct write access to Access or the client signing key are inside that trust boundary; client-side role checks do not protect the database from someone editing it directly.

## Verification

Build the WinForms client with Visual Studio/MSBuild and the server with `dotnet build ConstructionApp/ConstructionAppServer.csproj`.

Run `dotnet run --project tests/NotificationRelayChecks/NotificationRelayChecks.csproj` to check the actual server's removed REST endpoints, user-specific delivery, multiple connections, reconnect routing, and invalid/expired identity rejection. This test starts a temporary server and does not open or modify Access.

Access runtime verification must cover submission rollback, contractor approval/rejection, owner filtering, offline unread retrieval, and explicit read marking. The execution environment used for this change could compile both projects and run the SignalR checks, but its Access provider hung when opening the database; these database workflows were not verified against the local file.


