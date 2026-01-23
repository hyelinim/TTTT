using System.Collections.Generic;
using System.Linq;
//--------------------------------
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Text;


namespace Googling_TCP
{
    internal class Serv
    {
        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("서버 시작, 클라이언트 대기 중...");

            while (true)
            {
                // 비동기로 클라이언트 연결 수락
                TcpClient client = await listener.AcceptTcpClientAsync();
                Console.WriteLine("클라이언트 연결됨.");

                // 연결된 클라이언트를 비동기적으로 처리 (Fire-and-forget)
                _ = HandleClientAsync(client);
            }
        }

        static async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[1024];
                while (true)
                {
                    // 비동기 데이터 수신
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break; // 연결 종료

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"수신: {message}");

                    // 에코 응답 (데이터 돌려보내기)
                    await stream.WriteAsync(buffer, 0, bytesRead);
                }
            }
            Console.WriteLine("클라이언트 연결 종료.");
        }
    }
}
