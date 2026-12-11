# CSC 592 – Final VR Assignment

## Roll, Spin, Problem, Play – VR: Island Adventure

**University of North Carolina Wilmington | Fall 2026 | Group 12**

**Team:** Jatin Repalli and Danny Soza

## Overview and rationale

Island Adventure adapts the educational board game Roll, Spin, Problem, Play, originally proposed by Hannah and Bailey in EDN 303, into an immersive single-player VR experience. The learning objective is to reinforce addition, subtraction, and odd/even classification through interactive play. A colorful island, a giant board, immediate feedback, and a friendly robot tutor encourage exploration and repeated practice.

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

## Asset credits

### Models, artwork and fonts

| Asset | Creator and source | License / notes |
| --- | --- | --- |
| Dice, `diceb_LOD1.fbx` | [Modanung – Low poly dice (with LODs)](https://opengameart.org/content/low-poly-dice-with-lods) | CC0; resized and animated |
| Wooden table, `tableCross` | [Kenney Furniture Kit](https://kenney.nl/assets/furniture-kit) | CC0 |
| Trees, bushes, flowers, mushrooms, rocks and nature props | [Kenney Nature Kit](https://kenney.nl/assets/nature-kit) | CC0 |
| Rolly robot | [Fachrul Hasan – Kawaii & Cute Flying Robot](https://sketchfab.com/3d-models/kawaii-cute-flying-robot-e8e85bce90644fa486ac21e033c71d92) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/); converted, resized and animated for the project |
| Spinner base, pointer, face texture and associated materials | [OpenAI ChatGPT](https://chatgpt.com/) | AI-generated custom assets, 2026 |
| Lilita One font | [Lilita One – Google Fonts](https://fonts.google.com/specimen/Lilita+One) | SIL Open Font License; retain original license notice |
| Board geometry, arrows, signs, UI, minimap, teleport effects and island geometry | Project team with ChatGPT assistance | Custom Unity geometry and scripts |
| Moai / stone head statue | [Kenney Nature Kit](https://kenney.nl/assets/nature-kit) | CC0; scaled and positioned as the central island landmark |

### Materials, textures and images

| Surface or image | Implementation and attribution |
| --- | --- |
| Grass / `Mat_Ground` | Textured green island surface; original imported image creator not established from available records. |
| Stone / `Mat_Path` | Cream stone-textured board path; original imported image creator not established. |
| Sand shoreline | Custom Unity shoreline geometry and sand-colored surface; any external texture map requires its original credit. |
| Ocean | Turquoise surface with white ripple/caustic texture and custom UV animation; original ripple image creator not established. |
| Activity materials | Project-configured URP/Lit colors: `Mat_Start`, `Mat_Conversation`, `Mat_Movement`, `Mat_Math`, `Mat_Reward`, `Mat_Finish`. |
| Wooden signs and decorative borders | Custom Unity geometry and project-configured materials; any imported wood image requires separate attribution. |
| Table, vegetation, rocks and stone head materials | Kenney asset packs credited above; original model materials retained or adjusted in Unity. |
| Dice face and pip materials | Modanung dice model credited above. |
| Robot body and face materials | Fachrul Hasan model credited above. |
| Spinner face PNG and wood/base/pointer materials | Custom AI-generated assets by OpenAI ChatGPT (2026). |
| Rounded UI sprites, map markers, button symbols and progress graphics | Procedurally created in Unity with ChatGPT-assisted scripts. |
| AI-generated island concept illustrations and board design visualizations | OpenAI ChatGPT (2026); concept art, not actual gameplay screenshots. |
| Gameplay screenshots and demo recordings | Captured from the team's Unity project; underlying third-party assets retain their respective credits. |

The original texture files and download receipts are not available in the supplied project records. No unverified creator or license is assigned to these images. Check the original filenames and source archives before redistributing them.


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


### Audio

| Asset | Source | License / notes |
| --- | --- | --- |
| DiceRolling | [ElevenLabs Dice Roll](https://elevenlabs.io/sound-effects/dice-roll) | Verify exact clip and applicable terms |
| Spinnerwheel | [tommy_mooney – Freesound sound 386712](https://freesound.org/people/tommy_mooney/sounds/386712/) | Verify exact license |
| CorrectAnswer | [Mixkit Correct](https://mixkit.co/free-sound-effects/correct/) | Mixkit Sound Effects Free License; exact clip title pending |
| WrongAnswer | [Mixkit Wrong](https://mixkit.co/free-sound-effects/wrong/) | Same |
| Teleportation | [Mixkit Magic](https://mixkit.co/free-sound-effects/magic/) | Same |
| Victory | [Mixkit Win](https://mixkit.co/free-sound-effects/win/) | Same |
| RobotApproach, RobotHint, RobotSuccess | [Mixkit Robot](https://mixkit.co/free-sound-effects/robot/) | Same |
| Button clicks | [Mixkit Click](https://mixkit.co/free-sound-effects/click/) | Same; confirm final scene usage |
| IslandAdventure background music | Original track source not established | Verify license |
| GentleOcean ambience | Original clip source not established | Verify license |

License references: [Mixkit sound effects](https://mixkit.co/license/modal/sfxFree/), [ElevenLabs creative terms](https://elevenlabs.io/creative-terms), [CC0](https://creativecommons.org/publicdomain/zero/1.0/). Third-party assets retain their respective licenses. Do not redistribute restricted raw audio or other source assets without authorization. Attribution does not grant redistribution rights.

## Technical references

- [Unity 6.3 documentation](https://docs.unity3d.com/6000.3/Documentation/Manual/index.html)
- [XR Interaction Toolkit](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.3/manual/index.html) (including Starter Assets and XR Interaction Simulator)
- [Unity OpenXR](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.14/manual/index.html)
- [Universal Render Pipeline](https://docs.unity3d.com/Manual/universal-render-pipeline.html)
- [TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html)
- [Microsoft C# documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Visual Studio Code](https://code.visualstudio.com/)
- [GitHub Unity gitignore](https://github.com/github/gitignore/blob/main/Unity.gitignore)

## AI assistance disclosure

OpenAI ChatGPT was used to assist with concept visualization, custom spinner model and texture generation, C# scripting, procedural board and UI development, debugging, model conversion, adaptive hint logic and documentation. Rolly uses scripted adaptive responses, not a live generative AI service. The team is responsible for integration, verification and the final submission. AI-generated concept images, if included in the repository or presentation, are credited to OpenAI ChatGPT (2026) and are not screenshots of the implemented application.

## Repository organization

```text
Assets/           Unity scenes, scripts, models, materials, textures and audio
Packages/         Package manifest and dependency lock file
ProjectSettings/  Unity and XR project configuration
Screenshots/      Gameplay screenshots (add before submission)
README.md         Project documentation and asset attribution
.gitignore        Unity-specific generated-file exclusions
```

Keep Unity `.meta` files with their assets. Do not commit generated Library, Temp, Logs or Obj folders. Preserve third-party license notices. This README is not a blanket license for third-party assets.

## Acknowledgments

Thank you to Hannah and Bailey for the original educational game concept, the CSC 592 course team, and the creators of the third-party assets listed above.
