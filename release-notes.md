## AutoHotkeys for SPT 4.1.6

Key **5** now defaults to **F-1 RD (reduced delay)** instead of RDG-2B smoke. Key **4** remains M67. Other defaults and once-per-raid binding behavior are unchanged.

### Install or upgrade
Close EFT and extract **AutoHotkeys-v1.0.1.zip** into the game root, replacing the previous DLL. No server update is required.

Existing settings are preserved. To switch an existing smoke binding, set `Key 5 = 67b49e7335dec48e3e05e057` under `[Hotkeys]` in `BepInEx/config/local.autohotkeys.cfg`. Carry an F-1 RD in your rig or pockets at raid start.

### Package verification
The DLL uses the v1.0.0 release binary with only the two equal-length .NET string constants for the Key 5 template and label changed to match 9fb3bc9. Internal version metadata is unchanged. ZIP integrity and .NET metadata verified. No in-game test performed for this package.

SHA-256 (ZIP) `f1604086cb1e621f6b0606814340588445d3e2fc7d48bf60894a56ff5844b650`
