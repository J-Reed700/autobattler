@echo off
rem Builds the C# client and opens the game in Godot 4.7.2 (.NET) on Windows. Godot launched from a
rem terminal runs whatever DLL was last compiled, so building first keeps it from running stale code.
rem Set GODOT to the editor's .exe to use a Godot that winget didn't install.
setlocal
cd /d "%~dp0.."

if not defined GODOT (
  for /f "delims=" %%f in ('where /r "%LOCALAPPDATA%\Microsoft\WinGet\Packages" Godot_v4.7.2-stable_mono_win64.exe 2^>nul') do set "GODOT=%%f"
)
if not defined GODOT (
  echo run.cmd: Godot 4.7.2 .NET not found. Install it with:
  echo   winget install -e --id GodotEngine.GodotEngine.Mono
  echo or set GODOT to the full path of its .exe.
  exit /b 1
)

rem Don't leave a background MSBuild server running after the build.
set DOTNET_CLI_USE_MSBUILD_SERVER=0
dotnet build src\AstralBreach.Client\AstralBreach.Client.csproj || exit /b 1
"%GODOT%" --path src\AstralBreach.Client
