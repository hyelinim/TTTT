using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace TcpManager
{
    public class Helpers
    {
        //마샬링
        public static byte[] StructToByte <T> (T str) where T : struct
        {
            int size = Marshal.SizeOf(str);
            byte[] data = new byte[size];
            IntPtr ptr = Marshal.AllocHGlobal(size);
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
                throw new Exception("데이터가 구조체 크기보다 작다.");
            }

            IntPtr ptr = Marshal.AllocHGlobal(size);
            Marshal.Copy(data, 0, ptr, size);
            T obj = (T)Marshal.PtrToStructure(ptr, typeof(T));

            return obj;
        }

        public static byte Checksum(byte[] data)
        {
            if (data == null || data.Length < 4) return 0;

            int lengthToSum = data.Length - 4;

            int sum = 0;

            for(int i = 0; i < lengthToSum; i++)
            {
                sum += data[i];
            }
            return (byte)(~sum + 1);
        }
    }
}
