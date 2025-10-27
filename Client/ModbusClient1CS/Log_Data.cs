using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace ModbusClientCS
{
    public partial class Log_Data : Form
    {
        private static Log_Data _instance = null;
        private static List<(string sendTime, string recvTime, string type, string data)> logList
            = new List<(string, string, string, string)>();

        string[] txtFiles = null;

        public Log_Data()
        {
            InitializeComponent();
            _instance = this;
            RefreshLogGrid();
        }

        #region (1)그리드 뷰 로그 관련
        public static async Task AddLog(string sendTime, string recvTime, string type, string data) // 비동기 로그 추가
        {
            logList.Add((sendTime, recvTime, type, data));

            if (_instance != null && !_instance.IsDisposed)
            {
                await _instance.InvokeAsync(() =>
                {
                    _instance.poisonDataGridView1.Rows.Add(sendTime, recvTime, type, data);
                });
            }
        }

        private void RefreshLogGrid() // Grid뷰 초기화
        {
            poisonDataGridView1.Rows.Clear();
            foreach (var item in logList)
            {
                poisonDataGridView1.Rows.Add(
                    item.sendTime, item.recvTime, item.type, item.data
                );
            }
        }
        private void poisonDataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            // 특정 열에 대한 검사 
            int targetColumnIndex = 2; // Type 열

            if (e.ColumnIndex == targetColumnIndex)
            {
                if (e.Value != null && e.Value.ToString() == "ERROR")
                {
                    // 해당 행 전체의 배경색을 빨간색으로 변경
                    poisonDataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    poisonDataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White; // 글자색 변경 (선택 사항)
                }
                else
                {
                    // 기본 색상으로 복원 (필수: 그렇지 않으면 다른 행도 빨간색으로 남음)
                    poisonDataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    poisonDataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
        #endregion

        #region (2)로그 정보 텍스트 파일에 저장
        public static void SaveLogToFile(string sendTime, string recvTime, string type, string data)
        {
            //절대경로에 저장
            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogData");
            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(directoryPath, fileName);

            try
            {
                // 경로가 존재하지 않으면 폴더 먼저 생성
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // 로그 파일에 데이터 추가 (append 모드)
                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    //컬럼별 값들 가져옴
                    sw.WriteLine(sendTime + " " + recvTime + " " + type + " " + data + " ");
                    //sw.WriteLine($"{sendTime},{recvTime},{type},{data}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("로그 저장 중 오류 발생: " + ex.Message);
            }
        }
        #endregion

        #region (3) 날짜별 로그 데이터 불러오기
        private void Log_Data_Load(object sender, EventArgs e)
        {
            string folderPath = @"C:\Users\BIT\Desktop\Modbus\ModbusProjectFinal\Client\ModbusClient1CS\bin\Debug\net8.0-windows\LogData"; // 실제 파일 경로

            //파일 경로에 있는.txt 파일을 ComboBox에 추가
            txtFiles = Directory.GetFiles(folderPath, "*.txt");

            foreach (string file in txtFiles)
            {
                //파일 이름만 추출해서 ComboBox에 추가
                LogData_ComboBox.Items.Add(Path.GetFileName(file));
            }
        }

        private void LogData_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string folderPath = @"C:\Users\BIT\Desktop\Modbus\ModbusProjectFinal\Client\ModbusClient1CS\bin\Debug\net8.0-windows\LogData"; // 실제 파일 경로로 변경
            string selectedFile = LogData_ComboBox.SelectedItem.ToString();
            string filePath = Path.Combine(folderPath, selectedFile);

            // 파일 내용 읽기
            string[] lines = File.ReadAllLines(filePath);

            // DataGridView 초기화 (기존에 있던 데이터 삭제)
            poisonDataGridView1.Rows.Clear();

            // 파일 내용에 따라 DataGridView에 컬럼을 추가하고, 데이터 추가
            if (lines.Length > 0)
            {
                foreach (string line in lines)
                {
                    // 줄에서 공백을 기준으로 분리
                    string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string type = parts[1];
                    string sendtime = "";
                    string recvtime = "";
                    string data = "";
                    if (parts.Length >= 3)
                    {
                        if (type == "SEND")
                        {
                            sendtime = parts[0]; // 시간
                            data = string.Join(" ", parts, 2, parts.Length - 2); // 명령어 뒤의 데이터
                        }
                        else
                        {
                            recvtime = parts[0]; // 메시지 종류 (SEND/RECV)
                            data = parts[2];
                        }
                        // AddLog 형식에 맞춰 로그 추가
                        AddLog(sendtime, recvtime, type, data);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (LogData_ComboBox.SelectedIndex >= 0 && txtFiles != null)
            {
                string selectedFile = txtFiles[LogData_ComboBox.SelectedIndex];

                try
                {
                    // 메모장(Notepad)으로 선택한 로그 파일 열기
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = selectedFile,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("파일을 열 수 없습니다: " + ex.Message);
                }
            }
        }

        #endregion  
    }
    public static class LogDataAsync
    {
        public static Task InvokeAsync(this Control control, Action action)
        {
            return Task.Run(() =>
            {
                if (control.InvokeRequired)
                {
                    control.Invoke(action);
                }
                else
                {
                    action();
                }
            });
        }
    }
}
