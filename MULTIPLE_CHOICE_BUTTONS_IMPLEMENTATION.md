# Multiple Choice Buttons Implementation Guide

## Overview

The COMN (Classroom) scene now supports individual choice buttons (2 or 3 options) instead of toggle arrows (▲/▼). When choice buttons are displayed, the character is hidden and buttons are positioned to the left.

## Changes Made

### 1. New Variables Added (`csExplainMgr.cs`)

```csharp
// Choice button textures
Texture txBtnChoice1;
Texture txBtnChoice2;
Texture txBtnChoice3;
Texture txBtnChoice1Focus;
Texture txBtnChoice2Focus;
Texture txBtnChoice3Focus;

// Choice button state
bool isChoice1BtnDown = false;
bool isChoice2BtnDown = false;
bool isChoice3BtnDown = false;
int nSelectedChoice = 1;      // Currently selected choice (1, 2, or 3)
int nChoiceCount = 0;         // Number of choices (2 or 3, 0 = no choices)
bool bShowChoices = false;    // Whether to show choice buttons
```

### 2. Button Positioning

- **X Position**: 200 pixels (moved to the left as specified)
- **Y Position**: 300 pixels (first button)
- **Button Spacing**: 80 pixels between buttons
- **Character**: Hidden when `bShowChoices == true`

### 3. New Methods

#### `ShowChoices(int choiceCount)`
Displays choice buttons (2 or 3 options).

```csharp
// Example: Show 2 choice buttons
csExplainMgr.ShowChoices(2);

// Example: Show 3 choice buttons
csExplainMgr.ShowChoices(3);
```

#### `HideChoices()`
Hides choice buttons and shows character again.

```csharp
csExplainMgr.HideChoices();
```

#### `GetSelectedChoice()`
Returns the currently selected choice (1, 2, or 3).

```csharp
int selected = csExplainMgr.GetSelectedChoice();
```

#### `OnChoiceSelected(int choice)`
Called when a choice is selected. Override this method to handle choice selection logic.

#### `DrawChoiceButtons()`
Internal method that draws the choice buttons.

## Usage

### Basic Usage

1. **Show choices when a multiple-choice question appears:**
```csharp
// In your question initialization code
csExplainMgr explainMgr = GetComponent<csExplainMgr>();
explainMgr.ShowChoices(2);  // For 2-choice question
// or
explainMgr.ShowChoices(3);  // For 3-choice question
```

2. **Handle choice selection:**
The `OnChoiceSelected(int choice)` method is automatically called when:
- User presses A button (gamepad/keyboard)
- User clicks a choice button with mouse

Override this method to implement your choice handling logic:
```csharp
void OnChoiceSelected(int choice)
{
    Debug.Log($"Choice {choice} selected");
    
    // Example: Check if answer is correct
    if (choice == correctAnswer)
    {
        // Show correct feedback
        ShowCorrectFeedback();
    }
    else
    {
        // Show incorrect feedback
        ShowIncorrectFeedback();
    }
    
    // Hide choices after selection
    HideChoices();
}
```

### Input Controls

**Keyboard/Gamepad:**
- **UP/DOWN arrows**: Navigate between choices
- **A button**: Confirm selected choice

**Mouse:**
- Click directly on a choice button to select it

### Button Textures

The system looks for these texture files in `Resources/PNG/COMN/Windows/`:
- `COMN_btn_choice1` / `COMN_btn_choice1_cursor`
- `COMN_btn_choice2` / `COMN_btn_choice2_cursor`
- `COMN_btn_choice3` / `COMN_btn_choice3_cursor`

If these textures don't exist, the system falls back to:
- `COMN_btn` (normal button)
- `COMN_btn_cursor` (focused button)

**Note**: You may need to create these texture files or use existing button textures.

## Customization

### Change Button Position

Edit the `DrawChoiceButtons()` method:

```csharp
void DrawChoiceButtons()
{
    float buttonY = 300f;      // Change Y position
    float buttonSpacing = 80f; // Change spacing
    float buttonX = 200f;     // Change X position (left position)
    // ...
}
```

### Change Button Appearance

Modify the texture loading in `createBackground()`:

```csharp
txBtnChoice1 = Resources.Load<Texture>("Your/Path/To/Button1");
txBtnChoice1Focus = Resources.Load<Texture>("Your/Path/To/Button1Focus");
// ...
```

## Integration with Existing Code

### Detecting Multiple-Choice Questions

You'll need to determine when to show choices. This might be based on:
- Screen index
- Question type from data files
- Specific flags in `SCREEN_INFO`

Example:
```csharp
// In LoadExplain() or similar method
if (/* condition for multiple-choice question */)
{
    if (/* 2-choice question */)
        ShowChoices(2);
    else if (/* 3-choice question */)
        ShowChoices(3);
}
```

### Replacing Old Toggle System

If you have existing code that uses UP/DOWN arrows for choice selection, replace it with:

```csharp
// Old code (remove):
// if (InputManager.Instance.IsTrigger(BTN.UP)) { Answer++; }
// if (InputManager.Instance.IsTrigger(BTN.DOWN)) { Answer--; }

// New code:
ShowChoices(2);  // or 3
// Selection is handled automatically
```

## Testing

1. **Test 2-choice display:**
   - Call `ShowChoices(2)`
   - Verify 2 buttons appear
   - Verify character is hidden
   - Test navigation with UP/DOWN
   - Test selection with A button
   - Test mouse clicks

2. **Test 3-choice display:**
   - Call `ShowChoices(3)`
   - Verify 3 buttons appear
   - Test all navigation and selection methods

3. **Test hiding:**
   - Call `HideChoices()`
   - Verify buttons disappear
   - Verify character reappears

## Troubleshooting

**Problem**: Buttons don't appear
- **Solution**: Check that `ShowChoices()` is being called
- **Solution**: Verify `bShowChoices == true` and `nChoiceCount > 0`

**Problem**: Character still visible when choices shown
- **Solution**: Check that character drawing code respects `bShowChoices` flag

**Problem**: Buttons not clickable
- **Solution**: Verify texture files exist or fallback textures are loaded
- **Solution**: Check button positions match click detection positions

**Problem**: Wrong button selected
- **Solution**: Verify `nSelectedChoice` is being set correctly
- **Solution**: Check navigation logic in UP/DOWN input handling

## Notes

- The character is automatically hidden when `bShowChoices == true`
- Buttons are positioned to the left (X = 200) as specified
- The system supports both 2-choice and 3-choice questions
- All choices are displayed simultaneously (no toggle)
- Selection can be made via keyboard/gamepad or mouse

## Future Enhancements

Possible improvements:
- Add button labels/text
- Add animation for button appearance
- Support for more than 3 choices
- Custom button layouts
- Sound effects for button navigation

