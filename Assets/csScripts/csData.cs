using UnityEngine;
using System.Collections;
using System.IO;

public class csData {
	static string[] splitLines = new string[]{"\r\n", "\r", "\n"};
	public static string[] readStringsFromFile(string filePath) {
		TextAsset textAsset = getTextAsset(filePath);
		string text = textAsset.text;
		return text.Split (splitLines, System.StringSplitOptions.None);
	}

	public static string[] readStringsFromFile(string filePath, System.Text.Encoding encoding) {
		TextAsset textAsset = getTextAsset(filePath);
		byte[] bytes = textAsset.bytes;
		string text = encoding.GetString(bytes);
		return text.Split (splitLines, System.StringSplitOptions.None);
	}

	public static byte[] readAllBytesFromFile(string filePath) {
		TextAsset textAsset = getTextAsset(filePath);
		return textAsset.bytes;
	}

	static TextAsset getTextAsset(string filePath) {
		string fileNameWithoutExt = Path.GetFileNameWithoutExtension (filePath);
		string finalPath = Path.GetDirectoryName (filePath) + "/" + fileNameWithoutExt;
		TextAsset textAsset = Resources.Load<TextAsset> (finalPath);
		return textAsset;
	}
}
