# Club Feature Integration Guide

This guide provides step-by-step instructions for integrating the Club feature into your project.

## Overview

The Club feature (originally named "Dojo" in the source project) needs to be integrated at the same level as TitlePanel, accessible when pressing the second button (B1_menugame2_01 / IDC_BTN_GAME2) in the TitlePanel.

## Step-by-Step Integration

### Step 1: Code Changes (Already Done ✅)

The following code changes have been completed:

1. **Added WND_CLUB to WND_LIST enum** in `CGSShogiWndMgr.cs`
2. **Added clubPanel reference** to `CGSShogiWndMgr.cs`
3. **Added WND_CLUB handling** in `ShowNextWindow()` and `HideAllPanels()` methods
4. **Updated TitlePanelManager** to navigate to Club when IDC_BTN_GAME2 is pressed
5. **Created ClubPanelManager** adapter class to bridge DojoSettingWnd with current project

### Step 2: Fix Club Script Dependencies

The Club scripts reference `ShogiWndMgr` which doesn't exist in this project. You need to:

#### 2.1 Create ShogiWndMgr Adapter

Create a file `Assets/Baduk_Main/Scripts/Club/ShogiWndMgrAdapter.cs`:

```csharp
using UnityEngine;
using IgoGame;

public class ShogiWndMgr
{
    public static ShogiWndMgr Instance { get; private set; }
    
    private CGSShogiWndMgr windowManager;
    
    public ShogiWndMgr()
    {
        Instance = this;
        windowManager = GameObject.FindObjectOfType<CGSShogiWndMgr>();
        if (windowManager == null)
        {
            Debug.LogError("ShogiWndMgrAdapter: CGSShogiWndMgr not found!");
        }
    }
    
    public void SwitchWindow(int nTaskID, int nWnd)
    {
        if (windowManager == null)
        {
            Debug.LogError("ShogiWndMgrAdapter: windowManager is null!");
            return;
        }
        
        WND_LIST nextWnd = (WND_LIST)nWnd;
        WND_LIST prevWnd = WND_LIST.WND_NONE; // You may need to track this
        
        windowManager.SwitchWindow(prevWnd, nextWnd, false);
    }
}

public enum APP_WND_ID
{
    APP_WND_MAINMENU = (int)WND_LIST.WND_TITLE,
    APP_WND_GAME = (int)WND_LIST.WND_GAME,
    APP_WND_CLUB = (int)WND_LIST.WND_CLUB
}
```

#### 2.2 Fix ClubSettingWnd.cs

Update the `MyDestroy` method in `ClubSettingWnd.cs` to use the adapter:

```csharp
// Around line 261, change:
ShogiWndMgr.Instance.SwitchWindow(nTaskID, nWnd);

// To:
if (ShogiWndMgr.Instance == null)
{
    new ShogiWndMgr(); // Initialize if needed
}
ShogiWndMgr.Instance.SwitchWindow(nTaskID, nWnd);
```

### Step 3: Unity Scene Setup

#### 3.1 Create Club Panel GameObject

1. In Unity Editor, open the MainScene
2. Find the Camera GameObject (or the parent of TitlePanel)
3. Create a new GameObject named "ClubPanel" as a child of the same parent as TitlePanel
4. Set the ClubPanel's position, rotation, and scale to match TitlePanel's structure

#### 3.2 Add Components to ClubPanel

1. Select ClubPanel GameObject
2. Add Component: `UIPanel` (NGUI)
3. Add Component: `ClubPanelManager` (the adapter we created)
4. Add Component: `DojoSettingWnd` (from Club scripts)

#### 3.3 Configure ClubPanelManager

In the Inspector for ClubPanel:
- **UIManager**: Drag the GameObject that has `CGSShogiWndMgr` component
- **clubWindow**: This should auto-reference the `DojoSettingWnd` component on the same GameObject

#### 3.4 Configure DojoSettingWnd

The DojoSettingWnd component needs these references (assign in Inspector):
- `dojoMenuTab`: GameObject reference
- `dojoCharTab`: GameObject reference  
- `dojoRuleTab`: GameObject reference
- `m_btnFormat`: GameObject reference
- `m_btnStart`: GameObject reference
- `m_btnSelect`: GameObject reference
- `m_btnB`: GameObject reference
- `focusInfoObj`: GameObject reference
- `dispTitles[]`: Array of GameObjects
- `dispTitle_1`: GameObject reference
- `focusInfoRoot`: GameObject reference
- `fadeBlack`: GameObject reference

