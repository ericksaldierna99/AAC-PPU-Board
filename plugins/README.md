# Tool plugins

Each tooling type is a separate assembly (`PpuHmi.Tools.<Name>`) loaded at runtime from the app `plugins/` output folder.

The core solution must not add a `ProjectReference` to a concrete tool project. `PpuHmi.App` copies nothing by name; each plugin copies its own DLL into the app output after build.

This PPU Board HMI ships:

- `PpuHmi.Tools.DataMan` plus `PpuHmi.Tools.DataMan.Ui` for the Cognex DM80-D2A48A over TCP Telnet
- `PpuHmi.Tools.Jems` plus `PpuHmi.Tools.Jems.Ui` for JEMS sign-in

They load in one plugin context so the DataTemplate key matches the ViewModel type. Tool Management and the JEMS workspace host the view from `IToolViewFactory.CreateView`. Enable them with `tools.enabled` / `tools.selectedId` in `hmi.json`. A plugin that fails to load raises an application alarm and does not take down the HMI.

UR robot Dashboard Server and RTDE stay in core (not a tool plugin). PLC is still the Phase 0 placeholder; DataMan bolt-edge scans (`process.bolt` 0→1) stay wired and will fire when a live PLC channel is added.

DataMan config lives in `dataman.json` (`tcp.host` **192.168.111.6**, port **23**). Trigger writes `||>TRIGGER ON` then CR LF and reads until LF or timeout (not CR-only); command echo is stripped. Each 0→1 of `HMI_BOLT_TRACKER` (`process.bolt`) requests a scan; Tools still has a manual Trigger. Port hard-defaults to 23. Core does not open `SerialPort`. Host and port are shown (and can be changed) in Settings.

JEMS sign-in lives in `jems.json`: empty `user` / `password` placeholders and `signInUrl`. Edit user, password, and URL in that file only — the HMI fields are read-only. TLS validation stays on. Do not log the password.
