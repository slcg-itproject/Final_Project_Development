param(
    [string]$SqlInstance='.\SQLEXPRESS',
    [int]$Port=13068,
    [string]$PlaywrightModule=$env:PLAYWRIGHT_MODULE
)
$ErrorActionPreference='Stop'
$repository=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if(-not $SqlInstance.StartsWith('.\')){throw 'Use an existing local SQL instance for this isolated regression test.'}
$site=Join-Path $PSScriptRoot ('login-staging/site-'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
[void](New-Item -ItemType Directory -Path $site -Force)
foreach($name in @('bin','bootstrap','datatables','fontawesome','css','js')){
    Copy-Item -LiteralPath (Join-Path $repository "CG_Dashboard/$name") -Destination $site -Recurse
}
foreach($name in @('Global.asax','Home.aspx','Site1.Master','UserLogin.aspx','SessionDetails.ashx','AccessDenied.aspx')){
    Copy-Item -LiteralPath (Join-Path $repository "CG_Dashboard/$name") -Destination $site
}
[xml]$webConfig=Get-Content -LiteralPath (Join-Path $repository 'CG_Dashboard/Web.config')
$webConfig.configuration.'system.web'.compilation.SetAttribute('debug','false')
$webConfig.Save((Join-Path $site 'Web.config'))
[xml]$connections='<connectionStrings />'
foreach($name in @('CGDash','CGHRMS','BillManagement','OfficersBar')){
    $connectionBuilder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder
    $connectionBuilder['Data Source']=if($name -in @('CGHRMS','BillManagement')){'tcp:127.0.0.1,1'}else{$SqlInstance}
    $connectionBuilder['Initial Catalog']=switch($name){'CGDash'{'User_DB'} 'CGHRMS'{'UnavailableHR'} 'BillManagement'{'BillManagementDB'} 'OfficersBar'{'OfficersBarDB'}}
    $connectionBuilder['Integrated Security']=$true
    $connectionBuilder['TrustServerCertificate']=$true
    $connectionBuilder['Connect Timeout']=1
    $entry=$connections.CreateElement('add')
    $entry.SetAttribute('name',$name)
    $entry.SetAttribute('connectionString',$connectionBuilder.ConnectionString)
    $entry.SetAttribute('providerName','System.Data.SqlClient')
    [void]$connections.DocumentElement.AppendChild($entry)
}
$connections.Save((Join-Path $site 'ConnectionStrings.config'))
$identity=$connections.connectionStrings.add | Where-Object {$_.name -eq 'CGDash'}
$database=New-Object System.Data.SqlClient.SqlConnection($identity.connectionString)
$server=$null
$previousAccount=$env:SLCG_LOGIN_TEST_ACCOUNT
$previousModule=$env:PLAYWRIGHT_MODULE
$previousUrl=$env:LOGIN_TEST_URL
try{
    $database.Open()
    $command=$database.CreateCommand()
    $command.CommandText="SELECT TOP 1 Login_ID,UPassword FROM dbo.Member_Sign_Up WHERE U_Status='Active' AND User_type IN('Admin','Super Admin','SuperAdmin','System Administrator','System Admin') AND Login_ID IS NOT NULL ORDER BY Login_ID"
    $adapter=New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $account=New-Object System.Data.DataTable
    [void]$adapter.Fill($account)
    if($account.Rows.Count -eq 0){throw 'No existing active local administrator is available for the login regression test.'}
    $testLogin=[string]$account.Rows[0]['Login_ID']
    $env:SLCG_LOGIN_TEST_ACCOUNT=@{Login=$testLogin;Password=[string]$account.Rows[0]['UPassword']} | ConvertTo-Json -Compress
    $account.Clear()
    $command.CommandText="SELECT COUNT(*) FROM dbo.PermissionAuditLog WHERE ActionType='UserLogin' AND PerformedBy=@login"
    [void]$command.Parameters.AddWithValue('@login',$testLogin)
    $auditsBefore=[int]$command.ExecuteScalar()
    if(-not [string]::IsNullOrWhiteSpace($PlaywrightModule)){$env:PLAYWRIGHT_MODULE=$PlaywrightModule}
    $env:LOGIN_TEST_URL="http://localhost:$Port"
    $server=Start-Process -FilePath 'C:/Program Files/IIS Express/iisexpress.exe' -ArgumentList @("/path:$site","/port:$Port",'/systray:false') -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $site 'iis.stdout.log') -RedirectStandardError (Join-Path $site 'iis.stderr.log')
    $ready=$false
    for($attempt=0;$attempt -lt 30;$attempt++){
        try{$response=Invoke-WebRequest "$env:LOGIN_TEST_URL/UserLogin.aspx" -UseBasicParsing -TimeoutSec 3; $ready=$response.StatusCode -eq 200}catch{}
        if($ready){break}
        Start-Sleep -Milliseconds 200
    }
    if(-not $ready){throw 'The isolated login test site did not start.'}
    & node (Join-Path $PSScriptRoot 'login-browser.cjs')
    if($LASTEXITCODE -ne 0){throw 'Browser login regression checks failed.'}
    $audited=$false
    for($attempt=0;$attempt -lt 20;$attempt++){
        if([int]$command.ExecuteScalar() -gt $auditsBefore){$audited=$true;break}
        Start-Sleep -Milliseconds 250
    }
    if(-not $audited){throw 'The background sign-in audit was not recorded.'}
    Write-Output 'PASS: Successful sign-in is still audited. No accounts, passwords or business records changed.'

    # Change only the disposable test site's identity connection, never the source configuration.
    $unavailableBuilder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($identity.connectionString)
    $unavailableBuilder['Data Source']='tcp:127.0.0.1,1'
    $identity.SetAttribute('connectionString',$unavailableBuilder.ConnectionString)
    $connections.Save((Join-Path $site 'ConnectionStrings.config'))
    & node (Join-Path $PSScriptRoot 'login-browser.cjs') --database-unavailable
    if($LASTEXITCODE -ne 0){throw 'Unavailable account database regression check failed.'}
}finally{
    $env:SLCG_LOGIN_TEST_ACCOUNT=$previousAccount
    $env:PLAYWRIGHT_MODULE=$previousModule
    $env:LOGIN_TEST_URL=$previousUrl
    if($null -ne $server -and -not $server.HasExited){Stop-Process -Id $server.Id}
    $database.Dispose()
}
