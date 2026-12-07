#Requires -Version 7.0
<# .SYNOPSIS Regenerates the standalone client from the checked-in public OpenAPI snapshot.
.DESCRIPTION Optionally refreshes the snapshot from a tenant API. No credentials, databases, or business operations are used.
#>
param([Uri] $ApiBaseUrl)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'Kombine.Flex.Portal.Client'
$snapshot = Join-Path $project 'OpenApi/portal.openapi.json'
if ($ApiBaseUrl) {
    if (!$ApiBaseUrl.IsAbsoluteUri -or $ApiBaseUrl.Scheme -ne 'https' -or $ApiBaseUrl.UserInfo -or $ApiBaseUrl.Query -or $ApiBaseUrl.Fragment) { throw 'Use an HTTPS API base URL without credentials, query, or fragment.' }
    $sources = @('swagger/v1/swagger.json', 'swagger/public/swagger.json')
    $documents = @($sources | ForEach-Object { Invoke-RestMethod ([Uri]::new($ApiBaseUrl, $_)) -MaximumRedirection 0 })
    $merged = $documents[0] | ConvertTo-Json -Depth 100 | ConvertFrom-Json -AsHashtable
    foreach ($document in $documents | Select-Object -Skip 1) {
        $next = $document | ConvertTo-Json -Depth 100 | ConvertFrom-Json -AsHashtable
        foreach ($path in $next.paths.Keys) {
            if ($merged.paths.Contains($path)) { throw "Duplicate API path: $path" }
            $merged.paths[$path] = $next.paths[$path]
        }
        foreach ($section in $next.components.Keys) {
            if (!$merged.components.Contains($section)) { $merged.components[$section] = [ordered]@{} }
            foreach ($name in $next.components[$section].Keys) {
                $value = $next.components[$section][$name]
                if ($merged.components[$section].Contains($name) -and ($merged.components[$section][$name] | ConvertTo-Json -Depth 100 -Compress) -ne ($value | ConvertTo-Json -Depth 100 -Compress)) { throw "Conflicting schema: $name" }
                $merged.components[$section][$name] = $value
            }
        }
    }
    # SDK methods are identified by stable operation IDs. NSwag otherwise invents
    # names for anonymous actions that the other client generators omit.
    $verbs = @('get', 'put', 'post', 'delete', 'options', 'head', 'patch', 'trace')
    foreach ($path in @($merged.paths.Keys)) {
        $operations = $merged.paths[$path]
        foreach ($method in @($operations.Keys | Where-Object { $_ -in $verbs })) {
            if (!$operations[$method].operationId) { $operations.Remove($method) | Out-Null }
        }
        if (!($operations.Keys | Where-Object { $_ -in $verbs })) { $merged.paths.Remove($path) | Out-Null }
    }
    $merged.Remove('servers') | Out-Null
    $merged.info.title = 'Kombine Flex Portal public and manager integrations'
    $merged['x-source-documents'] = $sources
    [IO.File]::WriteAllText($snapshot, ($merged | ConvertTo-Json -Depth 100) + "`n", [Text.UTF8Encoding]::new($false))
}
$tools = Join-Path $root 'artifacts/client-tools'
if (!(Test-Path (Join-Path $tools 'nswag.exe'))) {
    dotnet tool install NSwag.ConsoleCore --version 14.7.1 --tool-path $tools --configfile (Join-Path $root 'NuGet.Client.Config')
    if ($LASTEXITCODE) { throw 'NSwag installation failed.' }
}
Push-Location $root
try {
    & (Join-Path $tools 'nswag.exe') run (Join-Path $project 'client.nswag')
    if ($LASTEXITCODE) { throw 'Client generation failed.' }
} finally { Pop-Location }
$generatedSource = Join-Path $project 'Generated/PortalApiClient.g.cs'
$generatedText = [IO.File]::ReadAllText($generatedSource)
$generatedText = $generatedText.Replace('client_.SendAsync(request_, System.Net.Http.HttpCompletionOption.ResponseHeadersRead, cancellationToken)', 'SendRequestAsync(request_, System.Net.Http.HttpCompletionOption.ResponseHeadersRead, cancellationToken)')
# NSwag 14.7.1 treats a non-nullable multipart file as required even when the
# containing schema omits it from required. Keep the API's optional motion part
# absent for ordinary photos/videos; do not weaken the required original/token.
$contract = Get-Content $snapshot -Raw | ConvertFrom-Json -AsHashtable
# Keep CancellationToken in the existing position when adding the optional mask query.
$bankLocations = $contract.paths.Values | ForEach-Object { $_.get } | Where-Object operationId -eq 'GetBankLocations'
if ($bankLocations.parameters.name -contains 'includeAccessMasks') {
    $generatedSignature = 'GetBankLocationsAsync(string bankKid, bool? includeAccessMasks = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))'
    if ([regex]::Matches($generatedText, [regex]::Escape($generatedSignature)).Count -ne 2) { throw 'The generated bank locations signature changed.' }
    $generatedText = $generatedText.Replace($generatedSignature, 'GetBankLocationsAsync(string bankKid, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken), bool? includeAccessMasks = null)')
}
$cameraForm = $contract.paths['/api/v1/camera'].post.requestBody.content['multipart/form-data'].schema
if ($cameraForm.properties.Contains('motion') -and $cameraForm.required -notcontains 'motion') {
    $guard = '(?m)^(?<indent> +)if \(motion == null\)\r?\n +throw new System.ArgumentNullException\("motion"\);\r?\n +else'
    if ([regex]::Matches($generatedText, $guard).Count -ne 1) { throw 'The optional camera motion guard changed; review NSwag output before packaging.' }
    $generatedText = [regex]::Replace($generatedText, $guard, '${indent}if (motion != null)')
    $generatedText = $generatedText.Replace('FileParameter motion = null', 'FileParameter? motion = null')
}
$generatedText = [Text.RegularExpressions.Regex]::Replace($generatedText, '(?m)[ \t]+(?=\r?$)', '')
for ($attempt = 0; ; $attempt++) {
    try {
        [IO.File]::WriteAllText($generatedSource, $generatedText, [Text.UTF8Encoding]::new($false))
        break
    } catch [IO.IOException] {
        if ($attempt -ge 5) { throw }
        Start-Sleep -Milliseconds 500
    }
}
$contract = Get-Content $snapshot -Raw | ConvertFrom-Json -AsHashtable
$rows = foreach ($path in $contract.paths.Keys) {
    foreach ($method in $contract.paths[$path].Keys) {
        $operation = $contract.paths[$path][$method]
        if ($operation.operationId) { '| `' + $operation.operationId + 'Async` | ' + $method.ToUpperInvariant() + ' | `' + $path + '` |' }
    }
}
$markdown = "# Client operations`n`nGenerated from the checked-in public integration contract. All business rules are enforced by the API.`n`n| Method | HTTP | Path |`n| --- | --- | --- |`n" + (($rows | Sort-Object) -join "`n") + "`n"
[IO.File]::WriteAllText((Join-Path $project 'OPERATIONS.md'), $markdown, [Text.UTF8Encoding]::new($false))
Write-Host "Generated $($rows.Count) public operations. NSwag is a development tool, not a package dependency."
