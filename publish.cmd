@echo off
rem Publishes the self-contained single-file host and copies it to dist\FGOAC scooby.exe.
setlocal
set "ROOT=%~dp0"
dotnet publish "%ROOT%src\FGOLocalPlatform.csproj" -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none || exit /b 1
if not exist "%ROOT%dist" mkdir "%ROOT%dist"
copy /y "%ROOT%src\bin\Release\net6.0-windows\win-x64\publish\FGOLocalPlatform.exe" "%ROOT%dist\FGOAC scooby.exe" || exit /b 1
if exist "%ROOT%src\bin\Release\net6.0-windows\win-x64\publish\FGOAC_Background.mp4" (
  copy /y "%ROOT%src\bin\Release\net6.0-windows\win-x64\publish\FGOAC_Background.mp4" "%ROOT%dist\FGOAC_Background.mp4" || exit /b 1
)
if exist "%ROOT%src\bin\Release\net6.0-windows\win-x64\publish\LocalAssets\FGOAC-Arcade.ico" (
  if not exist "%ROOT%dist\LocalAssets" mkdir "%ROOT%dist\LocalAssets"
  copy /y "%ROOT%src\bin\Release\net6.0-windows\win-x64\publish\LocalAssets\FGOAC-Arcade.ico" "%ROOT%dist\LocalAssets\FGOAC-Arcade.ico" || exit /b 1
)
echo Published "%ROOT%dist\FGOAC scooby.exe"
endlocal
