# Progress Display Setup Guide for Problem Type Selection Screen

## Overview
The progress display shows "correct/total" (e.g., "0/60", "11/180") in the white section on the right side of each problem type button.

## Step-by-Step Setup

### Step 1: Button Structure
Each problem type button should have this structure:
```
Button (UIButton)
├── Dark Section (Left) - Contains type name like 【布石】
│   └── UILabel (Type Name) - Shows "【布石】", "【詰碁】", etc.
└── White Section (Right) - Contains progress numbers
    └── UILabel (Progress) - Shows "0/60", "11/180", etc.
```

### Step 2: Create Progress Labels

**Option A: Using Child Labels (Recommended)**
1. For each of the 5 problem type buttons:
   - Select the button GameObject
   - In the white section (right side), create a child GameObject
   - Add Component → NGUI → UILabel
   - Position it in the white section on the right
   - Name it "ProgressLabel" or similar

**Option B: Using Assigned Array**
1. In `ProblemTypeSelectionScreen` Inspector:
   - Find "Progress Labels" section
   - Set array size to 5
   - For each element, drag the UILabel from the white section of each button

### Step 3: Configure UILabel Settings

For each progress label:
1. **Text**: Leave empty (will be set by code)
2. **Font**: Use TT-MaruFoPro-Heavy.ttf (create UIFont asset if needed)
3. **Font Size**: 62px
4. **Alignment**: Center (or adjust as needed)
5. **Color**: Black (for visibility on white background)
6. **Position**: Place in the white section on the right side of button

### Step 4: Verify Setup

1. Run the game
2. Navigate to Problem Type Selection Screen
3. Check Console for warnings:
   - If you see "Could not find progress label" → Label not found
   - If you see "progress: 0/60" → Label found and working!

### Step 5: Format Details

The progress text format is:
- **Format**: `"correct/total"` (no spaces, e.g., "0/60", "11/180")
- **Display**: Shows in the white section on the right side of each button
- **Update**: Automatically updates when progress changes

## Troubleshooting

**Problem: Progress text not showing**
- Check that UILabel is a child of the button (in white section)
- Verify UILabel is active and enabled
- Check Console for warnings about missing labels

**Problem: Wrong label being updated**
- If button has multiple labels, the code looks for the second one (first is usually type name)
- Or assign labels explicitly in the `progressLabels` array in Inspector

**Problem: Text not visible**
- Check UILabel color (should be black for white background)
- Check UILabel position (should be in white section)
- Check UILabel depth (should be higher than background)

## Example Button Hierarchy

```
HusekiButton (UIButton)
├── TypeNameLabel (UILabel) - "【布石】" (in dark section)
└── ProgressLabel (UILabel) - "0/60" (in white section)
```

## Code Behavior

The `UpdateProgressDisplay()` method:
1. Gets correct count for each problem type (currently 0)
2. Gets total count from `TOTAL_PROBLEMS` array
3. Formats as "correct/total" (e.g., "0/60")
4. Finds UILabel in button's white section
5. Updates the label text

