using UnityEditor;
using UnityEngine;

/// <summary>
/// Simple test script to verify Unity Editor menu system is working
/// If you see "Test Menu" in the menu bar, Editor scripts are working correctly
/// </summary>
public class MenuTest
{
    [MenuItem("Test Menu/Hello World")]
    public static void TestHelloWorld()
    {
        Debug.Log("Hello World! Editor menu system is working!");
        EditorUtility.DisplayDialog("Success", "Editor menu system is working!\n\nIf you see this, the 'Baduk Drill' menu should also appear.", "OK");
    }

    [MenuItem("Test Menu/Check Baduk Drill Menu")]
    public static void CheckBadukDrillMenu()
    {
        // Try to find the Baduk Drill menu item
        bool menuExists = Menu.GetChecked("Baduk Drill/Import Igodrill Assets");
        
        if (menuExists)
        {
            EditorUtility.DisplayDialog("Found!", "Baduk Drill menu exists!", "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Not Found", 
                "Baduk Drill menu not found.\n\n" +
                "Possible reasons:\n" +
                "1. Scripts not compiled yet\n" +
                "2. Scripts in wrong folder (must be in Editor/)\n" +
                "3. Compilation errors\n" +
                "4. Need to restart Unity\n\n" +
                "Check Console for errors!", "OK");
        }
    }
}

