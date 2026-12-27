# Fast Bot Loadouts

A lightweight way to change weapons and armor for Scavs, PMCs, and bosses before a raid in SPT 4.1.7. Press **F10**, pick the gear for each group, and save. For a shotgun raid, pick **Shotguns** and an armor class for all three groups.

[Инструкция на русском](README.ru.md) · [Downloads](https://github.com/Colhiri/raid-bot-loadouts/releases/latest)

## Screenshots (Russian interface)

![The F10 menu with loadout choices for Scavs, PMCs, and bosses](docs/screenshots/pre-raid-menu.jpg)

[Weapon categories](docs/screenshots/weapon-categories.jpg) · [Armor classes](docs/screenshots/armor-classes.jpg) · [Scrollable model list](docs/screenshots/model-list.jpg)

## Install

1. Close the game and the SPT server.
2. Copy `BepInEx` and `SPT_Runtime` alongside `EscapeFromTarkov.exe`. Merge the folders and replace both mod DLLs. Keep `SPT_Runtime/user/mods/RaidBotLoadouts/settings` to preserve your choices.
3. Start the server and the game. Choose a map and continue to the raid settings screen.

Version **1.2.1** is for **SPT 4.1.7**. For SPT 4.1.6 use [1.2.0](https://github.com/Colhiri/raid-bot-loadouts/releases/tag/v1.2.0).

## Use

Press **F10** or click **Bot Loadouts** on the raid settings screen. The menu uses Russian when the game is set to Russian and English for all other languages. Install both the client and server files from the same release to get translated item names and error messages.

To change the shortcut, open **F12 → Raid Bot Loadouts → Open loadout editor**.

| In the menu | Meaning |
| --- | --- |
| Scavs / PMCs / Bosses | Choose gear separately for each group. |
| Category / Armor class / Model | Pick a category, a protection class, or a specific item. |
| Melee only | Use a knife or the bot’s standard melee weapon. Remove firearms and grenades. |
| No armor | Remove body armor, armored rigs, helmets, ballistic masks, and protective inserts. |
| No grenades | Remove grenades for that group independently of its weapon choice. |
| Give all bots ushankas | Replace each bot’s headgear with an ushanka. |
| Only selected weapons and armor in this raid | Restrict raid equipment and loot to the combined selection. |
| Default | Clear the selection for this field. |

Select a category or protection class to get a random matching model. Selected armor gets front and back plates wherever the model supports them. The front plate determines its class. The back uses the same class when compatible. The model list scrolls and accepts Russian and English search terms.

With the filter enabled, ground loot, containers, airdrops and bot inventories use the combined gear selection across the three groups. Unconfigured bots can draw from that selection. If melee is the only weapon choice, the filter removes firearms and grenades from loot. If no armor is the only armor choice, the filter removes armor from loot. The filter also removes grenades when all three groups exclude them. An equipment type with no selections uses standard generation. Mounted weapons and quest items are exempt. SPT handles the bot spawns.

To restore the default gear and loot for the next raid, set both fields to **Default** for every group, clear **No grenades**, turn off ushankas and the raid filter, and save. With the filter on, a default field can inherit the gear selected for another group.

Select **Save** before starting the raid. Settings are per profile. The client exchanges settings and catalog data with your SPT server. The mod has no external service or telemetry.

## Remove

Close the game and server and remove `BepInEx/plugins/RaidBotLoadouts` and `SPT_Runtime/user/mods/RaidBotLoadouts`. The server folder also holds the mod's saved settings.

## Build

Use the .NET 10 SDK and an SPT 4.1.7 installation.

```powershell
dotnet build Client -c Release -p:SptRoot=C:/Games/SPT-4.1.7
dotnet build Server -c Release -p:SptRoot=C:/Games/SPT-4.1.7
```

[MIT License](LICENSE)
