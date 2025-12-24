# Reset Progress Dialog Setup Guide

## Overview
When the user presses the **+ button** in Problem Type Selection Screen, a confirmation dialog appears asking if they want to reset progress for the current difficulty level.

## Implementation Details

### Step 1: Implement MessageControlEvent Interface

The `ProblemTypeSelectionScreen` class now implements `IgoGame.MessageControlEvent`:
```csharp
public class ProblemTypeSelectionScreen : KeyEventHandler, IgoGame.MessageControlEvent
```

### Step 2: Dialog Message

**Message Text (Japanese):**
```
"進捗をリセットしますか？\n（この難易度のデータがすべて消去されます）"
```

**Translation:**
- "Do you want to reset progress?"
- "(All data for this difficulty level will be deleted)"

### Step 3: Dialog Flow

1. **User presses + button** → `OnResetButton()` is called
2. **Show Dialog** → `MessageControl.OnShowWindow()` displays Yes/No dialog
3. **User selects:**
   - **Yes (btnIndex = 0)** → `ResetProgress()` is called
   - **No (btnIndex = 1)** → Dialog closes, no action

### Step 4: Reset Progress Function

When user confirms:
- Resets all problem statuses to `Unanswered` for current difficulty
- Updates progress display (shows 0/total for all types)
- Plays confirmation sound

### Step 5: MessageControl Setup

**Required Components:**
- `MessageControl` component must exist in the scene
- Usually attached to a GameObject in the UI hierarchy
- Must have `UIManager` reference assigned

**Check in Unity Editor:**
1. Find `MessageControl` GameObject in scene
2. Verify it has `MessageControl` component
3. Check that `UIManager` is assigned
4. Verify button arrays (`btns0` for Yes/No) are assigned

## Code Structure

### OnResetButton()
```csharp
public void OnResetButton()
{
    // Play sound
    // Show confirmation dialog using MessageControl
    // Dialog shows: "進捗をリセットしますか？"
}
```

### OnClick_MessageControl()
```csharp
public void OnClick_MessageControl(int callbackID, int btnIndex)
{
    if (callbackID == RESET_CONFIRM_CALLBACK_ID)
    {
        if (btnIndex == 0) // Yes
            ResetProgress();
        else // No
            // Cancel, do nothing
    }
}
```

### ResetProgress()
```csharp
void ResetProgress()
{
    // Reset all problems for current difficulty
    // Update progress display
    // Play sound
}
```

## Testing

1. Navigate to Problem Type Selection Screen
2. Press **+ button** (PLUS key on controller)
3. Dialog should appear with Yes/No buttons
4. Select **Yes** → Progress resets to 0/total
5. Select **No** → Dialog closes, progress unchanged

## Troubleshooting

**Problem: Dialog doesn't appear**
- Check `MessageControl.ME` is not null
- Verify `MessageControl` GameObject is active in scene
- Check Console for errors

**Problem: Reset doesn't work**
- Verify `DrillManager.Instance` is not null
- Check `DrillManager.Instance.progress` is initialized
- Verify difficulty is set correctly

**Problem: Progress display doesn't update**
- Check `UpdateProgressDisplay()` is called after reset
- Verify progress labels are assigned/found

