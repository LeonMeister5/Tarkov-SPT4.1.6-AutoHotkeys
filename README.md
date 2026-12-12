# AutoHotkeys

Automatically binds consumables once at raid start. No in-raid rebinding.

**SPT 4.1.6** | Client-side

| Key | Default |
|---|---|
| 4 | M67 |
| 5 | RDG-2B |
| 6 | Vaseline |
| 7 | AFAK |
| 8 | CALOK-B |
| 9 | Aluminum splint |
| 0 | Bandage |

Change item template IDs in the BepInEx configuration (F12 if Configuration Manager is installed). Leave a value blank to disable that key. Changes apply next raid.

## Install

Requires Windows PowerShell and .NET 10 SDK. Close SPT, extract this repository, open PowerShell in its folder and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\Install.ps1 -SptRoot "D:\SPT"
```

Replace the example path(s) with your installation path(s). The script builds against your local game files and installs the mod.
