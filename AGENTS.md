# Agents Guide

This file defines how agents should build the Game Break Reminder desktop app.

## Mission

Create a Windows-first desktop reminder app for PC gamers. The product must help users protect eyes, posture, joints, wrists, and hydration while respecting gameplay.

## Product Philosophy

The app is a quiet health assistant, not a punishment system. It must never sabotage a match, steal focus, block input, or cover critical gameplay by default.

## Non-Negotiable UX Rules

- Never minimize a game.
- Never steal focus from the active window.
- Never block input during gameplay.
- Never show a full-screen forced break overlay in MVP.
- Never make overlay the only reminder channel.
- Never spam sounds or notifications.
- Always allow snooze.
- Always allow users to disable overlay and sound separately.

## MVP Platform

- Build Windows desktop first.
- Do not start Android or web app work unless explicitly requested.
- A website may be added later as a landing page only.

## Preferred Stack

- C# / WPF (Windows Presentation Foundation) for rich UI styling, vector layouts, and window customization.
- .NET 10.0 as the target runtime.
- Win32 API calls (via P/Invoke) for advanced click-through overlays and window styling if needed.

## WPF & .NET 10.0 Rules

- Use WPF MVVM (Model-View-ViewModel) pattern where practical to separate logic from UI.
- Keep the application entry point clean; initialize tray icon and windows in App.xaml.cs.
- Design the transparent overlay using WindowStyle="None", AllowsTransparency="True", and Background="Transparent".
- Implement click-through capability by setting WS_EX_TRANSPARENT (0x20) and WS_EX_LAYERED (0x80000) using GetWindowLong/SetWindowLong Win32 APIs.
- Monitor mouse movement using a background dispatch timer or global hook to detect mouse hover over the overlay's hot zone.
- Use WPF animations (DoubleAnimation) or Storyboards for smooth FadeIn / FadeOut transitions.
- Store user settings in an AppData JSON file.
- Do not introduce third-party libraries unless absolutely necessary.
- Return error status or handle exceptions gracefully inside async tasks.

## Architecture Rules

- Keep timer state separate from UI components.
- Keep notification, overlay, sound, and tray integrations behind small service modules.
- Keep user settings centralized.
- Persist settings locally.
- Do not add cloud sync, accounts, analytics, telemetry, or backend services for MVP.
- Do not introduce third-party dependencies unless they solve a real problem and are approved.

## Suggested Module Boundaries

- Timer engine: play/break cycle, pause, resume, reset, snooze.
- Settings store: durations, overlay options, sound options, pre-warning options.
- Reminder service: decides when to notify.
- Notification service: native OS notifications.
- Overlay service: small topmost click-through window behavior.
- Sound service: short reminder audio.
- Stats service: local daily counters.
- Tray service: quick actions and status.

## UI Requirements

- Main dashboard must show current state and remaining time.
- Settings must expose play duration, break duration, sound, overlay, overlay position, pre-warning, snooze duration, and max snoozes.
- Break screen must show a countdown and one short health prompt.
- UI copy must be concise.
- Avoid alarmist or guilt-heavy wording.
- Use a calm gamer-friendly visual style.

## Overlay Requirements

- Small, transparent, borderless, always-on-top.
- Default size target: about 280x90 px.
- Default position: top-right.
- Available positions: top-right, top-left, bottom-right, bottom-left.
- Click-through by default.
- Optional and disableable.
- Must fail gracefully if unsupported over a game.

## Reminder Rules

- Pre-warning should be quiet and short.
- Break-due warning may use sound, native notification, and overlay.
- Delayed reminders must stay non-blocking.
- Consecutive snoozes should be limited by setting.
- The user can always open the app manually from tray.

## Health Prompt Rules

- Prompts must be short and practical.
- Prompts must not make medical claims beyond general wellness guidance.
- Include eye, posture, wrist, shoulder, neck, hydration, and movement prompts.
- Do not present the app as medical treatment.

## i18n Rules

- Do not hardcode user-visible strings in components.
- Store UI strings in locale files once the app source exists.
- Use snake_case keys scoped by feature.
- Keep active locale files synchronized.

## Documentation Rules

- Update `PLAN.md` when product scope changes.
- Update this file when implementation conventions change.
- Any code change that changes behavior must include corresponding documentation updates.

## Testing Rules

- Timer transitions must be covered by automated tests where practical.
- Settings persistence must be tested.
- Snooze behavior must be tested.
- Manual verification must include a full play-break-play cycle.
- Manual verification must confirm overlay click-through behavior when implemented.

## Explicitly Out of Scope for MVP

- Account system.
- Cloud sync.
- Backend API.
- Android app.
- Browser extension.
- Mandatory break lock.
- Invasive game hooks.
- Anti-cheat-sensitive integrations.
- Complex game detection.

## Build Priority

1. Project scaffold.
2. Timer engine and settings model.
3. Main dashboard.
4. Break screen.
5. Local settings persistence.
6. Native notification and sound.
7. Tray menu.
8. Optional overlay.
9. Daily stats.
10. Packaging and smoke test.
