using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetsDB
{
    public partial class MainForm : Form
    {
        private string connectionString = @"Server=DESKTOP-O8TSIAS\SQLEXPRESS;Database=AssetsDB;Trusted_Connection=True;";
        private int userRole;
        private string userName;
        public MainForm(int roleID, string fullName)
        {
            InitializeComponent();
            this.userRole = roleID;
            this.userName = fullName;

            MainStyling();
            SetupAccessRights();
        }
        private DataGridView GetActiveDataGridView()
        {
            if (tabControl1.SelectedTab.Name == "tabPage1") return dgvEquipment;
            if (tabControl1.SelectedTab.Name == "tabPage2") return dgvEmployees;
            if (tabControl1.SelectedTab.Name == "tabPage3") return dgvLocations;
            if (tabControl1.SelectedTab.Name == "tabPage4") return dgvMovement;
            if (tabControl1.SelectedTab.Name == "tabPage5") return dgvStatus;
            return null;
        }

        private (string TableName, string PkColumn) GetActiveTableInfo()
        {
            if (tabControl1.SelectedTab.Name == "tabPage1") return ("Оборудование", "ID_Equipment");
            if (tabControl1.SelectedTab.Name == "tabPage2") return ("Сотрудники", "ID_Employee");
            if (tabControl1.SelectedTab.Name == "tabPage3") return ("Помещения", "ID_Location");
            if (tabControl1.SelectedTab.Name == "tabPage4") return ("Движение_оборудования", "ID_Movement");
            if (tabControl1.SelectedTab.Name == "tabPage5") return ("Статус", "ID_Status");
            return ("", "");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshAllData();
        }
        private void MainStyling()
        {
            this.BackColor = Color.FromArgb(32, 34, 37);
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AssetsDB — Панель управления МТБ";

            lblUserInfo.Text = $"Пользователь: {userName}";
            lblUserInfo.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblUserInfo.ForeColor = Color.FromArgb(114, 137, 218);

            if (this.Controls.ContainsKey("tabControl1"))
            {
                TabControl tc = (TabControl)this.Controls["tabControl1"];
                tc.Font = new Font("Segoe UI", 10, FontStyle.Regular);

                foreach (TabPage page in tc.TabPages)
                {
                    page.BackColor = Color.FromArgb(47, 49, 54);
                    page.ForeColor = Color.White;

                    foreach (Control ctrl in page.Controls)
                    {
                        if (ctrl is DataGridView)
                        {
                            StyleDataGridView((DataGridView)ctrl);
                        }
                        else if (ctrl is Button)
                        {
                            StyleButton((Button)ctrl);
                        }
                    }
                }
            }
        }
        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(47, 49, 54);
            dgv.ForeColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(32, 34, 37);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(32, 34, 37);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(114, 137, 218);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;

            dgv.DefaultCellStyle.BackColor = Color.FromArgb(47, 49, 54);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(114, 137, 218);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(54, 57, 63);
        }
        private void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;

            if (btn.Name.Contains("Delete") || btn.Name.Contains("Exit"))
                btn.BackColor = Color.FromArgb(240, 71, 71);
            else if (btn.Name.Contains("Add") || btn.Name.Contains("Register") || btn.Name.Contains("Save"))
                btn.BackColor = Color.FromArgb(67, 181, 129);
            else
                btn.BackColor = Color.FromArgb(114, 137, 218);
        }

        private void SetupAccessRights()
        {
            if (userRole == 2)
            {
                SetControlEnabled("btnAddEquipment", false);
                SetControlEnabled("btnEditEquipment", false);
                SetControlEnabled("btnDeleteEquipment", false);
                SetControlEnabled("btnSaveStatus", false);
                SetControlEnabled("btnRegisterMove", false);
                lblRoleStatus.Text = "Доступ: Чтение (Менеджер)";
                lblRoleStatus.ForeColor = Color.Orange;
            }
            else
            {
                lblRoleStatus.Text = "Доступ: Администратор";
                lblRoleStatus.ForeColor = Color.FromArgb(67, 181, 129);
            }
        }

        private void SetControlEnabled(string name, bool enabled)
        {
            foreach (Control tab in this.Controls)
            {
                if (tab is TabControl)
                {
                    foreach (TabPage page in ((TabControl)tab).TabPages)
                    {
                        if (page.Controls.ContainsKey(name))
                            page.Controls[name].Enabled = enabled;
                    }
                }
            }
        }

        private void RefreshAllData()
        {
            LoadData("SELECT e.ID_Equipment AS [ID], e.Inventory_Number AS [Инв. номер], e.Name AS [Наименование], e.Condition AS [Состояние], e.Cost AS [Стоимость], e.Purchase_Date AS [Дата закупки], emp.Surname + ' ' + emp.Name AS [Ответственный], loc.Room_Name AS [Помещение] FROM Оборудование e JOIN Сотрудники emp ON e.ID_Employee = emp.ID_Employee JOIN Помещения loc ON e.ID_Location = loc.ID_Location", dgvEquipment);
            LoadData("SELECT ID_Employee AS [ID], Surname AS [Фамилия], Name AS [Имя], Patronymic AS [Отчество], Position AS [Должность], Phone AS [Телефон], Email AS [Email] FROM Сотрудники", dgvEmployees);
            LoadData("SELECT ID_Location AS [ID], Room_Name AS [Помещение], Location_Type AS [Тип], Floor AS [Этаж], Area AS [Площадь] FROM Помещения", dgvLocations);
            LoadData("SELECT m.ID_Movement AS [ID], e.Name AS [Оборудование], emp.Surname + ' ' + emp.Name AS [Сотрудник], loc.Room_Name AS [Помещение], m.Move_Date AS [Дата перемещения] FROM Движение_оборудования m JOIN Оборудование e ON m.ID_Equipment = e.ID_Equipment JOIN Сотрудники emp ON m.ID_Employee = emp.ID_Employee JOIN Помещения loc ON m.ID_Location = loc.ID_Location", dgvMovement);
            LoadData("SELECT s.ID_Status AS [ID], e.Name AS [Оборудование], emp.Surname + ' ' + emp.Name AS [Кто изменил], s.Status_Date AS [Дата], s.New_Condition AS [Состояние], s.Notes AS [Описание], s.Maintenance_Cost AS [Затраты] FROM Статус s JOIN Оборудование e ON s.ID_Equipment = e.ID_Equipment JOIN Сотрудники emp ON s.ID_Employee = emp.ID_Employee", dgvStatus);
        }

        private void LoadData(string sql, DataGridView dgv)
        {
            if (dgv == null) return;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении данных: " + ex.Message, "Ошибка СУБД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAllData();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataGridView dgv = GetActiveDataGridView();

            if (dgv == null || dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выделите строку для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
            var tableInfo = GetActiveTableInfo();

            DialogResult result = MessageBox.Show($"Вы уверены, что хотите удалить запись (ID: {selectedId}) из таблицы «{tableInfo.TableName}»?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = $"DELETE FROM {tableInfo.TableName} WHERE {tableInfo.PkColumn} = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedId);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Запись успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshAllData(); 
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547)
                            MessageBox.Show("Нельзя удалить эту запись, так как она используется в других таблицах (например, за сотрудником числится техника)!", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                            MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            DataGridView dgv = GetActiveDataGridView();

            if (dgv == null || dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выделите строку для изменения!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
            var tableInfo = GetActiveTableInfo();

            MessageBox.Show($"Здесь должна открыться форма редактирования.\nВыбрана таблица: {tableInfo.TableName}\nID записи: {selectedId}", "Режим редактирования");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var tableInfo = GetActiveTableInfo();

            MessageBox.Show($"Здесь должна открыться форма добавления новой записи для таблицы: {tableInfo.TableName}", "Режим добавления");
        }
    }
}
