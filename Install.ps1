param([string]$SptRoot = "$env:USERPROFILE\Desktop\SPT")
$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_UI_LANGUAGE = 'en-US'
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)
$OutputEncoding = [Console]::OutputEncoding
$root = $SptRoot
$src = $PSScriptRoot
$dll = Get-ChildItem $root -Recurse -File -Filter Assembly-CSharp.dll | Where-Object { Test-Path (Join-Path $_.Directory.Parent.Parent.FullName 'BepInEx\core\BepInEx.dll') } | Select-Object -First 1
if (!$dll) { throw 'No client Assembly-CSharp.dll with matching BepInEx installation found.' }
$managed = $dll.Directory.FullName
$game = $dll.Directory.Parent.Parent.FullName
$core = Join-Path $game 'BepInEx\core'
$dest = Join-Path $game 'BepInEx\plugins\AutoHotkeys'
Write-Host "Client: $game"
$project = Join-Path $src 'AutoHotkeys.csproj'
@'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.1</TargetFramework>
    <LangVersion>latest</LangVersion>
    <AssemblyName>AutoHotkeys</AssemblyName>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="AutoHotkeys.cs" />
    <Reference Include="Assembly-CSharp"><HintPath>$(GameManaged)/Assembly-CSharp.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="UnityEngine.CoreModule"><HintPath>$(GameManaged)/UnityEngine.CoreModule.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="UnityEngine"><HintPath>$(GameManaged)/UnityEngine.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="BepInEx"><HintPath>$(BepCore)/BepInEx.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="Comfort"><HintPath>$(GameManaged)/Comfort.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="Sirenix.Serialization"><HintPath>$(GameManaged)/Sirenix.Serialization.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="0Harmony"><HintPath>$(BepCore)/0Harmony.dll</HintPath><Private>false</Private></Reference>
  </ItemGroup>
</Project>
'@ | Set-Content $project -Encoding UTF8
$log = Join-Path $src 'build.log'
& dotnet build $project -c Release --nologo "-p:GameManaged=$managed" "-p:BepCore=$core" 2>&1 | Tee-Object -FilePath $log
if ($LASTEXITCODE -ne 0) { throw "Build failed; no game files changed. Log: $log" }
$out = Join-Path $src 'bin\Release\netstandard2.1\AutoHotkeys.dll'
if (!(Test-Path $out)) { throw 'Build output missing.' }
if (Test-Path $dest) {
    $backup = "$env:USERPROFILE\Downloads\AutoHotkeys-Backup-$(Get-Date -Format yyyyMMdd-HHmmss)"
    Copy-Item $dest $backup -Recurse -Force
}
New-Item -ItemType Directory -Path $dest -Force | Out-Null
Copy-Item $out (Join-Path $dest 'AutoHotkeys.dll') -Force
Write-Host "Installed AutoHotkeys: $dest" -ForegroundColor Green
