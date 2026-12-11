# CSC 592 – Final VR Assignment

## Roll, Spin, Problem, Play – VR: Island Adventure

**University of North Carolina Wilmington | Fall 2026 | Group 12**

**Team:** Jatin Repalli and Danny Soza

## Overview and rationale

Island Adventure adapts the educational board game Roll, Spin, Problem, Play, originally proposed by Hannah and Bailey in EDN 303, into an immersive single-player VR experience. The learning objective is to reinforce addition, subtraction, and odd/even classification through interactive play. A colorful island, a giant board, immediate feedback, and a friendly robot tutor encourage exploration and repeated practice.

## Using a Meta Quest Headset
- Branch is MetaQuest/use-for-headset-experience -> this runs one the quest, main -> we used the simulator due to not having a headset on hand. 
### Requirements

- Windows PC with Unity **6000.3.22f1**
- Meta Quest 2, 3, 3S or Pro, connected by Link cable or Air Link
- **Meta Horizon Link** app

### Setup

1. In Meta Horizon Link, go to **Settings → General → OpenXR Runtime** and click **Set Meta Horizon Link as active**.
2. Put on the headset and turn on **Quest Link** from quick settings.
3. In Unity, open **`Assets/RollSpinMainRollSpinMain.unity`**.
4. Select **XR Interaction Simulator** in the Hierarchy and untick its checkbox in the Inspector, so it doesn't override the headset.
5. Press **Play**.

## Educational design and intended audience

The original tabletop game was designed for second-grade learners (approximately ages 7–8). Our adaptation turns the learner into the game piece: rather than moving a token on a small board, the player explores a life-sized island and advances by solving arithmetic problems. The learning goals are addition and subtraction within 12, number recognition, odd/even classification, and confidence through repeated practice. The intended audience describes the educational design, not authorization for children below the headset manufacturer's minimum age to use VR.

The island uses a playful low-poly aesthetic, saturated activity colors, large rounded buttons, readable typography and a friendly companion. Incorrect responses provide opportunities to retry rather than penalizing the player. The interaction station travels with the player so the same controls remain familiar throughout the adventure.

## Gameplay

1. Roll two six-sided dice using the floating interaction panel.
2. Spin the operation wheel to select addition or subtraction.
3. Solve the equation (subtraction uses the larger number first).
4. Classify the answer as odd or even. Odd advances one tile; even advances two tiles, including zero.
5. Teleport along the 20-tile board and complete special activities on landing.
6. Reach the finish tile to complete the adventure.

### Features

- Animated dice and operation spinner; controller-selectable world-space UI.
- Live adventure map and progress indicator.
- Conversation, movement, bonus math and golden-star reward tiles with randomized activities.
- Rolly, a rule-based adaptive math tutor that offers progressive hints after incorrect answers; no external LLM or speech recognition is required.
- Controlled teleportation, island environment, audio feedback and celebration effects.
- Movement and conversation activities use player confirmation rather than automatic gesture or speech recognition.

## Board and special activities

The winding board contains 20 spaces, including START and FINISH. Each landing space has a visual identity and a corresponding activity. Activities are selected from randomized pools to reduce repetition during a playthrough.

| Tile | Color | Purpose and interaction |
| --- | --- | --- |
| Start | Green | Introduces the adventure and the roll/spin/solve sequence. |
| Path | Cream | Continues the regular arithmetic loop. |
| Conversation | Blue | Prompts learners to relate counting and mathematics to everyday experiences. Answers are spoken voluntarily and completion is self-confirmed. |
| Movement | Red | Offers gentle physical activities, with a skip option for accessibility. No automatic gesture recognition is claimed. |
| Math | Purple | Presents a bonus arithmetic question with selectable answers and progressive hints. |
| Reward | Yellow | Awards a golden star and positive feedback. |
| Finish | Orange | Displays the completion celebration and restart option. |

## Technical implementation

### Environment and visual design

