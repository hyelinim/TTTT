using System.Collections.Generic;
using System.Linq;
//--------------------------------
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace JIG_Clnt
{
    public class Jig
    {
        static async Task Main(string[] args)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    // 서버에 비동기 연결
                    await client.ConnectAsync("127.0.0.1", 5000);
                    Console.WriteLine("서버에 연결됨.");

                    using (NetworkStream stream = client.GetStream())
                    {
                        // 데이터 전송
                        string message = "Hello, Server!";
                        byte[] data = Encoding.UTF8.GetBytes(message);
                        await stream.WriteAsync(data, 0, data.Length);
                        Console.WriteLine($"전송: {message}");

                        // 데이터 수신
                        byte[] buffer = new byte[1024];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        Console.WriteLine($"수신: {Encoding.UTF8.GetString(buffer, 0, bytesRead)}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"에러: {ex.Message}");
            }
        }
    }
}
