# Settings Window Setup Guide for ProblemDisplayScreen

## Overview
This guide explains how to set up the Settings window in `ProblemDisplayScreen` so it uses the same database and records as the Settings window in `DifficultySelectionScreen`.

## Important Notes
- **Both Settings windows share the same data**: They both use the same PlayerPrefs keys (`Drill_Setting_BGM` and `Drill_Setting_SE`), so changes in one window will be reflected in the other.
- **Auto-finding is enabled**: The script will automatically find the Settings component and UI elements if they follow the naming conventions below.
- **Manual setup is optional**: If auto-finding works, you don't need to manually assign anything. Use manual setup only if auto-finding fails.

## Hierarchy Structure
Your Settings window should be structured like this under `ProblemDisplayScreen`:

```
ProblemDisplayScreen
└── SettingWindows (GameObject)
    ├── SettingBackground-01 (GameObject with UITexture)
    ├── Cancel-01 (UIButton)
    ├── Accept-01 (UIButton)
    ├── BGM-01 (UIButton)
    │   ├── ON-01 (UIButton)
    │   └── OFF-01 (UIButton)
    └── SoundEffect (UIButton)
        ├── ON-01 (UIButton)
        └── OFF-01 (UIButton)
```

## Manual Setup Instructions

### Step 1: Create Settings Component
1. In the Hierarchy, select the `ProblemDisplayScreen` GameObject (or create a new child GameObject named `SettingManager`).
2. In the Inspector, click "Add Component".
3. Search for and add the `Settings` script component.

### Step 2: Assign Settings Window GameObject
1. In the Inspector, find the `Settings Component` section.
2. Drag the `SettingWindows` GameObject from the Hierarchy into the **Settings Window** field.

### Step 3: Assign Settings Window Background
1. In the `Settings Component` section, find the **Settings Window Bg** field.
2. Drag the `SettingBackground-01` GameObject (or the GameObject with the UITexture component) into this field.

### Step 4: Assign BGM Button
1. Find the **Bgm Button** field in the Settings component.
2. Drag the `BGM-01` GameObject from the Hierarchy into this field.

### Step 5: Assign SE Button
1. Find the **Se Button** field in the Settings component.
2. Drag the `SoundEffect` GameObject from the Hierarchy into this field.

### Step 6: Assign BGM ON/OFF Buttons
1. Find the **Bgm On Button** field.
   - Drag `BGM-01/ON-01` into this field.
2. Find the **Bgm Off Button** field.
   - Drag `BGM-01/OFF-01` into this field.

### Step 7: Assign SE ON/OFF Buttons
1. Find the **Se On Button** field.
   - Drag `SoundEffect/ON-01` into this field.
2. Find the **Se Off Button** field.
   - Drag `SoundEffect/OFF-01` into this field.

### Step 8: Assign Confirm Button
1. Find the **Confirm Button** field.
2. Drag the `Accept-01` GameObject into this field.

### Step 9: Assign Cancel Button
1. Find the **Cancel Button** field.
2. Drag the `Cancel-01` GameObject into this field.

### Step 10: Verify Settings Component Assignment in ProblemDisplayScreen
1. Select the `ProblemDisplayScreen` GameObject in the Hierarchy.
2. In the Inspector, find the `Problem Display Screen (Script)` component.
3. Scroll down to the **Settings Component** section.
4. Drag the GameObject that has the `Settings` component (from Step 1) into the **Settings Component** field.

## Verification Checklist
- [ ] Settings component is added to a GameObject (either `ProblemDisplayScreen` or `SettingManager` child)
- [ ] Settings Window field is assigned (SettingWindows GameObject)
- [ ] Settings Window Bg field is assigned (SettingBackground-01 UITexture)
- [ ] Bgm Button field is assigned (BGM-01 UIButton)
- [ ] Se Button field is assigned (SoundEffect UIButton)
- [ ] Bgm On Button field is assigned (BGM-01/ON-01 UIButton)
- [ ] Bgm Off Button field is assigned (BGM-01/OFF-01 UIButton)
- [ ] Se On Button field is assigned (SoundEffect/ON-01 UIButton)
- [ ] Se Off Button field is assigned (SoundEffect/OFF-01 UIButton)
- [ ] Confirm Button field is assigned (Accept-01 UIButton)
- [ ] Cancel Button field is assigned (Cancel-01 UIButton)
- [ ] ProblemDisplayScreen's Settings Component field is assigned (the GameObject with Settings script)

## Testing
1. Enter GamePlayButton mode in ProblemDisplayScreen.
2. Press '+' to open the Menu.
3. Select "Settings" and press 'A'.
4. The Settings window should open.
5. Test BGM and SE toggles with LEFT/RIGHT keys.
6. Test navigation with UP/DOWN keys.
7. Press 'A' to confirm or 'B' to cancel.
8. Verify that changes are saved and persist (check DifficultySelectionScreen's Settings window to confirm they share the same data).

## Troubleshooting

### Settings window doesn't open
- Check that the Settings component is assigned in ProblemDisplayScreen's Inspector.
- Check that the Settings Window GameObject is assigned in the Settings component.
- Check the Console for error messages.

### Buttons don't respond
- Verify all button fields are assigned in the Settings component.
- Check that each button has a UIButton component.
- Check that each button has a UITexture component (for sprite changes).

### Settings don't persist
- Both windows use the same PlayerPrefs keys, so they should share data automatically.
- Check the Console for any save errors.
- Verify PlayerPrefs keys: `Drill_Setting_BGM` and `Drill_Setting_SE`.

### Auto-finding doesn't work
- Ensure GameObject names match exactly (case-sensitive):
  - `SettingWindows` (not `SettingWindow` or `SettingsWindow`)
  - `BGM-01` (not `BGM` or `bgm-01`)
  - `SoundEffect` (not `SE` or `Sound`)
  - `ON-01` and `OFF-01` (not `On` or `Off`)
- Use manual assignment if names don't match.

## Notes
- The Settings component uses the same PlayerPrefs keys as DifficultySelectionScreen, so both windows share the same data automatically.
- The Settings window will automatically activate its parent hierarchy when opened, so it works even if DifficultySelectionScreen is inactive.
- All button textures are loaded from `IgodrillAssets/css/img/M-2/` folder.

