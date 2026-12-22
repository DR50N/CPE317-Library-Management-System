@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "target=ClassDemo"
set "buildOnly=no"
if /i "%~1"=="--build-only" set "buildOnly=yes"
if /i "%~2"=="--build-only" set "buildOnly=yes"
if /i "%~1"=="--fresh" goto fresh
if /i "%~2"=="--fresh" goto fresh
goto build

:fresh
rem Choose a new output folder. Never change an existing demo database.
set "target=ClassDemo-%RANDOM%-%RANDOM%"
if exist "LibraryManagementSystem\bin\%target%" goto fresh

:build
set "finder=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
set "builder="
if exist "%finder%" for /f "usebackq delims=" %%I in (`"%finder%" -latest -products * -requires Microsoft.Component.MSBuild -property installationPath`) do set "builder=%%I\MSBuild\Current\Bin\MSBuild.exe"
if not defined builder goto needvs
if not exist "%builder%" goto needvs
"%builder%" LibraryManagementSystem.sln /nologo /v:minimal /clp:Summary /t:Build /nr:false /warnaserror /p:UseSharedCompilation=false /p:Configuration=Release "/p:OutputPath=bin\%target%/" "/p:IntermediateOutputPath=obj\%target%/"
if errorlevel 1 goto failed
set "folder=LibraryManagementSystem\bin\%target%"
if not exist "%folder%\LibraryManagementSystem.exe" goto failed
if not exist "%folder%\System.Data.SQLite.dll" goto failed
if not exist "%folder%\x86\SQLite.Interop.dll" goto failed
if not exist "%folder%\x64\SQLite.Interop.dll" goto failed
if not exist "%folder%\Images\cover_course_2.png" goto failed
echo Demo folder is %folder%
if /i "%buildOnly%"=="yes" goto done
start "" "%folder%\LibraryManagementSystem.exe" --course-demo
if errorlevel 1 goto failed

:done
popd
exit /b 0

:needvs
echo Install Visual Studio with .NET desktop development and .NET Framework 4.8 targeting support, or run the prepared demo executable.

:failed
echo Check that NuGet packages are restored and close only the demo before rebuilding.
if /i "%buildOnly%"=="no" pause
popd
exit /b 1
