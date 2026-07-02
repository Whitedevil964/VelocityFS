# Project Context: VelocityFS

## App Overview
- **Core Purpose:** A high-speed, multithreaded file transfer and management utility designed as a modern, graphical alternative to the Windows command-line `robocopy` tool. Target users are power users, sysadmins, and anyone needing rapid, reliable, and verifiable file transfers (with SHA-256 checksums).
- **Platform:** Windows Desktop Application. This is a native Windows app built using .NET 8 WPF (Windows Presentation Foundation).
- **UI Constraints Implications:** Because it's a native WPF app on the UI thread, heavily animated or complex blur effects (like true background-acrylic blur) can impact the render thread and require specific Windows 11 API hooks. The UI must remain highly responsive while the backend hammers the disk and CPU with parallel file I/O operations.

## Tech Stack
- **Framework:** .NET 8, C#, Windows Presentation Foundation (WPF).
- **UI/Styling Approach:** Native WPF XAML controls. Styling is currently handled via raw XAML `<Style>` and `<ControlTemplate>` definitions directly in `MainWindow.xaml` (no external component libraries like MaterialDesignInXAML or MahApps.Metro are currently used).
- **Design System:** None currently. It uses a bespoke, manually defined "Visual Studio Dark" inspired theme with explicit hex codes.

## Current UI State
- **Screens:** Single Window App (`MainWindow.xaml`).
- **Major View Components:**
  - **Configuration Area:** Source/Destination folder selection with browse buttons, Mode dropdown (Copy/Move), Threads input (defaults to system logical processors), and a "Verify Checksums" toggle.
  - **Action Area:** Prominent START TRANSFER (Blue) and STOP (Red) buttons.
  - **Log View:** A scrollable, read-only text box outputting real-time engine logs and file operations.
  - **Status Dashboard:** Shows overall transfer progress bar, current speed (MB/s), bytes transferred, and ETA.
- **Current Color Palette (Hex Codes):**
  - `#1E1E1E` - Main Window Background
  - `#007ACC` - Primary Accent (Buttons, Progress Bar, Active Text)
  - `#005A9E` - Button Hover State
  - `#555555` - Disabled Button Background
  - `#AAAAAA` - Disabled Button Text, Standard Labels
  - `#2D2D30` - Input Fields / Progress Bar Track Background
  - `#3F3F46` - Component Borders
  - `#D13438` - Destructive Action (STOP Button)
  - `#181818` - Log Viewer Background
  - `#CCCCCC` - Log Viewer Text
  - `#888888` - Secondary/Muted Metric Labels (SPEED, ETA)
- **Current Typography:**
  - `Segoe UI` (Primary Application Font)
  - `Consolas` (Monospace font for the Log Viewer)
- **Image Assets:**
  - `app_icon.png` / `app_icon.ico` (Root directory)

## Features & Functionality
- **Core Features:**
  - Parallel asynchronous file copying via `Parallel.ForEachAsync` and `FileStream`.
  - Automatic directory scanning and exact mirror structure creation.
  - On-the-fly SHA-256 checksum verification to ensure data integrity.
  - Retry logic for locked or inaccessible files.
  - Granular thread control.
- **Data-Heavy Views:** 
  - The **Log Window** is a dense, high-frequency updating text box requiring a clean monospace font for alignment and readability.
  - The **Status Dashboard** requires highly legible, numeric-friendly fonts for rapidly changing metrics (Speed, ETA).

## Constraints
- **Performance Constraints:** As a native desktop file-transfer tool, CPU and I/O resources should be dedicated to the transfer engine. Complex UI animations (like heavy drop shadows, dynamic blurs, or layout-thrashing animations) should be avoided so as not to stall the UI dispatcher thread while the app is processing thousands of events per second.
- **Accessibility:** Must maintain high contrast (e.g., ensuring dropdown text is readable against backgrounds, which was recently fixed). 
- **File Size Limits:** Minimal limits; desktop binaries can absorb high-res icons or local fonts easily.

## What Needs Redesigning
- **Specific Components/Screens:** The entire visual presentation in `MainWindow.xaml` can be overhauled. The current look is very basic and functional (developer-designed). It needs a "Pro Max" premium overhaul (e.g., better spacing, modern glassmorphism, curated dark palettes, elegant typography, polished input fields).
- **Do NOT Touch:** 
  - The core C# business logic in `TransferEngine.cs`, `FileCopier.cs`, and `SettingsManager.cs`.
  - The existing data bindings/control names in XAML (e.g., `x:Name="txtSource"`, `x:Name="progressBar"`, `Click="BtnStart_Click"`) as the code-behind relies on these exact names to drive the logic. Layout structure (Grid definitions) can be tweaked, but the functional controls must remain accessible.
