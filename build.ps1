[CmdletBinding()]
param(
    [string]$OutputDirectory,
    [switch]$Test,
    [switch]$Preview
)
$ErrorActionPreference = 'Stop'
# Windows PowerShell 5.1 can leave $PSScriptRoot empty in parameter defaults.
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $PSScriptRoot '发布版'
}
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$destination = [IO.Path]::GetFullPath($OutputDirectory)
$work = Join-Path $env:TEMP ('MoTuan.Build.' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($work)
[void][IO.Directory]::CreateDirectory($destination)
Push-Location -LiteralPath $PSScriptRoot
try {
    $sources = Get-ChildItem -LiteralPath 'src' -Filter '*.cs' -File | Select-Object -ExpandProperty FullName
    $base = @('/nologo','/optimize+','/codepage:65001','/platform:x64','/warn:4',
        '/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Core.dll')
    $tool = Join-Path $work 'MakeIcon.exe'
    & $compiler @base /target:exe /main:MoTuan.IconMaker /out:$tool $sources 'tools\IconMaker.cs'
    if ($LASTEXITCODE) {throw 'Icon tool build failed'}
    & $tool 'art\MoTuan.ico' 'art\MoTuan.png' 'art\Cards.png'
    if ($LASTEXITCODE) {throw 'Icon generation failed'}
    if (-not (Test-Path -LiteralPath 'art\InkDot.cur')) {
        Add-Type -Path 'tools\DotPointer.cs'
        [DotPointer]::Build((Join-Path $PSScriptRoot 'art\InkDot.cur'))
    }
    $resources = @('/win32icon:art\MoTuan.ico','/win32manifest:src\app.manifest',
        '/resource:art\Ragdoll.png,Ragdoll.png',
        '/resource:art\Raven.png,Raven.png',
        '/resource:art\Rouge.png,Rouge.png',
        '/resource:art\Camellia.png,Camellia.png',
        '/resource:art\Yue.png,Yue.png',
        '/resource:art\Cards.png,Cards.png',
        '/resource:art\InkDot.cur,InkDot.cur',
        '/resource:art\MoTuan.ico,MoTuan.ico')
    $output = Join-Path $destination 'MoTuan.exe'
    & $compiler @base @resources /target:winexe /main:MoTuan.Program /out:$output $sources
    if ($LASTEXITCODE) {throw 'MoTuan build failed'}
    if ($Test -or $Preview) {
        $tests = Join-Path $work 'Tests.exe'
        & $compiler @base @resources /target:exe /main:MoTuan.Tests /out:$tests $sources 'tools\Tests.cs' 'tools\Preview.cs' 'tools\PounceFilm.cs' 'tools\StudioFilm.cs'
        if ($LASTEXITCODE) {throw 'Test build failed'}
        if ($Preview) {& $tests --preview $destination} else {& $tests}
        if ($LASTEXITCODE) {throw 'Verification failed'}
    }
    Get-Item -LiteralPath $output | Select-Object FullName,Length,LastWriteTime
} finally {
    Pop-Location
    foreach ($item in @('MakeIcon.exe','Tests.exe')) {
        $file = Join-Path $work $item
        if (Test-Path -LiteralPath $file) {Remove-Item -LiteralPath $file -Force}
    }
    if ((Get-ChildItem -LiteralPath $work -Force | Measure-Object).Count -eq 0) {
        Remove-Item -LiteralPath $work -Force
    }
}