The island combines custom Unity geometry for the grassy landmass, sandy shoreline and surrounding ocean with Kenney's low-poly vegetation and stone head landmark. The board is generated as a winding sequence of raised tiles with borders, labels, directional arrows and destination transforms. Wooden START and FINISH signs provide orientation. URP materials distinguish activity types and environmental surfaces. The ocean uses animated UV offsets and a shoreline foam effect to suggest gentle motion.

### VR interaction and locomotion

The XR Origin and XR Interaction Toolkit provide the controller interaction foundation. The world-space interface uses selectable colliders and XR interactables. The player advances by discrete teleportation to destination transforms rather than forced continuous camera motion. The interaction station is repositioned near the player after movement, retaining access to the table, dice, spinner and floating interface. A live map displays the board layout, current location and progress.

### Dice, spinner and game state

The dice use controlled rolling animations with calibrated face orientations so the displayed values correspond to the selected results. The spinner uses a custom model and a two-section operation texture; its pointer animates toward the selected addition or subtraction sector. The interface manages the turn sequence, prevents premature actions, generates answer choices, validates arithmetic and parity, and triggers movement and landing activities. Subtraction is ordered to avoid negative results, and zero is treated as even.

### Rolly: adaptive learning companion

Rolly is a floating robot with a world-space speech panel. The tutor introduces the rules and responds to mistakes with increasingly explicit, rule-based hints, such as counting strategies and visual grouping. Correct responses trigger encouragement. The system does not require a network connection, external language model, microphone or speech recognition.

### Audio and feedback

Looping island music and ocean ambience establish the environment. Separate sound effects accompany dice rolling, spinner motion, correct and incorrect responses, teleportation, robot feedback and victory. The audio setup utility locates imported clips and connects them to the relevant components. Visual feedback includes animated buttons, teleportation bubbles, reward stars and celebration effects.

### Main scripts

| Script | Responsibility |
| --- | --- |
| `BoardPlayerMovement.cs` | Board destination lookup and controlled player movement. |
| `DiceRollController.cs` | Animated dice and numerical results. |
| `AutomaticDiceCalibration.cs` | Dice face orientation calibration. |
| `SpinnerController.cs` | Operation selection and pointer animation. |
| `SpinnerFaceFix.cs` | Spinner texture orientation. |
| `IslandAdventureUI.cs` | Game state, interactive panels, randomized activities, map, rewards and restart. |
| `AdaptiveMathTutor.cs` | Progressive arithmetic and parity hints. |
| `AIHelperRobot.cs` | Robot movement, speech panel and feedback. |
| `WaterAnimation.cs` | Animated ocean texture offsets. |
| `IslandAudioSetup.cs` | Editor-side audio configuration. |
| `IslandAutomaticAudio.cs` | Runtime gameplay sound triggers. |

## Development process and challenges

The project progressed from the original educational game and concept sketches to a generated board, island environment, XR interaction station, arithmetic loop, adaptive tutor and special tile activities. Key challenges included aligning imported dice faces with their results, correcting spinner texture orientation, maintaining readable world-space UI, repositioning the interaction station after teleportation, and integrating sound effects without duplicate looping sources. The prototype uses controlled animation rather than unreliable dice physics and discrete movement to improve predictability. Final device performance, accessibility and participant feedback should be documented from actual testing, not assumed.

## Screenshots and demo

<!-- Add final gameplay screenshots to Screenshots/ and remove this comment. -->
<!-- ![Island overview](Screenshots/01-island.png) -->
<!-- ![Math challenge](Screenshots/02-math.png) -->
<!-- ![Rolly tutor](Screenshots/03-rolly.png) -->
<!-- ![Special tile](Screenshots/04-special-tile.png) -->
<!-- Add a link to the final demo video here. -->

### Overview of the map
<img width="2940" height="1912" alt="image" src="https://github.com/user-attachments/assets/f798a86c-747a-4bc3-8698-5781c63f05d0" />

### Start of map
<img width="2940" height="1912" alt="image" src="https://github.com/user-attachments/assets/e9db936e-4191-4183-b5cf-60a42255f8c3" />

