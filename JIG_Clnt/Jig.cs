using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using static Shared.Models;
using System.Collections.Concurrent;

namespace JIG_TRCM_Clnt
{
    public class Jig
    {
        private TcpManager _tcp = new TcpManager();

        public ConcurrentQueue<string> ConcurrentLogQueue { get; } = new ConcurrentQueue<string>();

        public async Task Start(string ip, int port)
        {
            try
            {
                // 데이터 수신 이벤트 연결
                _tcp.OnDataReceived -= OnJigPacketReceived;
                _tcp.OnDataReceived += OnJigPacketReceived;

                // 서버에 연결을 시도
                await _tcp.ConnectAsync(ip, port);

            }
            catch (Exception ex)
            {
                Shared.Helpers.Logger.LogQueue.Enqueue($"JIG 서버 연결 오류: {ex.Message}");
                throw;
            }
        }

        private void SetHeader(ref Header header, ushort msgId, byte desId)
        {
            header.HeadId = 0x5753574E;
            header.SrcId = 0x33;
            header.DesId = desId;
            header.MsgId = msgId;
            header.Len = 0; // 길이는 헤더 크기로 초기화
        }

        #region [JIG 명령 전송] 
        public async Task SendJigCommand(int menuIndex, int subIndex, int OptionIdx = -1)
        {
            try
            {
                string cmdName = "";
                string subName = "";
                switch (menuIndex)
                {
                    case 0: // 1. 장치 정보 조회 요청 (0x0101)
                        var req0 = new Jig_Packet_DeviceInfo_Req();
                        SetHeader(ref req0.Header, 0x0101, 0x11); // DesId: JIG(02)
                        req0.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req0);
                        req0.Tail.ETX = 0x4445;
                        await SendPacket(req0); // SendPacket 함수 통해서 마샬링하고 TCP로 전송
                        cmdName = "장치 정보 조회"; //ui 로그용
                        subName = "";
                        break;

                    case 1: // 2. 상태 조회 요청 (0x0102)
                        var req1 = new Jig_Packet_Status_Req();
                        SetHeader(ref req1.Header, 0x0102, 0x11);
                        req1.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req1);
                        req1.Tail.ETX = 0x4445;
                        await SendPacket(req1);
                        cmdName = "상태 조회";
                        subName = "";
                        break;

                    case 2: // 3. Aurora Loopback 설정 요청 (0x1101)
                        var req2 = new Jig_Packet_AuroraLoopback_Req();
                        SetHeader(ref req2.Header, 0x0201, 0x11);
                        req2.Body.LoopbackControl = (byte)subIndex;

                        req2.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req2);
                        req2.Tail.ETX = 0x4445;
                        await SendPacket(req2);
                        cmdName = "Aurora Loopback 설정";
                        subName = (subIndex == 0) ? "해제" : "설정";
                        break;

                    case 3: // 4. UDAM BER 검사 설정 요청 (0x1103)
                        var req3 = new Jig_Packet_UdamBerSet_Req();
                        SetHeader(ref req3.Header, 0x0203, 0x11);
                        req2.Body.LoopbackControl = (byte)subIndex;

                        req3.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req3);
                        req3.Tail.ETX = 0x4445;
                        await SendPacket(req3);
                        cmdName = "UDAM BER 검사 설정";
                        subName = (subIndex == 0) ? "정지" : "시작";
                        break;

