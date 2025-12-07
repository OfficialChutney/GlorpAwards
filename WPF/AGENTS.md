# Repository Guidelines

## Project Structure & Module Organization
- `App.xaml`/`App.xaml.cs` bootstrap the WPF app; `MainWindow.xaml` defines the face and mouth overlays; `MainWindow.xaml.cs` plays audio and maps amplitude to mouth sprites via `UpdateMouth`.
- `TapSampleProvider.cs` wraps NAudio to tap each sample for UI updates.
- `Images/` holds `face.png`, `mouth_closed.png`, `mouth_mid.png`, and `mouth_open.png`; keep transparency intact. `bin/` and `obj/` are build outputs.
- Default audio file is read from `C:\Users\noah8\AppData\Local\GlorpAwards\OutputFiles\response_*.mp3`; update the path in `MainWindow.xaml.cs` if you use a different location.

## Build, Test, and Development Commands
- `dotnet restore` — restore NuGet packages (NAudio 2.2.1).
- `dotnet build WPF.csproj` — compile for `net8.0-windows`.
- `dotnet run --project WPF.csproj` — launch the app; alternatively use Visual Studio with this project set as Startup and press F5.
- If assets or audio are missing, the window may render blank; confirm files copy to the output folder (`Copy always` or Resource) in project settings.

## Coding Style & Naming Conventions
- C# with 4-space indentation, braces on new lines, and `Nullable` enabled.
- PascalCase for types/properties/events; camelCase for locals and private fields; event handlers prefixed with `On` (e.g., `OnSample`).
- Keep XAML concise; prefer `Visibility` toggles over dynamic element creation for mouth states.

## Testing Guidelines
- No automated tests yet. Manual check: run the app, verify the face renders, and watch the mouth cycle Closed/Mid/Open while the audio plays.
- For future unit tests, isolate `TapSampleProvider` by feeding a short buffer and asserting `OnSample` receives both channels.

## Commit & Pull Request Guidelines
- Write small, descriptive commits (e.g., `fix: update audio path resolution` or `feat: add VU meter overlay`).
- PRs should describe behavior changes, include repro or validation steps, and add screenshots if UI changes. Link related issues and note any asset or path requirements.

## Audio/Assets & Troubleshooting
- Verify all PNGs exist under `Images/` and are marked as Resource or Copy to Output; missing assets cause an empty window.
- Confirm the audio file exists at the configured path; if silent or missing, the mouth stays closed. Use a short, loud clip while testing.
- If nothing renders, check `bin/Debug/net8.0-windows/` for copied assets and ensure the window size is not minimized or off-screen.
