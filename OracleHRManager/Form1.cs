using System;
using System.IO;
using System.Text.Json;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client; // 引入剛剛裝好的 Oracle 套件

namespace OracleHRManager
{
    public partial class Form1 : Form
    {
        private readonly string connString;

        public Form1()
        {
            InitializeComponent();
            connString = LoadConnectionString();
        }

        private string LoadConnectionString()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
            {
                MessageBox.Show("找不到 appsettings.json 設定檔，請參考範例檔建立！", "設定錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
            string json = File.ReadAllText(path);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("ConnectionString").GetString() ?? "";
        }
        private void LoadEmployees()
        {
            // 把原本 button1_Click 裡面的整個查詢程式碼剪下貼到這裡
            // 取得使用者在輸入框打的字，並去掉前後多餘空白
            string keyword = textBox1.Text.Trim();


            try
            {
                using (OracleConnection conn = new OracleConnection(connString))
                {
                    conn.Open();

                    // 準備 SQL：如果有輸入關鍵字就加上 WHERE 條件，沒輸入就查全部
                    string sql = "SELECT * FROM EMP";
                    if (!string.IsNullOrEmpty(keyword))
                    {
                        // 使用 UPPER() 讓大小寫都能搜到；用 :p_name 當作參數佔位符
                        sql += " WHERE UPPER(ENAME) LIKE UPPER(:p_name)";
                    }

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        // 重要習慣：讓 Oracle 依照「參數名稱」對應，避免未來多參數時順序錯亂
                        cmd.BindByName = true;

                        if (!string.IsNullOrEmpty(keyword))
                        {
                            // 透過 OracleParameter 安全地把值帶進去（前後加上 % 做模糊搜尋）
                            cmd.Parameters.Add("p_name", OracleDbType.Varchar2).Value = "%" + keyword + "%";
                        }

                        // 把設定好參數的 cmd 交給 Adapter 去撈資料
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("查詢失敗：\n" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }
        


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. 前端防呆：確認輸入的員工編號與幅度都是合法數字
            if (!int.TryParse(textBox2.Text.Trim(), out int empno))
            {
                MessageBox.Show("請輸入正確的數字員工編號！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(textBox3.Text.Trim(), out decimal percent))
            {
                MessageBox.Show("請輸入正確的調薪幅度數字（例如 10）！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(connString))
                {
                    conn.Open();

                    // 2. 指定要呼叫的 Package Function，並將 CommandType 設為 StoredProcedure
                    using (OracleCommand cmd = new OracleCommand("emptools.raiseSal", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;

                        // 3. 因為 raiseSal 是 Function，必須先加上一個 ReturnValue 參數來接回傳值 (1 或 0)
                        OracleParameter retParam = new OracleParameter("ret_val", OracleDbType.Decimal);
                        retParam.Direction = ParameterDirection.ReturnValue;
                        cmd.Parameters.Add(retParam);

                        // 4. 傳入你在 PL/SQL 定義的兩個參數 (名稱必須與 Package 完全一致)
                        cmd.Parameters.Add("p_empno", OracleDbType.Int32).Value = empno;
                        cmd.Parameters.Add("p_percent", OracleDbType.Decimal).Value = percent;

                        // 5. 執行資料庫函數
                        cmd.ExecuteNonQuery();

                        // 6. 讀取 Oracle 回傳的結果 (1 = 成功, 0 = 找不到員工)
                        int result = Convert.ToInt32(retParam.Value.ToString());

                        if (result == 1)
                        {
                            MessageBox.Show($"員工 {empno} 調薪 {percent}% 成功！", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadEmployees(); // 自動刷新表格，直接看到最新薪資
                        }
                        else
                        {
                            MessageBox.Show($"找不到員工編號 {empno}，未異動任何資料。", "查無此人", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                // 精準攔截 Oracle Trigger 拋出的自訂錯誤 (ORA-20000 ~ ORA-20999)
                if (ex.Number >= 20000 && ex.Number <= 20999)
                {
                    MessageBox.Show($"資料庫規則攔截（ORA-{ex.Number}）：\n{ex.Message}", "調薪遭拒絕", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    MessageBox.Show($"Oracle 執行錯誤（ORA-{ex.Number}）：\n{ex.Message}", "資料庫錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("系統錯誤：\n" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}