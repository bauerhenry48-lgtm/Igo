# GFS and GF5 File Decoding Guide

## Overview

The `.gfs` and `.gf5` files are text-based format files used to store Go (Baduk) problem data in the Igodrill system. These files are encoded in **Shift-JIS (SJIS)** character encoding and contain structured data representing Go board positions, moves, and problem information.

## File Format Differences

- **`.gfs` files**: Used for **Fuseki (Opening)** problems (category ID = 1)
- **`.gf5` files**: Used for other problem types:
  - **Tumego (Life and Death)** - category ID = 2
  - **Tesuji (Tactics)** - category ID = 3
  - **Yose (Endgame)** - category ID = 4
  - **Semeai (Capturing Race)** - category ID = 5

## File Structure

Both file formats use a **line-based structure** where each line represents a specific piece of data. Lines are separated by `\r\n` (CRLF).

### Common Structure (Both GFS and GF5)

```
Line 0: Board Type (integer)
Line 1: First Color (1 = Black, 2 = White)
Line 2: Problem Description (text with @@ as line breaks)
Line 3+: Problem-specific data
```

### GFS File Structure (Fuseki/Opening Problems)

```
Line 0: Board Type (integer)
Line 1: First Color (1 = Black, 2 = White)
Line 2: Problem Description (text with @@ as line breaks)
Line 3: Answer Number (integer) - indicates which answer is correct
Line 4: Black Stones (comma-separated coordinates, ending with 999)
Line 5: White Stones (comma-separated coordinates, ending with 999)
Line 6: Marks (colon-separated mark data, ending with 999)
Line 7: Route Count (integer) - number of answer routes
Line 8+: Answer Routes (3 lines per route)
  - Route N, Line 0: Stone coordinates (comma-separated, ending with 999)
  - Route N, Line 1: Mark coordinates (colon-separated, ending with 999)
  - Route N, Line 2: Route description text
```

### GF5 File Structure (Other Problem Types)

```
Line 0: Board Type (integer)
Line 1: First Color (1 = Black, 2 = White)
Line 2: Problem Description (text with @@ as line breaks)
Line 3: Black Stones (comma-separated coordinates, ending with 999)
Line 4: White Stones (comma-separated coordinates, ending with 999)
Line 5: Marks (colon-separated mark data, ending with 999)
Line 6: Route Count (integer) - number of answer routes
Line 7+: Answer Routes (3 lines per route)
  - Route N, Line 0: Stone coordinates (comma-separated, ending with 999)
  - Route N, Line 1: Mark coordinates (colon-separated, ending with 999)
  - Route N, Line 2: Route description text
```

## Decoding Process

The decoding is performed in PHP by the `convertQuestion()` function in `igodrill/lib/main.php` (lines 325-464).

### Step-by-Step Decoding Process

1. **File Reading**
   ```php
   $text = @file_get_contents($fname);
   $text = mb_convert_encoding($text, 'UTF-8', 'SJIS');  // Convert from Shift-JIS to UTF-8
   $text = cnvCRLF($text);  // Normalize line endings to \r\n
   $text = explode("\r\n", $text);  // Split into array of lines
   ```

2. **Board Type Mapping**
   ```php
   $tbl_board_type = array(
       1 => 1,   // 19x19 full board
       2 => 2,   // 13x13 board
       3 => 3,   // 13x13 board (right-top)
       4 => 4,   // 13x13 board (right-bottom)
       5 => 5,   // 13x13 board (left-bottom)
       8 => 1,   // Same as 1
       9 => 2,   // Same as 2
       10 => 3,  // Same as 3
       11 => 4,  // Same as 4
       12 => 5   // Same as 5
   );
   ```

3. **Index Determination**
   - **GFS files**: Answer number is at index 3
   - **GF5 files**: No answer number (always -1)

4. **Stone Coordinate Parsing**
   ```php
   // Black stones
   $tmp1 = explode(',', $text[$q_idx_first_black]);
   for ($i=0; $i < count($tmp1)-1; $i++) {  // Exclude trailing 999
       $black_stone[] = $tmp1[$i];
   }
   
   // White stones (same process)
   // Marks use ':' separator instead of ','
   ```

5. **Answer Route Parsing** (for game mode)
   ```php
   for ($j=$q_idx_route_start; $j < count($text); $j += 3) {
       if ($text[$j + 0] == '') break;
       
       // Parse stone coordinates
       $tmp1 = explode(',', $text[$j + 0]);
       for ($i=0; $i < count($tmp1)-1; $i++) {
           if ($tmp1[$i] == 777) {
               $r_odd = true;  // Special flag for odd situations
               break;
           }
           $r_stone[] = $tmp1[$i];
       }
       
       // Parse mark coordinates
       $tmp1 = explode(':', $text[$j + 1]);
       for ($i=0; $i < count($tmp1)-1; $i++) {
           $r_mark[] = $tmp1[$i];
       }
       
       // Route description
       $r_detail = $text[$j + 2];
   }
   ```

## Coordinate System

Coordinates are represented as **3-digit numbers** (e.g., "043", "075", "195"):

