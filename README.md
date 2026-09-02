[🇺🇸 Read in English](README.md) | [🇹🇷 Türkçe Olarak Oku](README_TR.md)

# Gamer Health Break 🎮❤️

A **modern Windows health assistant** designed to help protect your eyes, posture, joints, and overall well-being during long gaming sessions.

This application gently encourages healthy break habits without interrupting your gameplay or stealing focus.

---

## 🌟 Key Features

*   **HUD Game Friendly:** Never minimizes games, never steals focus, and does not block clicks/input by default (`WS_EX_TRANSPARENT | WS_EX_LAYERED`).
*   **Flexible Overlay (HUD):** Configurable 4-corner positioning (**Top-Right**, **Top-Left**, **Bottom-Right**, **Bottom-Left**) with mouse proximity auto-fade. Can be toggled on or off in settings.
*   **Daily Activity Stats:** Real-time dashboard tracker showing completed breaks 🏆, snoozes ⏰, and total focused gaming time 🎮 with automatic daily rollover.
*   **Dual Health Recommendations:** When a break starts, the screen prominently displays the primary guideline (**"Look at least 6 meters (20 feet) away and walk around the house"**) alongside one of 12 randomly selected additional wellness tips (eye, back, neck, breathing exercises, etc.).
*   **Custom Durations & Snooze Controls:** Adjust play and break durations to your exact liking (minutes and seconds). Configure snooze duration (2, 3, 5, or 10 minutes) and consecutive snooze limits.
*   **Gentle Melodic Chime:** A pleasant, non-jarring synthesized 2-tone chime generated cleanly in-memory (replacing harsh system beeps).
*   **Rich System Tray:** Context menu with direct Start/Pause, Snooze, and Break Now controls, plus a live tooltip displaying remaining time and status.
*   **Start with Windows:** Optional system startup integration to launch minimized to tray automatically on PC boot.
*   **Dynamic Localization:** Full English and Turkish language support across all panels, settings, and the system tray.
*   **Automated Unit Tests:** Tested with xUnit covering timer state transitions, snooze boundaries, daily stats, and JSON persistence.

---

## 📸 Screenshots

| Dashboard | In Break | Settings |
| :---: | :---: | :---: |
| ![Dashboard](assets/dashboard-en.png) | ![In Break](assets/inbreak-en.png) | ![Settings](assets/settings-en.png) |

### HUD Warning / Notification
![HUD Notification](assets/inbreak-notification-en.png)

---

## 🚀 Getting Started

### Prerequisites
*   Windows 10 / 11
*   .NET 10.0 Runtime

### How to Run
1.  Open the application folder.
2.  Launch `twenty.exe` (or use `dotnet run` in developer mode).
3.  The application will run quietly in the system tray (bottom-right corner).

### Running Automated Tests
```powershell
dotnet test tests/twenty.Tests/twenty.Tests.csproj
```

---

## ⚙️ How It Works

### 1. Dashboard View
*   **IN GAME:** Tracks remaining gaming time with a visual progress circle.
*   **IN BREAK:** Shows active break timer and health instructions.
*   **Daily Activity Card:** Displays today's completed breaks, snoozes, and focused play time.
*   **Pause / Start:** Start or pause the countdown timers manually at any time.

### 2. Settings View
*   **Play & Break Duration:** Select a predefined interval or input custom values.
*   **HUD Overlay & Position:** Toggle overlay on/off and choose preferred screen corner.
*   **Snooze Settings:** Configure snooze duration and maximum snooze limits before break is enforced.
*   **Sound & Pre-warning:** Enable or disable audible reminders and HUD pre-warnings.
*   **Start with Windows:** Launch quietly on boot.
*   **Language Selection:** Seamlessly toggle between English and Turkish.

---

## 🩺 Why Use Gamer Health Break?

Remaining sedentary and looking at displays for long periods poses risks:
*   **Digital Eye Strain:** The 20-20-20 rule (looking 20 feet/6 meters away for 20 seconds every 20 minutes) relaxes eye focus muscles.
*   **Postural Stress:** Quick neck, shoulder, and back stretches during breaks help protect spinal health.
*   **Hydration:** Periodic reminders to drink water keep your metabolism active.

*This application is not a medical device or treatment and is intended solely as a wellness assistant to improve screen-time quality.*
