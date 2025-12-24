# Complete Guide: Customizing UI Positions and Text in COMN Scene

This guide covers how to modify UI element positions and text content in the COMN (Classroom) scene.

---

## 📋 Table of Contents

1. [Understanding the Coordinate System](#understanding-the-coordinate-system)
2. [UI Element Positions](#ui-element-positions)
3. [Text Positions](#text-positions)
4. [Changing Text Content](#changing-text-content)
5. [Button Positions](#button-positions)
6. [Character Position](#character-position)
7. [Message Window Position](#message-window-position)
8. [Quick Reference Table](#quick-reference-table)

---

## 🎯 Understanding the Coordinate System

**Base Resolution**: 960x540 pixels
- All coordinates are based on this resolution
- The system automatically scales using `csGlobal.scaleW` and `csGlobal.scaleH`
- Coordinates are in **pixels** relative to top-left corner (0,0)

**Key Files**:
- `Assets/csScripts/csExplainMgr.cs` - Main UI rendering
- `Assets/csScripts/csGlobal.cs` - Text drawing utilities

---

## 🖼️ UI Element Positions

### Main Rendering Method: `drawBackGround()`

**Location**: `Assets/csScripts/csExplainMgr.cs` (line ~2045)

This method draws all UI elements in order:
1. Board background
2. Board stones/marks
3. Message window
4. Character sprite
5. Title text
6. Buttons (if enabled)

---

## 📝 Text Positions

### 1. Title Text Positions

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 2103-2112)

```csharp
// Title Line 0 (Main title)
csGlobal.DrawTextByFont(562, 7, 500, 30, 25, 0, m_sTitle[0]);
//                    ↑   ↑   ↑    ↑   ↑  ↑  ↑
//                    x   y  width height font position text

// Title Line 1
csGlobal.DrawTextByFont(587, 34, 500, 30, 25, 0, m_sTitle[1]);

// Title Line 2
csGlobal.DrawTextByFont(587, 60, 500, 30, 25, 0, m_sTitle[2]);

// Subtitle Line 0
csGlobal.DrawTextByFont(610, 97, 500, 30, 25, 0, m_sSubTitle[0]);

// Subtitle Line 1
csGlobal.DrawTextByFont(610, 124, 500, 30, 25, 0, m_sSubTitle[1]);
```

**To Change Position**:
- **X position**: Change first number (e.g., `562` → `600` moves right)
- **Y position**: Change second number (e.g., `7` → `20` moves down)
- **Width**: Third number (text area width)
- **Height**: Fourth number (text area height)
- **Font size**: Fifth number (25 = font size)
- **Alignment**: Sixth number (0 = UpperLeft, 1 = MiddleCenter, 2 = UpperCenter)

**Example - Move title to center**:
```csharp
// Original
csGlobal.DrawTextByFont(562, 7, 500, 30, 25, 0, m_sTitle[0]);

// Centered (x = 230 for 500px width centered in 960px)
csGlobal.DrawTextByFont(230, 7, 500, 30, 25, 1, m_sTitle[0]);
//                                                      ↑ Changed to 1 (MiddleCenter)
```

---

### 2. Message Window Text Position

**Location**: `Assets/csScripts/csGlobal.cs` (lines 1468-1520)

The message window text is drawn inside the message window. Position is relative to the window.

```csharp
// In DrawTextInTxtWindow() method
x = 70;  // X offset from window left edge
// Line 0
y = 374; // Y position for first line
// Line 1
y = 405; // Y position for second line
// Line 2
y = 437; // Y position for third line
// Line 3
y = 468; // Y position for fourth line
```

**To Change Message Text Position**:
1. Open `Assets/csScripts/csGlobal.cs`
2. Find `DrawTextInTxtWindow()` method (line ~1468)
3. Modify the `x` and `y` values:

```csharp
// Example: Move text more to the right and down
x = 100;  // Changed from 70
if (i == 0)
    y = 380;  // Changed from 374
else if (i == 1)
    y = 410;  // Changed from 405
// ... etc
```

---

## 🎮 Button Positions

### Button Click Detection Positions

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 2939-2974)

Buttons are detected via mouse collision. You need to update BOTH:
1. Click detection in `OnMouseDown()` / `OnMouseUp()`
2. Visual rendering (if buttons are enabled)

#### Menu Button
```csharp
// Click detection (line 2943)
if (csGlobal.isMouseInTexture(pos, 889, 13, txBtnMenu))
//                                ↑   ↑
//                                x   y

// Visual rendering (commented out, line 2120)
// csGlobal.MyDrawTexture(889, 13, txBtnMenu);
```

#### Previous Move Button (Kifu mode)
```csharp
// Click detection (line 2951)
if (csGlobal.isMouseInTexture(pos, 17, 492, txMainBtn))
//                                ↑   ↑
//                                x   y
```

#### Next Move Button (Kifu mode)
```csharp
// Click detection (line 2954)
if (csGlobal.isMouseInTexture(pos, 154, 492, txMainBtn))
```

#### Back Button
```csharp
// Click detection (line 2965)
if (csGlobal.isMouseInTexture(pos, 674, 492, txMainBtn))
```

#### Move On Button
```csharp
// Click detection (line 2968)
if (csGlobal.isMouseInTexture(pos, 811, 492, txMainBtn))
```

#### Close Button (Message Window)
```csharp
// Click detection (line 2971)
if (csGlobal.isMouseInTexture(pos, 916, (ptMesWnd.y - 17), txBtnClose))
//                                ↑    ↑
//                                x    y (relative to message window)
```

**To Change Button Position**:
1. Update the coordinates in `OnMouseDown()` method
2. Update the coordinates in `OnMouseUp()` method (if present)
3. If buttons are visually rendered, update `MyDrawTexture()` calls

**Example - Move Menu Button**:
```csharp
// In OnMouseDown() (line 2943)
if (csGlobal.isMouseInTexture(pos, 850, 50, txBtnMenu))  // Changed from (889, 13)
{ 
    isMenuBtnDown = true;
}

// In OnMouseUp() (line 2762)
if (isMenuBtnDown && csGlobal.isMouseInTexture(pos, 850, 50, txBtnMenu))
{
    // ... handle click
}
```

---

## 👤 Character Position

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 2093-2101)

```csharp
// Character sprite position
DrawMark(0, 0, txChara, new Vector2(648, 175));
//                              ↑    ↑
//                              x    y

// Character mouth (when speaking)
DrawMark(0, 0, txCharaMouth, new Vector2(648, 175));
```

**To Change Character Position**:
```csharp
// Example: Move character to the left
DrawMark(0, 0, txChara, new Vector2(500, 175));  // Changed x from 648 to 500
DrawMark(0, 0, txCharaMouth, new Vector2(500, 175));
```

---

## 💬 Message Window Position

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 865-910, 2071)

### Window Y Positions

The message window has two main positions:

```csharp
// In SetMesWnd() method (line 884)
ptMesWnd.y = 360 - 3;  // Lower position (WINDOW_CONTINUE)

// In SetMesWnd() method (line 896)
ptMesWnd.y = 460 - 3;  // Higher position (WINDOW_OPEN)
```

### Window Rendering

```csharp
// In drawBackGround() method (line 2071)
DrawMesWnd(txMesWnd, new Rect(0 + csGlobal.left, ptMesWnd.y * s_scaleH + csGlobal.upper, 960 * s_scaleW, 151 * s_scaleH));
//                              ↑                    ↑                                    ↑              ↑
//                              x                    y                                    width          height
```

**To Change Message Window Position**:
1. Modify `ptMesWnd.y` values in `SetMesWnd()` method
2. Modify the `Rect` in `DrawMesWnd()` call if you want to change X position or size

**Example - Move window higher**:
```csharp
// In SetMesWnd() method
ptMesWnd.y = 300 - 3;  // Changed from 360-3 (moves window up)
```

---

## 📄 Changing Text Content

### 1. Title Text Content

**Source**: Loaded from data files
- Binary data: `Data/explain/dat_{pyon}-{kwon}-{jang}.dat`
- Text data: `Data/explain/txt_{pyon}-{kwon}-{jang}.txt`

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 816-833)

The title is loaded in `SetTitle()` method:
```csharp
void SetTitle()
{
    int idx = csCommon.instance.m_nIndex[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang];
    m_sTitle[0] = csCommon.instance.g_sTitle[idx, 0];
    m_sTitle[1] = csCommon.instance.g_sTitle[idx, 1];
    m_sTitle[2] = "";
}
```

**To Change Title Text**:
1. **Option A**: Modify `csCommon.instance.g_sTitle` array (if accessible)
2. **Option B**: Override after loading:
```csharp
void SetTitle()
{
    // ... existing code ...
    
    // Override with custom text
    m_sTitle[0] = "Custom Title";
    m_sTitle[1] = "Custom Subtitle";
}
```

### 2. Explanation Text Content

**Source**: Loaded from text file in `LoadExplain()` method

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 1064-1110)

The explanation text (`m_sExplain`) is parsed from the text file.

**To Change Explanation Text**:
1. **Option A**: Edit the source text file:
   - `Data/explain/txt_{pyon}-{kwon}-{jang}.txt`
2. **Option B**: Override after loading:
```csharp
// After LoadExplain() completes, you can modify:
m_sExplain = "Your custom explanation text here";
```

### 3. Unity UI Text Components

**Location**: `Assets/csScripts/csExplainMgr.cs` (lines 42-47)

There are also Unity UI Text components that can be modified in the Unity Editor:
```csharp
public Text textTitle0;
public Text textTitle0_shadow;
public Text textTitle1;
public Text textTitle1_shadow;
public Text textTitle2;
public Text textTitle2_shadow;
```

**To Change via Unity Editor**:
1. Select the GameObject with `csExplainMgr` component
2. In Inspector, find the Text component references
3. Modify text content directly in the Text component's "Text" field
4. Or modify via code in `DrawTitle()` method (line 2747)

---

## 🎨 Board Position

The board is drawn at position (0, 0) and fills the screen.

**Location**: `Assets/csScripts/csExplainMgr.cs` (line 2051)

```csharp
csGlobal.MyDrawTexture(0, 0, txBoard);
//                      ↑  ↑
//                      x  y
```

**To Change Board Position**:
```csharp
csGlobal.MyDrawTexture(50, 50, txBoard);  // Move board 50px right and down
```

---

## 📊 Quick Reference Table

| Element | X Position | Y Position | File | Line |
|---------|-----------|-----------|------|------|
| **Title Line 0** | 562 | 7 | csExplainMgr.cs | 2103 |
| **Title Line 1** | 587 | 34 | csExplainMgr.cs | 2104 |
| **Title Line 2** | 587 | 60 | csExplainMgr.cs | 2105 |
| **Subtitle Line 0** | 610 | 97 | csExplainMgr.cs | 2108 |
| **Subtitle Line 1** | 610 | 124 | csExplainMgr.cs | 2111 |
| **Character** | 648 | 175 | csExplainMgr.cs | 2093 |
| **Message Window (Lower)** | 0 | 360-3 | csExplainMgr.cs | 884 |
| **Message Window (Upper)** | 0 | 460-3 | csExplainMgr.cs | 896 |
| **Message Text X** | 70 | - | csGlobal.cs | 1502 |
| **Message Text Line 0** | - | 374 | csGlobal.cs | 1504 |
| **Message Text Line 1** | - | 405 | csGlobal.cs | 1506 |
| **Message Text Line 2** | - | 437 | csGlobal.cs | 1508 |
| **Message Text Line 3** | - | 468 | csGlobal.cs | 1510 |
| **Menu Button** | 889 | 13 | csExplainMgr.cs | 2943 |
| **Prev Move Button** | 17 | 492 | csExplainMgr.cs | 2951 |
| **Next Move Button** | 154 | 492 | csExplainMgr.cs | 2954 |
| **Back Button** | 674 | 492 | csExplainMgr.cs | 2965 |
| **Move On Button** | 811 | 492 | csExplainMgr.cs | 2968 |
| **Close Button X** | 916 | (ptMesWnd.y - 17) | csExplainMgr.cs | 2971 |

---

## 🔧 Step-by-Step Examples

### Example 1: Move Title to Center

1. Open `Assets/csScripts/csExplainMgr.cs`
2. Find line 2103: `csGlobal.DrawTextByFont(562, 7, 500, 30, 25, 0, m_sTitle[0]);`
3. Change to:
```csharp
csGlobal.DrawTextByFont(230, 7, 500, 30, 25, 1, m_sTitle[0]);
//                      ↑ Changed x to center (960-500)/2 = 230
//                                                      ↑ Changed to 1 (center alignment)
```

### Example 2: Move Character to Left Side

1. Open `Assets/csScripts/csExplainMgr.cs`
2. Find line 2093: `DrawMark(0, 0, txChara, new Vector2(648, 175));`
3. Change to:
```csharp
DrawMark(0, 0, txChara, new Vector2(400, 175));  // Moved 248px left
```
4. Also update line 2098 and 2100 (character mouth):
```csharp
DrawMark(0, 0, txCharaMouth, new Vector2(400, 175));
```

### Example 3: Move Message Window Higher

1. Open `Assets/csScripts/csExplainMgr.cs`
2. Find `SetMesWnd()` method (line 865)
3. Change line 884:
```csharp
ptMesWnd.y = 300 - 3;  // Changed from 360-3
```
4. Change line 896:
```csharp
ptMesWnd.y = 400 - 3;  // Changed from 460-3
```

### Example 4: Change Button Position

1. Open `Assets/csScripts/csExplainMgr.cs`
2. Find `OnMouseDown()` method (line 2939)
3. Update button coordinates (e.g., Menu button at line 2943):
```csharp
if (csGlobal.isMouseInTexture(pos, 850, 50, txBtnMenu))  // Changed from (889, 13)
```
4. Also update in `OnMouseUp()` method (line 2762):
```csharp
if (isMenuBtnDown && csGlobal.isMouseInTexture(pos, 850, 50, txBtnMenu))
```

---

## ⚠️ Important Notes

1. **Coordinate System**: All coordinates are in pixels based on 960x540 resolution
2. **Scaling**: Positions are automatically scaled by `csGlobal.scaleW` and `csGlobal.scaleH`
3. **Button Detection**: If you move a button visually, you MUST also update the click detection coordinates
4. **Text Alignment**: 
   - `0` = UpperLeft
   - `1` = MiddleCenter  
   - `2` = UpperCenter
5. **Message Window**: The window Y position is set in `SetMesWnd()` and used in `drawBackGround()`
6. **Character Position**: Update both the main sprite AND the mouth sprite positions

---

## 🎯 Testing Your Changes

1. **Save** all modified files
2. **Return to Unity Editor**
3. **Enter Play Mode**
4. **Load the COMN scene** and navigate to the explanation screen
5. **Verify** that:
   - Text appears in new positions
   - Buttons are clickable at new positions
   - Character appears in new position
   - Message window appears in new position

---

## 📝 Summary Checklist

When modifying UI positions:

- [ ] Update text X/Y coordinates in `DrawTextByFont()` calls
- [ ] Update button click detection in `OnMouseDown()` and `OnMouseUp()`
- [ ] Update button visual rendering (if enabled)
- [ ] Update character position (both sprite and mouth)
- [ ] Update message window position in `SetMesWnd()`
- [ ] Update message text position in `DrawTextInTxtWindow()`
- [ ] Test all changes in Play Mode
- [ ] Verify button click areas match visual positions

---

## 🆘 Troubleshooting

**Problem**: Text doesn't appear after moving
- **Solution**: Check that X/Y coordinates are within screen bounds (0-960 for X, 0-540 for Y)

**Problem**: Button doesn't respond to clicks
- **Solution**: Ensure click detection coordinates in `OnMouseDown()` match the visual position

**Problem**: Text is cut off
- **Solution**: Increase the width parameter in `DrawTextByFont()` call

**Problem**: Character appears in wrong position
- **Solution**: Update BOTH `txChara` and `txCharaMouth` positions

---

**End of Guide**

