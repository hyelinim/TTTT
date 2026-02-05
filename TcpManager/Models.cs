using System.Runtime.InteropServices;

namespace Shared
{
    public class Models
    {
        public enum DeviceType : int
        {
            Jig = 1,
            Trcm = 2
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Header
        {
            public uint HeadId;
            public byte SrcId;
            public byte DesId;
            public ushort MsgId;
            public uint Len;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Tail
        {
            public ushort CS;
            public ushort ETX;
        }

        #region JIG Requests (JIG ← SW)

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_DeviceInfo_Req { public Header Header; public Tail Tail; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_Status_Req { public Header Header; public Tail Tail; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_UdamBerResult_Req { public Header Header; public Tail Tail; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_TrbBerResult_Req { public Header Header; public Tail Tail; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_AirbornInput_Req { public Header Header; public Tail Tail; }

        // 3. Aurora Loopback 설정 요청
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_AuroraLoopback_Req
        {
            public byte LoopbackControl;
            public byte Reserved1;
            public ushort Reserved2;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_AuroraLoopback_Req { public Header Header; public Jig_Body_AuroraLoopback_Req Body; public Tail Tail; }

        // 4. UDAM BER 검사 설정 요청
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_UdamBerSet_Req
        {
            public byte CheckControl;
            public byte Reserved1;
            public ushort Reserved2;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_UdamBerSet_Req { public Header Header; public Jig_Body_UdamBerSet_Req Body; public Tail Tail; }

        // 6. TRB BER 검사 설정 요청
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_TrbBerSet_Req
        {
            public byte CheckControl;
            public byte Reserved1;
            public ushort Reserved2;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_TrbBerSet_Req { public Header Header; public Jig_Body_TrbBerSet_Req Body; public Tail Tail; }

        // 8. Airborn Output 설정 요청
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_AirbornOutput_Req
        {
            public byte OutputControl;
            public byte Reserved1;
            public ushort Reserved2;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_AirbornOutput_Req { public Header Header; public Jig_Body_AirbornOutput_Req Body; public Tail Tail; }

        #endregion

        #region JIG Responses (JIG → SW)
        // (기존 구조 유지 - 이미 잘 정의되어 있음)
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_DeviceInfo_Res { public byte Minor_Version; public byte Major_Version; public ushort Reserved; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_DeviceInfo_Res { public Header Header; public Jig_Body_DeviceInfo_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_Status_Res { public byte ClockStatus; public byte AuroraStatus; public ushort Reserved; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_Status_Res { public Header Header; public Jig_Body_Status_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_AuroraLoopback_Res { public byte LoopbackResponse; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_AuroraLoopback_Res { public Header Header; public Jig_Body_AuroraLoopback_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_UdamBerSet_Res { public byte CheckResponse; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_UdamBerSet_Res { public Header Header; public Jig_Body_UdamBerSet_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_UdamBerResult_Res { public uint UartBerErrorCount; public uint McpBerErrorCount; public uint NcpBerErrorCount; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_UdamBerResult_Res { public Header Header; public Jig_Body_UdamBerResult_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_TrbBerSet_Res { public byte CheckResponse; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_TrbBerSet_Res { public Header Header; public Jig_Body_TrbBerSet_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_TrbBerResult_Res
        {
            public uint UART_CH1_ErrorCount; public uint UART_CH2_ErrorCount; public uint UART_CH3_ErrorCount;
            public uint UART_CH4_ErrorCount; public uint UART_CH5_ErrorCount; public uint UART_CH6_ErrorCount;
            public uint UART_CH7_ErrorCount; public uint UART_CH8_ErrorCount; public uint UART_CH9_ErrorCount;
            public uint MCP_CH1_ErrorCount; public uint MCP_CH2_ErrorCount; public uint MCP_CH3_ErrorCount;
            public uint NCP_CH1_ErrorCount; public uint NCP_CH2_ErrorCount; public uint NCP_CH3_ErrorCount;
            public uint RES_CH1_ErrorCount; public uint RES_CH2_ErrorCount; public uint RES_CH3_ErrorCount;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_TrbBerResult_Res { public Header Header; public Jig_Body_TrbBerResult_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_AirbornOutput_Res { public byte OutputResponse; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_AirbornOutput_Res { public Header Header; public Jig_Body_AirbornOutput_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Body_AirbornInput_Res { public byte InputResponse; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Jig_Packet_AirbornInput_Res { public Header Header; public Jig_Body_AirbornInput_Res Body; public Tail Tail; }
        #endregion

        #region TRCM Requests (TRCM ← SW)

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_DeviceInfo_Req { public Header Header;public Tail Tail; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_Status_Req { public Header Header; public Tail Tail; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AirbornInput_Req { public Header Header; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AuroraGen_Req { public byte GenControl; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AuroraGen_Req { public Header Header; public Trcm_Body_AuroraGen_Req Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_DataCapture_Req { public uint CaptureSize; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_DataCapture_Req { public Header Header; public Trcm_Body_DataCapture_Req Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AirbornOutput_Req { public byte OutputControl; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AirbornOutput_Req { public Header Header; public Trcm_Body_AirbornOutput_Req Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_TxChEnable_Req { public byte EnableControl; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_TxChEnable_Req { public Header Header; public Trcm_Body_TxChEnable_Req Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_TxSignalType_Req { public byte SignalType; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_TxSignalType_Req { public Header Header; public Trcm_Body_TxSignalType_Req Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_ChannelLoopback_Req { public byte LoopbackControl; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_ChannelLoopback_Req { public Header Header; public Trcm_Body_ChannelLoopback_Req Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AdcCapture_Req { public byte AdcChannelIndex; public byte Reserved1; public ushort Start_POS; public ushort SampleCount; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AdcCapture_Req { public Header Header; public Trcm_Body_AdcCapture_Req Body; public Tail Tail; }

        #endregion

        #region TRCM Responses (TRCM → SW)
        // (기존 구조 유지)
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_DeviceInfo_Res { public ushort SoftwareVersion; public ushort RFDCVersion; public ushort ADCSampleRate; public ushort DACSampleRate; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_DeviceInfo_Res { public Header Header; public Trcm_Body_DeviceInfo_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_Status_Res { public uint FPGA_Temperature; public uint ClockStatus; public uint PowerStatus; public uint AuroraStatus; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_Status_Res { public Header Header; public Trcm_Body_Status_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AuroraGen_Res { public byte GenResult; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AuroraGen_Res { public Header Header; public Trcm_Body_AuroraGen_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_DataCapture_Res { public uint CapturedSize; [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)] public byte[] RawData; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_DataCapture_Res { public Header Header; public Trcm_Body_DataCapture_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AirbornOutput_Res { public byte OutputResult; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AirbornOutput_Res { public Header Header; public Trcm_Body_AirbornOutput_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AirbornInput_Res { public byte InputStatus; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AirbornInput_Res { public Header Header; public Trcm_Body_AirbornInput_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_TxChEnable_Res { public byte EnableResult; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_TxChEnable_Res { public Header Header; public Trcm_Body_TxChEnable_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_TxSignalType_Res { public byte SignalTypeResult; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_TxSignalType_Res { public Header Header; public Trcm_Body_TxSignalType_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_ChannelLoopback_Res { public byte LoopbackResult; public byte Reserved1; public ushort Reserved2; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_ChannelLoopback_Res { public Header Header; public Trcm_Body_ChannelLoopback_Res Body; public Tail Tail; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Body_AdcCapture_Res { public byte AdcChannelIndex; public byte Reserved1; public ushort Start_POS; public ushort SampleCount; [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)] public uint[] AdcData; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Trcm_Packet_AdcCapture_Res { public Header Header; public Trcm_Body_AdcCapture_Res Body; public Tail Tail; }
        #endregion
    }
}