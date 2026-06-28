using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Warehouse
{
    public partial class FormПоставщики : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Иван\Универ\3 семестр\Информационные технологии\Warehouse.accdb;Persist Security Info=False;";
        OleDbDataAdapter adapter;
        DataSet dataSet;
        OleDbConnection connection;
        public FormПоставщики()
        {
            InitializeComponent();
            dataSet = new DataSet();
            connection = new OleDbConnection(connectionString);

        }
        private void LoadData()
        {
            string query = "SELECT * FROM Поставщики";

            try
            {
                connection.Open();

                adapter = new OleDbDataAdapter(query, connection);

                // Создаем команды для адаптера
                OleDbCommandBuilder commandBuilder = new OleDbCommandBuilder(adapter);
                adapter.InsertCommand = commandBuilder.GetInsertCommand();
                adapter.UpdateCommand = commandBuilder.GetUpdateCommand();
                adapter.DeleteCommand = commandBuilder.GetDeleteCommand();

                dataSet.Clear(); // Очищаем DataSet перед заполнением
                adapter.Fill(dataSet, "Поставщики");

                dataGridView1.DataSource = dataSet.Tables["Поставщики"];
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
            dataGridView1.Columns["ID_Поставщика"].Visible = false;
            dataGridView1.Columns["КонтактнаяИнформация"].HeaderText = "Контактная информация";
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {

            // Проверяем, выбрана ли строка
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Получаем ID выбранной строки
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID_Поставщика"].Value);

                string query = "DELETE FROM Поставщики WHERE ID_Поставщика = @Id";

                try
                {
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();

                        using (OleDbCommand command = new OleDbCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();

                            MessageBox.Show("Запись успешно удалена.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    // Обновляем таблицу после удаления
                    LoadData();
                    connection.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void DataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            connection.Open();
            try
            {
                if (dataSet.HasChanges()) // Проверяем, есть ли изменения
                {
                    adapter.Update(dataSet, "Поставщики"); // Сохраняем изменения
                    dataSet.Tables["Поставщики"].AcceptChanges();
                    dataSet.Clear(); // Очищаем DataSet перед заполнением
                    adapter.Fill(dataSet, "Поставщики");// Подтверждаем изменения в DataSet
                    MessageBox.Show("Изменения успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { connection.Close(); }
        }

        private void TextBoxSearch_TextChanged(object sender, EventArgs e)
        {
            // Получаем введенный текст
            string searchText = textBox1.Text.Trim().ToLower();

            // Если текст пустой, показываем все товары
            if (string.IsNullOrEmpty(searchText))
            {
                // Загружаем все данные
                LoadData();
            }
            else
            {
                // Фильтруем данные по названию товара
                DataView dataView = new DataView(dataSet.Tables["Поставщики"]);
                dataView.RowFilter = string.Format("Название LIKE '%{0}%'", searchText); // Фильтрация по названию

                // Применяем фильтр к DataGridView
                dataGridView1.DataSource = dataView;
            }
        }


        private void FormТовары_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
