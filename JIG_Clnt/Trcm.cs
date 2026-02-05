using System;
using System.Threading.Tasks;
using static Shared.Models;
using System.Collections.Generic;
using System.Collections.Concurrent;

namespace JIG_TRCM_Clnt
{
    public class Trcm
    {
        // 1. 필드 선언 (Main 메서드 밖으로 이동)
        private TcpManager _tcp = new TcpManager();

        public ConcurrentQueue<string> ConcurrentLogQueue { get; } = new ConcurrentQueue<string>();

        public async Task Start(string ip, int port)
        {
            try
            {
                // 데이터 수신 이벤트 연결
                _tcp.OnDataReceived -= OnTrcmPacketReceived;
                _tcp.OnDataReceived += OnTrcmPacketReceived;

                // 서버에 연결을 시도
                await _tcp.ConnectAsync(ip, port);
            }
            catch (Exception ex)
            {
                Shared.Helpers.Logger.LogQueue.Enqueue($"[TRCM] 서버 연결 오류: {ex.Message}");
                throw;
            }
        }

        #region [TRCM 제어 - 독립 TCP 연결]

        public async Task SendTrcmCommand(int menuIndex, int subIndex, int OptionIdx = -1)
        {
            try
            {
                string cmdName = "";
                string subName = "";
                // 모든 케이스에서 공통으로 쓰기 위해 변수 미리 선언
                // 각 Packet 클래스들이 정의되어 있어야 합니다.

                switch (menuIndex)
                {
                    case 0:
                        var req0 = new Trcm_Packet_DeviceInfo_Req();
                        SetHeader(ref req0.Header, 0x0101, 0x22);
                        req0.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req0);
                        req0.Tail.ETX = 0x4445;
                        await SendPacket(req0);
                        cmdName = "장치 정보 조회";
                        subName = "";
                        break;

                    case 1:
                        var req1 = new Trcm_Packet_Status_Req();
                        SetHeader(ref req1.Header, 0x0102, 0x22);
                        req1.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req1);
                        req1.Tail.ETX = 0x4445;
                        await SendPacket(req1);
                        cmdName = "상태 정보 조회";
                        subName = "";
                        break;

                    case 2:
                        var req2 = new Trcm_Packet_AuroraGen_Req();
                        SetHeader(ref req2.Header, 0x0201, 0x22);
                        req2.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req2);
                        req2.Tail.ETX = 0x4445;
                        await SendPacket(req2);
                        cmdName = "통신신호 발생 요청";
                        subName = (subIndex == 0) ? "해제" : "설정";
                        break;

                    case 3:
                        var req3 = new Trcm_Packet_DataCapture_Req();
                        SetHeader(ref req3.Header, 0x0202, 0x22);
                        req3.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req3);
                        req3.Tail.ETX = 0x4445;
                        await SendPacket(req3);
                        cmdName = "통신신호 데이터 수집 요청";
                        subName = "";
                        break;

