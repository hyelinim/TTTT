using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using static Shared.Models;
using Shared;

namespace Googling_TCP
{
    internal class Serv
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("서버 시작, 클라이언트 대기 중");

            // 포트와 이름을 명확히 대문자로 통일하여 시작
            _ = Task.Run(() => StartListenerAsync(5000, "JIG"));
            _ = Task.Run(() => StartListenerAsync(6000, "TRCM"));

            Console.WriteLine("서버 대기중 (Enter를 누르면 종료됩니다)");
            Console.ReadLine();
        }

        static async Task StartListenerAsync(int port, string serverName)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"[{serverName}] 서버 포트 {port} 오픈됨");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                Console.WriteLine($"[{serverName}] 클라이언트 연결됨! (Port: {port})");

                _ = Task.Run(() => ProcessClientSession(client, serverName));
            }
        }

        static async Task ProcessClientSession(TcpClient client, string serverName)
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[4096];
                while (client.Connected)
                {
                    try
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0) break;

                        byte[] data = new byte[bytesRead];
                        Array.Copy(buffer, 0, data, 0, bytesRead);

                        HandleClientAsync(data, serverName, stream);
                    }
                    catch { break; }
                }
            }
            Console.WriteLine($"[{serverName}] 클라이언트 연결 종료.");
        }

        static void HandleClientAsync(byte[] data, string serverName, NetworkStream stream)
        {
            try
            {
                var header = Helpers.ByteToStruct<Models.Header>(data);
                Console.WriteLine($"[{serverName} 수신] MsgId: 0x{header.MsgId:X4}, Length: {header.Len}");

                // 대소문자 구분 없이 비교하기 위해 ToUpper() 사용
                string nameUpper = serverName.ToUpper();

                if (nameUpper == "JIG")
                {
                    Jig_ProcessRequest(header.MsgId, data, stream);
                }
                else if (nameUpper == "TRCM")
                {
                    Trcm_ProcessRequest(header.MsgId, data, stream);
                }
            }
            catch (Exception ex) { Console.WriteLine($"[{serverName} 파싱 오류] {ex.Message}"); }
        }

        static void Jig_ProcessRequest(ushort msgId, byte[] data, NetworkStream stream)
        {
            switch (msgId)
            {
                case 0x0101:
                    var req = Helpers.ByteToStruct<Jig_Packet_DeviceInfo_Req>(data);
                    Console.WriteLine("[JIG] 장치 정보 요청 수신");
                    Jig_SendResponse_1101(stream);
                    break;
                case 0x0102: Jig_SendResponse_1102(stream); break;
                case 0x0201: Jig_SendResponse_1201(stream); break;
                case 0x0203: Jig_SendResponse_1203(stream); break;
                case 0x0204: Jig_SendResponse_1204(stream); break;
                case 0x0205: Jig_SendResponse_1205(stream); break;
                case 0x0206: Jig_SendResponse_1206(stream); break;
                case 0x0301: Jig_SendResponse_1301(stream); break;
                case 0x0302: Jig_SendResponse_1302(stream); break;
                default:
                    Console.WriteLine($"[JIG] 처리되지 않은 요청 ID: 0x{msgId:X4}");
                    break;
            }
        }

        static void Trcm_ProcessRequest(ushort msgId, byte[] data, NetworkStream stream)
        {
            switch (msgId)
            {
                case 0x0101:
                    // TRCM용 요청 구조체 사용
                    var req = Helpers.ByteToStruct<Trcm_Packet_DeviceInfo_Req>(data);
                    Console.WriteLine("[TRCM] 장치 정보 요청 수신");
                    Trcm_SendResponse_1101(stream);
                    break;
                case 0x0102: Trcm_SendResponse_1102(stream); break;
                case 0x0201: Trcm_SendResponse_1201(stream); break;
                case 0x0202: Trcm_SendResponse_1202(stream); break;
                case 0x0301: Trcm_SendResponse_1301(stream); break;
                case 0x0302: Trcm_SendResponse_1302(stream); break;
                case 0x0303: Trcm_SendResponse_1303(stream); break;
                case 0x0304: Trcm_SendResponse_1304(stream); break;
                case 0x0305: Trcm_SendResponse_1305(stream); break;
                case 0x0306: Trcm_SendResponse_1306(stream); break;
                default:
                    Console.WriteLine($"[TRCM] 처리되지 않은 요청 ID: 0x{msgId:X4}");
                    break;
            }
        }

        #region [JIG 응답 생성 상세]
        static void Jig_SendResponse_1101(NetworkStream stream)
        {
            var res = new Jig_Packet_DeviceInfo_Res();
            SetDefaultHeader(ref res.Header, 0x1101, typeof(Jig_Body_DeviceInfo_Res), 0x11);
            res.Body.Major_Version = 1; // Models.cs의 필드명과 일치
            res.Body.Minor_Version = 0;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1102(NetworkStream stream)
        {
            var res = new Jig_Packet_Status_Res();
            SetDefaultHeader(ref res.Header, 0x1102, typeof(Jig_Body_Status_Res), 0x11);
            res.Body.ClockStatus = 0x01;
            res.Body.AuroraStatus = 0x01;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1201(NetworkStream stream)
        {
            var res = new Jig_Packet_AuroraLoopback_Res();
            SetDefaultHeader(ref res.Header, 0x1201, typeof(Jig_Body_AuroraLoopback_Res), 0x11);
            res.Body.LoopbackResponse = 0x01;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1203(NetworkStream stream)
        {
            var res = new Jig_Packet_UdamBerSet_Res();
            SetDefaultHeader(ref res.Header, 0x1203, typeof(Jig_Body_UdamBerSet_Res), 0x11);
            res.Body.CheckResponse = 0x01;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1204(NetworkStream stream)
        {
            var res = new Jig_Packet_UdamBerResult_Res();
            SetDefaultHeader(ref res.Header, 0x1204, typeof(Jig_Body_UdamBerResult_Res), 0x11);
            res.Body.UartBerErrorCount = 0;
            res.Body.McpBerErrorCount = 5;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1205(NetworkStream stream)
        {
            var res = new Jig_Packet_TrbBerSet_Res();
            SetDefaultHeader(ref res.Header, 0x1205, typeof(Jig_Body_TrbBerSet_Res), 0x11);
            res.Body.CheckResponse = 0x01;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1206(NetworkStream stream)
        {
            var res = new Jig_Packet_TrbBerResult_Res();
            SetDefaultHeader(ref res.Header, 0x1206, typeof(Jig_Body_TrbBerResult_Res), 0x11);
            res.Body.UART_CH1_ErrorCount = 0;
            res.Body.UART_CH2_ErrorCount = 0;
            res.Body.UART_CH3_ErrorCount = 2;
            res.Body.UART_CH4_ErrorCount = 0;
            res.Body.UART_CH5_ErrorCount = 0;
            res.Body.UART_CH6_ErrorCount = 0;
            res.Body.UART_CH7_ErrorCount = 0;
            res.Body.UART_CH8_ErrorCount = 0;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1301(NetworkStream stream)
        {
            var res = new Jig_Packet_AirbornOutput_Res();
            SetDefaultHeader(ref res.Header, 0x1301, typeof(Jig_Body_AirbornOutput_Res), 0x11);
            res.Body.OutputResponse = 0x07;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Jig_SendResponse_1302(NetworkStream stream)
        {
            var res = new Jig_Packet_AirbornInput_Res();
            SetDefaultHeader(ref res.Header, 0x1302, typeof(Jig_Body_AirbornInput_Res), 0x11);
            res.Body.InputResponse = 0x01;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }
        #endregion

        #region [TRCM 응답 생성 상세]
        static void Trcm_SendResponse_1101(NetworkStream stream)
        {
            var res = new Trcm_Packet_DeviceInfo_Res();
            SetDefaultHeader(ref res.Header, 0x1101, typeof(Trcm_Body_DeviceInfo_Res), 0x22);
            res.Body.SoftwareVersion = 100;
            res.Body.RFDCVersion = 200;
            res.Body.ADCSampleRate = 125;
            res.Body.DACSampleRate = 500;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1102(NetworkStream stream)
        {
            var res = new Trcm_Packet_Status_Res();
            SetDefaultHeader(ref res.Header, 0x1102, typeof(Trcm_Body_Status_Res), 0x22);
            res.Body.FPGA_Temperature = 42;
            res.Body.ClockStatus = 1;
            res.Body.PowerStatus = 1;
            res.Body.AuroraStatus = 1;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1201(NetworkStream stream)
        {
            var res = new Trcm_Packet_AuroraGen_Res();
            SetDefaultHeader(ref res.Header, 0x1201, typeof(Trcm_Body_AuroraGen_Res), 0x22);
            res.Body.GenResult = 1;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1202(NetworkStream stream)
        {
            var res = new Trcm_Packet_DataCapture_Res();
            SetDefaultHeader(ref res.Header, 0x1202, typeof(Trcm_Body_DataCapture_Res), 0x22);
            res.Body.CapturedSize = 1024;
            res.Body.RawData = new byte[1024];
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1301(NetworkStream stream)
        {
            var res = new Trcm_Packet_AirbornOutput_Res();
            SetDefaultHeader(ref res.Header, 0x1301, typeof(Trcm_Body_AirbornOutput_Res), 0x22);
            res.Body.OutputResult = 1;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1302(NetworkStream stream)
        {
            var res = new Trcm_Packet_AirbornInput_Res();
            SetDefaultHeader(ref res.Header, 0x1302, typeof(Trcm_Body_AirbornInput_Res), 0x22);
            res.Body.InputStatus = 0x0F;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1303(NetworkStream stream)
        {
            var res = new Trcm_Packet_TxChEnable_Res();
            SetDefaultHeader(ref res.Header, 0x1303, typeof(Trcm_Body_TxChEnable_Res), 0x22);
            res.Body.EnableResult = 1;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1304(NetworkStream stream)
        {
            var res = new Trcm_Packet_TxSignalType_Res();
            SetDefaultHeader(ref res.Header, 0x1304, typeof(Trcm_Body_TxSignalType_Res), 0x22);
            res.Body.SignalTypeResult = 1;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1305(NetworkStream stream)
        {
            var res = new Trcm_Packet_ChannelLoopback_Res();
            SetDefaultHeader(ref res.Header, 0x1305, typeof(Trcm_Body_ChannelLoopback_Res), 0x22);
            res.Body.LoopbackResult = 1;
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }

        static void Trcm_SendResponse_1306(NetworkStream stream)
        {
            var res = new Trcm_Packet_AdcCapture_Res();
            SetDefaultHeader(ref res.Header, 0x1306, typeof(Trcm_Body_AdcCapture_Res), 0x22);
            res.Body.AdcChannelIndex = 1;
            res.Body.Start_POS = 0;
            res.Body.SampleCount = 256;
            res.Body.AdcData = new uint[256];
            res.Tail.ETX = 0x4544;
            Send(stream, res);
        }
        #endregion

        static void SetDefaultHeader(ref Models.Header header, ushort msgId, Type bodyType, byte srcId)
        {
            header.HeadId = 0x5753574E;
            header.SrcId = srcId; // Server ID
            header.DesId = 0x33; // PC ID
            header.MsgId = msgId;
            header.Len = (uint)Marshal.SizeOf(bodyType);
        }

        static void Send<T>(NetworkStream stream, T packet) where T : struct
        {
            try
            {
                byte[] data = Helpers.PreparePacket(packet);
                stream.Write(data, 0, data.Length);
                stream.Flush();
                Console.WriteLine($"[전송] ID: 0x{GetMsgId(packet):X4}, Size: {data.Length} bytes");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[전송 실패] {ex.Message}");
            }
        }

        static ushort GetMsgId<T>(T packet)
        {
            var field = typeof(T).GetField("Header");
            if (field != null)
            {
                var header = (Models.Header)field.GetValue(packet);
                return header.MsgId;
            }
            return 0;
        }
    }
}