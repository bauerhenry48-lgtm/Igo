# SplashPanel Setup Guide

This guide explains how to set up the new SplashPanel in MainScene.

## Overview

The SplashPanel is a new panel that displays a splash screen with a title logo animation when the game starts. It automatically transitions to the TitlePanel when:
- **A button** is pressed (after minimum display time)
- **Mouse is clicked** anywhere on the screen (after minimum display time)

## Files Created/Modified

### Created Files:
1. `Assets/Baduk_Main/Scripts/UI/PanelManager/SplashPanelManager.cs` - Main splash panel script

### Modified Files:
1. `Assets/Baduk_Main/Scripts/UI/CGSShogiWndMgr.cs` - Added WND_SPLASH enum and panel management
2. `Assets/Baduk_Drill/Scripts/DifficultySelectionScreen.cs` - Updated comment (no functional change)

## Unity Editor Setup Steps

### Step 1: Create SplashPanel GameObject

1. Open **MainScene** in Unity Editor
2. In the Hierarchy, navigate to: `UI Root` → `Camera`
3. Right-click on `Camera` and select **Create Empty**
4. Rename the new GameObject to **`SplashPanel`**
5. Ensure `SplashPanel` is at the same level as `TitlePanel` and `OptionPanel` (both children of `Camera`)

### Step 2: Add SplashPanelManager Component

1. Select `SplashPanel` GameObject
2. In the Inspector, click **Add Component**
3. Search for and add **`SplashPanelManager`** script
4. The component should appear in the Inspector

### Step 3: Create Logo GameObject with Animation

1. Under `SplashPanel`, create a new GameObject (right-click `SplashPanel` → Create Empty)
2. Rename it to **`SplashLogo`** (or similar)
3. Add an **Animator** component to `SplashLogo`:
   - Select `SplashLogo`
   - Add Component → **Animator**
4. Create or assign an Animator Controller:
   - In the Animator component, assign an Animator Controller
   - You can reuse the same controller used by `TitlePanel`'s logo (`B1_titleLogo_1`)
   - The animation should include:
     - **`B_1_FadeIn_01`** - Fade-in animation (same as TitlePanel logo)
     - **`FadeOut_01`** - Fade-out animation

### Step 4: Setup Logo Visual (UITexture or Sprite)

You need to add a visual component to display the logo:

**Option A: Using UITexture (NGUI)**
1. Select `SplashLogo` GameObject
2. Add Component → **UITexture**
3. Assign your logo texture to the **Main Texture** field
4. Set **Width** and **Height** to match your logo size
5. Set **Pivot** to **Center**

**Option B: Using UISprite (NGUI)**
1. Select `SplashLogo` GameObject
2. Add Component → **UISprite**
3. Assign your sprite/atlas to the **Atlas** field
4. Select the appropriate **Sprite Name**
5. Set **Pivot** to **Center**

### Step 5: Create Background (Optional)

1. Under `SplashPanel`, create another GameObject
2. Rename it to **`BackgroundImage`** (or similar)
3. Add **UITexture** or **UISprite** component
4. Add **Animator** component
5. Assign the same Animator Controller with `FadeIn_01` and `FadeOut_01` animations
6. Set it to fill the screen (full width/height)

### Step 6: Configure SplashPanelManager

1. Select `SplashPanel` GameObject
2. In the Inspector, find the **SplashPanelManager** component
3. Assign the following fields:
   - **UIManager**: Drag the `UIManagers` GameObject (from `UI Root`) here
   - **Splash Logo**: Drag the `SplashLogo` GameObject here
   - **Background Image**: (Optional) Drag the `BackgroundImage` GameObject here

### Step 7: Configure CGSShogiWndMgr

1. In the Hierarchy, find **`UIManagers`** GameObject (under `UI Root`)
2. Select it and find the **CGSShogiWndMgr** component in the Inspector
3. In the **Splash Panel** field, drag the `SplashPanel` GameObject here

### Step 8: Set Initial Panel State

1. In the Hierarchy, ensure all panels are **disabled** initially:
   - `SplashPanel` - **Enabled** (will be shown first)
   - `TitlePanel` - **Disabled**
   - `OptionPanel` - **Disabled**
   - Other panels - **Disabled**

The `CGSShogiWndMgr` script will automatically show the SplashPanel on scene start.

## Animation Setup

### Required Animations

The SplashPanel uses the same animation system as TitlePanel:

1. **Fade-In Animation** (`B_1_FadeIn_01`):
   - Animates logo from alpha 0 to alpha 1
   - Typically 0.5-1.0 seconds duration
   - Can reuse the same animation used by TitlePanel logo

2. **Fade-Out Animation** (`FadeOut_01`):
   - Animates logo from alpha 1 to alpha 0
   - Typically 0.3 seconds duration
   - Used when transitioning to TitlePanel

### Creating Animations

If you need to create new animations:

1. Select the GameObject with the Animator
2. Open **Window** → **Animation** → **Animation**
3. Click **Create** to create a new animation clip
4. Name it `B_1_FadeIn_01` or `FadeOut_01`
5. Add keyframes for alpha/color changes
6. Set the animation to play automatically on state entry

## Testing

### Test Scenarios

1. **Normal Start**:
   - Play the scene
   - SplashPanel should appear with fade-in animation
   - Wait 1 second (minimum display time)
   - Press **A button** or **click mouse** → Should transition to TitlePanel

2. **Skip Test**:
   - Play the scene
   - Try pressing A or clicking before 1 second → Should not proceed
   - After 1 second, pressing A or clicking → Should proceed

3. **From Drill Scene**:
   - Load from Drill scene
   - Should skip SplashPanel and go directly to TitlePanel

## Code Features

### SplashPanelManager Features:

- **Fade-in animation** for logo on start
- **Minimum display time** (1 second) before allowing proceed
- **A button** support (via KeyEventHandler)
- **Mouse click** support (full-screen clickable area)
- **Automatic transition** to TitlePanel after fade-out
- **Screen touch management** (enables/disables during transitions)

### Integration Points:

- Registered in `CGSShogiWndMgr` as `WND_SPLASH`
- Automatically shown on scene start
- Can be skipped when loading from other scenes
- Follows same pattern as other panels (TitlePanel, OptionPanel, etc.)

## Troubleshooting

### SplashPanel doesn't appear:
- Check that `SplashPanel` GameObject is enabled
- Verify `CGSShogiWndMgr` has `SplashPanel` assigned
- Check console for errors

### Logo doesn't fade in:
- Verify `SplashLogo` has an Animator component
- Check that Animator Controller has `B_1_FadeIn_01` animation
- Ensure animation is set to play on state entry

### Can't proceed with A button or mouse:
- Check that `UIManager` is assigned in SplashPanelManager
- Verify controller mode is initialized (check console)
- Ensure minimum display time (1 second) has passed

### Transition doesn't work:
- Verify `UIManager` reference is correct
- Check that TitlePanel exists and is properly configured
- Check console for errors during transition

## Notes

- The SplashPanel uses the same animation system as TitlePanel for consistency
- Full-screen click detection uses a BoxCollider that covers the entire UI Root area
- The panel automatically handles screen touch enable/disable during transitions
- Minimum display time prevents accidental skips during loading