- Format: `YYX` where:
  - `Y` = Y coordinate (row, 0-19)
  - `X` = X coordinate (column, 0-19)
- Example: `043` = row 0, column 43 (but typically row 0, column 4, row 3)
- Actually: The coordinate system uses a **20x20 grid** internally:
  - Position = `(Y * 20) + X`
  - Example: Position `043` = `(0 * 20) + 43` = 43
  - But in practice, coordinates are stored as 3-digit strings: `000` to `400`

### Coordinate Conversion

The JavaScript code in `quiz.js` shows how coordinates are used:
```javascript
// Cell ID format: "cell-043"
// Position calculation: (y * 20) + x
var no = (y+g_ofsY) * 20 + (x+g_ofsX);
var cellId = ('00' + no).substr(-3);  // Pad to 3 digits
```

## Mark System

Marks are represented as **3-digit codes** followed by coordinates:

- Format: `CODE,COORD:CODE,COORD:999`
- Mark codes:
  - `500-505`: Letters A-F (Ａ, Ｂ, Ｃ, Ｄ, Ｅ, Ｆ)
  - `600-604`: Japanese characters (あ, い, う, え, お)
  - `700-706`: Symbols (▲, ■, ×, ←, →, ↑, ↓)

Example: `500,065:501,162:999`
- `500,065` = Mark "Ａ" at position 065
- `501,162` = Mark "Ｂ" at position 162

## Special Values

- **`999`**: End-of-list marker (terminates coordinate lists)
- **`777`**: Special flag indicating an "odd" situation (e.g., Ko, Seki, or pass)
- **`@@`**: Line break marker in description text (converted to `<br>` in HTML)

## Example File Decoding

### GFS Example (0001.gfs - Fuseki problem)

```
8          → Board type 8 → maps to 1 (19x19 board)
1          → First color: 1 (Black)
黒番です。@@次の一手はＡ、Ｂのどちらが良いでしょう。  → Description
1          → Answer number: 1 (first answer is correct)
043,075,195,243,262,276,283,999  → Black stone positions
082,282,302,313,315,323,325,999  → White stone positions
500,065:501,162:999              → Marks (A at 065, B at 162)
2          → 2 answer routes
065,142,999                      → Route 0: Stone moves
999                              → Route 0: No marks
残念でした。@@黒１は方向違いです。@@白２と打たれると右下隅の白２子の顔が立ちます。  → Route 0 description
162,063,044,042,022,041,047,999  → Route 1: Stone moves
999                              → Route 1: No marks
黒１はヒラキとハサミを兼ねた好点です。@@黒７まで定石の進行で黒不満のない布石です。  → Route 1 description
```

### GF5 Example (0001.gf5 - Tumego problem)

```
3          → Board type 3 → maps to 3 (13x13 right-top)
1          → First color: 1 (Black)
黒番です。@@白を取ってください。  → Description
034,035,052,053,056,072,076,077,092,097,112,117,133,134,135,136,999  → Black stones
054,055,073,075,093,096,113,114,115,116,999  → White stones
999        → No marks
3          → 3 answer routes
094,999    → Route 0: Stone move
999        → Route 0: No marks
@@黒１で三目ナカデです。  → Route 0 description
074,094,999  → Route 1: Stone moves
999        → Route 1: No marks
@@残念でした。  → Route 1 description
095,094,999  → Route 2: Stone moves
999        → Route 2: No marks
@@残念でした。  → Route 2 description
```

## Implementation in Unity (C#)

To decode these files in Unity, you would need to:

1. **Read the file as bytes** and convert from Shift-JIS to UTF-8:
   ```csharp
   byte[] bytes = File.ReadAllBytes(filePath);
   string text = Encoding.GetEncoding("shift_jis").GetString(bytes);
   ```

2. **Normalize line endings**:
   ```csharp
   text = text.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
   ```

3. **Split into lines**:
   ```csharp
   string[] lines = text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
   ```

4. **Parse according to file type** (GFS vs GF5) using the structure described above.

5. **Convert coordinates** from string format to board positions:
   ```csharp
   int position = int.Parse(coordinateString);
   int x = position % 20;
   int y = position / 20;
   ```

## Key Points

1. **Character Encoding**: Files are in **Shift-JIS**, must convert to UTF-8
2. **Line Endings**: Normalize to `\r\n` (CRLF)
3. **Termination**: Lists end with `999` (exclude from parsing)
4. **Separators**: 
   - Stones use comma (`,`)
   - Marks use colon (`:`)
5. **Special Values**: 
   - `777` = odd situation flag
   - `@@` = line break in text
6. **Board Types**: Mapped from file value to internal representation
7. **Answer Routes**: Always 3 lines per route (stones, marks, description)

## Reference Code Location

- **PHP Decoder**: `igodrill/lib/main.php` - `convertQuestion()` function (lines 325-464)
- **JavaScript Usage**: `igodrill/assets/js/quiz.js` - Board creation and stone placement
- **Constants**: `igodrill/lib/config.php` - Index definitions and board type mappings

