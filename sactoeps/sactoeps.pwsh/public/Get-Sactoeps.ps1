[CmdletBinding()]
param(
    [Parameter()]
    [string]$UserId

)

$PsDefaultParameterValues["*-MgUser*:UserId"] = $UserId

if (-not $UserId) {
    $ctx = Get-MgContext
    if (-not $ctx) {
        throw "Must enter user id or else must have active Graph session"
    }

    $UserId = $ctx.Account
}

Connect-MgGraph -Scope "Mail.Read"

$folder = Get-MgUserMailFolder -All | Where-Object -Property DisplayName -Eq SapCrm | Select-Object -Index 0

if (-not $folder) {
    throw "No folder named `"SapCrm`", check again"
}

$PsDefaultParameterValues["*-MgUser*:MailFolderId"] = $folder.Id


Get-MgUserMailFolderMessage 