### Transition screen
<img width="2828" height="1520" alt="image" src="https://github.com/user-attachments/assets/193c588a-3575-4e1b-af5b-02f23b4eed5c" />


### Finish of map
<img width="2828" height="1520" alt="image" src="https://github.com/user-attachments/assets/23ee0a55-77c8-4699-a6fc-11e23afae2af" />

### Addition and Subtraction map spots
<img width="2940" height="1912" alt="image" src="https://github.com/user-attachments/assets/6dca2854-6254-438f-8baf-041b829ad0e5" />

### Conversation map spot
<img width="2828" height="1520" alt="image" src="https://github.com/user-attachments/assets/24f7e9f9-a299-4fd9-ac82-bebd5d44b145" />




## Setup

- Unity 6000.3.22f1 LTS, Universal Render Pipeline.
- XR Interaction Toolkit 3.3.2, OpenXR, TextMesh Pro.
- Open the repository project folder through Unity Hub. Allow packages to resolve, open the main scene (`RollSpinMainRollSpinMain`), and enter Play mode with the configured XR simulator or compatible XR hardware.
- Target hardware: Meta Quest 2/3; device compatibility and performance must be verified on hardware. The educational audience is conceptual; headset testing must comply with device age and safety requirements.
- If audio files are omitted for licensing reasons, obtain authorized copies from the sources below, restore the original asset names and run Island Adventure > Setup All Audio as needed.

## Asset Credits

### Models, Artwork and Fonts

