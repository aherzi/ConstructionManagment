param([string]$HubUrl = 'https://localhost:7071/notificationHub')
$ErrorActionPreference = 'Stop'
$bytes = New-Object byte[] 32
$random = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $random.GetBytes($bytes) } finally { $random.Dispose() }
$key = [Convert]::ToBase64String($bytes)
$clientConfig = New-Object System.Xml.XmlDocument
[void]$clientConfig.AppendChild($clientConfig.CreateElement('appSettings'))
foreach ($entry in @{ NotificationSigningKey = $key; SignalRHubUrl = $HubUrl }.GetEnumerator()) {
    $add = $clientConfig.CreateElement('add')
    $add.SetAttribute('key', $entry.Key)
    $add.SetAttribute('value', $entry.Value)
    [void]$clientConfig.DocumentElement.AppendChild($add)
}
$clientConfig.Save((Join-Path $PSScriptRoot 'ConstructionAppClient\NotificationSettings.local.config'))
@{ Notifications = @{ SigningKey = $key } } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'ConstructionApp\notifications.local.json')
Write-Output 'Matching local notification keys configured. Rebuild and restart the server and clients.'
