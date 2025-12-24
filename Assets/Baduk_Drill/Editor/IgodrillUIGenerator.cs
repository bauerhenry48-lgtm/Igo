using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using System;

namespace Baduk_Drill.Editor
{
    /// <summary>
    /// Generates NGUI UI elements from igodrill HTML/CSS structure
    /// </summary>
    public class IgodrillUIGenerator
    {
        private const float HTML_WIDTH = 320f;
        private const float HTML_HEIGHT = 568f;
        private const float UNITY_WIDTH = 1920f;
        private const float UNITY_HEIGHT = 1080f;
        private const float SCALE_FACTOR = UNITY_WIDTH / HTML_WIDTH; // 6.0

        /// <summary>
        /// Generate Difficulty Selection Screen from c1.html and CSS
        /// </summary>
        [MenuItem("Baduk Drill/Generate UI/Difficulty Selection Screen")]
        public static void GenerateDifficultySelectionScreen()
        {
            string htmlPath = Path.Combine(Application.dataPath, "..", "igodrill", "assets", "c1.html");
            string cssPath = Path.Combine(Application.dataPath, "..", "igodrill", "assets", "css", "app.css");
            
            if (!File.Exists(htmlPath) || !File.Exists(cssPath))
            {
                EditorUtility.DisplayDialog("Error", "Could not find igodrill files. Make sure igodrill folder exists.", "OK");
                return;
            }

            // Find or create the screen GameObject
            GameObject screen = GameObject.Find("DifficultySelectionScreen");
            if (screen == null)
            {
                screen = new GameObject("DifficultySelectionScreen");
                // Try to add the component using reflection (in case runtime scripts aren't compiled yet)
                // This allows the Editor script to work even if runtime scripts haven't compiled
                Type componentType = Type.GetType("BadukDrill.DifficultySelectionScreen, Assembly-CSharp") ??
                                     Type.GetType("BadukDrill.DifficultySelectionScreen");
                if (componentType != null && componentType.IsSubclassOf(typeof(MonoBehaviour)))
                {
                    screen.AddComponent(componentType);
                    Debug.Log("Added DifficultySelectionScreen component to GameObject.");
                }
                else
                {
                    Debug.LogWarning("DifficultySelectionScreen component not found. The GameObject was created, but please add the DifficultySelectionScreen script manually in Inspector after runtime scripts compile.");
                }
            }

            // Create Panel
            GameObject panel = CreateNGUIPanel(screen.transform, "Panel");

            // Parse HTML and CSS
            var htmlContent = File.ReadAllText(htmlPath);
            var cssContent = File.ReadAllText(cssPath);
            var cssParser = new CSSParser();
            cssParser.ParseContent(cssContent);
            
            // Also parse app.css for additional rules
            string appCssPath = Path.Combine(Path.GetDirectoryName(cssPath), "app.css");
            if (File.Exists(appCssPath))
            {
                cssParser.ParseFile(appCssPath);
            }

            // Generate header
            GenerateHeader(panel.transform, cssParser);

            // Generate difficulty buttons (6 buttons in 2x3 grid)
            GenerateDifficultyButtons(panel.transform, cssParser);

            // Generate status display
            GenerateStatusDisplay(panel.transform, cssParser);

            EditorUtility.DisplayDialog("Complete", "Difficulty Selection Screen generated!", "OK");
        }

        static GameObject CreateNGUIPanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);
            
            // Add UIPanel component (requires NGUI)
            var uiPanel = panel.AddComponent<UIPanel>();
            uiPanel.depth = 0;
            uiPanel.clipping = UIDrawCall.Clipping.None;