| Asset | Creator and Source | License / Notes |
| --- | --- | --- |
| Dice, `diceb_LOD1.fbx` | [Modanung – Low Poly Dice with LODs](https://opengameart.org/content/low-poly-dice-with-lods) | CC0; resized and animated for gameplay. |
| Wooden table, `tableCross` | [Kenney Furniture Kit](https://kenney.nl/assets/furniture-kit) | CC0; used as the interactive gameplay station. |
| Trees, bushes, flowers, mushrooms, rocks and nature props | [Kenney Nature Kit](https://kenney.nl/assets/nature-kit) | CC0; used to create the stylized island environment. |
| Rolly robot | [Fachrul Hasan – Kawaii & Cute Flying Robot](https://sketchfab.com/3d-models/kawaii-cute-flying-robot-e8e85bce90644fa486ac21e033c71d92) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/); converted, resized and animated for the adaptive mathematics tutoring system. |
| Spinner base, pointer, face texture and associated materials | [OpenAI ChatGPT](https://chatgpt.com/) | Custom AI-generated assets, 2026. |
| Lilita One font | [Lilita One – Google Fonts](https://fonts.google.com/specimen/Lilita+One) | SIL Open Font License; original license notice must be retained. |
| Board geometry, arrows, signs, UI, minimap, teleport effects and island geometry | Project team with ChatGPT assistance | Custom Unity geometry, graphics and C# scripts. |
| Moai / stone head statue, `statue_head` | [Kenney Nature Kit](https://kenney.nl/assets/nature-kit) | CC0; scaled and positioned as the central island landmark. |

### Materials, Textures and Images

| Surface or Image | Creator, Source and Attribution | License / Usage |
| --- | --- | --- |
| Grass texture / `Mat_Ground` | [Jonas Voland – Voxel Core Lab, Watercolor Terrain Textures](https://voxelcorelab.itch.io/watercolor-terrain-textures) | CC0 1.0 Universal; hand-painted grass texture and associated normal map used for the island terrain. |
| Stone texture / `Mat_Path` | [Jonas Voland – Voxel Core Lab, Watercolor Terrain Textures](https://voxelcorelab.itch.io/watercolor-terrain-textures) | CC0 1.0 Universal; hand-painted stone texture and associated normal map used for the regular board pathway tiles. |
| Sand shoreline texture | [Jonas Voland – Voxel Core Lab, Watercolor Terrain Textures](https://voxelcorelab.itch.io/watercolor-terrain-textures) | CC0 1.0 Universal; stylized terrain texture and associated normal map adapted for the sandy shoreline. |
| Ocean water texture | [Made Good Designs – Water Texture Generator](https://madegooddesigns.com/tools/water-texture/) | Free personal and commercial use under the provider's stated terms; used for the turquoise ocean with white ripple and caustic patterns. |
| Ocean normal map and animation | Made Good Designs water texture with project-team modifications | Integrated into a custom Unity water material with UV animation and surface detail. |
| Activity tile materials | Project team with ChatGPT assistance | Custom URP/Lit materials: `Mat_Start`, `Mat_Conversation`, `Mat_Movement`, `Mat_Math`, `Mat_Reward` and `Mat_Finish`. |
| Wooden signs and decorative borders | Project team with ChatGPT assistance | Custom Unity geometry and project-configured materials. |
| Table, vegetation, rocks and stone head materials | [Kenney Furniture Kit](https://kenney.nl/assets/furniture-kit) and [Kenney Nature Kit](https://kenney.nl/assets/nature-kit) | CC0; original model materials retained or adjusted within Unity. |
| Dice face and pip materials | [Modanung – Low Poly Dice with LODs](https://opengameart.org/content/low-poly-dice-with-lods) | CC0; associated dice model materials. |
| Robot body and face materials | [Fachrul Hasan – Kawaii & Cute Flying Robot](https://sketchfab.com/3d-models/kawaii-cute-flying-robot-e8e85bce90644fa486ac21e033c71d92) | CC BY 4.0; associated robot model materials. |
| Spinner face PNG and wood/base/pointer materials | [OpenAI ChatGPT](https://chatgpt.com/) | Custom AI-generated assets, 2026; designed for addition and subtraction gameplay. |
| Rounded UI sprites, map markers, button symbols and progress graphics | Project team with ChatGPT assistance | Procedurally created in Unity with ChatGPT-assisted scripts. |
| Teleportation bubbles, sparkles and victory confetti | Project team with ChatGPT assistance | Custom Unity visual effects and materials. |
| AI-generated island concept illustrations and board design visualizations | [OpenAI ChatGPT](https://chatgpt.com/) | AI-generated concept artwork, 2026; not actual gameplay screenshots. |
| Gameplay screenshots and demo recordings | Project team | Captured directly from the team's Unity project; underlying third-party assets retain their respective licenses. |

The grass, sand and stone textures were obtained from the same Voxel Core Lab Watercolor Terrain Textures pack. These textures were integrated into Unity materials to create a colorful, stylized and child-friendly island environment.

The ocean texture was obtained from the Made Good Designs Water Texture Generator and integrated into the project's animated ocean material.

#### Texture Source and License References

- [Voxel Core Lab – Watercolor Terrain Textures](https://voxelcorelab.itch.io/watercolor-terrain-textures)
- [Voxel Core Lab – Releasing 16 Hand-Painted Watercolor Terrain Textures, Free CC0](https://voxelcorelab.itch.io/watercolor-terrain-textures/devlog/986400/releasing-16-hand-painted-watercolor-terrain-textures-free-cc0)
- [Made Good Designs – Water Texture Generator](https://madegooddesigns.com/tools/water-texture/)
- [Creative Commons CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)

### Audio

Music and sound effects were incorporated to enhance immersion, provide immediate gameplay feedback, support the adaptive tutoring experience and create a relaxing island atmosphere.

| Asset | Creator and Source | License / Notes |
| --- | --- | --- |
| `DiceRolling` | [ElevenLabs – Dice Roll Sound Effects](https://elevenlabs.io/sound-effects/dice-roll) | Subject to applicable ElevenLabs terms; used during dice-rolling animations. Exact clip license requires confirmation. |
| `Spinnerwheel` | [tommy_mooney – Freesound Sound 386712](https://freesound.org/people/tommy_mooney/sounds/386712/) | Subject to the individual Freesound asset license; used during spinner rotation. Exact license requires confirmation. |
| `CorrectAnswer` | [Mixkit – Correct Sound Effects](https://mixkit.co/free-sound-effects/correct/) | Mixkit Sound Effects Free License; positive feedback for correct answers. |
| `WrongAnswer` | [Mixkit – Wrong Sound Effects](https://mixkit.co/free-sound-effects/wrong/) | Mixkit Sound Effects Free License; feedback following incorrect answers. |
| `Teleportation` | [Mixkit – Magic Sound Effects](https://mixkit.co/free-sound-effects/magic/) | Mixkit Sound Effects Free License; accompanies the bubble teleportation transition. |
| `Victory` | [Mixkit – Win Sound Effects](https://mixkit.co/free-sound-effects/win/) | Mixkit Sound Effects Free License; played upon successful completion of the island adventure. |
| `RobotApproach` | [Mixkit – Robot Sound Effects](https://mixkit.co/free-sound-effects/robot/) | Mixkit Sound Effects Free License; played when Rolly approaches the player. |
| `RobotHint` | [Mixkit – Robot Sound Effects](https://mixkit.co/free-sound-effects/robot/) | Mixkit Sound Effects Free License; accompanies adaptive mathematics hints. |
| `RobotSuccess` | [Mixkit – Robot Sound Effects](https://mixkit.co/free-sound-effects/robot/) | Mixkit Sound Effects Free License; provides encouraging feedback from Rolly. |
| Button click effects | [Mixkit – Click Sound Effects](https://mixkit.co/free-sound-effects/click/) | Mixkit Sound Effects Free License; intended for interactive UI feedback. Final scene usage requires confirmation. |
| `IslandAdventure` – Background music | [Sonican – Tropical Beach Music – Happy Loop, Pixabay](https://pixabay.com/es/music/isla-tropical-beach-music-happy-loop-633317/) | Reported Pixabay Content License source; used as looping background music. Exact downloaded track requires confirmation. |
| `GentleOcean` – Ocean ambience | [u_0lndlt5pdf – Ocean Waves, Pixabay](https://pixabay.com/ro/sound-effects/natura-ocean-waves-562776/) | Reported Pixabay Content License source; approximately 2 minutes and 1 second in duration. Used as ambient ocean sound surrounding the island. |

The ocean ambience was obtained from the Pixabay Ocean Waves sound effects collection:

- [Pixabay – Ocean Waves Sound Effects](https://pixabay.com/sound-effects/search/ocean%20waves/)

Mixkit links identify the original sound effect collections. Individual clip titles and identifiers should be retained where available.

All audio assets remain subject to their respective licensing conditions. Royalty-free audio does not necessarily mean copyright-free audio.

### License References

- [Creative Commons CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
- [Creative Commons Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/)
- [Kenney Asset Licensing](https://kenney.nl/support)
- [SIL Open Font License](https://openfontlicense.org/)
- [Voxel Core Lab – CC0 Texture License Announcement](https://voxelcorelab.itch.io/watercolor-terrain-textures/devlog/986400/releasing-16-hand-painted-watercolor-terrain-textures-free-cc0)
- [Made Good Designs – Water Texture Generator](https://madegooddesigns.com/tools/water-texture/)
- [Pixabay Content License](https://pixabay.com/service/license-summary/)
- [Mixkit Sound Effects Free License](https://mixkit.co/license/modal/sfxFree/)
- [Freesound Licensing Information](https://freesound.org/help/faq/)
- [ElevenLabs Creative Terms](https://elevenlabs.io/creative-terms)
- [Unity Legal Terms](https://unity.com/legal)
- [OpenAI Terms of Use](https://openai.com/policies/terms-of-use/)

Third-party assets retain their respective licenses and ownership. Attribution is provided for academic transparency and acknowledgment of the original creators.

Restricted raw audio, textures or other source assets must not be redistributed without authorization. Attribution alone does not grant redistribution rights.

## Technical References

- [Unity 6.3 Documentation](https://docs.unity3d.com/6000.3/Documentation/Manual/index.html)
- [XR Interaction Toolkit](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.3/manual/index.html) – including Starter Assets and XR Interaction Simulator.
- [Unity OpenXR](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.14/manual/index.html)
- [Universal Render Pipeline](https://docs.unity3d.com/Manual/universal-render-pipeline.html)
- [TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html)
- [Microsoft C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Visual Studio Code](https://code.visualstudio.com/)
- [GitHub](https://github.com/)
- [GitHub Desktop](https://desktop.github.com/)
- [GitHub Unity Gitignore](https://github.com/github/gitignore/blob/main/Unity.gitignore)

## AI Assistance Disclosure

OpenAI ChatGPT was used as an assistive tool throughout the design, development and documentation of Roll, Spin, Problem, Play – VR (Island Adventure).

AI assistance included:

- Concept brainstorming and visualization.
- Initial educational board-game concept illustrations.
- Custom spinner wheel model, pointer and face texture generation.
- C# scripting and debugging.
- Procedural board generation and island environment development.
- Gameplay interface and interactive UI development.
- Adventure minimap and player progress tracking.
- Model conversion and asset integration assistance.
- Adaptive mathematics hint logic for Rolly.
- Teleportation effects and victory celebration effects.
- Audio integration and asset organization.
- Project documentation and README preparation.
- Final PowerPoint presentation preparation and slide content organization.

Rolly uses programmed, rule-based adaptive responses to provide contextual mathematics hints and encouragement. It does not use a live generative AI service during gameplay.

AI-generated concept illustrations are credited to OpenAI ChatGPT (2026) and are distinguished from screenshots captured directly from the implemented Unity application.

The project team, Jatin Repalli and Danny Soza, is responsible for asset integration, Unity configuration, implementation, verification and the final project submission.

## Repository Organization

```text
Assets/
    Audio/              Background music, ambience and sound effects
    Editor/             Unity editor and setup scripts
    Fonts/              Gameplay fonts
    GeneratedBoard/     Generated board assets
    Materials/          Unity materials and surface configurations
    Models/             Dice, robot, furniture, nature and spinner models
    Prefabs/            Reusable Unity objects
    Scenes/             Unity gameplay scenes
    Scripts/            Gameplay logic and interaction scripts
    Settings/           Rendering and project asset settings
    Textures/
        Grass/          Grass textures and normal maps
        Sand/           Shoreline textures and normal maps
        Tiles/          Stone pathway textures and normal maps
        Water/          Ocean textures and normal maps
    UI/                 User interface assets
    XRI/                XR interaction assets

Packages/               Package manifest and dependency lock file
ProjectSettings/        Unity and XR project configuration
Screenshots/            Gameplay screenshots and visual documentation
README.md               Project documentation and asset attribution
.gitignore              Unity-specific generated-file exclusions
```

Unity `.meta` files must be preserved with their corresponding assets. Generated folders such as `Library`, `Temp`, `Logs` and `Obj` should not be committed to the repository.

All original third-party license notices must be preserved. This README does not constitute a blanket license for third-party assets.

## Acknowledgments

Special thanks to Hannah and Bailey from EDN 303 for proposing the original Rollspin Problem Play educational board-game concept, which served as the foundation for this immersive virtual reality adaptation.

We also acknowledge the CSC 592 Virtual Reality course team at the University of North Carolina Wilmington for their guidance and support throughout the project.

Additional thanks to Kenney, Modanung, Fachrul Hasan, Jonas Voland, Voxel Core Lab, Made Good Designs, Google Fonts, Pixabay, Mixkit, ElevenLabs, Freesound and their respective creators for providing the resources used in this educational VR experience.

OpenAI ChatGPT is acknowledged for its assistance with development, custom asset generation, debugging, documentation and presentation preparation.

**Developed by Jatin Repalli and Danny Soza**

**Group 12 – CSC 592 Virtual Reality**

**University of North Carolina Wilmington – Fall 2026**
