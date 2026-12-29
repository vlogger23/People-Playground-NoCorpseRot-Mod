# No Corpse Rot (People Playground Mod)

Prevents corpses and severed limbs from rotting or decaying by default in **People Playground (1.28)**.

## Features
- **No rotting by default** when launching the game (applies to already dead, newly dead, and severed limbs).
- **Dynamic toggle button** at the top of the **Entities** tab (slot 1): **Corpse Rot Toggle**
  - **Green button (right, default):** `No Corpse Rot: ON` — corpses are preserved.
  - **Red button (left):** `No Corpse Rot: OFF` — corpses will decay normally.
- Clicking the button does **not** place a physical object; it toggles rotting immediately and shows a notification.
- **Zero performance overhead:** event-driven (no `Update`/`FixedUpdate`/`LateUpdate` loop).
- Leaves damage, blood, fire, acid, death, and healing completely unchanged.
- Does not reset already-decayed limbs (no "healing" effect).

## Requirements
- **People Playground 1.28**
- **[deSwitcher (C# mod loader)](https://steamcommunity.com/sharedfiles/filedetails/?id=3860961146)** — Workshop ID: `3860961146` · Website: [deswitchstudio.com](https://deswitchstudio.com/)

## Installation
1. Download or clone this repository.
2. Copy the mod files (`mod.json`, `script.cs`, `rot_toggle_off.png`, `rot_toggle_on.png`, `thumb.png`) into:
   ```text
   <People Playground Folder>\Mods\NoCorpseRot\
   ```
3. Launch People Playground with **deSwitcher** and enable **No Corpse Rot** in the Mods menu.

## Notes
- The toggle state resets to **ON (protected)** on every game launch by design.
- Planned to be ported to **Lua** once official Lua modding is released by Studio Minus.

## Contributors
- **Alt** — Creator & Maintainer
- **Antigravity** (Google DeepMind) — Coding & Debugging Assistant

## License & Copyright
Copyright © 2026 **Alt** — All Rights Reserved.  
Original repository: https://github.com/vlogger23/People-Playground-NoCorpseRot-Mod  
Please do not re-upload, redistribute, or claim this mod or its assets as your own without permission. See [LICENSE](LICENSE).
