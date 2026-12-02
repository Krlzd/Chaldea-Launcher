<img width="1917" height="1016" alt="image" src="https://github.com/user-attachments/assets/69c5fdbc-45ad-426d-836c-3192e14cf8b3" />

NOT PROVIDING A RELEASE SO BUILD IT FROM SOURCE

# Build F/GO Arcade from source

This guide covers building the Windows launcher from this repository. Building the launcher does
not download or include Fate/Grand Order Arcade, its server, or game assets. To run it with the game,
you need a separate FGO Arcade local platform installation.

## Requirements

- Windows 10 or 11, 64-bit.
- Git, to clone the repository.
- The .NET 10 SDK. The project targets `net6.0-windows`; the SDK restores the required .NET
  reference packs and NuGet dependencies during the first build.
- An internet connection for the initial restore from NuGet.

Confirm that the SDK is installed and available in your terminal:

```powershell
dotnet --info
```

The output should list a .NET SDK version 10.x. If `dotnet` is not recognized, install the .NET 10
SDK and reopen your terminal.

## Get the source

Clone this repository, then change into its folder:

```powershell
git clone <repository-url> FGOAC-Krnel
cd FGOAC-Krnel
```

Replace `<repository-url>` with the HTTPS or SSH URL of the repository you are using. You can also
download the repository source as a ZIP and extract it instead.

## Build

From the repository folder, run:

```powershell
.\build.cmd
```

This runs a Release configuration compile and restores NuGet dependencies if needed. The first
build may take longer while packages are downloaded. The compiled launcher assembly is written to:

```text
src\bin\Release\net6.0-windows\FGOLocalPlatform.dll
```

You can run the equivalent .NET command directly:

```powershell
dotnet build .\src\FGOLocalPlatform.csproj -c Release
```

## Publish a standalone launcher

To create a self-contained, single-file Windows x64 launcher, run:

```powershell
.\publish.cmd
```

The published launcher is:

```text
dist\FGOAC scooby.exe
```

The publish step may take longer than the compile-only build. It creates the `dist` folder and
includes the .NET runtime in the executable, so users do not need to install .NET to run the
published app. If local branding assets are available in `src\LocalAssets`, the script also copies
them beside the executable.

The build and publish outputs are ignored by Git and should not be committed.

## Run or deploy

The launcher is designed to work with an existing FGO Arcade local platform installation. For a
local test, place the published launcher beside that installation's `App` and `Server` folders, then
run it. The launcher may request administrator permission because the game requires it.

To copy the published executable into an existing installation, run:

```powershell
.\deploy.cmd "D:\Games\FGOA"
```

Replace the example path with the folder containing that installation's `App` folder. Publish
first; `deploy.cmd` copies the executable from `dist` and does not package or install the game.

## Project notes

- The WPF launcher project is `src\FGOLocalPlatform.csproj`.
- The project targets `net6.0-windows` and is built with the .NET 10 SDK.
- NuGet packages are restored automatically; no game installation is needed just to compile.
- `build.cmd` compiles the project. `publish.cmd` creates the standalone executable. `deploy.cmd`
  copies that executable into a game installation.
- Do not redistribute game files or assets unless you have permission to do so.
