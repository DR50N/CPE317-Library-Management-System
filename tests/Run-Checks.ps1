param(
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Debug',
    [ValidateSet('x86', 'x64')][string]$Platform = 'x86',
    [string]$MSBuildPath,
    [switch]$KeepOutput
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$vswhere = Join-Path $([Environment]::GetFolderPath('ProgramFilesX86')) 'Microsoft Visual Studio\Installer\vswhere.exe'
if (!$MSBuildPath -and (Test-Path -LiteralPath $vswhere)) {
    $ide = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    if ($ide) { $MSBuildPath = Join-Path $ide 'MSBuild\Current\Bin\MSBuild.exe' }
}
if (!$MSBuildPath) { throw 'Supply the path to Visual Studio MSBuild.exe with -MSBuildPath.' }
$buildDirectory = Split-Path -Parent $MSBuildPath
if ((Split-Path -Leaf $buildDirectory) -eq 'amd64') { $buildDirectory = Split-Path -Parent $buildDirectory }
$compiler = Join-Path $buildDirectory 'Roslyn\csc.exe'
# Match the resource generator to the target instead of waiting on a cross-bitness task host.
$nativeBuild = Join-Path $buildDirectory 'amd64\MSBuild.exe'
if ($Platform -eq 'x64' -and (Test-Path -LiteralPath $nativeBuild)) { $MSBuildPath = $nativeBuild }
if (!(Test-Path -LiteralPath $MSBuildPath) -or !(Test-Path -LiteralPath $compiler)) {
    throw 'Supply the path to Visual Studio MSBuild.exe with -MSBuildPath.'
}

# The app and the test executable both use their own directory for data.
# Always build into a new folder, separate from the student's bin\Debug.
$testRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'bin'))
$name = 'check-' + [guid]::NewGuid().ToString('N')
$run = Join-Path $testRoot $name
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
try {
    $buildArgs = @(
        (Join-Path $root 'LibraryManagementSystem.sln'), '/nologo', '/v:minimal', '/clp:Summary', '/warnaserror',
        '/t:Build', '/nr:false', '/p:UseSharedCompilation=false',
        "/p:Configuration=$Configuration", "/p:OutDir=$run/", "/p:IntermediateOutputPath=$run/obj/"
    )
    if ($Platform -eq 'x64') {
        $buildArgs += '/p:Prefer32Bit=false', '/p:PlatformTarget=x64'
    }
    & $MSBuildPath @buildArgs
    if ($LASTEXITCODE -ne 0) { throw 'Application build failed.' }

    $framework = 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
    $compileArgs = @(
        '/nologo', '/noconfig', '/nostdlib+', '/target:exe', '/warnaserror+', '/codepage:65001', "/platform:$Platform",
        "/out:$run\LibraryChecks.exe", "/reference:$run\LibraryManagementSystem.exe",
        "/reference:$run\System.Data.SQLite.dll", "/reference:$framework\mscorlib.dll", "/reference:$framework\System.dll",
        "/reference:$framework\System.Data.dll", "/reference:$framework\System.Drawing.dll", "/reference:$framework\System.Core.dll",
        "/reference:$framework\System.Windows.Forms.dll", "/reference:$framework\System.Windows.Forms.DataVisualization.dll",
        (Join-Path $PSScriptRoot 'LibraryChecks.cs'), (Join-Path $PSScriptRoot 'FormChecks.cs')
    )
    & $compiler @compileArgs
    if ($LASTEXITCODE -ne 0) { throw 'Checks did not compile.' }

    & (Join-Path $run 'LibraryChecks.exe')
    if ($LASTEXITCODE -ne 0) { throw 'Library checks failed.' }
}
finally {
    if ($KeepOutput) {
        Write-Output "Disposable build retained in tests\bin\$name"
    }
    else {
        $target = (Resolve-Path -LiteralPath $run).Path
        if ((Split-Path -Parent $target) -ne $testRoot -or (Split-Path -Leaf $target) -ne $name -or
            ((Get-Item -LiteralPath $run).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw 'Unexpected test folder. Cleanup stopped.'
        }
        Remove-Item -LiteralPath $target -Recurse -Force
    }
}
