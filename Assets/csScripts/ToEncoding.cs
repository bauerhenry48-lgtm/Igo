using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace USEncoder
{
    /// <summary>
    /// SJISとUTF-8の相互変換を行うクラス
    /// </summary>
    public class ToEncoding
    {
        public static string ToUnicode(byte[] sjis_bytes)
        {
            List<byte> uni_bytes = new List<byte>();

            for (int i = 0; i < sjis_bytes.Length; i++)
            {
                ushort sjis_code;

                if ((sjis_bytes[i] >= 0x81 && sjis_bytes[i] <= 0x9F) || (sjis_bytes[i] >= 0xE0 && sjis_bytes[i] <= 0xEA))
                {
                    // 2バイト文字
                    sjis_code = (ushort)(sjis_bytes[i] << 8);
                    sjis_code += sjis_bytes[++i];
                }
                else
                {
                    // 1バイト文字
                    sjis_code = sjis_bytes[i];
                }

                ushort uni_code = USEncoder.ToUnicode.GetCode(sjis_code);
                byte top = (byte)(uni_code >> 8);
                byte under = (byte)(uni_code & 0xFF);
                uni_bytes.Add(under);
                uni_bytes.Add(top);     // テーブルがBigEndianだったので，underとtopを逆にしてLittleに戻す
            }

            return Encoding.Unicode.GetString(uni_bytes.ToArray());
        }
    }
}
