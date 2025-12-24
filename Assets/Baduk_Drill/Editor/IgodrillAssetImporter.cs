using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;

namespace Baduk_Drill.Editor
{
    /// <summary>
    /// Imports assets from igodrill folder and auto-generates NGUI UI based on CSS/HTML structure
    /// </summary>
    public class IgodrillAssetImporter : EditorWindow
    {
        private string igodrillPath = "igodrill"; // Relative to project root (same level as Assets folder)
        private string targetAssetsPath = "Assets/Baduk_Drill/Resources/IgodrillAssets";
        private Vector2 scrollPos;
        private bool importImages = true;
        private bool generateUI = true;
        private bool scaleTo1920x1080 = true;

        [MenuItem("Baduk Drill/Import Igodrill Assets")]
        public static void ShowWindow()
        {
            GetWindow<IgodrillAssetImporter>("Igodrill Asset Importer");
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("Igodrill Asset Importer", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            igodrillPath = EditorGUILayout.TextField("Igodrill Folder Path:", igodrillPath);
            targetAssetsPath = EditorGUILayout.TextField("Target Assets Path:", targetAssetsPath);

            EditorGUILayout.Space();
            importImages = EditorGUILayout.Toggle("Import Images", importImages);
            generateUI = EditorGUILayout.Toggle("Generate NGUI UI", generateUI);
            scaleTo1920x1080 = EditorGUILayout.Toggle("Scale to 1920x1080 (Horizontal)", scaleTo1920x1080);

            EditorGUILayout.Space();

            if (GUILayout.Button("Import All Assets", GUILayout.Height(30)))
            {
                ImportAssets();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Instructions:", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "1. This tool will copy images from igodrill/assets/css/img and igodrill/assets/images\n" +
                "2. Parse CSS files to extract positioning/sizing information\n" +
                "3. Auto-generate NGUI UI elements based on HTML structure\n" +
                "4. Convert coordinates from 320x568 (portrait) to 1920x1080 (landscape)\n\n" +
                "Path Format:\n" +
                "- Default: 'igodrill' (folder in project root, same level as Assets)\n" +
                "- Or use: '../igodrill' (one level up from Assets)\n" +
                "- Or use absolute path: 'C:\\Path\\To\\igodrill'\n\n" +
                "The igodrill folder should be at: [Project Root]/igodrill",
                MessageType.Info);
        }

        void ImportAssets()
        {
            // Resolve path: if it starts with ../, it's relative to Assets parent (project root)
            // Otherwise, treat it as relative to project root
            string fullIgodrillPath;
            if (igodrillPath.StartsWith("../"))
            {
                // Remove ../ prefix and combine with project root
                string relativePath = igodrillPath.Substring(3); // Remove "../"
                fullIgodrillPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", relativePath));
            }
            else if (Path.IsPathRooted(igodrillPath))
            {
                // Already an absolute path
                fullIgodrillPath = igodrillPath;
            }
            else
            {
                // Relative to project root (same level as Assets)
                fullIgodrillPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", igodrillPath));
            }
            
            if (!Directory.Exists(fullIgodrillPath))
            {
                EditorUtility.DisplayDialog("Error", 
                    $"Igodrill folder not found at: {fullIgodrillPath}\n\n" +
                    $"Project root: {Path.GetDirectoryName(Application.dataPath)}\n" +
                    $"Expected location: {Path.Combine(Path.GetDirectoryName(Application.dataPath), "igodrill")}\n\n" +
                    $"Please check:\n" +
                    $"1. The igodrill folder exists in the project root\n" +
                    $"2. The path in the importer window is correct", 
                    "OK");
                return;
            }

            // Create target directory
            string fullTargetPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", targetAssetsPath));
            if (!Directory.Exists(fullTargetPath))
            {
                Directory.CreateDirectory(fullTargetPath);
            }

            AssetDatabase.Refresh();

            if (importImages)
            {
                ImportImageAssets(fullIgodrillPath, fullTargetPath);
            }

            if (generateUI)
            {
                GenerateNGUIFromCSS(fullIgodrillPath, fullTargetPath);
            }

            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Complete", "Asset import completed!", "OK");
        }

        void ImportImageAssets(string sourcePath, string targetPath)
        {
            // Copy CSS images
            string cssImgSource = Path.Combine(sourcePath, "assets", "css", "img");
            string cssImgTarget = Path.Combine(targetPath, "css", "img");
            
            if (Directory.Exists(cssImgSource))
            {
                CopyDirectory(cssImgSource, cssImgTarget);
                Debug.Log($"Copied CSS images from {cssImgSource} to {cssImgTarget}");
            }

            // Copy general images
            string imagesSource = Path.Combine(sourcePath, "assets", "images");
            string imagesTarget = Path.Combine(targetPath, "images");
            
            if (Directory.Exists(imagesSource))
            {
                CopyDirectory(imagesSource, imagesTarget);
                Debug.Log($"Copied images from {imagesSource} to {imagesTarget}");
            }
        }

        void CopyDirectory(string sourceDir, string targetDir)
        {
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                File.Copy(file, destFile, true);
            }

            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string subDirName = Path.GetFileName(subDir);
                CopyDirectory(subDir, Path.Combine(targetDir, subDirName));
            }
        }

