# Game Break Reminder - Product Plan

## Product Direction

Build a Windows-first desktop app that helps PC gamers take short health breaks without sabotaging gameplay. The app should behave like a quiet assistant: visible enough to remind, never aggressive enough to ruin a match.

## Core Principle

The app must not block, minimize, steal focus from, or cover gameplay by default. Reminders should be progressive, dismissible, and gamer-friendly.

## Target User

PC gamers who play in 20-40 minute sessions and want reminders for eye strain, posture, joints, wrists, hydration, and movement.

## MVP Scope

### Platform

- Windows desktop app first.
- Web and Android are out of scope for MVP.
- Future web presence can be a landing page or demo, not the primary reminder system.

### Main Features

- Session timer with selectable play duration: 20, 25, 30, 35, or 40 minutes.
- Break timer with selectable break duration: 20 seconds, 1 minute, or 3 minutes.
- Start, pause, reset, and snooze controls.
- System tray menu for quick control.
- Quiet pre-warning before break time.
- Break-time notification using sound, native Windows notification, and optional overlay.
- Break screen with countdown and simple health prompt.
- Local daily stats: completed breaks, snoozed breaks, total focused play time.

### Reminder Flow

1. User starts a play session.
2. App runs in background and tray.
3. Two minutes before break time, app shows a small quiet pre-warning if enabled.
4. At break time, app plays a short soft sound if enabled.
5. App shows a small transparent overlay if enabled.
6. App sends a native Windows notification.
7. User can ignore, snooze, or Alt-Tab to the app.
8. If user starts the break, app shows the break countdown.
9. After the break ends, the next play session starts automatically unless paused.

## Warning Model

### Level 1: Pre-Warning

- Trigger: 1-2 minutes before break.
- Behavior: small corner hint, no sound by default.
- Purpose: avoid surprise interruption.

### Level 2: Break Due

- Trigger: selected play duration reached.
- Behavior: short sound, native notification, optional overlay.
- Purpose: clear reminder without gameplay sabotage.

### Level 3: Delayed Reminder

- Trigger: user ignores the break for a configured delay.
- Behavior: slightly more visible reminder, still non-blocking.
- Purpose: nudge without becoming hostile.

## Overlay Requirements

- Borderless, transparent, always-on-top window.
- Small size, approximately 280x90 px.
- Default position: top-right corner.
- User-selectable positions: top-right, top-left, bottom-right, bottom-left.
- Click-through by default, so game input is not intercepted.
- Never centered by default.
- Never full-screen in MVP.
- Must be optional.
- Must gracefully fall back to sound and native notifications if overlay is unsupported or unreliable.

## Gamer Safety Rules

- Do not steal focus from games.
- Do not minimize games.
- Do not block input.
- Do not force a mandatory break lock.
- Do not spam repeated audio.
- Do not use invasive game hooks in MVP.
- Avoid anti-cheat-sensitive behavior.

## Break Prompt Examples

- Look at something far away for 20 seconds.
- Stand up and relax your shoulders.
- Rotate your wrists slowly.
- Drink some water.
- Stretch your neck gently.
- Unclench your jaw and relax your posture.

## Suggested Technical Stack

### Recommended

- C# for application logic.
- WPF (Windows Presentation Foundation) for the desktop UI.
- .NET 10.0 runtime.

### Why C# and WPF

- Native Windows integration.
- Extremely lightweight memory footprint compared to Webview/Tauri/Electron.
- Clean Win32 API access for overlay positioning, click-through, and mouse-hover hot zones.
- Support for vector-based styling, gradients, and custom animations.

## WPF Architecture Notes

- Separate core timer engine and settings managers from WPF views.
- Keep overlay window transparent, borderless, and click-through using WS_EX_TRANSPARENT.
- Use a background timer or hook to monitor mouse position and trigger FadeIn/FadeOut animations.
- Persist settings locally inside the user's LocalAppData folder as a JSON file.

## Application Screens

### Main Dashboard

- Current timer state.
- Remaining play or break time.
- Start, pause, reset, snooze, and break-now buttons.
- Today's stats.

### Settings

- Play duration.
- Break duration.
- Sound enabled/disabled.
- Overlay enabled/disabled.
- Overlay position.
- Pre-warning enabled/disabled.
- Snooze duration.
- Maximum consecutive snoozes.

### Break Screen

- Large countdown.
- One short health instruction.
- Skip and finish buttons.
- Automatic resume after completion.

## Tray Menu

- Show app.
- Start or pause timer.
- Snooze 5 minutes.
- Start break now.
- Current remaining time.
- Settings.
- Quit.

## Data Storage

Persist locally only for MVP:

- User settings.
- Current timer state when useful.
- Daily stats.
- Last selected durations.

No account system, cloud sync, analytics, or remote backend in MVP.

## Future Enhancements

- Game detection based on active foreground app or known game processes.
- Automatic game mode when a full-screen app is detected.
- More break categories: eyes, posture, wrists, hydration, breathing.
- Weekly stats and streaks.
- Custom reminder sounds.
- Import/export settings.
- Landing page.
- Android companion app only after desktop MVP is validated.

## Definition of Done for MVP

- App can run in the background from tray.
- User can configure play duration and break duration.
- Timer survives normal app window close when tray mode is active.
- Reminder flow works without stealing focus.
- Overlay can be enabled, disabled, positioned, and does not intercept clicks.
- Sound and native notification work independently from overlay.
- Break screen completes a full play-break-play cycle.
- Settings persist after restart.
- Basic daily stats update correctly.

## Current Milestone

C# WPF implementation path:

- [x] Create WPF project structure (`dotnet new wpf`) and project scaffold
- [x] Implement central settings model and JSON local storage persistence
- [x] Develop background timer engine (play, snooze, break states, lifecycle events)
- [x] Design main settings & dashboard WPF window (modern dark mode gaming style)
- [x] Build transparent, borderless click-through overlay window with 4-corner positioning
- [x] Implement mouse position polling for overlay hover-fade detection (auto-fade on proximity)
- [x] Set up system tray integration (notify icon, double-click restore, context menu with quick actions, live tooltip)
- [x] Implement gentle synthesized sound chiming and native Windows toast notifications
- [x] Implement daily activity stats tracking (completed breaks, snoozes, focused play time)
- [x] Add snooze duration and max snooze limits configuration
- [x] Add optional Start with Windows integration
- [x] Automated unit test suite covering timer transitions, stats, and settings persistence
- [x] Verify functionality, zero-warning compilation, and test execution