#### 3.5 Register ClubPanel in CGSShogiWndMgr

1. Find the GameObject with `CGSShogiWndMgr` component
2. In Inspector, find the "Club Panel" field
3. Drag the ClubPanel GameObject into this field

### Step 4: Fix Namespace and Class Name Issues

The Club scripts use "Dojo" naming. You have two options:

#### Option A: Keep Dojo Naming (Easier)
- Leave class names as-is (DojoSettingWnd, DojoMenuTab, etc.)
- Just use them as "Club" in your UI

#### Option B: Rename to Club (More Work)
- Rename all classes: `DojoSettingWnd` → `ClubSettingWnd`
- Update all references throughout the codebase
- Update GameObject names and prefabs

**Recommendation**: Use Option A for now, rename later if needed.

### Step 5: Fix Missing Dependencies

Check for these dependencies that Club scripts need:

1. **AnimationSolver**: Should exist in the project
   - If missing, you'll need to add it or create a stub

2. **Global class**: Club scripts reference `Global.g_userInfo`, `Global.g_playRule`, etc.
   - Check if your project has a `Global` class or if it's named differently (e.g., `Globals`)
   - Update references accordingly

3. **Game.GameEngine**: Club scripts reference `Game.GameEngine`
   - Check if this exists or needs to be mapped to your engine interface

4. **SoundManager**: Club scripts use `SoundManager.m_pYomiSound`
   - Check if your project uses `SoundManager.ME` instead
   - Update references

5. **GameRes**: Club scripts reference `GameRes.g_GameRes`
   - Check if this exists in your project

### Step 6: Test Integration

1. Run the game
2. Navigate to Title Panel
3. Press the second button (B1_menugame2_01)
4. Verify that Club Panel opens
5. Test navigation within Club
6. Test going back to Title Panel

### Step 7: Fix Common Errors

#### Error: "ShogiWndMgr not found"
- Solution: Create the ShogiWndMgrAdapter as described in Step 2.1

#### Error: "Global class not found"
- Solution: Find your equivalent class (might be `Globals`) and create an adapter or update references

#### Error: "AnimationSolver not found"
- Solution: Check if AnimationSolver exists, if not, you may need to port it from the source project

#### Error: "Game.GameEngine not found"
- Solution: Map to your engine interface (likely `GameEngineInterface`)

#### Error: "SoundManager.m_pYomiSound not found"
- Solution: Update to use `SoundManager.ME` and appropriate methods

### Step 8: UI Prefab Setup

If the Club feature uses prefabs:

1. Import any Club-related prefabs from the source project
2. Place them in an appropriate folder (e.g., `Assets/Baduk_Main/Prefabs/Club/`)
3. Update references in DojoSettingWnd component

### Step 9: Resources Setup

If the Club feature uses resources (textures, sounds, etc.):

1. Copy resources from source project to your project
2. Maintain the same folder structure (e.g., `Resources/UI/E1/`, `Resources/UI/D1/`)
3. Or update resource paths in the code

## Troubleshooting

### Club Panel doesn't appear
- Check that ClubPanel GameObject is active
- Verify ClubPanel is assigned in CGSShogiWndMgr
- Check console for errors

### Navigation doesn't work
- Verify DojoSettingWnd component is properly configured
- Check that all required GameObjects are assigned
- Ensure KeyEventHandler is working

### Errors about missing classes
- Check the "Fix Missing Dependencies" section above
- Create adapter classes as needed
- Update namespace references

## Next Steps

After basic integration works:

1. Test all Club features thoroughly
2. Fix any remaining dependency issues
3. Update UI/UX to match your project's style
4. Consider renaming "Dojo" to "Club" throughout if desired
5. Add mouse event support if needed (similar to other panels)

## Notes

- The Club feature was originally designed for a different project structure
- Some adaptation is required to fit your current architecture
- The ClubPanelManager adapter helps bridge the gap
- You may need to create additional adapters for other dependencies

