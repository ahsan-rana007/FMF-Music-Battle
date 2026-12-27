# FMF Music Battle

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/FMF-Music-Battle/)**

A rhythm-flavored arena battle game built in Unity, set on a disco dance floor. Time your arrow actions against an AI enemy, race the level timer, and earn coins to unlock character skins.

## Gameplay / Features

- Arrow timing mechanics with speed control (`ArrowCtr`, `ArrowInstant`)
- AI enemy opponent with its own timer (`AiEnemy`, `lvlmanagerr`)
- Level progression with player/enemy timers, retry and next-level flow
- Coins and a skin selection menu (`gamemanager`, `UiManager`)
- Disco nightclub environment: animated dance floor with random colors and speed changes, flickering lights and spotlight effects
- Music playback with pitch/timer handling, plus banner/interstitial/rewarded ads

## Tech Stack

- Unity 2022.3.11f1
- C#
- TextMesh Pro, uGUI, Unity Ads
- Google Mobile Ads (AdMob) via Gley Ads

## Project Structure

- `Assets/scripts — gameplay: gamemanager, lvlmanagerr, AiEnemy, ArrowCtr, UiManager`
- `Assets/Scenes — Splash and game scenes`
- `Assets/characters, Assets/models, Assets/Arena1 — characters and arena assets`
- `Assets/sound, Assets/sprites, Assets/img — audio and UI artwork`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/FMF-Music-Battle.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open `Assets/Scenes/Splash.unity` (the first scene in Build Settings) and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- AdMob/Unity Ads IDs are replaced with placeholders — add your own before publishing.
- No signing keystore is included.
