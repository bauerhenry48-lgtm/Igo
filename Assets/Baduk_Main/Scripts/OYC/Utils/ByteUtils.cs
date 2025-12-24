using UnityEngine;
using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using OYC.Utils;

namespace OYC.Utils.ByteExtends
{
    public static class CryptUtil
    {
        public const int MD5LENGTH = 16;
        public static byte[] _calcMD5(this byte[] data, int count = -1, int offset = 0)
        {
            if (count < 0)
            {
                count = data.Length - 16;
            }
            using (var md5 = MD5.Create())
            {
                return md5.ComputeHash(data, offset, count);
            }
        }
    }
    public static class ByteUtil
    {
        public static byte[] _setSize(this byte[] data, int length = CryptUtil.MD5LENGTH)
        {
            if (data.Length + length < 0)
            {
                throw new Exception("Error trimMD5Length Length");
            }
            if (data.Length + length == 0)
            {
                return new byte[0];
            }
            byte[] exBytes = new byte[data.Length + length];
            int mincount = Math.Min(data.Length + length, data.Length);
            for (int i = 0; i < exBytes.Length; i++)
            {
                if (i < mincount)
                {
                    exBytes[i] = data[i];
                }
                else
                {
                    exBytes[i] = 0;
                }
            }
            return exBytes;
        }
        public static byte[] _subBytes(this byte[] data, int count = 0, int offset = 0)
        {
            if (count <= 0) return null;
            byte[] arr = new byte[count];
            for (int i = 0; i < count; i++)
            {
                int index = (offset < 0 ? data.Length - offset : offset) + i;
                arr[i] = data[index];
            }
            return arr;
        }
        public static string _toString(this byte[] data)
        {
            string str = "";
            foreach (byte child in data)
            {
                str += child + ",";
            }
            return str;
        }
        public static bool _equalsEnd(this byte[] data, byte[] target)
        {
            for (int i = 0; i < target.Length; i++)
            {
                if (data[data.Length - target.Length + i] != target[i])
                {
                    return false;
                }
            }
            return true;
        }
        public static void _copyEnd(this byte[] data, byte[] target)
        {
            for (int i = 0; i < target.Length; i++)
            {
                data[data.Length - target.Length + i] = target[i];
            }
        }
    }
    public static class StructUtil
    {
        public static byte[] _toBytes<T>(this T str) where T : struct
        {
            int size = Marshal.SizeOf(str);
            byte[] arr = new byte[size];

            IntPtr ptr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(str, ptr, true);
            Marshal.Copy(ptr, arr, 0, size);
            Marshal.FreeHGlobal(ptr);
            return arr;
        }
        public static T _toStruct<T>(this byte[] receiveData) where T : struct
        {
            IntPtr p = Marshal.AllocHGlobal(receiveData.Length);
            Marshal.Copy(receiveData, 0, p, receiveData.Length);
            T t = (T)Marshal.PtrToStructure(p, typeof(T));
            Marshal.FreeHGlobal(p);
            return t;
        }
    }
}