                    case 4:
                        var req4 = new Trcm_Packet_DataCapture_Req();
                        SetHeader(ref req4.Header, 0x0301, 0x22);
                        req4.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req4);
                        req4.Tail.ETX = 0x4445;
                        await SendPacket(req4);
                        cmdName = "Airborn Output 설정 요청";
                        subName = (subIndex == 0) ? "해제" : "설정"; ;
                        break;

                    case 5:
                        var req5 = new Trcm_Packet_AirbornOutput_Req();
                        SetHeader(ref req5.Header, 0x0302, 0x22);
                        req5.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req5);
                        req5.Tail.ETX = 0x4445;
                        await SendPacket(req5);
                        cmdName = "Airborn Input 상태 요청";
                        subName = "";
                        break;

                    case 6:
                        var req6 = new Trcm_Packet_AirbornInput_Req();
                        SetHeader(ref req6.Header, 0x0303, 0x22);
                        req6.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req6);
                        req6.Tail.ETX = 0x4445;
                        await SendPacket(req6);
                        cmdName = "송신채널 활성화 설정 요청";
                        subName = "";
                        break;

                    case 7:
                        var req7 = new Trcm_Packet_TxChEnable_Req();
                        SetHeader(ref req7.Header, 0x0304, 0x22);
                        req7.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req7);
                        req7.Tail.ETX = 0x4445;
                        await SendPacket(req7);
                        cmdName = "송신채널 신호 형태 설정 요청";
                        subName = "";
                        break;

                    case 8:
                        var req8 = new Trcm_Packet_TxSignalType_Req();
                        SetHeader(ref req8.Header, 0x0305, 0x22);
                        req8.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req8);
                        req8.Tail.ETX = 0x4445;
                        await SendPacket(req8);
                        cmdName = "송수신 채널 Loopback 설정 요청";
                        subName = (subIndex == 0) ? "해제" : "설정"; ;
                        break;

                    case 9:
                        var req9 = new Trcm_Packet_ChannelLoopback_Req();
                        SetHeader(ref req9.Header, 0x0306, 0x22);
                        req9.Header.Len = (uint)System.Runtime.InteropServices.Marshal.SizeOf(req9);
                        req9.Tail.ETX = 0x4445;
                        await SendPacket(req9);
                        cmdName = "ADC Capture 데이터 요청";
                        subName = "";
                        break;

                    default:
                        cmdName = "알 수 없는 명령";
                        break;
                }
                Shared.Helpers.Logger.LogQueue.Enqueue($"[TRCM] 명령 전송: {cmdName} - {subName}");
            }
            catch (Exception ex)
            {
                Shared.Helpers.Logger.LogQueue.Enqueue($"[TRCM] 서버 연결 오류: {ex.Message}");
            }
        }
        #endregion

        // 헤더 설정 공통 함수 (Shared.Models.Header 참조)
        private void SetHeader(ref Header header, ushort msgId, byte desId)
        {
            header.HeadId = 0x5753574E;
            header.SrcId = 0x33;  // 이제 에러 없이 작동함
            header.DesId = desId;
            header.MsgId = msgId;
            header.Len = 0;
        }

        // 수신 이벤트 핸들러
        private void OnTrcmPacketReceived(byte[] data)
        {
            string hexData = Shared.Helpers.ByteToHexString(data);
            Shared.Helpers.Logger.LogQueue.Enqueue($"[TRCM] {hexData}");

            if (data == null || data.Length < 12)
            {
                Shared.Helpers.Logger.LogQueue.Enqueue("[TRCM] 에러: 데이터가 너무 짧습니다.");
                return;
            }

            try
            {
                var header = Shared.Helpers.ByteToStruct<Header>(data);
                string info = $"[TRCM] ID: 0x{header.MsgId:X4} -> ";

                switch (header.MsgId)
                {
                    case 0x1101:
                        var res1 = Shared.Helpers.ByteToStruct<Trcm_Packet_DeviceInfo_Res>(data);
                        info += $"SW:{res1.Body.SoftwareVersion}, RFDC:{res1.Body.RFDCVersion}, ADC:{res1.Body.ADCSampleRate}";
                        break;
                    case 0x1102:
                        var res2 = Shared.Helpers.ByteToStruct<Trcm_Packet_Status_Res>(data);
                        info += $"온도:{res2.Body.FPGA_Temperature}, 클럭:{res2.Body.ClockStatus}, 전원:{res2.Body.PowerStatus}";
                        break;
                    case 0x1201:
                        var res3 = Shared.Helpers.ByteToStruct<Trcm_Packet_AuroraGen_Res>(data);
                        info += $"발생결과:{(res3.Body.GenResult == 1 ? "성공" : "실패")}";
                        break;
                    case 0x1202:
                        var res4 = Shared.Helpers.ByteToStruct<Trcm_Packet_DataCapture_Res>(data);
                        info += $"수집크기:{res4.Body.CapturedSize}";
                        break;
                    case 0x1301:
                        var res5 = Shared.Helpers.ByteToStruct<Trcm_Packet_AirbornOutput_Res>(data);
                        info += $"Output결과:0x{res5.Body.OutputResult:X2}";
                        break;
                    case 0x1302:
                        var res6 = Shared.Helpers.ByteToStruct<Trcm_Packet_AirbornInput_Res>(data);
                        info += $"Input상태:0x{res6.Body.InputStatus:X2}";
                        break;
                    case 0x1303:
                        var res7 = Shared.Helpers.ByteToStruct<Trcm_Packet_TxChEnable_Res>(data);
                        info += $"활성결과:0x{res7.Body.EnableResult:X2}";
                        break;
                    case 0x1304:
                        var res8 = Shared.Helpers.ByteToStruct<Trcm_Packet_TxSignalType_Res>(data);
                        info += $"신호형태결과:0x{res8.Body.SignalTypeResult:X2}";
                        break;
                    case 0x1305:
                        var res9 = Shared.Helpers.ByteToStruct<Trcm_Packet_ChannelLoopback_Res>(data);
                        info += $"루프백결과:0x{res9.Body.LoopbackResult:X2}";
                        break;
                    case 0x1306:
                        var res10 = Shared.Helpers.ByteToStruct<Trcm_Packet_AdcCapture_Res>(data);
                        info += $"ADC채널:{res10.Body.AdcChannelIndex}, 샘플:{res10.Body.SampleCount}";
                        break;
                    default: info += "미정의 응답"; break;
                }
                Shared.Helpers.Logger.LogQueue.Enqueue(info);
            }
            catch (Exception ex) { Shared.Helpers.Logger.LogQueue.Enqueue($"[TRCM] 서버 연결 오류: {ex.Message}"); }
        }

        private async Task SendPacket<T>(T packet) where T : struct
        {
            // Helpers를 사용해 체크섬과 헤더 길이가 포함된 바이트 배열 생성
            byte[] bytes = Shared.Helpers.PreparePacket(packet);

            string hexData = Shared.Helpers.ByteToHexString(bytes);
            Shared.Helpers.Logger.LogQueue.Enqueue($"[전송 데이터][TRCM] {hexData}");

            // TcpManager를 통해 실제 전송
            await _tcp.Send(bytes);
        }
        public void Stop()
        {
            _tcp.OnDataReceived -= OnTrcmPacketReceived;

            // 2. TCP 연결 끊기
            _tcp.Disconnect();

            Shared.Helpers.Logger.LogQueue.Enqueue("[TRCM] 연결을 종료했습니다.");
        }

    }
}