# Troubleshooting: Mouse Clicks Not Working

## Critical Check: Console Messages

When you run the game, check the Unity Console for these messages:

### ✅ Setup Messages (Should See):
1. `"[ButtonClickTest] Component created on button X"` - Test component added
2. `"[ButtonClickTest] Component enabled on button X"` - Component is enabled
3. `"Button X - Active: True, Enabled: True, isEnabled: True"` - Button is ready

### ❌ Problem Indicators:

#### If you see NO ButtonClickTest messages at all:
- The component isn't being added - check for errors during SetupButtons()

#### If you see component created but NO click/hover messages:
- **Most Likely**: UICamera isn't detecting mouse input
- **Check**: 
  - Is mouse cursor actually over the button when clicking?
  - Are there other UI elements blocking (check Z-order/depth)
  - Is the button GameObject actually visible on screen?

#### If you see OnHover but NO OnClick:
- Mouse is detected but clicks aren't registering
- Check if another script is consuming the click event

## Most Common Issues:

### 1. Button GameObject Not Active
**Symptom**: Button exists but can't receive messages
**Fix**: In Unity Hierarchy, ensure button GameObject has checkbox checked (active)

### 2. Component Disabled
**Symptom**: Button exists but component is disabled
**Fix**: In Inspector, ensure UIButton component checkbox is checked

### 3. Collider Disabled
**Symptom**: Button looks fine but no interaction
**Fix**: Check BoxCollider component is enabled (should be automatic with code)

### 4. Another UI Element Blocking
**Symptom**: Clicking does nothing
**Fix**: Check if there's a transparent panel or other UI element on top of buttons

### 5. Button Outside Camera View
**Symptom**: Button exists but clicks don't register
**Fix**: Ensure button is within camera's viewport

## Manual Test in Unity Editor:

1. **Select a button GameObject** in Hierarchy
2. **In Inspector**, check:
   - ✓ GameObject is active (checkbox at top)
   - ✓ UIButton component is enabled
   - ✓ BoxCollider exists and is enabled
   - ✓ Layer matches UICamera's eventReceiverMask

3. **Add a simple test**:
   - Add a MonoBehaviour script with `void OnClick() { Debug.Log("TEST CLICK"); }`
   - Attach to button GameObject
   - Run game and click button
   - If you see "TEST CLICK", the button works and issue is with our setup
   - If you DON'T see it, the button itself has a problem

## Next Steps:

Run the game and report:
1. Do you see `[ButtonClickTest] Component created` messages?
2. Do you see `[ButtonClickTest] OnHover(true)` when moving mouse over buttons?
3. Do you see `[ButtonClickTest] OnPress(true)` when clicking buttons?
4. Do you see ANY messages when clicking buttons?

This will help identify exactly where the problem is.
