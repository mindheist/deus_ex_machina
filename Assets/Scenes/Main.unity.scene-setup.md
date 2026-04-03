## Main Scene Setup (Unity Editor)

Create a scene named `Main` under `Assets/Scenes` and configure:

### 1) World root
- Empty GameObject: `GameRoot`
  - Add component: `GameBootstrap`
  - Add component: `GameController`
  - Add component: `HUDController`
  - Assign `HUDController` references in Inspector:
    - `chapterText` (TMP Text)
    - `cpuText` (TMP Text)
    - `healthText` (TMP Text)
    - `objectiveText` (TMP Text)
    - `resultText` (TMP Text)

### 2) Player
- 2D Object > Sprite > Square
  - Name: `Player`
  - Position: (0, 0, 0)
  - Scale: (0.75, 0.75, 1)
  - Add `Rigidbody2D`:
    - Body Type: Dynamic
    - Gravity Scale: 0
    - Freeze Rotation Z: enabled
  - Add `CircleCollider2D`
  - Add component: `PlayerController`
  - Add component: `Tag` = `Player`

### 3) Resource orb prefab source
- 2D Object > Sprite > Circle
  - Name: `OrbTemplate`
  - Scale: (0.45, 0.45, 1)
  - Add `CircleCollider2D`:
    - Is Trigger: enabled
  - Add component: `ResourceOrb`
  - Disable object in hierarchy (acts as prefab template reference)

### 4) Camera
- Main Camera position: (0, 0, -10)
- Orthographic size: 6

### 5) UI Canvas
- Create Canvas (Screen Space Overlay)
- Add `TitlePrompt` component to an empty child named `TitlePrompt`
- Add TMP text elements for chapter/cpu/health/objective/result and wire into `HUDController`

### 6) Wire GameController
- On `GameRoot`, set:
  - `player` -> `PlayerController` component on Player
  - `orbPrefab` -> drag `OrbTemplate`
  - `spawnRadius`: 5
  - `orbsPerChapter`: 4 (or your preferred value)
  - `targetCpuPerChapter`: 100
  - `maxChapters`: 3

### 7) Build settings
- Add `Main` scene to File > Build Settings.
