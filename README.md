# MyMenu

## Original project

- Original repository: https://code.google.com/archive/p/mymenu-mediaportal-plugin/
- Original author(s): Packstlaurent
- Licence: Apache-2.0 (stated in the project metadata).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

MyMenu plugin for MediaPortal 1.39 (x86 + x64)

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly
is AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/MyMenu.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

Do not use the online catalogue tile for this plugin: it still offers the old
upstream build, which is not MediaPortal 1.39 compatible.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (use the x64 program folder for the 64-bit client, the x86
installation path for the 32-bit client).

```
msbuild MyMenu/MyMenu.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* loads in both the x86 and the x64 MediaPortal 1.39 test client
* package validated structurally and installed headless via MpeCore

Origin and licence: see `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MyMenu, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | After command (ENTER) | ![MyMenu - Apollo - After command (ENTER)](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | MyMenu overlay menu | ![MyMenu - Apollo - MyMenu overlay menu](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | After command (ENTER) | ![MyMenu - Ares - After command (ENTER)](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | MyMenu overlay menu | ![MyMenu - Ares - MyMenu overlay menu](docs/screenshots/x64-Ares-main-01.png) |
