using System;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace JIG_TRCM_Clnt
{
    public class TcpManager
    {
        private TcpClient _client;
        private NetworkStream _stream;
          
        public event Action<byte[]> OnDataReceived; // byte를 받도록 선언

        public async Task ConnectAsync(string ip, int port) //연결/스트림/받기
        {

            _client = new TcpClient();
            await _client.ConnectAsync(ip, port);
            _stream = _client.GetStream();
           
            _ = RecieveLoop(); 
        }

        private async Task RecieveLoop()
        {
            byte[] buffer = new byte[4096];
            try
            {
                while (_stream != null && _client.Connected)
                {
                    // 장비로부터 데이터가 들어올 때까지 대기
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead > 0)
                    {
                        byte[] data = new byte[bytesRead];
                        Array.Copy(buffer, 0, data, 0, bytesRead);

                        // [중요] 여기서 바로 이벤트를 발생시켜서 화면 로그에 찍히게 함
                        OnDataReceived?.Invoke(data);

                        // 디버그용 콘솔 출력
                        Console.WriteLine($"[수신 데이터 확인]: {BitConverter.ToString(data).Replace("-", " ")}");
                    }
                    else if (bytesRead == 0)
                    {
                        Console.WriteLine("장비에 의해 연결이 끊겼습니다.");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"수신 에러: {ex.Message}");
            }
        }

        public async Task Send(byte[] data)
        { //보내기
            if (_stream != null)
            {
                await _stream.WriteAsync(data, 0, data.Length);
            }
        }
        public void Disconnect()
        {
            try
            {
                _stream?.Close();  // 통로 먼저 닫기
                _client?.Close();  // 소켓 닫기
                _client = null;    // 메모리 비우기
                _stream = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"연결 종료 중 에러: {ex.Message}");
            }
        }

        
    }
}

