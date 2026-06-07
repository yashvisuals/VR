# 🦕 Extinct Animal Zoo — Unity VR Experience

A fully immersive VR zoo where players explore 4 extinct animal habitats, interact with animals, grab fossils, and read facts — built for Meta Quest 2/3 or PC VR (SteamVR / OpenXR).

---

## 🛠️ Requirements

| Tool | Version |
|------|---------|
| Unity | 2022.3 LTS (URP) |
| XR Interaction Toolkit | 2.5.2+ |
| OpenXR Plugin | 1.9.1+ |
| TextMeshPro | 3.0.6+ |
| Target Headset | Meta Quest 2/3 or PC VR |

---

## 📦 Step 1 — Create the Unity Project

1. Open **Unity Hub** → New Project
2. Select **3D (URP)** template
3. Name it `ExtinctAnimalZoo`
4. Copy all files from this folder into the new project's root

---

## 📥 Step 2 — Install Packages

Open **Window > Package Manager** and install:

```
com.unity.xr.interaction.toolkit    2.5.2
com.unity.xr.management             4.4.0
com.unity.xr.openxr                 1.9.1
com.unity.xr.oculus                 4.1.2   (for Quest)
com.unity.textmeshpro               3.0.6
com.unity.inputsystem               1.7.0
```

Or paste the `Packages/manifest.json` from this repo — Unity will resolve automatically.

---

## ⚙️ Step 3 — XR Plugin Configuration

1. **Edit > Project Settings > XR Plug-in Management**
   - PC: enable **OpenXR**
   - Android (Quest): enable **Oculus** + **OpenXR**
2. Under **OpenXR** settings add **Interaction Profiles**:
   - Oculus Touch Controller Profile
   - HTC Vive Controller Profile

---

## 🗂️ Step 4 — Import 3D Models

Download free models from:

| Animal | Source | Search Term |
|--------|--------|-------------|
| T-Rex | https://sketchfab.com/features/free-3d-models | "Tyrannosaurus Rex" |
| Woolly Mammoth | https://sketchfab.com/features/free-3d-models | "Woolly Mammoth" |
| Dodo Bird | https://assetstore.unity.com | "Dodo bird free" |
| Saber-Tooth Tiger | https://www.turbosquid.com/Search/3D-Models/free | "Saber tooth tiger" |

- Export/import as **FBX** or **glTF**
- Place in `Assets/Models/<AnimalName>/`
- Set **Rig** type to **Humanoid** or **Generic** (Generic preferred for animals)
- Assign animations in the **Animations** tab of the model importer

---

## 🏗️ Step 5 — Auto-Setup the Scene

1. Open a new scene: `Assets/Scenes/ExtinctZoo.unity`
2. Run **ExtinctZoo > Setup Scene** from the Unity menu bar
   - This creates: XR Origin, ZoneManager, FadeCanvas, 5 Teleport Anchors, EventSystem
3. Assign the **FadeCanvas** CanvasGroup to `ZoneManager > ZoneTeleport > fadeCanvas`

---

## 🦖 Step 6 — Place Animals

For each animal:

1. Drag the model prefab into the scene at its zone anchor position
2. Add components:
   - `AnimalInteraction` (auto-adds `XRSimpleInteractable`)
   - `ProximityReaction` (assign the head bone)
3. Fill in Inspector fields:
   - `animalName`, `animalFact`, `secondFact`
   - `roarSound` AudioClip
   - `animalAnimator` reference
4. Create a **World Space Canvas** child → assign to `infoCanvas`
   - Add `TextMeshProUGUI` for name + facts → assign references

---

## 🗺️ Step 7 — Zone Layout

```
                    [Dodo - Tropical Island]
                           (0, 0, 30)
                              |
[Mammoth - Tundra]   [HUB]   [T-Rex - Jungle]
    (-30, 0, 0)    (0,0,0)      (30, 0, 0)
                              |
                  [Saber-Tooth - Savanna]
                           (0, 0, -30)
```

Each zone has:
- **Terrain** with Teleportation Area component
- **TeleportationAnchor** (created by Setup Scene)
- **Fence/barrier** GameObjects with Colliders
- **Zone lighting** (directional + point lights)
- **Ambient AudioSource** (assign clip to ZoneManager zone entry)

---

## 🎮 Controls

| Action | Input |
|--------|-------|
| Teleport | Left thumbstick push → aim arc → release |
| Interact / Click animal | Right trigger while pointing |
| Grab fossil | Right grip button |
| Toggle info board | Right trigger while pointing at board |

---

## 📝 Script Reference

| Script | Purpose | Attach To |
|--------|---------|-----------|
| `AnimalInteraction.cs` | Click to play sound + show fact; proximity head-look | Animal root |
| `InfoBoard.cs` | Standalone clickable info board | Board Canvas |
| `ZoneTeleport.cs` | Zone management + fade teleport | ZoneManager |
| `ZoneMapBoard.cs` | Hub map with 4 zone buttons | Hub Canvas |
| `FossilGrabInteractable.cs` | Grab + inspect fossil prop | Fossil GameObject |
| `ProximityReaction.cs` | Head-look at player | Animal root |
| `VRUIPointer.cs` | Ensures World Space Canvas gets ray events | World Canvas |
| `AnimalData.cs` | ScriptableObject for animal data | Asset only |
| `SceneSetupHelper.cs` | Editor menu tool to auto-build scene | Editor only |

---

## ✅ Final Checklist

- [ ] 4 animals imported with idle animation
- [ ] Teleportation working between all 4 zones + hub
- [ ] Each animal has info board with name + 2 facts
- [ ] Audio plays on interaction
- [ ] Colliders on all terrain, fences, and animals
- [ ] Frame rate stable at 72 fps on target headset
- [ ] Lighting baked (Window > Rendering > Lighting > Generate)
- [ ] XR Device Simulator works in Play Mode (no headset needed for testing)
- [ ] Android Build Support installed for Quest builds

---

## 📁 Folder Structure

```
Assets/
├── Models/
│   ├── TRex/
│   ├── Mammoth/
│   ├── Dodo/
│   └── SaberTooth/
├── Animations/
├── Audio/
├── Materials/
├── Prefabs/
├── Resources/
├── Scenes/
│   └── ExtinctZoo.unity
└── Scripts/
    ├── AnimalInteraction.cs
    ├── AnimalData.cs
    ├── InfoBoard.cs
    ├── ZoneTeleport.cs
    ├── ZoneMapBoard.cs
    ├── FossilGrabInteractable.cs
    ├── ProximityReaction.cs
    ├── VRUIPointer.cs
    └── SceneSetupHelper.cs  (Editor only)
```

---

## 🚀 Building for Meta Quest

1. **File > Build Settings** → switch to **Android**
2. Set **Texture Compression** to **ASTC**
3. **Player Settings**:
   - Minimum API Level: Android 10 (API 29)
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64
4. Enable **Quest Link** or use **ADB** to sideload the APK
