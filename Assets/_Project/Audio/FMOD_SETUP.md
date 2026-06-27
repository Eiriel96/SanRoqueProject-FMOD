# FMOD setup for San Roque

This project includes a Unity-side FMOD bridge in `SanRoqueFmodAudio`.
It is intentionally safe when FMOD is not installed yet: gameplay keeps using the current Unity audio, and FMOD events start playing once the FMOD Unity package and built Banks are available.

## Current project configuration

- FMOD Unity package imported at `Assets/Plugins/FMOD`.
- FMOD Unity settings point to `FMOD/SanRoqueAudio/SanRoqueAudio.fspro`.
- Bank source folder is `FMOD/SanRoqueAudio/Build`.
- Unity is configured to load all banks automatically.
- FMOD setup script is available at `FMOD/SanRoqueAudio/Scripts/SanRoqueSetup.js`.

To finish the FMOD Studio side, open `FMOD/SanRoqueAudio/SanRoqueAudio.fspro`, then run `Scripts > San Roque > Crear Banks y Events`. After that, use `File > Build` in FMOD Studio. The script assigns simple WAV tones from `FMOD/SanRoqueAudio/AudioAssets` so the events are audible.

In this local FMOD installation, `fmodstudiocl.exe` can build existing Banks but hangs when adding instruments to Events from the command line. For that reason, the reliable path is to run the setup script from inside FMOD Studio's menu, then build from FMOD Studio.

## Manual FMOD finish

1. Open `FMOD/SanRoqueAudio/SanRoqueAudio.fspro`.
2. In FMOD Studio, run `Scripts > San Roque > Crear Banks y Events`.
3. Confirm these folders exist in the Events browser: `Menu`, `Ambience`, `Music`, `UI`, `Animals`, `Shelter`.
4. Confirm the new Banks exist: `UI`, `SFX`, `Ambience`, `Music`.
5. Use `File > Build`.
6. Return to Unity and test from `Menu_Scene`.

## Banks expected by Unity

- `Master.strings`
- `Master`
- `SFX`
- `UI`
- `Ambience`
- `Music`

Build these Banks from FMOD Studio and copy the generated Bank files to the FMOD bank folder configured in Unity.

## Events expected by Unity

- `event:/Menu/Main`
- `event:/Menu/Intro`
- `event:/Menu/Options`
- `event:/Menu/ExitHover`
- `event:/Ambience/ShelterLow`
- `event:/Ambience/ShelterHigh`
- `event:/Music/Explore`
- `event:/Music/Pause`
- `event:/Music/Tension`
- `event:/UI/Purchase`
- `event:/UI/CannotAfford`
- `event:/UI/EndOfDay`
- `event:/UI/GameOver`
- `event:/UI/PurchaseSuccess`
- `event:/UI/PurchaseDenied`
- `event:/UI/StartOfDayStinger`
- `event:/UI/EndOfDayStinger`
- `event:/UI/GameOverStinger`
- `event:/Shelter/UnlockPen`
- `event:/Shelter/UnlockPenStinger`
- `event:/Animals/Bark`
- `event:/Animals/Happy`
- `event:/Animals/Sad`
- `event:/Animals/Angry`
- `event:/Animals/Eat`
- `event:/Animals/Drink`
- `event:/Animals/Petting`
- `event:/Animals/Medicine`
- `event:/Animals/BarkAction`
- `event:/Animals/HappyAction`
- `event:/Animals/SadAction`
- `event:/Animals/AngryAction`
- `event:/Animals/EatAction`
- `event:/Animals/DrinkAction`
- `event:/Animals/PettingAction`
- `event:/Animals/MedicineAction`

## Unity integration points

- `Menu_Scene` starts a semi-generative menu layer through `SanRoqueFmodMenuAudio`.
- `Menu_Scene` also plays `event:/Menu/Intro` once when the main menu loads.
- Hovering `Options_Button` switches from the main menu multi-instrument layer to the options multi-instrument layer.
- `MenuManager` creates an `Exit_Button` at runtime and hovering it switches to the exit-hover multi-instrument layer.
- `Main_Scene` starts `SanRoqueFmodAdaptiveAudio`, which changes ambience inside the scene and switches music for play, pause/menu, and game over states.
- Shop purchase buttons trigger `event:/UI/PurchaseSuccess`.
- Failed purchases trigger `event:/UI/PurchaseDenied`.
- Start and end of day trigger dedicated stingers.
- Pen unlocks trigger `event:/Shelter/UnlockPenStinger`.
- Animal reactions and care trigger dedicated `event:/Animals/*Action` Events.

## Suggested FMOD Studio structure

- Bank `UI`: `event:/Menu/*` and `event:/UI/*`.
- Bank `Ambience`: `event:/Ambience/*`.
- Bank `Music`: `event:/Music/*`.
- Bank `SFX`: `event:/Animals/*` and `event:/Shelter/*`.
- Bank `Master`: routes all buses.

For the assignment, this gives explicit Events, Banks, multi-instruments, and Unity gameplay calls that can be checked independently of visual or sound quality.
