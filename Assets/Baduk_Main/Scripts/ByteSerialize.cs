using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;
    [System.Serializable]
    public class ByteSerialize
    {
        public virtual void Reset()
        {

        }
        public void Copy(ByteSerialize source)
        {
            this.Load(source.GetBytes());
        }
        public byte[] GetBytes()
        {
            byte[] barr = GetBytes(Save());
            //UnityEngine.Debug.Log(this.GetType()+"  Save=> bytes:"+ barr.Length);
            return barr;
        }
        protected byte[] GetBytes(System.IO.BinaryWriter binWriter)
        {
            System.IO.BinaryReader binReader = new System.IO.BinaryReader(binWriter.BaseStream);
            binReader.BaseStream.Position = 0;
            return binReader.ReadBytes((int)binReader.BaseStream.Length);
        }
        public virtual System.IO.BinaryWriter Save(System.IO.BinaryWriter binWriter = null)
        {
            if (binWriter == null) binWriter = new System.IO.BinaryWriter(new System.IO.MemoryStream());
            return binWriter;
        }

        protected void Write(System.IO.BinaryWriter binWriter, int[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                binWriter.Write(arr[i]);
            }
        }
        protected void Write(System.IO.BinaryWriter binWriter, byte[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                binWriter.Write(arr[i]);
            }
        }
        protected void Write(System.IO.BinaryWriter binWriter, byte value)
        {
            binWriter.Write(value);
        }
        protected void Write(System.IO.BinaryWriter binWriter, long value)
        {
            binWriter.Write(value);
        }
        protected void Write(System.IO.BinaryWriter binWriter, uint value)
        {
            binWriter.Write(value);
        }
        protected void Write(System.IO.BinaryWriter binWriter, string str, int count)
        {
            char[] chars = str.ToCharArray();
            char[] charsC = new char[count + 1];
            for (int i = 0; i < charsC.Length; i++)
            {
                charsC[i] = (char)0;
                if (i < chars.Length)
                {
                    charsC[i] = chars[i];
                }
            }
            binWriter.Write(charsC, 0, count + 1);
        }
        protected void Write(System.IO.BinaryWriter binWriter, int value)
        {
            binWriter.Write(value);
        }
        protected void Write(System.IO.BinaryWriter binWriter, double value)
        {
            binWriter.Write(value);
        }
        public System.IO.BinaryReader Load(byte[] buffer)
        {
            if (buffer == null)
            {
                Reset();
                return null;
            }
            //UnityEngine.Debug.Log(this.GetType() + "  Load=> bytes:" + buffer.Length);
            System.IO.BinaryWriter binWriter = new System.IO.BinaryWriter(new System.IO.MemoryStream());
            binWriter.Write(buffer);
            System.IO.BinaryReader binReader = new System.IO.BinaryReader(binWriter.BaseStream);
            binReader.BaseStream.Position = 0;
            return Load(binReader);
        }

        public virtual System.IO.BinaryReader Load(System.IO.BinaryReader binReader)
        {
            return binReader;
        }

        protected void Read(System.IO.BinaryReader binReader, ref double[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                arr[i] = binReader.ReadDouble();
            }
        }
        protected void Read(System.IO.BinaryReader binReader, ref long[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                arr[i] = binReader.ReadInt64();
            }
        }
        protected void Read(System.IO.BinaryReader binReader, ref int[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                arr[i] = binReader.ReadInt32();
            }
        }
        protected void Read(System.IO.BinaryReader binReader, ref byte[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                arr[i] = binReader.ReadByte();
            }
        }
        protected void Read(System.IO.BinaryReader binReader, ref int value)
        {
            value = binReader.ReadInt32();
        }
        protected void Read(System.IO.BinaryReader binReader, ref long value)
        {
            value = binReader.ReadInt64();
        }
        protected void Read(System.IO.BinaryReader binReader, ref uint value)
        {
            value = (uint)binReader.ReadInt32();
        }
        protected void Read(System.IO.BinaryReader binReader, ref double value)
        {
            value = (uint)binReader.ReadDouble();
        }
        protected void Read(System.IO.BinaryReader binReader, ref byte value)
        {
            value = binReader.ReadByte();
        }
        protected void Read(System.IO.BinaryReader binReader, ref string str, int count)
        {
            char[] chars = new char[count + 1];
            str = new string(binReader.ReadChars(count + 1));
        }
        protected void Fill(int[] arr, int value = 0)
        {
            for (int i = 0; i < arr.Length; i++) arr[i] = value;
        }
        protected void Fill<T>(T[] arr, T value)
        {
            for (int i = 0; i < arr.Length; i++) arr[i] = value;
        }
        //csc------------------
        //read

        protected void Read(System.IO.BinaryReader binReader, ref RULE_MODE value)
        {
            value = (RULE_MODE)binReader.ReadByte();
        }
        protected void Write(System.IO.BinaryWriter binWriter, RULE_MODE value)
        {
            binWriter.Write((byte)value);
        }
        //
        protected void Read(System.IO.BinaryReader binReader, ref GAME_MODE value)
        {
            value = (GAME_MODE)binReader.ReadInt32();
        }
        protected void Write(System.IO.BinaryWriter binWriter, GAME_MODE value)
        {
            binWriter.Write((int)value);
        }
        //
        protected void Read(System.IO.BinaryReader binReader, ref BYTE value)
        {
            value = (BYTE)binReader.ReadChar();
        }
        protected void Write(System.IO.BinaryWriter binWriter, BYTE value)
        {
            binWriter.Write((char)value);
        }
        //
        protected void Read(System.IO.BinaryReader binReader, ref BOOL value)
        {
            value = (BOOL)binReader.ReadBoolean();
        }
        protected void Write(System.IO.BinaryWriter binWriter, BOOL value)
        {
            binWriter.Write(value);
        }
        //
        protected void Read(System.IO.BinaryReader binReader, ref BOOL[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                arr[i] = (BOOL)binReader.ReadBoolean();
            }
        }
        protected void Write(System.IO.BinaryWriter binWriter, BOOL[] arr, int start = 0, int length = -1)
        {
            if (length < 0) length = arr.Length;
            for (int i = 0; i < length; i++)
            {
                binWriter.Write(arr[i]);
            }
        }
    }
}