
# Regreso a Clase VR

## 1. Project Title and Brief Description

**Regreso a Clase VR** is an interactive virtual reality classroom experience developed for Meta Quest 3.

The player must collect five books scattered around a classroom and place them in their corresponding bookshelf locations within 90 seconds.

The experience includes object grabbing, snap-zone interactions, visual highlighting, sound effects, a countdown timer, and a progress counter. The game also features main menu, credits, victory, and defeat screens.

## 2. Technologies Used

- **Unity 6.3 LTS (6000.3.22f1):** Game engine used to develop the virtual reality environment.
- **C#:** Programming language used to implement game mechanics, interactions, and user interface management.
- **XR Interaction Toolkit 3.5.1:** Framework used for object grabbing, controller interactions, and XR ray interaction.
- **OpenXR Plugin 1.17.1:** Enables virtual reality device tracking and input management.
- **Meta OpenXR 2.5.1:** Provides Meta Quest integration through OpenXR.
- **Meta XR Simulator 81.0.0:** Used to simulate headset and controller interactions during development.
- **Unity Input System:** Handles input actions from the headset and controllers.
- **TextMeshPro:** Displays the countdown timer and book placement counter.

## 3. How to Build and Install the APK

### Requirements

- Unity 6.3 LTS with Android Build Support installed.
- Android SDK, NDK, and OpenJDK.
- Meta Quest 3 with Developer Mode enabled.
- USB cable for connecting the headset to the computer.

### Build the APK

1. Download or clone the GitHub repository.
2. Open the project using Unity Hub with Unity 6.3 LTS.
3. Go to **File > Build Profiles**.
4. Select **Android** as the target platform.
5. Verify that OpenXR and Meta Quest support are enabled in XR Plug-in Management.
6. Configure the scripting backend as **IL2CPP** and enable **ARM64**.
7. Make sure the main classroom scene is included in the build.
8. Click **Build** to generate the APK file.

### Install on Meta Quest 3

1. Enable Developer Mode on the Meta Quest 3.
2. Connect the headset to the computer using a USB cable.
3. Allow USB debugging permissions on the headset.
4. In Unity, use **Build And Run** to install and launch the application directly.

Alternatively, install the generated APK using Android Debug Bridge:

```bash
adb install -r RegresoAClase.apk
```

5. Launch the application from the headset's application library.

## 4. Known Issues and Future Improvements

### Known Issues

- Headset and controller tracking issues occurred during development and were resolved through OpenXR and XR input configuration.
- UI ray interaction initially presented detection problems with world-space buttons.
- The final version was successfully tested on Meta Quest 3.

### Future Improvements

- Improve XR ray precision and add aiming assistance for UI buttons.
- Add haptic feedback when grabbing and placing objects.
- Include additional classroom activities and interactive objects.
- Introduce different difficulty levels and customizable time limits.
- Optimize performance and expand compatibility with other VR devices.

## 5. AI Tools Used — Declaration Summary

**OpenAI ChatGPT** was used as an AI development assistant during the project.

It supported C# script development, code documentation, troubleshooting of Unity XR Interaction Toolkit and OpenXR configurations, and the preparation of technical documentation.

The generated suggestions and code were reviewed, implemented, and tested by the developer in Unity and on Meta Quest 3.
