<p align="center">
  <img src="images/icon.png" width="160" height="160" alt="Digitas Automatizados Icon" />
</p>

# ⚡ Digitas Automatizados (Keybound Typer)

[![Dalamud API 15](https://img.shields.io/badge/Dalamud-API%2015-blue.svg)](https://dalamud.dev/)
[![Ko-fi Support](https://img.shields.io/badge/Support%20me-Ko--fi-ff5e5b.svg)](https://ko-fi.com/n0way02)

Native **FFXIV (Dalamud)** plugin designed to automate, optimize, and farm the **Keybound Brawler** minigame in the Gold Saucer (FFXIV × FFVII collaboration).

---

## 📥 How to Install (Dalamud)

1. Launch FFXIV with Dalamud / XIVLauncher active.
2. In-game, type `/xlsettings` in chat and press Enter.
3. Go to the **Experimental** tab.
4. Under **Custom Plugin Repositories**, paste the unified repository URL below:
   ```text
   https://raw.githubusercontent.com/n0way02/DalamudPlugins/main/pluginmaster.json
   ```
5. Click the **`+`** button to add it, then click **Save and Close**.
6. Open the Plugin Installer (`/xlplugins`), search for **Digitas Automatizados**, and click **Install** (or **Update**).

---

## ⌨️ Commands

| Command | Description |
| :--- | :--- |
| `/digitas`, `/kbtyper`, or `/kbt` | Open or close the main control and settings window |
| `/kbttoggle` | Toggle the Auto-Typer ON/OFF |
| `/digitasloop` or `/kbtloop` | Instantly toggle **Auto-Loop Farm** mode ON/OFF |

---

## 🔄 Automated Auto-Loop Farm

Let the plugin farm consecutive matches completely hands-free:

1. Stand near the **Keybound Registrar** NPC in the Gold Saucer (X: 5.8, Y: 6.0).
2. In the **Auto-Loop (Farm)** tab, choose the number of matches (or enable **Infinite** mode) and click **Start Auto-Loop**.
3. The plugin will automatically:
   - Interact with the `Keybound Registrar` NPC;
   - Confirm the registration prompt;
   - Accept the duty pop (`Duty Ready / Commence`);
   - Handle typing inside the arena while prioritizing key targets and avoiding gaze mechanics;
   - Leave the arena immediately once the match ends (no need to wait 50 seconds);
   - Repeat the full cycle automatically upon returning to the Gold Saucer until your target count is reached!

---

## ✨ Features

- 🔄 **Full Auto-Loop Cycle**: 100% automated queueing, accepting, playing, and exiting with a match counter.
- 🎯 **Smart Target Priority**: Automatically prioritizes critical mechanics such as *Reflective Barrier* and enemy casts.
- 👁️ **Gaze Detection**: Automatically pauses typing during gaze/forbidden cast mechanics to prevent deaths and penalties.
- 🛡️ **Anti-Cast Filter**: Ignores enemy cast bar names and focuses strictly on damage and mechanic-resolution words.
- 🚀 **Safe Human Preset**: Tuned natural delay variations for reliable, smooth performance.
- 🪟 **Mini HUD Mode**: Toggle between the full configuration window and a compact floating Mini HUD.
- 🌐 **Bilingual UI**: Built-in support for both **English** and **Portuguese (BR)** with one-click switching.
- ☕ **Developer Support**: Quick Ko-fi link built right into the header.

---

## ☕ Support the Project

If this plugin helped you farm MGP or titles faster, consider buying me a coffee!

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20on%20Ko--fi-ff5e5b?style=for-the-badge&logo=ko-fi&logoColor=white)](https://ko-fi.com/n0way02)
