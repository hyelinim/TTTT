using DevExpress.Xpo.Logger;
using JIG_TRCM_Clnt;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Googling_Serv
{
    public partial class Clnt_ui : Form
    {
        private Jig _Jig = new Jig();
        private Trcm _Trcm = new Trcm();
        private Dictionary<string, List<string>> comboData = new Dictionary<string, List<string>>();
        private System.Windows.Forms.Timer timerLog = new System.Windows.Forms.Timer();

        public Clnt_ui()
        {
            InitializeComponent();
            InitializeComboBoxes();

            timerLog.Interval = 100;
            timerLog.Tick += logTimer_Tick;
            timerLog.Start();

        }
        private void InitializeComboBoxes()
        {
            // 첫 번째 ComboBox에 아이템 추가
            comboBox1.Items.Add("장치 정보 초회 요청");
            comboBox1.Items.Add("상태 조회 요청");
            comboBox1.Items.Add("Aurora Loopback 설정 요청");
            comboBox1.Items.Add("UDAM BER 검사 설정 요청");
            comboBox1.Items.Add("UDAM BER 검사 결과 요청");
            comboBox1.Items.Add("TRB BER 검사 설정 요청");
            comboBox1.Items.Add("TRB BER 검사 결과 요청");
            comboBox1.Items.Add("Airborn Output 설정 요청");
            comboBox1.Items.Add("Airborn Input 상태 요청");

            // 두 번째 ComboBox에 아이템 추가
            comboBox2.Items.Add("장치 정보 초회 요청");
            comboBox2.Items.Add("상태 조회 요청");
            comboBox2.Items.Add("통신신호 발생 요청");
            comboBox2.Items.Add("통신신호 데이터 수집 요청");
            comboBox2.Items.Add("Airborn Output 설정 요청");
            comboBox2.Items.Add("Airborn Input 상태 요청");
            comboBox2.Items.Add("송신채널 활성화 설정 요청");
            comboBox2.Items.Add("송신채널 신호 형태 설정 요청");
            comboBox2.Items.Add("송수신 채널 Loopback 설정 요청");
            comboBox2.Items.Add("ADC Capture 데이터 요청");

            comboData.Clear();

            // 각 항목에 따른 두 번째 ComboBox 데이터 설정
            comboData["장치 정보 초회 요청"] = new List<string> { "" };
            comboData["상태 조회 요청"] = new List<string> { "" };
            comboData["Aurora Loopback 설정 요청"] = new List<string> { "OFF", "ON" };
            comboData["UDAM BER 검사 설정 요청"] = new List<string> { "검사 정지", "검사 시작" };
            comboData["UDAM BER 검사 결과 요청"] = new List<string> { "" };
            comboData["TRB BER 검사 설정 요청"] = new List<string> { "검사 정지", "검사 시작" };
            comboData["TRB BER 검사 결과 요청"] = new List<string> { "" };
            comboData["Airborn Output 설정 요청"] = new List<string> { "Bit1", "Bit2", "Bit3" };
            comboData["Airborn Input 상태 요청"] = new List<string> { "" };

            comboData["장치 정보 초회 요청"] = new List<string> { "" };
            comboData["상태 조회 요청"] = new List<string> { "" };
            comboData["통신신호 발생 요청"] = new List<string> { "OFF", "ON" };
            comboData["통신신호 데이터 수집 요청"] = new List<string> { "" };
            comboData["Airborn Output 설정 요청"] = new List<string> { "OFF", "ON" };
            comboData["Airborn Input 상태 요청"] = new List<string> { "" };
            comboData["송신채널 활성화 설정 요청"] = new List<string> { "" };
            comboData["송신채널 신호 형태 설정 요청"] = new List<string> { "OFF", "ON" };
            comboData["송수신 채널 Loopback 설정 요청"] = new List<string> { "" };
            comboData["ADC Capture 데이터 요청"] = new List<string> { "" };

            // 첫 번째 ComboBox 선택 이벤트 연결
            comboBox1.SelectedIndexChanged -= ComboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;

            // 두 번째 ComboBox 선택 이벤트 연결
            comboBox2.SelectedIndexChanged -= ComboBox2_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
        }

        // 첫 번째 ComboBox 선택 시 두 번째 ComboBox 업데이트
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboBox1.SelectedItem?.ToString();
            comboBox3.Items.Clear(); // 기존 항목 제거

            if (!string.IsNullOrEmpty(selected) && comboData.ContainsKey(selected))
            {
                comboBox3.Items.AddRange(comboData[selected].ToArray());
                if(comboBox3.Items.Count > 0)
                {
                    comboBox3.SelectedIndex = 0; // 첫 번째 항목 선택
                }
            }
        }


        private void Clnt_ui_Shown(object sender, EventArgs e)
        {
            
        }

        private void Clnt_ui_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBox1.SelectedIndex;
            int subIndex = comboBox3.SelectedIndex;

            if (selectedIndex >= 0)
            {
                // JigClnt에게 명령 전송 시키기
                _Jig.SendJigCommand(selectedIndex, subIndex);
            }
            else
            {
                MessageBox.Show("명령을 먼저 선택해주세요!");
            }
        }

        private async void Button5_Click(object sender, EventArgs e)
        {
            string ipInput = txtIP.Text.Trim();
            string portInput = txtPort.Text.Trim();

            // 2. 입력값 검증 (비어있으면 연결 시도조차 안 함)
            if (string.IsNullOrEmpty(ipInput) || string.IsNullOrEmpty(portInput))
            {
                MessageBox.Show("IP와 Port를 모두 입력해주세요.");
                return;
            }

            // 3. 숫자로 변환 시도
            if (!int.TryParse(portInput, out int finalPort))
            {
                MessageBox.Show($"포트 번호가 올바르지 않습니다: {portInput}");
                return;
            }

            try
            {
                textStatus.Text = $"{finalPort}번 연결 중...";
                await _Jig.Start(ipInput, finalPort);

                textStatus.Text = "Jig 연결 성공";
                AddLogJig($"[JIG]{ipInput}:{finalPort} 연결되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("연결 실패: " + ex.Message);
            }
        }

        private void textStatus_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _Jig.Stop();
                textStatus.Text = "JIG 연결 해제됨";
                AddLogJig("[JIG] 연결이 종료되었습니다.");

                Trcm_status.Text = "TRCM 연결 해제됨";
                AddLogTrcm("[TRCM] 연결이 종료되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("연결 해제 중 오류 발생: " + ex.Message);
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        // JIG 전용 로그 출력
        private void AddLogJig(string message)
        {
            if (listBox1.InvokeRequired)
            {
                listBox1.Invoke(new Action(() => AddLogJig(message)));
            }
            else
            {
                string logLine = $"[{DateTime.Now:HH:mm:ss}] {message}";

                listBox1.Items.Insert(0, message);
            }
        }

        // TRCM 전용 로그 출력
        private void AddLogTrcm(string message)
        {
            // 여기서 listBox2를 사용합니다!
            if (listBox2.InvokeRequired)
            {
                listBox2.Invoke(new Action(() => AddLogTrcm(message)));
            }
            else
            {
                string logLine = $"[{DateTime.Now:HH:mm:ss}] {message}";
                listBox2.Items.Insert(0, message);
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboBox2.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selected)) return;

            comboBox4.Items.Clear();

            if (comboData.ContainsKey(selected))
            {
                comboBox4.Items.AddRange(comboData[selected].ToArray());
                if (comboBox4.Items.Count > 0)
                {
                    comboBox4.SelectedIndex = 0; // 첫 번째 항목 자동 선택
                }
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            string ipInput = Trcm_txtIP.Text.Trim();
            string portInput = Trcm_txtPort.Text.Trim();

            if (string.IsNullOrEmpty(ipInput) || string.IsNullOrEmpty(portInput))
            {
                MessageBox.Show("IP와 Port를 모두 입력해주세요.");
                return;
            }

            // 3. 숫자로 변환 시도
            if (!int.TryParse(portInput, out int finalPort))
            {
                MessageBox.Show($"포트 번호가 올바르지 않습니다: {portInput}");
                return;
            }

            try
            {
                Trcm_status.Text = $"{finalPort}번 연결 중...";
                await _Trcm.Start(ipInput, finalPort);
                Trcm_status.Text = "TRCM 연결 성공";
                AddLogTrcm($"[TRCM] {ipInput}:{finalPort} 연결되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("연결 실패: " + ex.Message);
            }
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBox2.SelectedIndex;
            int subIndex = comboBox4.SelectedIndex;

            if (selectedIndex >= 0)
            {
                // TrcmClnt에게 명령 전송 시키기
                _Trcm.SendTrcmCommand(selectedIndex, subIndex);
            }
            else
            {
                MessageBox.Show("명령을 먼저 선택해주세요!");
            }
        }

        private void Trcm_status_TextChanged(object sender, EventArgs e)
        {

        }
        private void logTimer_Tick(object sender, EventArgs e)
        {

            while (Shared.Helpers.Logger.LogQueue.TryDequeue(out string log))
            {
                string timeLog = $"[{DateTime.Now:HH:mm:ss}] {log}";

                if (log.ToUpper().Contains("[TRCM]"))
                {
                    listBox2.Items.Insert(0, timeLog); // 최신 로그를 맨 위로
                }
                else
                {
                    listBox1.Items.Insert(0, timeLog); // JIG 관련 로그
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _Trcm.Stop();
            Trcm_status.Text = "JIG 연결 해제";
        }

        private void Trcm_status_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