            return panel;
        }

        static void GenerateHeader(Transform parent, CSSParser parser)
        {
            // #level_header from CSS
            var headerRule = CSSParserExtensions.GetRule(parser, "#level_header");
            if (headerRule != null)
            {
                GameObject header = CreateNGUISprite(parent, "Header", headerRule);
                // Position and size are set by CreateNGUISprite
            }

            // #level_header_btn (back button)
            var btnRule = CSSParserExtensions.GetRule(parser, "#level_header_btn");
            if (btnRule != null)
            {
                GameObject backBtn = CreateNGUIButton(parent, "BackButton", btnRule);
            }
        }

        static void GenerateDifficultyButtons(Transform parent, CSSParser parser)
        {
            // Create container for buttons
            GameObject buttonContainer = new GameObject("ButtonContainer");
            buttonContainer.transform.SetParent(parent);
            
            // Add UIGrid for layout
            var grid = buttonContainer.AddComponent<UIGrid>();
            grid.arrangement = UIGrid.Arrangement.Horizontal;
            grid.maxPerLine = 2; // 2 columns
            grid.cellWidth = 154 * SCALE_FACTOR;
            grid.cellHeight = 104 * SCALE_FACTOR;

            // Create 6 difficulty buttons
            string[] buttonIds = {
                "#level_list_lv-01", "#level_list_lv-02", "#level_list_lv-03",
                "#level_list_lv-04", "#level_list_lv-05", "#level_list_lv-06"
            };

            foreach (string buttonId in buttonIds)
            {
                var rule = CSSParserExtensions.GetRule(parser, buttonId);
                if (rule != null)
                {
                    GameObject btn = CreateNGUIButton(buttonContainer.transform, buttonId.Replace("#", ""), rule);
                }
            }

            // Reposition grid
            grid.Reposition();
        }

        static void GenerateStatusDisplay(Transform parent, CSSParser parser)
        {
            var statusRule = CSSParserExtensions.GetRule(parser, "#issue_status");
            if (statusRule != null)
            {
                GameObject status = CreateNGUISprite(parent, "StatusDisplay", statusRule);
            }
        }

        static GameObject CreateNGUISprite(Transform parent, string name, CSSRule rule)
        {
            GameObject spriteObj = new GameObject(name);
            spriteObj.transform.SetParent(parent);

            // Add UISprite component
            var sprite = spriteObj.AddComponent<UISprite>();
            
            // Set size
            Vector2 size = rule.ConvertToUnitySize();
            sprite.width = Mathf.RoundToInt(size.x);
            sprite.height = Mathf.RoundToInt(size.y);

            // Set position
            Vector2 pos = rule.ConvertToUnityPosition();
            spriteObj.transform.localPosition = new Vector3(pos.x, pos.y, 0);

            // Load sprite from atlas or texture
            LoadSpriteTexture(sprite, rule.backgroundImage);

            return spriteObj;
        }

        static GameObject CreateNGUIButton(Transform parent, string name, CSSRule rule)
        {
            // Create sprite first
            GameObject btnObj = CreateNGUISprite(parent, name, rule);
            
            // Add UIButton component
            var button = btnObj.AddComponent<UIButton>();
            button.hover = Color.white;
            button.pressed = new Color(0.8f, 0.8f, 0.8f);
            button.disabledColor = new Color(0.5f, 0.5f, 0.5f);

            // Add collider for clicking
            var collider = btnObj.AddComponent<BoxCollider>();
            collider.size = new Vector3(rule.width * SCALE_FACTOR, rule.height * SCALE_FACTOR, 0);

            return btnObj;
        }

        static void LoadSpriteTexture(UISprite sprite, string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return;

            // Convert CSS path to Unity asset path
            // CSS: "img/C-1/C1_btn_A_01.png"
            // Unity: "Assets/Baduk_Drill/Resources/IgodrillAssets/css/img/C-1/C1_btn_A_01.png"
            
            string assetPath = $"Assets/Baduk_Drill/Resources/IgodrillAssets/css/{imagePath}";
            
            // Try to load as texture
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (texture != null)
            {
                // Create sprite from texture
                sprite.atlas = null; // We'll need to set up an atlas, or use UITexture instead
                // For now, use UITexture
                var textureComp = sprite.gameObject.AddComponent<UITexture>();
                textureComp.mainTexture = texture;
                textureComp.width = sprite.width;
                textureComp.height = sprite.height;
                UnityEngine.Object.DestroyImmediate(sprite); // Remove UISprite, use UITexture instead
            }
            else
            {
                Debug.LogWarning($"Could not load texture: {assetPath}");
            }
        }
    }

    // Extended CSSParser - add GetRule method
    public static class CSSParserExtensions
    {
        public static CSSRule GetRule(this CSSParser parser, string selector)
        {
            if (parser.rules.ContainsKey(selector))
            {
                return parser.rules[selector];
            }
            return null;
        }
    }
}