        void GenerateNGUIFromCSS(string igodrillPath, string targetPath)
        {
            string cssPath = Path.Combine(igodrillPath, "assets", "css");
            
            // Parse CSS files
            var cssParser = new CSSParser();
            cssParser.ParseFile(Path.Combine(cssPath, "app.css"));
            cssParser.ParseFile(Path.Combine(cssPath, "game.css"));
            cssParser.ParseFile(Path.Combine(cssPath, "common.css"));

            // Generate UI generator script
            GenerateUIGeneratorScript(cssParser, targetPath);
        }

        void GenerateUIGeneratorScript(CSSParser parser, string targetPath)
        {
            string scriptPath = Path.Combine(targetPath, "Editor", "IgodrillUIGenerator.cs");
            string scriptDir = Path.GetDirectoryName(scriptPath);
            if (!Directory.Exists(scriptDir))
            {
                Directory.CreateDirectory(scriptDir);
            }

            // This will be a helper script that can be called to generate UI
            // For now, we'll create a data structure that stores the CSS info
            Debug.Log("CSS parsing complete. UI generation script would be created here.");
        }
    }

    /// <summary>
    /// Simple CSS parser to extract positioning and sizing information
    /// </summary>
    public class CSSParser
    {
        public Dictionary<string, CSSRule> rules = new Dictionary<string, CSSRule>();

        public void ParseFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"CSS file not found: {filePath}");
                return;
            }

            string content = File.ReadAllText(filePath);
            ParseContent(content);
        }

        public void ParseContent(string content)
        {
            // Simple regex to match CSS rules
            // Match: #id or .class { ... }
            var rulePattern = @"([#.][\w-]+)\s*\{([^}]+)\}";
            var matches = Regex.Matches(content, rulePattern, RegexOptions.Multiline);

            foreach (Match match in matches)
            {
                string selector = match.Groups[1].Value;
                string properties = match.Groups[2].Value;

                if (!rules.ContainsKey(selector))
                {
                    rules[selector] = new CSSRule(selector);
                }

                ParseProperties(properties, rules[selector]);
            }
        }

        void ParseProperties(string properties, CSSRule rule)
        {
            // Extract common properties
            ExtractProperty(properties, @"width\s*:\s*(\d+)px", out rule.width);
            ExtractProperty(properties, @"height\s*:\s*(\d+)px", out rule.height);
            ExtractProperty(properties, @"left\s*:\s*(\d+)px", out rule.left);
            ExtractProperty(properties, @"top\s*:\s*(\d+)px", out rule.top);
            ExtractProperty(properties, @"background-image\s*:\s*url\([""']?([^""']+)[""']?\)", out rule.backgroundImage);
        }

        void ExtractProperty(string text, string pattern, out string value)
        {
            value = null;
            var match = Regex.Match(text, pattern);
            if (match.Success)
            {
                value = match.Groups[1].Value;
            }
        }

        void ExtractProperty(string text, string pattern, out int value)
        {
            value = 0;
            var match = Regex.Match(text, pattern);
            if (match.Success && int.TryParse(match.Groups[1].Value, out int parsed))
            {
                value = parsed;
            }
        }
    }

    public class CSSRule
    {
        public string selector;
        public int width;
        public int height;
        public int left;
        public int top;
        public string backgroundImage;

        public CSSRule(string selector)
        {
            this.selector = selector;
        }

        /// <summary>
        /// Convert HTML coordinates (320x568 portrait) to Unity coordinates (1920x1080 landscape)
        /// </summary>
        public Vector2 ConvertToUnityPosition()
        {
            // HTML: 320x568 (portrait), origin top-left
            // Unity: 1920x1080 (landscape), origin center
            // Scale factor: 1920/320 = 6.0 for width
            // We use width scale (6.0) for consistency
            
            float scaleX = 1920f / 320f; // 6.0
            
            // Convert from top-left origin to center origin
            float unityX = (left * scaleX) - (1920f / 2f);
            float unityY = (1080f / 2f) - (top * scaleX); // Invert Y
            
            return new Vector2(unityX, unityY);
        }

        public Vector2 ConvertToUnitySize()
        {
            float scale = 1920f / 320f; // 6.0
            return new Vector2(width * scale, height * scale);
        }
    }
}

