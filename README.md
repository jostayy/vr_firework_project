# Firework Workshop VR

A frugal VR experience for schools. Mix metal salts, roll them into rockets, carry them to a safe launch site and watch the colours burst over a night forest, using only an Android phone and a Google Cardboard viewer.

Made for the Frugal VR course (Frugal VR @ Oulu, University of Oulu). Unity 6 (6000.4.0f1), Built-in render pipeline, Android, Google Cardboard with the DPI calibration plugin.

## Why VR? (RIDE)

Real fireworks chemistry is:

- **Dangerous**: metal salts and burning powder cause burns and fires. In the app, the safety distance (at least 10 m from the launch site) is part of the game and the player is told when they stand too close.
- **Impossible in school**: students cannot legally or safely mix and launch pyrotechnics in class.
- **Expensive**: materials, equipment, permits and a safe place cost a lot. Here a phone and a cardboard viewer are enough.
- **Rare**: a real fireworks show or a flame-colour lab happens once in a while. In VR it can be repeated as often as needed.

## How to play

1. **Choose an element.** Look at a salt container and twist to add it. One rocket has one colour, and you can add effects to it. The ball flies to the paper and the powder pours onto it. Looking at a container shows an info card about the element.
2. **Add effects (optional).** Charcoal (C), strobe (Al + Mg) and sparks (Ti) work like salts. Twist at the same container again to remove a colour or an effect before rolling.
3. **Roll the paper.** Twist at the paper to roll it into a rocket. Up to eight rockets fit on the rack.
4. **Transport.** Press the MOVE (transport) button to carry the rockets to the launch site.
5. **Launch.** Press LAUNCH. After a countdown the rockets fire one by one, each in a slightly different direction.
6. **Watch.** Look at a pad (Close, Mid, Far, Under the rockets) and press to watch from another place. The pad labels appear only when you look at them. The Workshop pad takes you back.
7. **Challenge mode.** The game asks for a colour and an effect. Build it, launch it and see if it matches.

### Controls

| Glow colour | Gesture | Used on |
|---|---|---|
| Gold | Twist (tilt your head sideways) | salt and effect containers, the paper |
| Blue | Press (Cardboard button) | buttons and teleport pads |

Instruction boards in the scene show the current step. Language: English / Finnish, switched with the flag buttons.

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

- **Asia**: firework visuals and effects, scene and lighting, hints, labels and element cards, teleport pads, highlighting, sounds, localisation helper, cleanup
- **Adam**: rocket assembly, rolling and launching, element container and button models, calibration setup, final cleanup and fixes
- **Josu**: EN/FI language manager logic, instructions logic

## Credits

### Sound effects

| File | Used for | Author / source | Licence |
|---|---|---|---|
| fireworks-single-launch-and-burst-631987 | rocket launch and burst | vadim_makes_sound, Pixabay | Pixabay Content License |
| fireworks-343555 | fireworks (crackle / explosion, check) | yuliana-yurukova, Pixabay | Pixabay Content License |
| pouring-grain-or-seeds-37507 | powder pouring | freesound_community, Pixabay | Pixabay Content License |
| cutting-table-paper-roll-102903 | paper rolling | freesound_community, Pixabay | Pixabay Content License |
| button-press-382713 | click on TRANSPORT, LAUNCH and pads | dragon-studio, Pixabay | Pixabay Content License |
| city-night-ambience-328290 | ambient background | 49603404, Pixabay | Pixabay Content License |

### Assets and tools

- Unity Particle Pack (Unity Technologies): particle effects.
- LowlyPoly, SimpleNaturePack: trees and nature models (check the licence on the asset page).
- Real Stars Skybox: night sky.
- Free Fireworks sound pack (44.1k 16bit): check the licence on the asset page.
- Cardboard interaction scripts (twist / press / dwell) from the course template (CardboardInteract).
- Cardboard XR Plugin (DPI Calibration Fork) by Emilia Pyyny-Polat, based on the Google Cardboard XR Plugin for Unity (Apache 2.0).
- Models of containers and buttons: Adam.
- Textures for the stone pads, wooden signs and the guide crystal, and the scripts for hints, highlighting and powder animation, were created for this project with the help of an AI assistant (Claude by Anthropic).

## Build

1. Open the project in Unity 6000.4.0f1.
2. The calibration plugin is included in `Packages/com.vrsystems.cardboard-calibration`. In Project Settings > XR Plug-in Management (Android), Cardboard XR Plugin must be ticked.
3. Player settings (Android): Landscape Right, Auto Graphics API off, OpenGLES3 only.
4. File > Build Profiles > Android > Scene List, in this order: Ruler_Scene_xdpi (0), Ruler_Scene_ydpi (1), Fireworks (2).
5. Build and Run. On first start follow the two calibration screens (rulers), then the VR scene starts.

## Use of AI

We used an AI assistant (Claude by Anthropic) during this project. It helped to write C# codes and create textures for the pads, signs, floor and flags, and to debug build problems.

The team designed the scene and the interactions, chose the content, tested the app on phones, and reviewed and integrated all the code and assets.