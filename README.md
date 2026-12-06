# Firework Workshop VR

A frugal VR experience for schools. Mix metal salts, roll them into rockets, carry them to a safe launch site and watch the colours burst over a night forest, using only an Android phone and a Google Cardboard viewer.

Made for the Frugal VR course (University of Oulu). Unity 6 (6000.4.0f1), Built-in render pipeline, Android, Google Cardboard.

## Why VR? (RIDE)

Real fireworks chemistry is:

- **Dangerous**: metal salts and burning powder cause burns and fires. In the app, the safety distance (at least 10 m from the launch site) is part of the game and the player is told when they stand too close.
- **Impossible in school**: students cannot legally or safely mix and launch pyrotechnics in class.
- **Expensive**: materials, equipment, permits and a safe place cost a lot. Here a phone and a cardboard viewer are enough.
- **Rare**: a real fireworks show or a flame-colour lab happens once in a while. In VR it can be repeated as often as needed.

## How to play

1. **Choose salts.** Look at a salt container and twist to add it. Up to three colours can be mixed in one rocket. The ball flies to the paper and the powder pours onto it.
2. **Add effects (optional).** Charcoal (C), strobe (Al + Mg) and sparks (Ti) work like salts.
3. **Roll the paper.** Twist at the paper to roll it into a rocket. Up to eight rockets fit on the rack.
4. **Transport.** Press the MOVE (transport) button to carry the rockets to the launch site.
5. **Launch.** Press LAUNCH. After a countdown the rockets fire one by one. You must stand at least 10 m from the launch site.
6. **Watch.** Step on a pad to watch from another place.

### Controls

| Glow colour | Gesture | Used on |
|---|---|---|
| Gold | Twist (tilt your head sideways) | salt and effect containers, the paper |
| Blue | Press (Cardboard button) | buttons and teleport pads |

Instruction boards in the scene show the current step. Language: English / Finnish toggle (quiz and texts).

## Elements and colours

| Element | Colour in the app |
|---|---|
| Sr | red |
| Ca | orange |
| Na | yellow |
| Ba | green |
| Cu | blue |
| K | violet |
| Li | pink |

| Effect | Look |
|---|---|
| C (charcoal) | golden curtain |
| Al + Mg | white strobe flashes |
| Ti | sparks |

## Team

- **Asia**: firework particles creation and optimization, effects, lighting, sounds, hints and visual cues, scene
- **Adam**: element container and button models, workshop logic (mixing, rolling, transport, launch)
- **Josu**: quiz, EN/FI language toggle, descriptions

## Credits

### Sound effects

| File | Used for | Author / source | Licence |
|---|---|---|---|
| fireworks-single-launch-and-burst-631987 | rocket launch and burst | vadim_makes_sound, Pixabay (add link) | Pixabay Content License |
| fireworks-343555 | fireworks (crackle / explosion, check) | yuliana-yurukova, Pixabay (add link) | Pixabay Content License |
| pouring-grain-or-seeds-37507 | powder pouring | freesound_community, Pixabay (add link) | Pixabay Content License |
| cutting-table-paper-roll-102903 | paper rolling | freesound_community, Pixabay (add link) | Pixabay Content License |
| button-press-382713 | click on TRANSPORT, LAUNCH and pads | dragon-studio, Pixabay (add link) | Pixabay Content License |
| city-night-ambience-328290 | ambient background | 49603404, Pixabay (add link) | Pixabay Content License |

### Assets and tools

- Unity Particle Pack (Unity Technologies): particle effects.
- LowlyPoly, SimpleNaturePack: trees and nature models (check the licence on the asset page).
- Real Stars Skybox: night sky.
- Free Fireworks sound pack (44.1k 16bit): check the licence on the asset page.
- Cardboard interaction scripts (twist / press / dwell) from the course template.
- Models of containers and buttons: Adam.
- Textures for the stone pads, wooden signs and the guide crystal, and the scripts for hints, highlighting and powder animation, were created for this project with the help of an AI assistant (Claude by Anthropic).

## Build

1. Open the project in Unity 6000.4.0f1.
2. Open `Assets/Scenes/Fireworks.unity`.
3. File > Build Profiles > Android, add the scenes (Fireworks, Quiz), Build and Run.
4. Calibrate the viewer with the Google Cardboard app (or the course calibration) before use.
