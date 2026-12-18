using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.MikhailovVN.Sprint7.Project.V6.Lib;

namespace Tyuiu.MikhailovVN.Sprint7.Project.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogCsv_MVN.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_MVN.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            SetupGridColumns();
        }

        DataService ds = new DataService();
        bool isUpdating = false;
        string[,] currentMatrix = new string[0, 10];
        string currentFilePath = "";

        private void SetupGridColumns()
        {
            dataGridViewPatients_MVN.RowHeadersVisible = false;
            dataGridViewPatients_MVN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewPatients_MVN.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewPatients_MVN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPatients_MVN.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridViewPatients_MVN.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewPatients_MVN.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewPatients_MVN.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewPatients_MVN.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewPatients_MVN.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridViewPatients_MVN.Columns[0].FillWeight = 35;  
            dataGridViewPatients_MVN.Columns[1].FillWeight = 135; 
            dataGridViewPatients_MVN.Columns[2].FillWeight = 85;  
            dataGridViewPatients_MVN.Columns[3].FillWeight = 115; 
            dataGridViewPatients_MVN.Columns[4].FillWeight = 115; 
            dataGridViewPatients_MVN.Columns[5].FillWeight = 105; 
            dataGridViewPatients_MVN.Columns[6].FillWeight = 95;  
            dataGridViewPatients_MVN.Columns[7].FillWeight = 85;  
            dataGridViewPatients_MVN.Columns[8].FillWeight = 100; 
            dataGridViewPatients_MVN.Columns[9].FillWeight = 130;
        }

        private void DisplayMatrix(string[,] matrix)
        {
            dataGridViewPatients_MVN.Rows.Clear();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                string[] row = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    row[j] = matrix[i, j];
                }
                dataGridViewPatients_MVN.Rows.Add(row);
            }

            UpdateStatisticsAndChart(matrix);
        }

        private string[,] ReadMatrixFromGrid()
        {
            int rows = dataGridViewPatients_MVN.Rows.Count;
            if (dataGridViewPatients_MVN.AllowUserToAddRows) rows--;
            if (rows < 0) rows = 0;

            string[,] matrix = new string[rows, 10];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    object val = dataGridViewPatients_MVN.Rows[i].Cells[j].Value;
                    matrix[i, j] = val != null ? val.ToString().Trim() : "";
                }
            }
            return matrix;
        }

        private void UpdateFilterComboBox()
        {
            isUpdating = true;
            string selected = comboBoxFilterSpec_MVN.SelectedItem?.ToString() ?? "Все";
            comboBoxFilterSpec_MVN.Items.Clear();
            comboBoxFilterSpec_MVN.Items.Add("Все");

            HashSet<string> specs = new HashSet<string>();
            for (int i = 0; i < currentMatrix.GetLength(0); i++)
            {
                if (!string.IsNullOrWhiteSpace(currentMatrix[i, 4]))
                {
                    specs.Add(currentMatrix[i, 4]);
                }
            }

            foreach (string s in specs.OrderBy(x => x))
            {
                comboBoxFilterSpec_MVN.Items.Add(s);
            }

            comboBoxFilterSpec_MVN.SelectedItem = comboBoxFilterSpec_MVN.Items.Contains(selected) ? selected : "Все";
            isUpdating = false;
        }

        private void UpdateStatisticsAndChart(string[,] matrix)
        {
            // Столбец 7 — "Срок нетрудоспособности (дн.)"
            chartPatients_MVN.Series[0].Points.Clear();
            chartPatients_MVN.ChartAreas[0].AxisX.Title = "Пациент";
            chartPatients_MVN.ChartAreas[0].AxisY.Title = "Дни нетрудоспособности";
            chartPatients_MVN.ChartAreas[0].AxisX.Interval = 1;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                string patientName = string.IsNullOrWhiteSpace(matrix[i, 1]) ? $"Пациент {i + 1}" : matrix[i, 1];
                double.TryParse(matrix[i, 7], out double days);

                int pointIndex = chartPatients_MVN.Series[0].Points.AddXY(i, days);
                chartPatients_MVN.Series[0].Points[pointIndex].AxisLabel = patientName;
                chartPatients_MVN.Series[0].Points[pointIndex].IsValueShownAsLabel = true;
            }

        }

        private void OpenCsvFile_MVN_Click(object sender, EventArgs e)
        {
            if (openFileDialogCsv_MVN.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFilePath = openFileDialogCsv_MVN.FileName;
                    currentMatrix = ds.LoadDataFromFile(currentFilePath);
                    DisplayMatrix(currentMatrix);
                    UpdateFilterComboBox();
                    statusLabelFile_MVN.Text = "Открыт файл: " + currentFilePath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveCsvFile_MVN_Click(object sender, EventArgs e)
        {
            currentMatrix = ReadMatrixFromGrid();
            saveFileDialogCsv_MVN.FileName = string.IsNullOrEmpty(currentFilePath) ? "PolyclinicData.csv" : Path.GetFileName(currentFilePath);

            if (saveFileDialogCsv_MVN.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFilePath = saveFileDialogCsv_MVN.FileName;
                    ds.SaveDataToFile(currentFilePath, currentMatrix);
                    UpdateFilterComboBox();
                    UpdateStatisticsAndChart(currentMatrix);
                    statusLabelFile_MVN.Text = "Сохранено в: " + currentFilePath;
                    MessageBox.Show("Данные успешно сохранены!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddRow_MVN_Click(object sender, EventArgs e)
        {
            int nextNum = dataGridViewPatients_MVN.Rows.Count + 1;
            dataGridViewPatients_MVN.Rows.Add(nextNum.ToString(), "Новый пациент", "01.01.1990", "Врач", "Терапевт", "Осмотр", "Да", "0", "Нет", "");
            currentMatrix = ReadMatrixFromGrid();
            UpdateFilterComboBox();
            UpdateStatisticsAndChart(currentMatrix);
        }

        private void DeleteRow_MVN_Click(object sender, EventArgs e)
        {
            if (dataGridViewPatients_MVN.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridViewPatients_MVN.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dataGridViewPatients_MVN.Rows.Remove(row);
                    }
                }
                currentMatrix = ReadMatrixFromGrid();
                UpdateFilterComboBox();
                UpdateStatisticsAndChart(currentMatrix);
            }
            else if (dataGridViewPatients_MVN.CurrentRow != null && !dataGridViewPatients_MVN.CurrentRow.IsNewRow)
            {
                dataGridViewPatients_MVN.Rows.Remove(dataGridViewPatients_MVN.CurrentRow);
                currentMatrix = ReadMatrixFromGrid();
                UpdateFilterComboBox();
                UpdateStatisticsAndChart(currentMatrix);
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonSearch_MVN_Click(object sender, EventArgs e)
        {
            string[,] result = ds.SearchData(currentMatrix, textBoxSearch_MVN.Text);
            DisplayMatrix(result);
        }

        private void comboBoxFilterSpec_MVN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isUpdating) return;
            string filter = comboBoxFilterSpec_MVN.SelectedItem?.ToString() ?? "Все";
            string[,] result = ds.FilterByColumn(currentMatrix, 4, filter);
            DisplayMatrix(result);
        }

        private void buttonSortAsc_MVN_Click(object sender, EventArgs e)
        {
            int colIndex = comboBoxSortCol_MVN.SelectedIndex >= 0 ? comboBoxSortCol_MVN.SelectedIndex : 1;
            string[,] sorted = ds.SortByColumn(ReadMatrixFromGrid(), colIndex, true);
            DisplayMatrix(sorted);
        }

        private void buttonSortDesc_MVN_Click(object sender, EventArgs e)
        {
            int colIndex = comboBoxSortCol_MVN.SelectedIndex >= 0 ? comboBoxSortCol_MVN.SelectedIndex : 1;
            string[,] sorted = ds.SortByColumn(ReadMatrixFromGrid(), colIndex, false);
            DisplayMatrix(sorted);
        }

        private void buttonResetView_MVN_Click(object sender, EventArgs e)
        {
            textBoxSearch_MVN.Text = "";
            if (comboBoxFilterSpec_MVN.Items.Count > 0) comboBoxFilterSpec_MVN.SelectedIndex = 0;
            DisplayMatrix(currentMatrix);
        }

        private void dataGridViewPatients_MVN_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            currentMatrix = ReadMatrixFromGrid();
            UpdateFilterComboBox();
            UpdateStatisticsAndChart(currentMatrix);
        }

        private void OpenAbout_MVN_Click(object sender, EventArgs e)
        {
            FormAbout_MVN aboutForm = new FormAbout_MVN();
            aboutForm.ShowDialog();
        }

        private void OpenManual_MVN_Click(object sender, EventArgs e)
        {
            FormManual_MVN manualForm = new FormManual_MVN();
            manualForm.ShowDialog();
        }
        private void ExitApp_MVN_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
