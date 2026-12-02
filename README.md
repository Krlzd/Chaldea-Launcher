<p align="center">
  <img width="960" alt="F/GO Arcade launcher" src="https://github.com/user-attachments/assets/69c5fdbc-45ad-426d-836c-3192e14cf8b3" />
</p>

THIS WAS INTENDED FOR MYSELF ONLY. MADE THE REPOSITORY PUBLIC CUZ WHY NOT? 
NOT PLANNING ON DISTRIBUTING THIS SO IM NOT MAKING A RELEASE.
IF YOU SOMEHOW STUMBLED UPON THIS REPOSITORY AND WANT TO TRY IT OUT, BUILD IT FROM SOURCE.

# F/GO Arcade EN Launcher

**A fan-made English launcher and localization project for Fate/Grand Order Arcade.**

F/GO Arcade provides a Windows launcher and English patch tools for use with an existing FGO Arcade
local PC platform installation. The launcher helps manage local play, Masters, decks, controls and
settings. The project does not include the original game or the local platform's game files.

This is an unofficial solo project, not an official release of Fate/Grand Order Arcade.

<img width="1917" height="1016" alt="image" src="https://github.com/user-attachments/assets/62cc30b4-1422-47c2-9008-ed55e262a5a3" />

## What the launcher does

| Page | Functionality |
| --- | --- |
| **Play** | Shows local server and game status, the selected Master and current deck. Start or stop the game, manage the local server from the hamburger menu, open logs and save a diagnostic report. |
| **Online** | When offered by the installation, configure a community server, manage its separate account and start an online session. This feature is marked beta in the launcher. |
| **Cards** | Search and filter the card library, build and edit a deck, manage saved loadouts, share decks with codes, and configure local summon draw rates. |
| **Accounts** | Create, select, recover and manage local Masters; review account information and summon history; and use the available inventory and account-growth tools. |
| **Photo Mode** | Adjust the supported in-game camera and character presentation controls, including depth of field, while the game is running. |
| **Events** | Configure supported event switches for the local server. Available options depend on the installed game and server version. |
| **Battle Debug** | Access local battle-testing options, including the battle timer control. |
| **Controls** | Configure keyboard and controller input, on-screen button bindings, cursor behavior and compatible camera controls. |
| **Settings** | Adjust display, resolution, graphics compatibility, audio, battle effects, PC-play behavior and local server options. Diagnostics and Help explains common game errors. |
| **About** | View project credits and the disclaimer; the Easter egg appears when it is available for the installation. |

The project also includes English localization and patch tooling for supported local platform
installations. Localization covers in-game interface and text such as menus, tutorial, story,
battle screens and help. Some artwork may remain in Japanese because text embedded in images cannot
be translated like normal game text.

## Requirements

- Windows 10 or 11, 64-bit.
- The .NET 10 SDK. The launcher project targets `net6.0-windows`; the SDK restores its reference
  packs and NuGet dependencies.
- Internet access for the initial NuGet restore.
- Git to clone the repository, or download and extract its source archive.

You do not need a game installation just to compile the launcher. To run or deploy it, you need a
separate compatible FGO Arcade local platform installation.

Check that the SDK is available:

```powershell
dotnet --info
```

The listed SDK should be version 10.x. If `dotnet` is not recognized, install the .NET 10 SDK and
open a new terminal.

## Get the source

Clone this repository and enter its folder:

```powershell
git clone <repository-url> FGOAC-Krnel
cd FGOAC-Krnel
```

Replace `<repository-url>` with the HTTPS or SSH address of the repository you are using.

## Build from source

Run the compile check from the repository folder:

```powershell
.\build.cmd
```

This builds the launcher in Release configuration and restores NuGet packages when needed. The
compiled assembly is written to:

```text
src\bin\Release\net6.0-windows\FGOLocalPlatform.dll
```

The equivalent direct command is:

```powershell
dotnet build .\src\FGOLocalPlatform.csproj -c Release
```

To publish a self-contained, single-file Windows x64 launcher:

```powershell
.\publish.cmd
```

The executable is written to `dist\FGOAC scooby.exe`. The .NET runtime is included, so it does not
need a separately installed .NET runtime to start. The publish output also includes the project's
launcher icon and background video assets.

`deploy.cmd` copies the published executable into an existing installation. For example:

```powershell
.\deploy.cmd "*Insert the path where you installed cloud23333's release*"
```

Use the folder that contains the installation's `App` folder. Publish first; deployment copies the
launcher executable and does not install or package the game.

Build outputs are written under `src\bin`, `src\obj` and `dist`. This repository currently tracks
some generated files under `src\obj`, so a build may show generated-file changes in Git status.
Review those changes carefully and do not commit generated build outputs.


## Credits and ownership

**Cloud23333** created the FGO Arcade local PC platform and port that this project builds on,
including its local server package and original launcher. F/GO Arcade is a separate community
launcher and localization project; it does not replace or claim his work.

**scoob** (githubuser420x) - This launcher is just a modified version of his launcher. 

**SEGA and TYPE-MOON** developed Fate/Grand Order Arcade. The game, characters, original artwork and
related intellectual property belong to their respective owners. This project is an unofficial fan
project and is not affiliated with or endorsed by them.

Do not redistribute the game or other third-party assets unless you have permission to do so.
