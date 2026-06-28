using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
namespace Warehouse
{
    public partial class Form1 : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Иван\Универ\3 семестр\Информационные технологии\Warehouse.accdb;Persist Security Info=False;";
        DataSet dataSet;
        OleDbConnection connection;

        public Form1()
        {
            InitializeComponent();
            dataSet = new DataSet();
            connection = new OleDbConnection(connectionString);
        }

        private void LoadData()
        {
            string query = @"SELECT Поставки.ID_Поставки, Поставки.ID_Товара, Товары.Название AS Товар, 
                             Поставки.ID_Поставщика, Поставщики.Название AS Поставщик, 
                             Поставки.Количество, Поставки.Дата
                             FROM (Поставки
                             INNER JOIN Товары ON Поставки.ID_Товара = Товары.ID_Товара)
                             INNER JOIN Поставщики ON Поставки.ID_Поставщика = Поставщики.ID_Поставщика";

            try
            {
                connection.Open();
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                dataSet.Clear();
                adapter.Fill(dataSet, "Поставки");

                dataGridView1.DataSource = dataSet.Tables["Поставки"];
                initializeGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void initializeGrid()
        {
            dataGridView1.Columns["ID_Поставки"].Visible = false;
            dataGridView1.Columns["ID_Товара"].Visible = false;
            dataGridView1.Columns["ID_Поставщика"].Visible = false;
            dataGridView1.Columns["Товар"].HeaderText = "Товар";
            dataGridView1.Columns["Поставщик"].HeaderText = "Поставщик";
            dataGridView1.Columns["Количество"].HeaderText = "Количество";
            dataGridView1.Columns["Дата"].HeaderText = "Дата";
        }
        private void FormПоставки_Load(object sender, EventArgs e)
        {
            LoadData();
        }



        private void TextBoxSearch2_TextChanged(object sender, EventArgs e)
        {
            // Фильтрация по поставщику
            FilterBySupplier();
        }

       

        private void FilterBySupplier()
        {
            string searchText = textBox2.Text.Trim().ToLower(); // По поставщику

            if (string.IsNullOrEmpty(searchText))
            {
                // Если текстовое поле пустое, загружаем все данные
                LoadData();
            }
            else
            {
                // Фильтруем данные по поставщику
                DataView dataView = new DataView(dataSet.Tables["Поставки"]);
                dataView.RowFilter = string.Format("Поставщик LIKE '%{0}%'", searchText);

                // Применяем фильтр к DataGridView
                dataGridView1.DataSource = dataView;
            }
        }
        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void товарыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormТовары a = new FormТовары();
            a.Show();
        }

        private void поставщикиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormПоставщики a = new FormПоставщики();
            a.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}