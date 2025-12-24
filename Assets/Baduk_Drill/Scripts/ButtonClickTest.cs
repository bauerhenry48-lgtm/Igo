using UnityEngine;

namespace BadukDrill
{
    /// <summary>
    /// Simple test component to verify OnClick messages are being received from UICamera
    /// </summary>
    public class ButtonClickTest : MonoBehaviour
    {
        public int buttonIndex = -1;
        public string buttonName = "Unknown";
        
        void Awake()
        {
            Debug.Log($"[ButtonClickTest] Component created on button {buttonIndex} ({buttonName})");
        }
        
        void OnEnable()
        {
            Debug.Log($"[ButtonClickTest] Component enabled on button {buttonIndex} ({buttonName})");
        }
        
        void Start()
        {
            // Verify collider
            Collider col = GetComponent<Collider>();
            Collider2D col2D = GetComponent<Collider2D>();
            Debug.Log($"[ButtonClickTest] Button {buttonIndex} ({buttonName}) - Has Collider: {col != null}, Has Collider2D: {col2D != null}, GameObject active: {gameObject.activeInHierarchy}, Component enabled: {enabled}");
        }
        
        void OnClick()
        {
            Debug.Log($"[ButtonClickTest] ✓✓✓✓✓ OnClick() RECEIVED on button {buttonIndex} ({buttonName}) - UICamera is working!");
        }
        
        void OnPress(bool isPressed)
        {
            Debug.Log($"[ButtonClickTest] ✓✓✓ OnPress({isPressed}) received on button {buttonIndex} ({buttonName})");
        }
        
        void OnHover(bool isOver)
        {
            if (isOver)
            {
                Debug.Log($"[ButtonClickTest] ✓✓ OnHover(true) received on button {buttonIndex} ({buttonName}) - Mouse is over button!");
            }
        }
    }
}