                    case 4: // 5. UDAM BER 검사 결과 요청 (0x1104)
                        var req4 = new Jig_Packet_UdamBerResult_Req();
                        SetHeader(ref req4.Header, 0x0204, 0x11);
                        req4.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req4);
                        req4.Tail.ETX = 0x4445;
                        await SendPacket(req4);
                        cmdName = "UDAM BER 검사 결과 요청";
                        subName = "";
                        break;

                    case 5: // 6. TRB BER 검사 설정 요청 (0x1105)
                        var req5 = new Jig_Packet_TrbBerSet_Req();
                        SetHeader(ref req5.Header, 0x0205, 0x11);
                        req2.Body.LoopbackControl = (byte)subIndex;

                        req5.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req5);
                        req5.Tail.ETX = 0x4445;
                        await SendPacket(req5);
                        cmdName = "TRB BER 검사 설정";
                        subName = (subIndex == 0) ? "정지" : "시작";
                        break;

                    case 6: // 7. TRB BER 검사 결과 요청 (0x1106)
                        var req6 = new Jig_Packet_TrbBerResult_Req();
                        SetHeader(ref req6.Header, 0x0206, 0x11);
                        req6.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req6);
                        req6.Tail.ETX = 0x4445;
                        await SendPacket(req6);
                        cmdName = "TRB BER 검사 결과 요청";
                        subName = "";
                        break;

                    case 7: // 8. Airborn Output 설정 요청 (0x0301)
                        var req7 = new Jig_Packet_AirbornOutput_Req();
                        SetHeader(ref req7.Header, 0x0301, 0x11);
                        req2.Body.LoopbackControl = (byte)subIndex;

                        req7.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req7);
                        req7.Tail.ETX = 0x4445;
                        await SendPacket(req7);
                        cmdName = "Airborn Output 설정";
                        string[] bitNames = { "1Bit", "2Bit", "3Bit" }; // 실제 비트 가중치대로 적거나
                        subName = (subIndex >= 0 && subIndex < bitNames.Length) ? bitNames[subIndex] : "Unknown";
                        break;

                    case 8: // 9. Airborn Input 상태 요청 (0x0302)
                        var req8 = new Jig_Packet_AirbornInput_Req();
                        SetHeader(ref req8.Header, 0x0302, 0x11);
                        req8.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req8);
                        req8.Tail.ETX = 0x4445;
                        await SendPacket(req8);
                        cmdName = "Airborn Input 상태 요청";
                        subName = "";
                        break;

                    default:
                        cmdName = "알 수 없는 명령";
                        break;
                }
                Shared.Helpers.Logger.LogQueue.Enqueue($"JIG 명령 전송: {cmdName} - {subName}");
            }
            catch (Exception ex)
            {
                // 예외 처리 로직 (예: 로그 출력)
                Shared.Helpers.Logger.LogQueue.Enqueue($"JIG 서버 연결 오류: {ex.Message}");
            }
        }

        #endregion

        private async Task SendPacket<T>(T packet) where T : struct
        {
            byte[] bytes = Shared.Helpers.PreparePacket(packet);

            string hexString = Shared.Helpers.ByteToHexString(bytes);
            Shared.Helpers.Logger.LogQueue.Enqueue($"[전송 데이터] {hexString}");

            await _tcp.Send(bytes);
        }

        private void OnJigPacketReceived(byte[] data)
        {
            string hexString = Shared.Helpers.ByteToHexString(data);

            Shared.Helpers.Logger.LogQueue.Enqueue($"[수신 데이터] {hexString}");

            try
            {
                var header = Shared.Helpers.ByteToStruct<Header>(data);
                string logMsg = $"[JIG 수신] ID: 0x{header.MsgId:X4} -> ";

                switch (header.MsgId)
                {
                    case 0x1101:
                        var res1 = Shared.Helpers.ByteToStruct<Jig_Packet_DeviceInfo_Res>(data);
                        // 주신 이미지에서 에러 나던 부분 수정: Major_Version.Minor_Version 사용
                        logMsg += $"버전:{res1.Body.Major_Version}.{res1.Body.Minor_Version}";
                        break;
                    case 0x1102:
                        var res2 = Shared.Helpers.ByteToStruct<Jig_Packet_Status_Res>(data);
                        logMsg += $"클럭:{res2.Body.ClockStatus}, 오로라:{res2.Body.AuroraStatus}";
                        break;
                    case 0x1201:
                        var res3 = Shared.Helpers.ByteToStruct<Jig_Packet_AuroraLoopback_Res>(data);
                        logMsg += $"루프백 결과:0x{res3.Body.LoopbackResponse:X2}";
                        break;
                    case 0x1203:
                        var res4 = Shared.Helpers.ByteToStruct<Jig_Packet_UdamBerSet_Res>(data);
                        logMsg += $"UDAM 설정:0x{res4.Body.CheckResponse:X2}";
                        break;
                    case 0x1204:
                        var res5 = Shared.Helpers.ByteToStruct<Jig_Packet_UdamBerResult_Res>(data);
                        logMsg += $"UART 에러:{res5.Body.UartBerErrorCount}";
                        break;
                    case 0x1205:
                        var res6 = Shared.Helpers.ByteToStruct<Jig_Packet_TrbBerSet_Res>(data);
                        logMsg += $"TRB 설정:0x{res6.Body.CheckResponse:X2}";
                        break;
                    case 0x1206:
                        var res7 = Shared.Helpers.ByteToStruct<Jig_Packet_TrbBerResult_Res>(data);
                        logMsg += $"CH1 에러:{res7.Body.UART_CH1_ErrorCount}";
                        break;
                    case 0x1301:
                        var res8 = Shared.Helpers.ByteToStruct<Jig_Packet_AirbornOutput_Res>(data);
                        logMsg += $"Output 응답:0x{res8.Body.OutputResponse:X2}";
                        break;
                    case 0x1302:
                        var res9 = Shared.Helpers.ByteToStruct<Jig_Packet_AirbornInput_Res>(data);
                        logMsg += $"Input 상태:0x{res9.Body.InputResponse:X2}";
                        break;
                    default: logMsg += "미정의 응답"; break;
                }
                Shared.Helpers.Logger.LogQueue.Enqueue(logMsg);
            }
            catch (Exception ex)
            {
                Shared.Helpers.Logger.LogQueue.Enqueue($"JIG 패킷 처리 오류: {ex.Message}");
            }
        }
        public void Stop()
        {
            _tcp.Disconnect();
        }

    }
}
