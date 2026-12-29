# CustomKeycardAccess
 SCP:SL LabAPI plugin that allows you to redefine door permissions so different keycards can access them. By default, 079 generators have their permissions changed to Containment Level 2 (Scientist keycard or better). Below is a list of available door and keycard names.

## Doors
ID |
--- |
LczPc
LczWc
LczCheckpointA
LczCheckpointB
LczArmory
Lcz173Bottom
Lcz173Gate
Lcz173Connector
Lcz173Armory
LczGr18Inner
LczGr18Gate
Lcz914Gate
Lcz330
Lcz330Chamber
Hcz079FirstGate
Hcz079SecondGate
Hcz079Armory
Hcz096
Hcz939Cryo
HczArmory
Hcz049Armory
HczHidChamber
HczHidUpper
HczHidLower
HczNukeArmory
Hcz106Primiary
Hcz106Secondary
HczCheckpoint
Hcz127Lab
EzIntercom
EzGateA
EzGateB
SurfaceGate
SurfaceNuke
SurfaceEscapePrimary
SurfaceEscapeSecondary
SurfaceEscapeFinal

## Special Doors
ID |
--- |
ExperimentalWeaponLocker
Generator
LockerChamber
PedestalLocker
RifleRackLocker
WallCabinet

## Permission Types
ID |
--- |
None
All
Checkpoints
ExitGates
Intercom
AlphaWarhead
ContainmentLevelOne
ContainmentLevelTwo
ContainmentLevelThree
ArmoryLevelOne
ArmoryLevelTwo
ArmoryLevelThree
ScpOverride

# Building
 The project files are intended to be built using either the command line or VSCode with the C# Dev Tools extension, but Visual Studio should work too. You will need to have the SCP:SL dedicated server and .NET SDK 8 or above installed. You will also need to change the reference paths in the .csproj file to the location of your dedicated server.

# Contributing
 Contributions are welcome! Please read through the [guidelines](https://lambdagaming.github.io/guides/contributing) before submitting an issue or pull request.
