using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class Helpers
    {
        //마샬링
        public static byte[] StructToByte<T>(T str) where T : struct
        {
            int size = Marshal.SizeOf(str);
            byte[] data = new byte[size];
            IntPtr ptr = Marshal.AllocHGlobal(size);

            Marshal.StructureToPtr(str, ptr, false);

            Marshal.Copy(ptr, data, 0, size);
            Marshal.FreeHGlobal(ptr);

            return data;
        }

        //역마샬
        public static T ByteToStruct<T>(byte[] data) where T : struct
        {
            int size = Marshal.SizeOf(typeof(T));

            if (data.Length < size)
            {
                throw new Exception($"데이터 길이 부족: 필요({size}) / 수신({data.Length})");
            }

            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.Copy(data, 0, ptr, size);
                return (T)Marshal.PtrToStructure(ptr, typeof(T));
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        //Length 계산
        public static uint GetLength<T>(T str) where T : struct
        {
            return (uint)Marshal.SizeOf(str);
        }

        public static ushort Checksum(byte[] data)
        {
            if (data == null || data.Length < 16) return 0;

            int lengthToSum = data.Length - 4;
            uint sum = 0;

            for (int i = 0; i < lengthToSum; i++)
            {
                sum += data[i];
            }

            return (ushort)((~sum + 1) & 0xFFFF);
        }
        public static byte[] PreparePacket<T>(T packet) where T : struct
        {
            byte[] rawData = StructToByte(packet);

            // 1. 길이 덮어쓰기 (10진수 16이 0x10 00 00 00으로 잘 들어감)
            uint totalLen = (uint)rawData.Length;
            Array.Copy(BitConverter.GetBytes(totalLen), 0, rawData, 8, 4);

            rawData[rawData.Length - 4] = 0;
            rawData[rawData.Length - 3] = 0;

            // 2. 체크섬 계산 (Header + Body 범위만)
            ushort cs = Checksum(rawData);
            Array.Copy(BitConverter.GetBytes(cs), 0, rawData, rawData.Length - 4, 2);

            return rawData;
        }


        //16진수 문자열 변환
        public static string ByteToHexString(byte[] data)
        {
            if (data == null || data.Length == 0) return string.Empty;

            string tmp = "";

            foreach(byte b in data)
            {
                tmp += "0x" + string.Format("{0:X2}", b) + ",";
            }

            return tmp;
        }

        public static class Logger
        {
            public static ConcurrentQueue<string> LogQueue = new ConcurrentQueue<string>();
        }
    }
}
