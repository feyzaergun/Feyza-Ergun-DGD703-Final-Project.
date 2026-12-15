# Mooncatcher

> A cozy, nocturnal arcade-catching game where players collect falling moonbeams in a glowing jar while avoiding midnight hazards.

Name: Feyza Ergün · Student No: 240404015 · GitHub: feyzaergun  
Unity version: 6000.0.25f1  
Figma board: [https://www.figma.com/design/ssoc25LJeQgRzFtGi2F2my/Untitled?node-id=3-71&t=Hhr5wGL75gqpWiho-1](https://www.figma.com/design/ssoc25LJeQgRzFtGi2F2my/Untitled?node-id=3-71&t=Hhr5wGL75gqpWiho-1)  

## 1. Concept
Mooncatcher is a single-player vertical 2D arcade game set under a cozy, starry night sky. The player controls a glass moon-jar at the bottom of the screen to catch falling golden moons and starlight droplets. Each caught moon fills the jar and increases the score, while missing moons or hitting dark shadows costs lives. The goal is to fill the jar to the target quota to complete each night level.

## 2. Core Mechanic
- **The player:** Moves the moon-jar horizontally (left and right) across the bottom of the screen to catch falling moons.
- **Win when:** The player catches the required number of moons to completely fill the jar before running out of lives.
- **Lose when:** The player loses all 3 hearts/lives by missing too many moons or catching dark hazard wisps.

## 3. Controls
| Key / Input                 | Action                |
| --------------------------- | --------------------- |
| A / D or Left / Right Arrow | Move Left / Right     |
| Mouse Drag / Touch          | Move Jar Horizontally |
| ESC / Pause Button          | Pause Game            |

## 4. UI Vision
- **Feel:** Cozy, whimsical, and tactile—combining a deep twilight purple palette with warm, glowing golden buttons and soft springy animations.
- **Inspirations:** Inspired by *Stardew Valley* and *Cozy Grove* for warm rounded frames and inviting typography, and *Alto's Odyssey* for clean, distraction-free nocturnal HUD readability.
- **Player Guidance:** At a glance, the player sees their remaining hearts (top-left), current score and jar fill progress (top-center), and an unobtrusive pause trigger (top-right) without blocking the falling moons.

## 5. Style Guide
| Element              | Specification                                                                                                            |
| -------------------- | ------------------------------------------------------------------------------------------------------------------------ |
| Font(s)              | Henny Penny (Titles), Fredoka (Buttons & Body)                                                                           |
| Colours              | `#240938` (Deep Night Background), `#F5DDA6` (Warm Moon Gold Buttons), `#3B1E08` (Dark Espresso Text), `#FFFFFF` (HUD Text) |
| Button style         | Pill-shaped rounded buttons, 9-sliced (`Image Type: Sliced`), warm gold fill with punch scale feedback                   |
| Reference resolution | 1080 × 1920 (Portrait), Canvas Scaler Match 0.5                                                                          |

## 6. Project Structure
    Assets/
      Scenes/    Splash, MainMenu, Game
      Scripts/   ButtonPunch.cs, TitleBreathing.cs, MainMenuController.cs
      Art/UI/    UI_Button_Main.png, backgrounds, icons
      Fonts/     Fredoka & Henny Penny (.ttf and TMP SDF assets)
      Prefabs/   Reusable UI buttons and panels
      Audio/     UI SFX and ambient music

- **Scenes in Build order:** `0 Splash` · `1 MainMenu` · `2 Game`
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Main.png`, `ButtonPunch.cs`)

## 7. Screen List
| # | Screen          | What's on it                                                 | Goes to                   | Status     |
| - | --------------- | ------------------------------------------------------------ | ------------------------- | ---------- |
| 1 | Splash          | Game logo, animated moon-jar loading bar                     | Main Menu (auto)          | Wireframed |
| 2 | Main Menu       | Breathing title, Play, Settings, Quit buttons                | Game, Settings            | Done       |
| 3 | Settings        | Music/SFX sliders, quality selector, Back button             | Main Menu / Pause         | In Unity   |
| 4 | Game HUD        | Score counter, moon jar progress bar, 3 hearts, Pause button | Pause, Game Over/Win      | Wireframed |
| 5 | Pause           | Paused header, Resume, Settings, Main Menu buttons           | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Win/Lose banner, final score, Restart, Main Menu buttons     | Game, Main Menu           | Wireframed |

## 8. Juice List
| # | Where                      | Effect                | Trigger            | DOTween                        | Status  |
| - | -------------------------- | --------------------- | ------------------ | ------------------------------ | ------- |
| 1 | Main Menu buttons          | Punch scale           | Click              | `DOPunchScale`                 | Done    |
| 2 | Game Title (`MOONCATCHER`) | Gentle breathing loop | Scene start (loop) | `DOScale` + `Yoyo`             | Done    |
| 3 | Splash loading bar         | Smooth fill + end pop | Scene start        | `DOFillAmount`, `DOPunchScale` | Planned |
| 4 | HUD Score & Jar text       | Pop bounce            | Moon caught        | `DOPunchScale`                 | Planned |
| 5 | Game Over / Win panel      | Scale in + fade       | Level ends         | `DOScale`, `DOFade`          | Planned |

## 9. Playtest
(Filled in class on 17 December.)
- **Tester:** [name]
- **What confused them:**
- **What they liked:**
- **What I changed after the test:**

## 10. AI Use
- Used Gemini to assist with C# DOTween animation scripts (`ButtonPunch.cs`, `TitleBreathing.cs`, `MainMenuController.cs`), Unity UI anchoring/Canvas Scaler setup, and structuring the GDD README.

## 11. Credits & Licences
- **Henny Penny Font** – Google Fonts (SIL Open Font License)
- **Fredoka Font** – Google Fonts (SIL Open Font License)
- **DOTween (HOTween v2)** – Demigiant (Unity Asset Store, Free Standard License)