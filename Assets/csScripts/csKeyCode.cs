using UnityEngine;
using System.Collections;

public class csKeyCode {
#if UNITY_EDITOR || UNITY_STANDALONE
	public const KeyCode KEY_LEFT = KeyCode.LeftArrow;
	public const KeyCode KEY_RIGHT = KeyCode.RightArrow;
	public const KeyCode KEY_UP = KeyCode.UpArrow;
	public const KeyCode KEY_DOWN = KeyCode.DownArrow;

	public const KeyCode KEY_TRIANGLE = KeyCode.F2;
	public const KeyCode KEY_SQUARE = KeyCode.F1;
	public const KeyCode KEY_CIRCLE = KeyCode.Space;
	public const KeyCode KEY_CROSS = KeyCode.Escape;
    public const KeyCode KEY_RETURN = KeyCode.Return;

    public const KeyCode KEY_SELECT = KeyCode.F3;
	public const KeyCode KEY_START = KeyCode.Backspace;
	public const KeyCode KEY_L1 = KeyCode.A;
	public const KeyCode KEY_R1 = KeyCode.D;
#elif UNITY_SWITCH

    public const KeyCode KEY_LEFT = KeyCode.LeftArrow;
    public const KeyCode KEY_RIGHT = KeyCode.RightArrow;
    public const KeyCode KEY_UP = KeyCode.UpArrow;
    public const KeyCode KEY_DOWN = KeyCode.DownArrow;

    public const KeyCode KEY_TRIANGLE = KeyCode.F2;
    public const KeyCode KEY_SQUARE = KeyCode.F1;
    public const KeyCode KEY_CIRCLE = KeyCode.Space;//----A
    public const KeyCode KEY_CROSS = KeyCode.Escape;//----B
    public const KeyCode KEY_RETURN = KeyCode.Return;

    public const KeyCode KEY_SELECT = KeyCode.F3;
    public const KeyCode KEY_START = KeyCode.Backspace;
    public const KeyCode KEY_L1 = KeyCode.A;
    public const KeyCode KEY_R1 = KeyCode.D;
#elif UNITY_PSP2
	public const KeyCode KEY_LEFT = KeyCode.JoystickButton11;
	public const KeyCode KEY_RIGHT = KeyCode.JoystickButton9;
	public const KeyCode KEY_UP = KeyCode.JoystickButton8;
	public const KeyCode KEY_DOWN = KeyCode.JoystickButton10;

	public const KeyCode KEY_TRIANGLE = KeyCode.JoystickButton3;
	public const KeyCode KEY_SQUARE = KeyCode.JoystickButton2;
	public const KeyCode KEY_CIRCLE = KeyCode.JoystickButton1;
	public const KeyCode KEY_CROSS = KeyCode.JoystickButton0;

	public const KeyCode KEY_SELECT = KeyCode.JoystickButton6;
	public const KeyCode KEY_START = KeyCode.JoystickButton7;
	public const KeyCode KEY_L1 = KeyCode.JoystickButton4;
	public const KeyCode KEY_R1 = KeyCode.JoystickButton5;
#endif
}
