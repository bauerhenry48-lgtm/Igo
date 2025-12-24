# Problem List Screen (C-1) Setup Guide

## Overview
The Problem List Screen displays a grid of problem number buttons (5x5 = 25 buttons visible at a time) with pagination support. It shows:
- Selected problem type in `header-01` (e.g., "【布石】")
- Progress (correct/total) in `progressLabel_1` (e.g., "24/60")
- Selected difficulty in `header-02` (e.g., "初級者編")
- Correct status icons on buttons that have been answered correctly

## Features Implemented

### 1. NGUI Components
- Converted from Unity UI to NGUI (`UIButton`, `UILabel`, `UITexture`)
- Button states: Normal, Selected, Confirmed
- Status icons for correct answers

### 2. Controller Navigation
- **Directional Buttons**: Navigate between problem number buttons
- **A Button**: Confirm selected problem and navigate to Problem Display Screen (D-1)
- **B Button**: Return to Problem Type Selection Screen (B-1)
- **Left/Right**: Wrap around (first to last, last to first)
- **Up/Down at edges**: Automatically scrolls using Up/Down buttons

### 3. Pagination
- Displays 25 buttons at a time (5 columns × 5 rows)
- **Up Button**: Scrolls display up by one row (5 buttons)
- **Down Button**: Scrolls display down by one row (5 buttons)
- When scrolling, selection moves accordingly to maintain relative position

### 4. Save/Load
- Saves last selected problem number per difficulty/type combination
- Loads and displays last selected problem when transitioning to screen
- First time: Selects problem 1

## Setup Instructions

### Step 1: Assign UI Elements in Inspector

1. **Select the ProblemListScreen GameObject** in the scene hierarchy

2. **Assign NGUI Components:**
   - `header01` (UILabel): The label showing problem type (e.g., "【布石】")
   - `progressLabel1` (UILabel): The label showing progress (e.g., "24/60")
   - `header02` (UILabel): The label showing difficulty (e.g., "初級者編")
   - `upButton` (UIButton): The up arrow button (Uppage-01)
   - `downButton` (UIButton): The down arrow button (Downpage-01)
   - `backButton` (UIButton): The back button (backbutton-01)

3. **Assign Grid Container:**
   - `problemGridContainer` (Transform): The parent GameObject that will contain all problem buttons (ButtonContainer)

4. **Assign Button Prefab (Optional):**
   - `problemButtonPrefab` (GameObject): Prefab for problem number buttons (type_selection_lv-XX)
   - If not assigned, buttons will be created automatically

### Step 2: Create Problem Button Prefab (if not using existing)

If you don't have a prefab, the script will create buttons automatically. However, for best results, create a prefab with:

1. **GameObject Structure:**
   ```
   type_selection_lv-XX (UIButton)
   ├── UITexture (button background image)
   ├── ProblemNumber (UILabel) - shows problem number
   └── Correct (UITexture) - status icon (optional, hidden by default)
   ```

2. **Components:**
   - `UIButton` on root
   - `UITexture` for button image
   - `UILabel` child named "ProblemNumber" for the number text
   - `UITexture` child named "Correct" for the correct status icon

### Step 3: Configure Button Images

The script loads button images from `Resources/IgodrillAssets/css/img/C-1/`:

- **Number Buttons:**
  - Normal: `Btn_c1_number_n.png`
  - Selected: `Btn_c1_number_f.png`
  - Confirmed: `Btn_c1_number_s.png`

- **Up/Down Buttons:**
  - Up Normal: `Btn_c1_up_n.png`
  - Up Confirmed: `Btn_c1_up_s.png`
  - Down Normal: `Btn_c1_down_n.png`
  - Down Confirmed: `Btn_c1_down_s.png`

- **Status Icon:**
  - Correct: `Correct.png` (or whatever you set in `correctIconSprite`)

### Step 4: Grid Layout

The grid uses 5 columns and 5 rows (25 buttons total). Ensure your `problemGridContainer` has a layout component (e.g., `UIGrid`) configured for:
- **Columns**: 5
- **Cell Width/Height**: Match your button size
- **Arrangement**: Horizontal (fills rows first)

### Step 5: Test Navigation

1. **Controller Navigation:**
   - Use directional buttons to navigate
   - Press A to confirm and go to Problem Display Screen (D-1)
   - Press B to return to Problem Type Selection

2. **Mouse Navigation:**
   - Click problem buttons to select
   - Click Up/Down buttons to scroll
   - Click Back button to return

3. **Pagination:**
   - When at top edge and pressing Up, the grid scrolls up
   - When at bottom edge and pressing Down, the grid scrolls down
   - Up/Down buttons can also be clicked directly

## Code Features

### Button States
- **Normal**: Unselected button
- **Selected**: Currently highlighted button (controller navigation)
- **Confirmed**: Button being confirmed (briefly shown before navigation)

### Status Icons
- Shows orange circle icon on buttons for problems answered correctly
- Icon is loaded from `Correct` child GameObject or created automatically
- Only visible for `AnswerStatus.Correct` or `AnswerStatus.CorrectRetry`

### Progress Calculation
- Counts problems with `AnswerStatus.Correct` or `AnswerStatus.CorrectRetry`
- Displays as "correct/total" (e.g., "24/60")
- Updates automatically when progress changes

### Save/Load System
- Saves last selected problem using `PlayerPrefs`
- Key format: `"Drill_LastProblem_{difficulty}_{type}"`
- Automatically loads and centers the last selected problem in view

## Troubleshooting

### Buttons Not Appearing
- Check that `problemGridContainer` is assigned
- Verify button prefab has correct structure
- Check that button images exist in `Resources/IgodrillAssets/css/img/C-1/`

### Navigation Not Working
- Ensure `ProblemListScreen` extends `KeyEventHandler`
- Check that `CheckKeyEvent()` is called in `Update()`
- Verify controller is connected and configured

### Progress Not Updating
- Check that `DrillManager.Instance.progress` is initialized
- Verify `GetCorrectCount()` is counting correctly
- Ensure `progressLabel1` is assigned in Inspector

### Pagination Not Working
- Verify `totalProblems` is set correctly (from `TOTAL_PROBLEMS` array)
- Check that `firstVisibleProblem` is within valid range (1 to totalProblems)
- Ensure Up/Down buttons are assigned and click handlers are set

## Notes

- Total problems per type: Fuseki=60, Tsumego=180, Tesuji=60, Yose=30, Semeai=30
- Grid always shows 25 buttons, but buttons beyond total problems are hidden
- Selection automatically adjusts when scrolling to ensure valid selection
- Last selected problem is saved per difficulty/type combination

