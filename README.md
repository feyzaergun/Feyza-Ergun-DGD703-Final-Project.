# Mooncatcher

> A spooky Halloween arcade game: catch the golden moons falling over a haunted graveyard, dodge skulls, ghosts and cursed bats, solve surprise Math Spells, and spend the moons you collect to dress up your moon catcher: a jam jar, a basket, a Turkish tea glass, a wine glass, a pumpkin pail…

Name: Feyza Ergün · Student No: 240404015 · GitHub: feyzaergun  
Unity version: 6000.0.25f1  
Figma board: [https://www.figma.com/design/ssoc25LJeQgRzFtGi2F2my/Untitled?node-id=0-1&p=f&t=uOKuieawVjg1plMO-0](https://www.figma.com/design/ssoc25LJeQgRzFtGi2F2my/Untitled?node-id=0-1&p=f&t=uOKuieawVjg1plMO-0)  

| Splash | Main Menu (TR) | Customize (TR) | Settings (ES) | Game |
|:---:|:---:|:---:|:---:|:---:|
| ![Splash](Docs/Screenshots/Splash_EN.png) | ![Main Menu](Docs/Screenshots/MainMenu_TR.png) | ![Customize](Docs/Screenshots/Customize_TR.png) | ![Settings](Docs/Screenshots/Settings_ES.png) | ![Game](Docs/Screenshots/Game_EN.png) |

## 1. Concept
Mooncatcher is a single-player, portrait 2D arcade game set in a haunted graveyard on Halloween night. The player slides a glass moon-jar along the bottom of the screen while things fall from the starry sky. Golden moons fill the jar with moonlight; stars, potions and hearts help; skulls, ghosts and bats try to stop you. Fill the jar to clear the night, then the next night needs more moons and everything falls faster. Every moon you catch also goes into your moon bank, and in the Customize screen you spend it on new containers, hats, stickers and moonlight colours.

**What changed since the first milestone:** the first version was "catch every moon" with nothing to decide. Now there are good and bad things falling at the same time, ghosts and bats that swing sideways, a curse that flips the controls, power-ups and a combo multiplier, so the player has to read the sky and choose every second.

## 2. Core Mechanic
- **The player:** moves the jar left and right to catch golden moons (and helpful items) and dodge the bad ones.
- **Good:** moon = fills the jar (+100 × combo), star = bonus points (+250 × combo), potion = giant jar for 6 s, heart = +1 life.
- **Bad:** skull and ghost = −1 heart and the screen shakes; bat = cursed, controls are flipped for 4 s.
- **Combo:** catching good things in a row raises the multiplier (x2 at 5, up to x5). A hazard or a missed moon resets it.
- **Math Spell (event):** a parchment scroll unrolls with a math problem that gets harder every night (Night 1: times tables, division and two-digit +/-; Night 2: two-digit × one-digit, two-digit ÷ one-digit, "a × b + c"; Night 3: two-digit × two-digit, three-digit ÷ one-digit; Night 4+: problems like "(a + b) × c" and three-digit ÷ two-digit). Wrong answers are tricky: close numbers or off by ten and three numbered bubbles fall. Catch the right one for +500 × combo, +5 combo and 3 bonus moons; a wrong one shakes the screen and breaks the combo.
- **Moon Rain (event):** for 4.5 seconds only moons fall, very fast, and the sky glows gold.
- **Customization:** 9 containers (Moon Jar, Jelly Jar, Choco Jar, Basket, Tea Glass, Beer Mug, Wine Glass, Potion Bottle, Pumpkin Pail), 9 hats, 9 stickers and 9 moonlight colours (one is an animated rainbow). New players get 30 welcome moons.
- **Win when:** the jar is full (Night 1 = 15 moons, +5 every night). Then "Next Night".
- **Lose when:** all 3 hearts are gone. The best score is saved.

## 3. Controls
| Key / Input | Action |
|---|---|
| A / D or ← / → | Move the jar |
| Mouse drag / touch drag | Jar follows the pointer |
| On-screen ◀ ▶ buttons (hold) | Move the jar |
| ESC / Pause button | Pause (and close Settings) |

## 4. UI Vision
- **Feel:** cozy-spooky and bouncy: Halloween without being scary. Everything wobbles, pops and floats like it is slightly haunted, and every click gets a sound and a squash.
- **Inspirations:**
  - *Cult of the Lamb*: cute characters in a creepy setting; I took the contrast of soft shapes against dark purples.
  - *Don't Starve*: crooked silhouettes, so the background trees and graves are hand-drawn-looking silhouettes.
  - *Fruit Ninja*: instant score popups and combo feedback right where the action happens.
  - *Candy Crush / Royal Match*: very juicy menus, so buttons squash, punch and wiggle and panels pop in elastically.
- **How it helps the player:** the HUD keeps hearts (top-left), night (top-centre) and Pause (top-right) in one row, with the bat-winged moon bar and score right under it, away from the play area. The jar itself fills with moonlight, so progress is visible where the player is already looking. Colour coding is consistent: orange = action you can press, purple = frame/info, yellow = numbers and moons. The game is fully playable in English, Turkish and Spanish, switchable instantly from the Main Menu or Settings.

## 5. Style Guide
| Element | Specification |
|---|---|
| Font(s) | Henny Penny Regular (title, headings, countdown; gradient candle → pumpkin with ink outline), Fredoka Bold (everything else) |
| Colours | 5-colour palette, the same as the Figma style guide: `#170F2B` night ink (sky, outlines), `#30204A` deep purple (panels, dialogs), `#7856A6` lavender (round buttons, accents), `#E69A55` pumpkin (main buttons), `#F5DDA6` moonlight cream (text, values, highlights) |
| Button style | Pumpkin-shaped buttons with a stem, sprite swap for normal / hover / pressed / disabled, ink outline on labels; round purple icon buttons for quick actions |
| Panels | Wooden frame (menu) and purple stitched dialog (settings), 9-sliced (`Image Type: Sliced`) |
| Reference resolution | 1080 × 1920 portrait, Canvas Scaler **Expand**: the whole design always fits, wider screens show more of the background and every element is anchored to the edge it sits near (tested at 1080×1920, 1080×2400, 1536×2048 and 1920×1080) |

## 6. Project Structure
    Assets/
      Scenes/    Splash, MainMenu, Game
      Scripts/   one class per file (see below)
        Editor/  TurkishLettersEditor (shows ş, ğ, İ correctly in the editor)
      Art/UI/    Backgrounds, Buttons, Controls, Cursors, Decor, Hud, Icon, Inventory, Panel
        Game/    Game_Moon, Game_Skin_* (containers + fill masks), Game_Hat_*
      Fonts/     Fredoka & Henny Penny (.ttf, TMP font assets, Materials/)
      Prefabs/
        UI/       PumpkinButton, RoundButton
        Game/     FallingItem
        Effects/  SparkleEffect, FloatingText, EffectImage
        Systems/  GameSystems (audio + cursor, kept between scenes)
        Data/     MooncatcherCatalog (all customization items and prices)
      Audio/
        Music/    Music_SpookyWaltz
        SFX/      SFX_Click, SFX_Hover, SFX_Pop, SFX_Tick, SFX_Whoosh, SFX_Chime
    Docs/Screenshots/   README images

- **Scenes in Build order:** `0 Splash` · `1 MainMenu` · `2 Game`
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Pumpkin_Normal.png`, `SettingsController.cs`)
- **Scripts:** `SplashController`, `MainMenuController`, `SettingsController`, `QualitySelector`, `LanguageSelector`, `Localization`, `LocalizedText`, `AudioManager`, `ButtonPunch`, `TitleBreathing`, `TextLetterWave`, `FloatingMotion`, `FlyingBat`, `TileDrift`, `CustomCursor`, `MooncatcherGame`, `PlayerCatcher`, `FallingItem`, `HoldButton`, `GameplayUIManager`, `CustomizationCatalog`, `CustomizationSave`, `CustomizePanel`, `CustomizeSlot`, `JarLook`, `TweenSafety`

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo (moon + title), tagline, bat-winged loading bar with a pumpkin rider, %, rotating tips | Main Menu (auto) | Done |
| 2 | Main Menu | Wavy title, Play, Customize, Settings, Quit, quick Music and Language buttons | Game, Settings | Done |
| 3 | Settings | Music volume, SFX volume, Music on/off, Screen shake, Quality (Low/Medium/High), Language, Back, Close | Main Menu / Pause | Done |
| 4 | Game HUD | Hearts, night, Pause, bat-winged moon bar, score, combo, curse warning, ◀ ▶ buttons, countdown | Pause, Game Over | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Done |
| 6 | Game Over / Night Cleared | Title, moon or skull icon, score count-up, best score, New Best!, Try Again / Next Night, Main Menu | Game, Main Menu | Done |
| 7 | Customize | Moon bank, live preview of the dressed jar, tabs (Jar / Hat / Sticker / Glow), 3×3 grid with locked items and prices, price button (moon icon + cost) to unlock, Back, Close | Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Grow + wiggle on hover, squash on press, punch on click (+ sound) | Hover / click | `DOScale`, `DOPunchRotation`, `DOPunchScale` | Done |
| 2 | Title | Letters drop in one by one with a bounce, then float on a wave; whole title breathes | Scene start (loop) | Per-letter mesh animation + `DOScale` Yoyo | Done |
| 3 | Splash logo | Elastic pop-in, moon spins 360° | Scene start | `DOScale` (OutElastic), `DOLocalRotate`, `DOFade` | Done |
| 4 | Splash bar | Fills while the menu loads, pumpkin rides the bar, % counts up | Scene start | `DOFillAmount` | Done |
| 5 | Splash "done" | Bar + logo punch, warm flash, 14 sparkles burst, chime, "Ready!" pops | Bar full | `DOPunchScale`, `DOFade`, `DOAnchorPos`, `DORotate` | Done |
| 6 | Splash tips | Tip fades out, next tip pops in | Every 1.6 s | `DOFade`, `DOScale` (OutBack) | Done |
| 7 | Main Menu intro | Fade from black, panel flies up, buttons pop one by one, corner buttons pop | Scene start | `Sequence`, `DOAnchorPosY`, `DOScale` (OutBack) | Done |
| 8 | Settings panel | Opens: backdrop fades, window pops elastically and straightens, rows slide in one by one. Closes faster with a squash | Open / close | `DOScale` (OutElastic / InBack), `DOLocalRotate`, `DOFade`, `DOAnchorPosX` | Done |
| 9 | Settings controls | Label punches and ticks while dragging; toggles pop; quality tab jumps up | Value changed | `DOPunchScale`, `DOAnchorPosY` | Done |
| 10 | Language | Language name slides out/in; every text on screen pops in the new language | Language changed | `DOAnchorPos`, `DOFade`, `DOPunchScale` | Done |
| 11 | Background | Twinkling stars, bobbing moon, pulsing glows, drifting fog, flapping bats, swinging hanging ghost / bat | Always | `DOFade`, `DOAnchorPos`, `DOLocalRotate` loops | Done |
| 12 | Music | Fades in at start, fades out when music is switched off | Start / toggle | `DOVirtual.Float` | Done |
| 13 | Game start | 3-2-1-Go! countdown, each number slams in with a tilt | Scene start | `Sequence`, `DOScale`, `DOLocalRotate`, `DOFade` | Done |
| 14 | Moon jar | Leans into movement, squashes on catch, fills with glowing moonlight, grows with a potion, wobbles purple when cursed, shakes red when hit | Move / catch / power-up | `DOPunchScale`, `DOFillAmount`, `DOScaleX` (OutElastic), `DOShakeRotation`, `DOColor` | Done |
| 15 | Catch feedback | "+100 x2" popup floats up, sparkles burst, item gets sucked into the jar | Catch | `DOAnchorPosY`, `DOFade`, `DOScale` | Done |
| 16 | HUD | Score counts up and punches, moon bar fills and moon icon spins, combo text grows and turns red-hot, hearts pop in / shake out | Score / lives change | `DOVirtual.Float`, `DOFillAmount`, `DOPunchScale`, `DOPunchRotation`, `DOShakeAnchorPos` | Done |
| 17 | Damage | Red flash and screen shake | Skull or ghost caught | `DOFade`, `DOShakeAnchorPos` | Done |
| 18 | Pause panel | Elastic pop in, fast squash out | Pause / resume | `DOScale` (OutElastic / InBack), `DOFade` | Done |
| 19 | Game over | Slow motion, panel pops, title letters drop in, icon spins in, score counts up, New Best! pulses, sparkle rain on a win | Game ends | `Sequence`, `DOScale`, `DOLocalRotate`, `DOVirtual.Float` | Done |
| 20 | Math Spell | Banner slams in, parchment scroll unrolls and bobs, answer bubbles throb; right answer turns green and bursts, wrong one turns red and shakes | Event | `DOScaleY`, `DOAnchorPosY` loop, `DOShakeAnchorPos`, `DOPunchScale` | Done |
| 21 | Moon Rain | Banner, gold sky glow pulses, moon shower | Event | `DOFade` Yoyo | Done |
| 22 | Hit-stop | Game freezes for a split second on hits, stars and wrong answers | Hazard / star | `DOVirtual.DelayedCall` (unscaled) | Done |
| 23 | Moon trail + fly to HUD | Falling moons and stars leave after-images; caught moons arc into the HUD moon bar | Falling / catch | `DOJumpAnchorPos`, `DOFade`, `DOScale` | Done |
| 24 | Combo milestone | "x3!" bursts with a glowing ring, the HUD punches | Multiplier goes up | `DOScale` (OutElastic), `DOFade`, `DOPunchScale` | Done |
| 25 | Almost full | The jar glow throbs like a heartbeat from 80% | Fill ≥ 80% | `DOScale` Yoyo | Done |
| 26 | Customize | Window pops in, slots pop one by one, hats drop onto the jar and bounce, stickers slap on, unlock: lock shakes off, sparkles, moon counter counts down; not enough moons: counter and button shake | Open / click / unlock | `Sequence`, `DOAnchorPos` (OutBounce), `DOPunchRotation`, `DOShakeAnchorPos`, `DOVirtual.Float` | Done |

## 9. Playtest
**Before the test:** when I read my own GDD again I saw that the game was too simple: you only caught every moon and there was nothing to decide. So I added hazards (skulls, ghosts, cursed bats) and the Math Spell event before showing it to anyone.

**Testers:** my classmates Zeynep, Miraç, Beyza, Sıla, Enes and Batuhan played it in class.

| Tester | What they liked | What was missing or could be better |
|---|---|---|
| Zeynep | She liked the game a lot. | It needed more decoration. |
| Miraç | He liked the colours. | He found it not juicy enough and showed me many things I could still add. |
| Beyza | She found it good enough as it is. | A few more additions would make it more fun, and the music needed more care. |
| Sıla | She liked the visuals a lot. | I should add more effects. |
| Enes & Batuhan | They found it visually nice. | They wanted more animations, and I could add more panels and screens. |

**Thanks to Miraç:** he also taught me how to use AI more effectively: how to write prompts that ask only for help with small additions, so that the AI does not build my project for me.

**What confused them:** one tester did not understand which falling things they had to avoid (skulls, ghosts and bats) and which ones to catch.

**Fixes in short:**
1. **Confusing hazards:** new "Catch the golden moons!" / "Avoid skulls, ghosts and bats!" banners at the start of the first night.
2. **Not juicy enough:** more DOTween animations and effects on every screen.
3. **Screen shake:** added as a juice effect and as an on/off option in Settings.
4. **Boring character:** the jar can now be customized (containers, hats, stickers, moonlight colours).

**What I changed after the test:**
- **What to avoid (fix for the confusion above):** the first night now starts with two big banners, "Catch the golden moons!" and then "Avoid skulls, ghosts and bats!" (in English, Turkish and Spanish). The Splash tips also explain each item, bad items glow red and good ones glow gold.
- **Screen shake and language selection:** I saw both in my classmates' projects and added them to Settings (screen shake on/off; English, Turkish and Spanish).
- **Night / level system:** inspired by the level system I saw in Doruk's game. Each night needs more moons, things fall faster and the Math Spells get harder.
- **Customization screen:** my own idea after the test. When I played it again myself I felt the character (the moon jar) was too boring, because it always looked the same. The jar is more fun when you can turn it into a basket, a tea glass or a pumpkin pail, and the new screen makes the UI richer. It also answers "more decoration" and "more panels".
- **More juice, effects and animations:** Sıla wanted more effects, Miraç found it not juicy enough and Enes & Batuhan wanted more animations, so I added more DOTween feedback everywhere (see the Juice List, rows 20–26).
- **Music:** after Beyza's feedback I remade the music and sound effects with AI help (see AI Use).
- **Fixes found while testing:** letters such as ş, ğ and İ were missing in the fonts, some tweens kept running after a scene change, and some UI elements were not anchored so they slid on other screen sizes. All of these are fixed.

## 10. AI Use
- **Homework 1 and 2 (Main Menu):** I built them myself and learned what DOTween is and how to use it on my own. I only used **Gemini** to ask about problems I saw in the Console.
- **Final project:** when I started the game I began using **Claude** and **ChatGPT**, mostly for errors and for UI elements that slid out of place, and also for:
  - scripts and bugs (for example tweens leaking after a scene change, anchoring and layout problems),
  - the math in the gameplay (the Math Spell questions, positions and difficulty),
  - the music and sound effects and the background, jar and hat images: Claude wrote small scripts that drew the images and synthesized the sounds. I kept only the finished PNG and WAV files in `Art/UI` and `Audio`,
  - setting up the scenes and prefabs,
  - the language option: the English / Turkish / Spanish translations and the language system (`Localization`, `LocalizedText`, `LanguageSelector`) were made with AI help.
  - extra DOTween animations: after my classmates' feedback (more effects, more juice, more animations), AI helped me add extra DOTween animations and effects.
- **README:** Claude made the guide (outline) for this README and I wrote it with its help.
- **Not AI:** the game idea and the ideas I added came from me and my classmates' feedback. I chose the art style, the colours, the Cozy Spooky UI Kit and the fonts (Henny Penny and Fredoka) myself.

## 11. Credits & Licences
- **Cozy Spooky UI Kit** by sharranghaeyo ([sharranghaeyo.itch.io](https://sharranghaeyo.itch.io)): buttons, panels, controls, icons, decor, cursors. Bought on itch.io and used across the whole project. Licence: can be used in personal and commercial projects; the files may not be resold or redistributed as standalone assets.
- **Henny Penny**: Google Fonts, SIL Open Font License
- **Fredoka**: Google Fonts, SIL Open Font License
- **DOTween (HOTween v2)**: Demigiant, Unity Asset Store, free standard licence
- **Music and sound effects** (`Audio/Music`, `Audio/SFX`): made for this project with AI help (see AI Use)
- **Background and game art** (sky, moon, hills, trees, graves, fog, moon jar, crescent moons, the 9 containers and 7 of the hats; `Art/UI/Backgrounds`, `Art/UI/Game`): made for this project with AI help (see AI Use)
