using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
namespace OYC.Utils
{
    public class FileOperation
    {
        public static byte[] read(string path)
        {
            byte[] result = null;
            if (!File.Exists(path))
                return null;
            using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                result = new byte[fileStream.Length];
                fileStream.Read(result, 0, (int)fileStream.Length);
                fileStream.Close();
            }
            return result;
        }

        public static string save(byte[] fileBytes, string directory, string fileName)
        {
            string resultlPath = GetUserDirectoryPath(directory, fileName);
            using (FileStream fileStream = new FileStream(resultlPath, FileMode.OpenOrCreate, FileAccess.Write))
            {
                fileStream.Write(fileBytes, 0, (int)fileBytes.Length);
                fileStream.Close();
            }
            return resultlPath;
        }

        public static string GetUserDirectoryPath(string directory, string fileName)
        {
            string result = string.Empty;
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            result = directory + @"\" + fileName;
            return result;
        }

    }
}