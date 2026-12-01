param(
    [string]$DatabasePath = (Join-Path $PSScriptRoot '..\ConstructionApp\Construction_Management_DB.accdb'),
    [string]$Provider = 'Microsoft.ACE.OLEDB.16.0'
)

$ErrorActionPreference = 'Stop'
$DatabasePath = (Resolve-Path -LiteralPath $DatabasePath).Path
if (Test-Path -LiteralPath ([IO.Path]::ChangeExtension($DatabasePath, '.laccdb'))) {
    throw 'Close Access and all application instances before running this schema update.'
}

# Keep the existing database. Back it up before making any schema changes.
$backupPath = "$DatabasePath.notification-schema-backup-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').accdb"
Copy-Item -LiteralPath $DatabasePath -Destination $backupPath
Write-Output "Backup: $backupPath"
$builder = New-Object System.Data.Common.DbConnectionStringBuilder
$builder['Provider'] = $Provider
$builder['Data Source'] = $DatabasePath
$connection = New-Object System.Data.OleDb.OleDbConnection($builder.ConnectionString)
try {
    $connection.Open()
    $tables = @($connection.GetSchema('Tables').Rows | ForEach-Object { [string]$_.TABLE_NAME })
    if ($tables -notcontains 'Notification') {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = 'CREATE TABLE [Notification] ([NotificationID] COUNTER CONSTRAINT [PK_Notification] PRIMARY KEY, [SenderID] LONG NOT NULL, [RecipientID] LONG NOT NULL, [Message] TEXT(255) NOT NULL, [DateCreated] DATETIME NOT NULL, [IsRead] BIT NOT NULL)'
            [void]$command.ExecuteNonQuery()
        }
        finally { $command.Dispose() }
    }
    else {
        $columns = @($connection.GetSchema('Columns', [string[]]@($null, $null, 'Notification', $null)).Rows | ForEach-Object { [string]$_.COLUMN_NAME })
        foreach ($required in @('NotificationID', 'SenderID', 'RecipientID', 'Message', 'DateCreated', 'IsRead')) {
            if ($columns -notcontains $required) { throw "The existing Notification table is missing $required. No existing columns or rows were replaced." }
        }
    }
    $indexes = @($connection.GetSchema('Indexes').Rows | Where-Object { $_.TABLE_NAME -eq 'Notification' } | ForEach-Object { [string]$_.INDEX_NAME })
    if ($indexes -notcontains 'IX_Notification_Recipient_Unread') {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = 'CREATE INDEX [IX_Notification_Recipient_Unread] ON [Notification] ([RecipientID], [IsRead], [DateCreated])'
            [void]$command.ExecuteNonQuery()
        }
        finally { $command.Dispose() }
    }
    Write-Output 'Notification schema is ready in the existing database.'
}
finally { $connection.Dispose() }
