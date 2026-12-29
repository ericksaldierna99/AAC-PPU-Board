# AAC PPU Board

Windows HMI (WPF, C#, .NET 10) for the AAC PPU Board cell. The shell, UR robot stack, and tool-plugin loader come from [BDY-UR](https://github.com/ericksaldierna99/BDY-UR) PRs **#1** (HMI skeleton + UR robot / Robot JOG), **#6** (Cognex DataMan), and **#7** (JEMS). Namespaces, the solution, and plugin assemblies are `PpuHmi*` so this app is not a drop-in dump of `UrHmi`.

Screwdriver, CompactLogix EtherNet/IP, and the PCB screw overlay from later BDY-UR PRs are **not** included.

## What is in this tree

- **Core HMI** (`PpuHmi.App` and layered `src/` projects): Dashboard, Alarm Management, Tool Management, JEMS workspace, Settings. UR12e Dashboard Server (TCP 29999) and RTDE v2 (TCP 30004). Robot JOG (saved poses, initialize, freedrive).
- **UR robot** stays in core (not a tool plugin).
- **DataMan plugin** (`plugins/PpuHmi.Tools.DataMan` + `.Ui`): Cognex DM80-D2A48A over TCP Telnet. Manual Trigger on Tools. Dashboard SN. Settings host/port. Optional `process.bolt` 0→1 scan when a PLC later publishes `HMI_BOLT_TRACKER`.
- **JEMS plugin** (`plugins/PpuHmi.Tools.Jems` + `.Ui`): sign-in, Get info, Start / Auto Assemble / Complete / Abort Wip (Abort is UI-only until a URL exists). Hosted on the JEMS workspace.

Enable plugins with `tools.enabled` in `src/PpuHmi.App/hmi.json` (this cell defaults to `dataman` and `jems`). Core projects must not `ProjectReference` a concrete plugin; each plugin copies its DLL into the app `plugins/` output folder after build.

PLC Connection is still the Phase 0 placeholder (`simulator` / empty IP). Station status, UPH, and cycle times stay placeholders.

Default `robot.ip` is `192.168.37.105` (lab UR12e from BDY-UR). DataMan default host is `192.168.111.6:23`. JEMS URLs in `jems.json` still point at the BDY-UR staging host and `RouteStep` `SCREW ASSY 10` — change these for the PPU Board cell. Empty IP or safe mode does not open sockets. Do not put secrets in JSON.

## Build

Requirements: any .NET 10 SDK (10.0.100 or later) and Windows to run the WPF app. `global.json` pins `10.0.100` with `rollForward: latestMinor`. The solution targets `net10.0-windows` / x64.

```bash
dotnet restore PpuHmi.slnx
dotnet build PpuHmi.slnx -c Release
dotnet test PpuHmi.slnx -c Release
```

Open `PpuHmi.slnx` in Visual Studio 2026 to run `PpuHmi.App`.
