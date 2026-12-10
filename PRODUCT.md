# Product

<!-- impeccable:product-schema 1 -->

## Platform

web (public website for a native Windows desktop app)

## Stack

React, run with Bun, deployed on Vercel. Lives in its own top-level `web/` folder; the rest of the repository is the WPF app.

## Users

- People who spend hours at a Windows computer (developers, students, office and remote workers) and lose track of time without resting their eyes. They arrive on the site to understand what Breaksy is and download it.
- Developers who want to contribute to the open-source repository (C# / .NET 8 / WPF) and need context, the version history and the technical docs.

## Product Purpose

Breaksy is a Windows desktop app that forces periodic visual breaks. A hand-drawn character lives in the bottom-right corner of the screen, counts work time and, when it is time to rest, warns you, gets impatient and, if ignored, blocks the keyboard until you rest. Success: the visitor understands the mechanism in seconds and downloads the installer (or the portable version).

## Positioning

Not a timer you have to remember to restart: a character that lives on your screen and escalates (warning → impatience → keyboard lock) until you rest. After a 40 s rest it waits for a click, so no work time is consumed if you are away. Inspired by the 20-20-20 rule, with a 40 s default rest because the first seconds are lost looking away.

## Operating Context

The site has three parts: home (what it is + downloads), "Saber más" (how to contribute, project context, version history from `version.json`), and online documentation rendered from the Markdown files in `docs/es` and `docs/en` (user guide, customization guide, architecture, state machine, interruption levels, local development).

## Capabilities and Constraints

- Windows 10/11 only. Installer (`Breaksy-win-Setup.zip`) and portable (`Breaksy-win-Portable.zip`) from GitHub Releases latest; both auto-update (Velopack). Installer is unsigned: Windows SmartScreen warning must be explained.
- Three interruption levels: Ligero (warnings only), Intermedio (blocks keyboard), Estricto (blocks keyboard + centred warning). One "+5 minutos" extension per cycle.
- Full customisation of images and sounds per state; UI in English and Spanish; tray icon; optional start with Windows.
- Website bilingual ES/EN; Spanish copy first.
- Open decisions: domain, final logo (the current purple coffee-cup icon is to be recoloured), English copy.

## Brand Commitments

- Visual identity "Cuaderno" already used in the app: paper, ink black, red notebook margin; light and dark themes. Type: Bricolage Grotesque (titles), Figtree (UI/body), Patrick Hand only for the character's voice. The website must be a variation of this identity.
- The hand-drawn character (black line on white, simple round head) is the core asset and personality.
- Anti-"AI slop": no decorative gradients, glassmorphism, generic card grids or stock heroes.

## Evidence on Hand

- Character states: `assets/character/fallback/*.png` (idle "CLICK ME", waiting, warning, serious_warning, blocked_1/2, sleeping, awaken, paused, disabled).
- Real version history: `version.json` (v0.1, v0.2) and git tags up to v0.2.0.
- README.md / README.es.md, docs in `docs/es` and `docs/en`.
- No testimonials, download counts, press or user numbers exist: never invent them.

## Product Principles

1. Show the character doing its job; the mechanism is the pitch.
2. Honest and practical: real download links, real version history, clear SmartScreen note.
3. One identity across app and web (Cuaderno).
4. Documentation is for reading: structure and wayfinding before expression.
