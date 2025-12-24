using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace BadukDrill
{
    /// <summary>
    /// Decodes GFS and GF5 problem data files
    /// </summary>
    public static class ProblemDataDecoder
    {
        // Level directory names (maps to DrillDifficulty enum) - Japanese folder names
        private static readonly string[] levelDirs = new string[]
        {
            "１入門初級者編",    // Beginner (0)
            "２中級者編",        // Intermediate (1)
            "３上級者編",        // Advanced (2)
            "４有段者編Ⅰ",       // DanPlayer1 (3)
            "５有段者編Ⅱ",       // DanPlayer2 (4)
            "６高段者編"         // HighDan (5)
        };
        
        // Category directory names (maps to ProblemType enum) - Japanese folder names
        private static readonly string[] categoryDirs = new string[]
        {
            "１布石",      // Fuseki (0) - uses .gfs
            "２詰碁",      // Tsumego (1) - uses .gf5
            "３手筋",      // Tesuji (2) - uses .gf5
            "４ヨセ",      // Yose (3) - uses .gf5
            "５攻め合い"   // Semeai (4) - uses .gf5
        };
        
        // Board type mapping (from file value to internal board number 1-5)
        private static readonly Dictionary<int, int> boardTypeMap = new Dictionary<int, int>
        {
            { 1, 1 },   // 19x19 full board
            { 2, 2 },   // 13x13 board
            { 3, 3 },   // 13x13 board (right-top)
            { 4, 4 },   // 13x13 board (right-bottom)
            { 5, 5 },   // 13x13 board (left-bottom)
            { 8, 1 },   // Same as 1
            { 9, 2 },   // Same as 2
            { 10, 3 },  // Same as 3
            { 11, 4 },  // Same as 4
            { 12, 5 }   // Same as 5
        };
        
        /// <summary>
        /// Represents decoded problem data
        /// </summary>
        public class DecodedProblem
        {
            public int boardType;              // 1-5 (Board-01 through Board-05)
            public int firstColor;             // 1 = Black, 2 = White
            public string description;         // Problem description (with @@ as line breaks)
            public int answerNumber;           // Answer number (GFS only, -1 for GF5)
            public List<int> blackStones;     // Black stone positions
            public List<int> whiteStones;      // White stone positions
            public List<MarkData> marks;       // Mark data (A-F, etc.)
            public List<RouteData> routes;     // Answer routes (GFS and GF5)
            
            public DecodedProblem()
            {
                blackStones = new List<int>();
                whiteStones = new List<int>();
                marks = new List<MarkData>();
                routes = new List<RouteData>();
            }
        }
        
        /// <summary>
        /// Represents an answer route (for GFS and GF5 files)
        /// </summary>
        public class RouteData
        {
            public List<int> moves = new List<int>();          // Move coordinates (end with 999)
            public List<MarkData> routeMarks = new List<MarkData>(); // Marks specific to this route (if any)
            public string description;                         // Route-specific description
        }
        
        /// <summary>
        /// Represents a mark on the board
        /// </summary>
        public class MarkData
        {
            public int code;      // Mark code (500-505 for A-F)
            public int position;  // Board position
            
            public MarkData(int code, int position)
            {
                this.code = code;
                this.position = position;
            }
            
            /// <summary>
            /// Gets the character for mark codes 500-505 (A-F)
            /// </summary>
            public char GetCharacter()
            {
                if (code >= 500 && code <= 505)
                {
                    return (char)('A' + (code - 500));
                }
                return '?';
            }
        }
        
        /// <summary>
        /// Gets the file path for a problem data file
        /// </summary>
        public static string GetProblemFilePath(DrillDifficulty difficulty, ProblemType type, int problemNumber)
        {
            int levelIndex = (int)difficulty;
            int categoryIndex = (int)type;
            
            if (levelIndex < 0 || levelIndex >= levelDirs.Length)
            {
                Debug.LogError($"ProblemDataDecoder: Invalid difficulty index: {levelIndex}");
                return null;
            }
            
            if (categoryIndex < 0 || categoryIndex >= categoryDirs.Length)
            {
                Debug.LogError($"ProblemDataDecoder: Invalid problem type index: {categoryIndex}");
                return null;
            }
            
            string levelDir = levelDirs[levelIndex];
            string categoryDir = categoryDirs[categoryIndex];
            string extension = (type == ProblemType.Fuseki) ? "gfs" : "gf5";
            string fileName = $"{problemNumber:D4}.{extension}";
            
            // Path relative to Resources folder: Assets/Baduk_Drill/Resources/IgodrillAssets/database/...
            // Resources.Load path: IgodrillAssets/database/... (without .gfs/.gf5 extension for TextAsset)
            string path = $"IgodrillAssets/database/{levelDir}/{categoryDir}/{problemNumber:D4}";
            
            return path;
        }
        
        /// <summary>
        /// Loads and decodes a problem data file
        /// </summary>
        public static DecodedProblem LoadProblem(DrillDifficulty difficulty, ProblemType type, int problemNumber)
        {
            string filePath = GetProblemFilePath(difficulty, type, problemNumber);
            if (filePath == null)
            {
                return null;
            }
            
            // Try loading from Resources
            // Note: Unity TextAsset loading requires the file to be imported as TextAsset
            // If that doesn't work, we'll need to use File.ReadAllBytes with Application.dataPath
            TextAsset textAsset = Resources.Load<TextAsset>(filePath);
            byte[] fileBytes = null;
            
            if (textAsset != null)
            {
                fileBytes = textAsset.bytes;
                Debug.Log($"ProblemDataDecoder: Loaded problem {problemNumber} from Resources: {filePath} ({fileBytes.Length} bytes)");
            }
            else
            {
                // Fallback: Try loading directly from file system
                string fullPath = System.IO.Path.Combine(Application.dataPath, "Baduk_Drill", "Resources", filePath);
                string extension = (type == ProblemType.Fuseki) ? ".gfs" : ".gf5";
                fullPath = fullPath + extension;
                
                Debug.Log($"ProblemDataDecoder: Resources.Load failed, trying file system: {fullPath}");
                
                if (System.IO.File.Exists(fullPath))
                {
                    fileBytes = System.IO.File.ReadAllBytes(fullPath);
                    Debug.Log($"ProblemDataDecoder: Loaded problem {problemNumber} from file system: {fullPath} ({fileBytes.Length} bytes)");
                }
                else
                {
                    Debug.LogError($"ProblemDataDecoder: Could not load problem file: {filePath} (tried: {fullPath})");
                    Debug.LogError($"ProblemDataDecoder: File does not exist. Check if problem {problemNumber} exists for {difficulty}, {type}");
                    return null;
                }
            }
            
            // Convert from Shift-JIS to UTF-8
            string text = ConvertShiftJISToUTF8(fileBytes);
            if (text == null)
            {
                Debug.LogError($"ProblemDataDecoder: Failed to convert encoding for: {filePath}");
                return null;
            }
            
            // Normalize line endings
            text = NormalizeLineEndings(text);
            
            // Split into lines
            string[] lines = text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            
            // Decode based on file type
            if (type == ProblemType.Fuseki)
            {
                return DecodeGFS(lines);
            }
            else
            {
                return DecodeGF5(lines);
            }
        }
        
        /// <summary>
        /// Decodes a GFS file (Fuseki problems)
        /// </summary>
        private static DecodedProblem DecodeGFS(string[] lines)
        {
            DecodedProblem problem = new DecodedProblem();
            
            if (lines.Length < 8)
            {
                Debug.LogError($"ProblemDataDecoder: GFS file has insufficient lines ({lines.Length} lines, need at least 8)");
                if (lines.Length > 0)
                {
                    Debug.LogError($"ProblemDataDecoder: First few lines: {string.Join(" | ", lines, 0, Mathf.Min(5, lines.Length))}");
                }
                return null;
            }
            
            // Line 0: Board Type
            if (!int.TryParse(lines[0], out problem.boardType))
            {
                Debug.LogError("ProblemDataDecoder: Invalid board type in GFS file");
                return null;
            }
            problem.boardType = MapBoardType(problem.boardType);
            
            // Line 1: First Color
            if (!int.TryParse(lines[1], out problem.firstColor))
            {
                Debug.LogError("ProblemDataDecoder: Invalid first color in GFS file");
                return null;
            }
            
            // Line 2: Description
            problem.description = lines[2];
            
            // Line 3: Answer Number
            if (!int.TryParse(lines[3], out problem.answerNumber))
            {
                Debug.LogError("ProblemDataDecoder: Invalid answer number in GFS file");
                return null;
            }
            
            // Line 4: Black Stones
            if (lines.Length > 4)
            {
                problem.blackStones = ParseCoordinateList(lines[4], ',');
                Debug.Log($"ProblemDataDecoder: GFS - Line 4 (Black Stones): '{lines[4]}' -> Parsed {problem.blackStones.Count} black stones");
            }
            else
            {
                Debug.LogError("ProblemDataDecoder: GFS file missing line 4 (Black Stones)");
                problem.blackStones = new List<int>();
            }
            
            // Line 5: White Stones
            if (lines.Length > 5)
            {
                problem.whiteStones = ParseCoordinateList(lines[5], ',');
                Debug.Log($"ProblemDataDecoder: GFS - Line 5 (White Stones): '{lines[5]}' -> Parsed {problem.whiteStones.Count} white stones");
            }
            else
            {
                Debug.LogError("ProblemDataDecoder: GFS file missing line 5 (White Stones)");
                problem.whiteStones = new List<int>();
            }
            
            // Line 6: Marks
            if (lines.Length > 6)
            {
                problem.marks = ParseMarkList(lines[6]);
                Debug.Log($"ProblemDataDecoder: GFS - Parsed {problem.marks.Count} marks");
            }
            else
            {
                problem.marks = new List<MarkData>();
            }
            
            // Line 7+: Answer Routes (moves + marks + description per route)
            ParseGfsRoutes(lines, 7, problem);
            
            return problem;
        }

        /// <summary>
        /// Parses answer routes starting at the given line index.
        /// Works for both GFS (starts at line 7) and GF5 (starts at line 6) files.
        /// Format:
        ///   startIndex: number of routes (int)
        ///   for each route:
        ///     moves line   (comma separated, terminated by 999)
        ///     marks line   (colon separated CODE,POS pairs terminated by 999) - optional
        ///     description  (string)
        /// </summary>
        private static void ParseGfsRoutes(string[] lines, int startIndex, DecodedProblem problem)
        {
            if (lines.Length <= startIndex) return;
            
            if (!int.TryParse(lines[startIndex], out int routeCount))
            {
                Debug.LogWarning($"ProblemDataDecoder: Could not parse route count from line {startIndex} ('{lines[startIndex]}'), skipping routes.");
                return;
            }
            
            int cursor = startIndex + 1;
            for (int i = 0; i < routeCount; i++)
            {
                if (cursor >= lines.Length) break;
                
                RouteData route = new RouteData();
                
                // Moves
                route.moves = ParseCoordinateList(lines[cursor], ',');
                cursor++;
                
                // Marks (optional)
                if (cursor < lines.Length)
                {
                    route.routeMarks = ParseMarkList(lines[cursor]);
                    cursor++;
                }
                
                // Description (optional)
                if (cursor < lines.Length)
                {
                    route.description = lines[cursor];
                    cursor++;
                }
                
                problem.routes.Add(route);
            }
        }
        
        /// <summary>
        /// Decodes a GF5 file (other problem types)
        /// </summary>
        private static DecodedProblem DecodeGF5(string[] lines)
        {
            DecodedProblem problem = new DecodedProblem();
            
            if (lines.Length < 7)
            {
                Debug.LogError("ProblemDataDecoder: GF5 file has insufficient lines");
                return null;
            }
            
            // Line 0: Board Type
            if (!int.TryParse(lines[0], out problem.boardType))
            {
                Debug.LogError("ProblemDataDecoder: Invalid board type in GF5 file");
                return null;
            }
            problem.boardType = MapBoardType(problem.boardType);
            
            // Line 1: First Color
            if (!int.TryParse(lines[1], out problem.firstColor))
            {
                Debug.LogError("ProblemDataDecoder: Invalid first color in GF5 file");
                return null;
            }
            
            // Line 2: Description
            problem.description = lines[2];
            
            // GF5 has no answer number
            problem.answerNumber = -1;
            
            // Line 3: Black Stones
            if (lines.Length > 3)
            {
                problem.blackStones = ParseCoordinateList(lines[3], ',');
                Debug.Log($"ProblemDataDecoder: GF5 - Line 3 (Black Stones): '{lines[3]}' -> Parsed {problem.blackStones.Count} black stones");
            }
            else
            {
                Debug.LogError("ProblemDataDecoder: GF5 file missing line 3 (Black Stones)");
                problem.blackStones = new List<int>();
            }
            
            // Line 4: White Stones
            if (lines.Length > 4)
            {
                problem.whiteStones = ParseCoordinateList(lines[4], ',');
                Debug.Log($"ProblemDataDecoder: GF5 - Line 4 (White Stones): '{lines[4]}' -> Parsed {problem.whiteStones.Count} white stones");
            }
            else
            {
                Debug.LogError("ProblemDataDecoder: GF5 file missing line 4 (White Stones)");
                problem.whiteStones = new List<int>();
            }
            
            // Line 5: Marks
            if (lines.Length > 5)
            {
                problem.marks = ParseMarkList(lines[5]);
                Debug.Log($"ProblemDataDecoder: GF5 - Parsed {problem.marks.Count} marks");
            }
            else
            {
                problem.marks = new List<MarkData>();
            }
            
            // Line 6+: Answer Routes (same format as GFS, but starting at line 6 instead of line 7)
            ParseGfsRoutes(lines, 6, problem);
            Debug.Log($"ProblemDataDecoder: GF5 - Parsed {problem.routes.Count} routes");
            
            return problem;
        }
        
        /// <summary>
        /// Maps board type from file value to internal board number (1-5)
        /// </summary>
        private static int MapBoardType(int fileBoardType)
        {
            if (boardTypeMap.ContainsKey(fileBoardType))
            {
                return boardTypeMap[fileBoardType];
            }
            Debug.LogWarning($"ProblemDataDecoder: Unknown board type {fileBoardType}, defaulting to 1");
            return 1;
        }
        
        /// <summary>
        /// Parses a comma-separated list of coordinates
        /// </summary>
        private static List<int> ParseCoordinateList(string line, char separator)
        {
            List<int> coordinates = new List<int>();
            if (string.IsNullOrEmpty(line)) return coordinates;
            
            string[] parts = line.Split(separator);
            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (trimmed == "999" || string.IsNullOrEmpty(trimmed))
                {
                    break; // End marker
                }
                
                if (int.TryParse(trimmed, out int coord))
                {
                    coordinates.Add(coord);
                }
            }
            
            return coordinates;
        }
        
        /// <summary>
        /// Parses a colon-separated list of marks (format: CODE,COORD:CODE,COORD:999)
        /// </summary>
        private static List<MarkData> ParseMarkList(string line)
        {
            List<MarkData> marks = new List<MarkData>();
            if (string.IsNullOrEmpty(line)) return marks;
            
            string[] parts = line.Split(':');
            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (trimmed == "999" || string.IsNullOrEmpty(trimmed))
                {
                    break; // End marker
                }
                
                string[] markParts = trimmed.Split(',');
                if (markParts.Length >= 2)
                {
                    if (int.TryParse(markParts[0].Trim(), out int code) &&
                        int.TryParse(markParts[1].Trim(), out int position))
                    {
                        marks.Add(new MarkData(code, position));
                    }
                }
            }
            
            return marks;
        }
        
        /// <summary>
        /// Converts Shift-JIS encoded bytes to UTF-8 string
        /// </summary>
        private static string ConvertShiftJISToUTF8(byte[] bytes)
        {
            try
            {
                // Try to get Shift-JIS encoding
                Encoding shiftJIS = Encoding.GetEncoding("shift_jis");
                string text = shiftJIS.GetString(bytes);
                return text;
            }
            catch (Exception e)
            {
                Debug.LogError($"ProblemDataDecoder: Failed to convert Shift-JIS encoding: {e.Message}");
                // Fallback: try UTF-8
                try
                {
                    return Encoding.UTF8.GetString(bytes);
                }
                catch
                {
                    return null;
                }
            }
        }
        
        /// <summary>
        /// Normalizes line endings to \r\n
        /// </summary>
        private static string NormalizeLineEndings(string text)
        {
            text = text.Replace("\r\n", "\n");
            text = text.Replace("\r", "\n");
            text = text.Replace("\n", "\r\n");
            return text;
        }
        
        /// <summary>
        /// Converts description text, replacing @@ with line breaks
        /// </summary>
        public static string FormatDescription(string description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return "";
            }
            // Replace @@ with newline (NGUI UILabel will handle it)
            return description.Replace("@@", "\n");
        }
    }
}

