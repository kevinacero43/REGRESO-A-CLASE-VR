# Regreso a Clase

**Regreso a Clase** is an interactive virtual reality (VR) classroom experience developed in Unity for **Meta Quest 3**. The player explores a classroom, interacts with objects, and completes a timed activity by returning five books to their designated bookshelf locations.

The experience includes XR object grabbing, visual feedback, snap-zone placement animations, sound effects, a countdown timer, a progress counter, and menus for starting, restarting, viewing credits, and displaying victory or defeat.

## Technologies Used

| Technology | Purpose |
| --- | --- |
| **Unity 6.3 LTS (6000.3.22f1)** | Development engine and Android build pipeline. |
| **C#** | Gameplay logic, UI management, object interactions, and snap-zone behavior. |
| **XR Interaction Toolkit** | XR grab interactions, interactors, and interaction events. |
| **OpenXR Plugin** | XR runtime integration and headset/controller tracking. |
| **Unity Input System** | Input actions for the headset, controllers, and UI. |
| **Meta Quest SDK / Meta XR integration** | Meta Quest support through OpenXR; Meta XR Simulator was used during development. Check `Packages/manifest.json` to identify any separately installed Meta SDK packages and their exact versions. |
| **TextMeshPro** | Timer and book-counter text. |
| **Android SDK / NDK / OpenJDK** | Tools required to compile and deploy the APK. |

### Main Features

- Pick up and release interactive classroom objects, including an eraser and books.
- Highlight each book's destination while it is held.
- Place books into matching bookshelf snap zones with smooth animation and sound.
- Complete the five-book activity within a **90-second** time limit.
- Display remaining time and placement progress.
- Show victory or defeat panels and allow the experience to restart.
- Use world-space UI menus in VR.

## How to Build and Install the APK

### Requirements

- Unity Hub and **Unity 6.3 LTS** with **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** installed.
- A Meta Quest 3 headset with **Developer Mode** enabled.
- A compatible USB data cable and Android Debug Bridge (`adb`), or a supported Quest deployment tool.

### Build in Unity

1. Clone or download this repository and open its project folder in Unity Hub.
2. Use the Unity Editor version shown in `ProjectSettings/ProjectVersion.txt`.
3. Allow Unity to import the project's packages. Review package versions in `Packages/manifest.json`.
4. Open **File > Build Profiles**, select or create an **Android** profile, and activate it.
5. In **Project Settings > XR Plug-in Management > Android**, make sure **OpenXR** and the Meta Quest features required by the project are enabled.
6. In Android Player Settings, verify **IL2CPP** and **ARM64**. Ensure the **Input System** is enabled.
7. Include the main classroom scene in the build scene list and verify it is enabled.
8. Configure an APK build rather than an Android App Bundle (`.aab`). If applicable, disable **Build App Bundle (Google Play)**.
9. Select **Build**, choose an output location, and generate the `.apk` file.

### Install on Meta Quest 3

1. Enable **Developer Mode** for the headset through the Meta developer setup.
2. Connect the headset to the computer using a USB data cable and approve the USB debugging request inside the headset.
3. Check that ADB detects the device:

   ```bash
   adb devices
   ```

4. Install the generated application:

   ```bash
   adb install -r "path/to/RegresoAClase.apk"
   ```

5. Launch the application from the headset's application library (the **Unknown Sources** section or equivalent, depending on the headset interface).

**Alternative:** When Unity recognizes the headset as an Android device, use **Build And Run** in the Android build profile to deploy directly.

## Known Issues and Future Improvements

### Known Issues / Development Notes

- **No current blocking issue has been reported** in the Meta Quest 3 build tested by the developer.
- During development, headset/controller tracking and UI ray interaction required troubleshooting. These behaviors should be regression-tested whenever OpenXR, XR Interaction Toolkit, or input mappings are changed.
- Running more than one XR simulation/input source simultaneously can complicate testing. Use the intended runtime and confirm which input devices are active.
- The experience is targeted at Meta Quest 3; compatibility and performance on other devices have not been verified.

### Future Improvements

- Add optional aim assistance and larger interaction targets for more accessible UI selection.
- Improve interaction feedback with controller haptics and additional visual/audio cues.
- Expand the activity with more classroom challenges and adjustable difficulty levels.
- Perform additional performance and usability testing across Quest devices.

## AI Tools Used — Declaration Summary

**OpenAI ChatGPT** was used as a development assistant to help explain XR concepts, troubleshoot Unity/OpenXR behavior, draft and document C# scripts, and prepare technical documentation.

The project developer integrated, configured, tested, and validated the final experience in Unity and on Meta Quest 3. AI-assisted suggestions were reviewed and adapted during development. This declaration covers the AI assistance documented for this project; any other AI tools used should be added here before submission.

## Project Structure

The Unity project should include these version-controlled directories:

```text
Assets/             Scenes, scripts, prefabs, models, textures, and other assets
Packages/           Unity package manifest and package lock
ProjectSettings/     Unity project settings
README.md           Technical documentation
.gitignore          Git exclusions for generated and local files
```

Unity-generated folders such as `Library/`, `Temp/`, `Logs/`, and `UserSettings/` are intentionally excluded. Keep Unity `.meta` files in version control so asset references remain valid.

## Documentation and References

- [Unity Manual — Build Profiles](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-settings/create-build-profile)
- [Meta — Android Debug Bridge](https://developers.meta.com/vr/documentation/unity/ts-adb/)
- [GitHub — Adding an existing local project](https://docs.github.com/en/migrations/importing-source-code/using-the-command-line-to-import-source-code/adding-locally-hosted-code-to-github)
