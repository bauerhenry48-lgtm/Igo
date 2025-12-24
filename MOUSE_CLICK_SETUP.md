# Mouse Click Setup Instructions for NGUI

## Manual Actions Required in Unity Editor

For NGUI mouse clicks to work, you MUST manually configure the following in Unity Editor:

### Step 1: Verify UICamera Component Exists

1. **In Unity Hierarchy**, find your **Camera** GameObject (usually "Main Camera" or "Camera")
2. **In Inspector**, check if it has a **UICamera** component attached
3. If **NO UICamera component exists**:
   - Select the Camera GameObject
   - Click **"Add Component"** in Inspector
   - Search for **"UICamera"** or **"NGUI Event System (UICamera)"**
   - Add the component

### Step 2: Configure UICamera Settings

1. **Select the Camera** with UICamera component
2. **In Inspector**, find the **UICamera** component section
3. **Verify these settings**:
   - **Use Mouse**: ✓ Checked (should be checked by default)
   - **Event Type**: Usually `UI 3D` or `UI 2D` (depending on your setup)
   - **Event Receiver Mask**: Should include the layer your UI buttons are on (usually **Everything** or **UI layer**)

### Step 3: Verify Camera Culling Mask

1. **Still on the Camera** GameObject
2. **In Inspector**, find the **Camera** component (not UICamera)
3. **Check the Culling Mask** dropdown:
   - It MUST include the layer that your UI buttons are on
   - Usually you want to check the **"UI"** layer (or layer 5)
   - Or select **"Everything"** to include all layers

### Step 4: Verify Button Layer

1. **In Unity Hierarchy**, select one of your **button GameObjects** (e.g., a difficulty button)
2. **In Inspector**, check the **Layer** dropdown (top right of Inspector)
3. **Note which layer** the button is on (e.g., "UI", "Default", etc.)
4. **Make sure this layer is included in**:
   - The Camera's **Culling Mask** (Step 3)
   - The UICamera's **Event Receiver Mask** (Step 2)

## Quick Diagnostic Checklist

When you run the game, check the Unity Console for these messages:

### ✓ Good Messages (Setup is OK):
- `"DifficultySelectionScreen: Found X UICamera(s) in scene"` (X should be > 0)
- `"✓ UICamera 'CameraName' can see and receive events from layer X"`
- `"Button X - Collider: BoxCollider, Enabled: True"`

### ✗ Error Messages (Setup Needs Fix):
- `"NO UICAMERA FOUND! Mouse events will NOT work"` → **Add UICamera component to Camera**
- `"No UICamera can see layer X"` → **Fix Camera cullingMask or UICamera eventReceiverMask**
- `"NO COLLIDER FOUND!"` → **Shouldn't happen if code is running, but check button setup**

### ✗ No Messages at All:
- The script may not be running
- Check if DifficultySelectionScreen GameObject is active in scene
- Check if the script component is enabled

## Common Issues and Solutions

### Issue 1: "No UICamera found"
**Solution**: Add UICamera component to your Camera GameObject

### Issue 2: "UICamera cannot see layer X"
**Solution**: 
- Open the Camera GameObject in Inspector
- In Camera component, check the layer in Culling Mask
- In UICamera component, ensure Event Receiver Mask includes that layer

### Issue 3: "No collider found"
**Solution**: The code should auto-add colliders, but if this appears:
- Make sure the button GameObject is active
- Make sure the button has a UIButton component
- Check Unity Console for any errors during collider creation

### Issue 4: Buttons have colliders but clicks don't work
**Solution**:
- Verify UICamera.useMouse is checked
- Verify the button's layer is in Camera.cullingMask
- Verify the button's layer is in UICamera.eventReceiverMask
- Check if there are multiple cameras blocking (disable unnecessary cameras)

## Testing

After setup:
1. **Run the game** in Unity Editor
2. **Check Unity Console** for diagnostic messages
3. **Click a button** - you should see: `"✓✓✓ MOUSE CLICKED on difficulty button X"`
4. If you see click messages but button doesn't respond, check the button's onClick handler code

## Note

The code automatically:
- ✅ Adds colliders to buttons using NGUITools.AddWidgetCollider()
- ✅ Sets up UIEventListener for onClick and onHover
- ✅ Logs diagnostic information to help identify issues

You only need to manually configure:
- ❗ UICamera component on Camera
- ❗ Camera cullingMask
- ❗ UICamera eventReceiverMask
