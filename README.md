# Asterisk Caller ID Lookup (ACID) 0.4.0.999 for MediaPortal 1.39

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/AsteriskCallerID/
- Original author(s): Troky, GregorV
- Licence: No standalone licence file was included in the original SVN project; all rights remain with the authors.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Port of the SourceForge `mp-plugins` `AsteriskCallerID` plugin to MediaPortal 1.39 / .NET 4.7.2.

## Status

| Item | Value |
|---|---|
| Version | 0.4.0.999 |
| Package | `AsteriskCallerID-0.4.0.999.mpe1` (2 files, 120,156 bytes) |
| Target | AnyCPU, .NET 4.7.2, MediaPortal 1.39 |
| Build | 0 errors |
| Runtime | MediaPortal 1.39 x64 loads and starts `ACID.dll` from `Plugins\process` |
| MPE1 probe | Preflight PASS; install 2 / remove 2 / 0 leftovers |
| Extension GUID | `90329926-be63-447f-86b2-9c288f02c06b` |

## Changes from upstream

- `TargetFrameworkVersion` updated to v4.7.2; MediaPortal references point at the 1.39 client.
- `CompatibleVersion` updated to `1.39.0.0`; version raised to `0.4.0.999`.
- Removed obsolete `WindowPlugins`, `Bass.Net` references.
- `Thumbs.Yac` cover lookup replaced with the 1.39 thumbs path `Thumbs\yac`.
- `Action` references qualified to `MediaPortal.GUI.Library.Action`.
- Stop path guards a null Asterisk manager client.
- Package installs `ACID.dll` and `Asterisk.NET.dll` to `%Plugins%\process`.

## Configuration

Configure the plugin in MediaPortal's plugin configuration: Asterisk host/port, AMI user/password, and caller image path. The plugin listens to the Asterisk AMI and displays incoming caller notifications.
