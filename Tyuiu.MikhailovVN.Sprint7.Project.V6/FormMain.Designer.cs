using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.MikhailovVN.Sprint7.Project.V6
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            menuStripMain_MVN = new MenuStrip();
            menuItemFile_MVN = new ToolStripMenuItem();
            menuItemOpen_MVN = new ToolStripMenuItem();
            menuItemSave_MVN = new ToolStripMenuItem();
            menuItemExit_MVN = new ToolStripMenuItem();
            menuItemEdit_MVN = new ToolStripMenuItem();
            menuItemAddRow_MVN = new ToolStripMenuItem();
            menuItemDeleteRow_MVN = new ToolStripMenuItem();
            menuItemHelp_MVN = new ToolStripMenuItem();
            menuItemManual_MVN = new ToolStripMenuItem();
            menuItemAbout_MVN = new ToolStripMenuItem();
            panelTools_MVN = new Panel();
            buttonResetView_MVN = new Button();
            buttonSortDesc_MVN = new Button();
            buttonSortAsc_MVN = new Button();
            comboBoxSortCol_MVN = new ComboBox();
            labelSort_MVN = new Label();
            comboBoxFilterSpec_MVN = new ComboBox();
            labelFilter_MVN = new Label();
            buttonSearch_MVN = new Button();
            textBoxSearch_MVN = new TextBox();
            labelSearch_MVN = new Label();
            buttonDeletePatient_MVN = new Button();
            buttonAddPatient_MVN = new Button();
            buttonSaveFile_MVN = new Button();
            buttonOpenFile_MVN = new Button();
            splitContainerMain_MVN = new SplitContainer();
            groupBoxGrid_MVN = new GroupBox();
            dataGridViewPatients_MVN = new DataGridView();
            groupBoxAnalytics_MVN = new GroupBox();
            chartPatients_MVN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxStats_MVN = new GroupBox();
            labelStatMaxTitle_MVN = new Label();
            labelStatMaxVal_MVN = new Label();
            labelStatMinTitle_MVN = new Label();
            labelStatMinVal_MVN = new Label();
            labelStatAvgTitle_MVN = new Label();
            labelStatAvgVal_MVN = new Label();
            labelStatSumTitle_MVN = new Label();
            labelStatSumVal_MVN = new Label();
            labelStatCountTitle_MVN = new Label();
            labelStatCountVal_MVN = new Label();
            statusStripMain_MVN = new StatusStrip();
            statusLabelFile_MVN = new ToolStripStatusLabel();
            openFileDialogCsv_MVN = new OpenFileDialog();
            saveFileDialogCsv_MVN = new SaveFileDialog();
            toolTipMain_MVN = new ToolTip(components);
            ColumnNum_MVN = new DataGridViewTextBoxColumn();
            ColumnPatient_MVN = new DataGridViewTextBoxColumn();
            ColumnBirthDate_MVN = new DataGridViewTextBoxColumn();
            ColumnDoctor_MVN = new DataGridViewTextBoxColumn();
            ColumnProfile_MVN = new DataGridViewTextBoxColumn();
            ColumnDiagnosis_MVN = new DataGridViewTextBoxColumn();
            ColumnOutpatient_MVN = new DataGridViewTextBoxColumn();
            ColumnDays_MVN = new DataGridViewTextBoxColumn();
            ColumnDispensary_MVN = new DataGridViewTextBoxColumn();
            ColumnNote_MVN = new DataGridViewTextBoxColumn();
            menuStripMain_MVN.SuspendLayout();
            panelTools_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_MVN).BeginInit();
            splitContainerMain_MVN.Panel1.SuspendLayout();
            splitContainerMain_MVN.Panel2.SuspendLayout();
            splitContainerMain_MVN.SuspendLayout();
            groupBoxGrid_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatients_MVN).BeginInit();
            groupBoxAnalytics_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartPatients_MVN).BeginInit();
            groupBoxStats_MVN.SuspendLayout();
            statusStripMain_MVN.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain_MVN
            // 
            menuStripMain_MVN.ImageScalingSize = new Size(32, 32);
            menuStripMain_MVN.Items.AddRange(new ToolStripItem[] { menuItemFile_MVN, menuItemEdit_MVN, menuItemHelp_MVN });
            menuStripMain_MVN.Location = new Point(0, 0);
            menuStripMain_MVN.Name = "menuStripMain_MVN";
            menuStripMain_MVN.Padding = new Padding(11, 4, 0, 4);
            menuStripMain_MVN.Size = new Size(2199, 44);
            menuStripMain_MVN.TabIndex = 0;
            // 
            // menuItemFile_MVN
            // 
            menuItemFile_MVN.DropDownItems.AddRange(new ToolStripItem[] { menuItemOpen_MVN, menuItemSave_MVN, menuItemExit_MVN });
            menuItemFile_MVN.Name = "menuItemFile_MVN";
            menuItemFile_MVN.Size = new Size(90, 36);
            menuItemFile_MVN.Text = "Файл";
            // 
            // menuItemOpen_MVN
            // 
            menuItemOpen_MVN.Name = "menuItemOpen_MVN";
            menuItemOpen_MVN.Size = new Size(328, 44);
            menuItemOpen_MVN.Text = "Открыть CSV...";
            menuItemOpen_MVN.Click += OpenCsvFile_MVN_Click;
            // 
            // menuItemSave_MVN
            // 
            menuItemSave_MVN.Name = "menuItemSave_MVN";
            menuItemSave_MVN.Size = new Size(328, 44);
            menuItemSave_MVN.Text = "Сохранить CSV...";
            menuItemSave_MVN.Click += SaveCsvFile_MVN_Click;
            // 
            // menuItemExit_MVN
            // 
            menuItemExit_MVN.Name = "menuItemExit_MVN";
            menuItemExit_MVN.Size = new Size(328, 44);
            menuItemExit_MVN.Text = "Выход";
            menuItemExit_MVN.Click += ExitApp_MVN_Click;
            // 
            // menuItemEdit_MVN
            // 
            menuItemEdit_MVN.DropDownItems.AddRange(new ToolStripItem[] { menuItemAddRow_MVN, menuItemDeleteRow_MVN });
            menuItemEdit_MVN.Name = "menuItemEdit_MVN";
            menuItemEdit_MVN.Size = new Size(112, 36);
            menuItemEdit_MVN.Text = "Записи";
            // 
            // menuItemAddRow_MVN
            // 
            menuItemAddRow_MVN.Name = "menuItemAddRow_MVN";
            menuItemAddRow_MVN.Size = new Size(377, 44);
            menuItemAddRow_MVN.Text = "Добавить пациента";
            menuItemAddRow_MVN.Click += AddRow_MVN_Click;
            // 
            // menuItemDeleteRow_MVN
            // 
            menuItemDeleteRow_MVN.Name = "menuItemDeleteRow_MVN";
            menuItemDeleteRow_MVN.Size = new Size(377, 44);
            menuItemDeleteRow_MVN.Text = "Удалить выбранного";
            menuItemDeleteRow_MVN.Click += DeleteRow_MVN_Click;
            // 
            // menuItemHelp_MVN
            // 
            menuItemHelp_MVN.DropDownItems.AddRange(new ToolStripItem[] { menuItemManual_MVN, menuItemAbout_MVN });
            menuItemHelp_MVN.Name = "menuItemHelp_MVN";
            menuItemHelp_MVN.Size = new Size(126, 36);
            menuItemHelp_MVN.Text = "Справка";
            // 
            // menuItemManual_MVN
            // 
            menuItemManual_MVN.Name = "menuItemManual_MVN";
            menuItemManual_MVN.Size = new Size(444, 44);
            menuItemManual_MVN.Text = "Руководство пользователя";
            menuItemManual_MVN.Click += OpenManual_MVN_Click;
            // 
            // menuItemAbout_MVN
            // 
            menuItemAbout_MVN.Name = "menuItemAbout_MVN";
            menuItemAbout_MVN.Size = new Size(444, 44);
            menuItemAbout_MVN.Text = "О программе";
            menuItemAbout_MVN.Click += OpenAbout_MVN_Click;
            // 
            // panelTools_MVN
            // 
            panelTools_MVN.BackColor = SystemColors.ControlLight;
            panelTools_MVN.Controls.Add(buttonResetView_MVN);
            panelTools_MVN.Controls.Add(buttonSortDesc_MVN);
            panelTools_MVN.Controls.Add(buttonSortAsc_MVN);
            panelTools_MVN.Controls.Add(comboBoxSortCol_MVN);
            panelTools_MVN.Controls.Add(labelSort_MVN);
            panelTools_MVN.Controls.Add(comboBoxFilterSpec_MVN);
            panelTools_MVN.Controls.Add(labelFilter_MVN);
            panelTools_MVN.Controls.Add(buttonSearch_MVN);
            panelTools_MVN.Controls.Add(textBoxSearch_MVN);
            panelTools_MVN.Controls.Add(labelSearch_MVN);
            panelTools_MVN.Controls.Add(buttonDeletePatient_MVN);
            panelTools_MVN.Controls.Add(buttonAddPatient_MVN);
            panelTools_MVN.Controls.Add(buttonSaveFile_MVN);
            panelTools_MVN.Controls.Add(buttonOpenFile_MVN);
            panelTools_MVN.Dock = DockStyle.Top;
            panelTools_MVN.Location = new Point(0, 44);
            panelTools_MVN.Margin = new Padding(6);
            panelTools_MVN.Name = "panelTools_MVN";
            panelTools_MVN.Size = new Size(2199, 98);
            panelTools_MVN.TabIndex = 1;
            // 
            // buttonResetView_MVN
            // 
            buttonResetView_MVN.Location = new Point(2052, 17);
            buttonResetView_MVN.Margin = new Padding(6);
            buttonResetView_MVN.Name = "buttonResetView_MVN";
            buttonResetView_MVN.Size = new Size(126, 64);
            buttonResetView_MVN.TabIndex = 13;
            buttonResetView_MVN.Text = "Сброс";
            toolTipMain_MVN.SetToolTip(buttonResetView_MVN, "Сбросить поиск и фильтры");
            buttonResetView_MVN.UseVisualStyleBackColor = true;
            buttonResetView_MVN.Click += buttonResetView_MVN_Click;
            // 
            // buttonSortDesc_MVN
            // 
            buttonSortDesc_MVN.Location = new Point(1969, 17);
            buttonSortDesc_MVN.Margin = new Padding(6);
            buttonSortDesc_MVN.Name = "buttonSortDesc_MVN";
            buttonSortDesc_MVN.Size = new Size(65, 64);
            buttonSortDesc_MVN.TabIndex = 12;
            buttonSortDesc_MVN.Text = "▼";
            toolTipMain_MVN.SetToolTip(buttonSortDesc_MVN, "Сортировать по убыванию");
            buttonSortDesc_MVN.UseVisualStyleBackColor = true;
            buttonSortDesc_MVN.Click += buttonSortDesc_MVN_Click;
            // 
            // buttonSortAsc_MVN
            // 
            buttonSortAsc_MVN.Location = new Point(1892, 17);
            buttonSortAsc_MVN.Margin = new Padding(6);
            buttonSortAsc_MVN.Name = "buttonSortAsc_MVN";
            buttonSortAsc_MVN.Size = new Size(65, 64);
            buttonSortAsc_MVN.TabIndex = 11;
            buttonSortAsc_MVN.Text = "▲";
            toolTipMain_MVN.SetToolTip(buttonSortAsc_MVN, "Сортировать по возрастанию");
            buttonSortAsc_MVN.UseVisualStyleBackColor = true;
            buttonSortAsc_MVN.Click += buttonSortAsc_MVN_Click;
            // 
            // comboBoxSortCol_MVN
            // 
            comboBoxSortCol_MVN.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortCol_MVN.Items.AddRange(new object[] { "№", "ФИО пациента", "Дата рождения", "ФИО врача", "Специализация", "Диагноз", "Амбулаторно", "Срок нетруд. (дн.)" });
            comboBoxSortCol_MVN.Location = new Point(1668, 26);
            comboBoxSortCol_MVN.Margin = new Padding(6);
            comboBoxSortCol_MVN.Name = "comboBoxSortCol_MVN";
            comboBoxSortCol_MVN.Size = new Size(210, 40);
            comboBoxSortCol_MVN.TabIndex = 10;
            // 
            // labelSort_MVN
            // 
            labelSort_MVN.AutoSize = true;
            labelSort_MVN.Location = new Point(1523, 34);
            labelSort_MVN.Margin = new Padding(6, 0, 6, 0);
            labelSort_MVN.Name = "labelSort_MVN";
            labelSort_MVN.Size = new Size(151, 32);
            labelSort_MVN.TabIndex = 9;
            labelSort_MVN.Text = "Сортировка:";
            // 
            // comboBoxFilterSpec_MVN
            // 
            comboBoxFilterSpec_MVN.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterSpec_MVN.Location = new Point(1287, 26);
            comboBoxFilterSpec_MVN.Margin = new Padding(6);
            comboBoxFilterSpec_MVN.Name = "comboBoxFilterSpec_MVN";
            comboBoxFilterSpec_MVN.Size = new Size(210, 40);
            comboBoxFilterSpec_MVN.TabIndex = 8;
            toolTipMain_MVN.SetToolTip(comboBoxFilterSpec_MVN, "Фильтрация по специализации врача");
            comboBoxFilterSpec_MVN.SelectedIndexChanged += comboBoxFilterSpec_MVN_SelectedIndexChanged;
            // 
            // labelFilter_MVN
            // 
            labelFilter_MVN.AutoSize = true;
            labelFilter_MVN.Location = new Point(1185, 34);
            labelFilter_MVN.Margin = new Padding(6, 0, 6, 0);
            labelFilter_MVN.Name = "labelFilter_MVN";
            labelFilter_MVN.Size = new Size(99, 32);
            labelFilter_MVN.TabIndex = 7;
            labelFilter_MVN.Text = "Фильтр:";
            // 
            // buttonSearch_MVN
            // 
            buttonSearch_MVN.Location = new Point(1040, 17);
            buttonSearch_MVN.Margin = new Padding(6);
            buttonSearch_MVN.Name = "buttonSearch_MVN";
            buttonSearch_MVN.Size = new Size(121, 64);
            buttonSearch_MVN.TabIndex = 6;
            buttonSearch_MVN.Text = "Найти";
            toolTipMain_MVN.SetToolTip(buttonSearch_MVN, "Выполнить поиск по всем полям");
            buttonSearch_MVN.UseVisualStyleBackColor = true;
            buttonSearch_MVN.Click += buttonSearch_MVN_Click;
            // 
            // textBoxSearch_MVN
            // 
            textBoxSearch_MVN.Location = new Point(787, 26);
            textBoxSearch_MVN.Margin = new Padding(6);
            textBoxSearch_MVN.Name = "textBoxSearch_MVN";
            textBoxSearch_MVN.Size = new Size(238, 39);
            textBoxSearch_MVN.TabIndex = 5;
            toolTipMain_MVN.SetToolTip(textBoxSearch_MVN, "Введите ФИО, диагноз или врача");
            // 
            // labelSearch_MVN
            // 
            labelSearch_MVN.AutoSize = true;
            labelSearch_MVN.Location = new Point(702, 34);
            labelSearch_MVN.Margin = new Padding(6, 0, 6, 0);
            labelSearch_MVN.Name = "labelSearch_MVN";
            labelSearch_MVN.Size = new Size(87, 32);
            labelSearch_MVN.TabIndex = 4;
            labelSearch_MVN.Text = "Поиск:";
            // 
            // buttonDeletePatient_MVN
            // 
            buttonDeletePatient_MVN.Location = new Point(526, 17);
            buttonDeletePatient_MVN.Margin = new Padding(6);
            buttonDeletePatient_MVN.Name = "buttonDeletePatient_MVN";
            buttonDeletePatient_MVN.Size = new Size(149, 64);
            buttonDeletePatient_MVN.TabIndex = 3;
            buttonDeletePatient_MVN.Text = "- Удалить";
            toolTipMain_MVN.SetToolTip(buttonDeletePatient_MVN, "Удалить выделенную строку");
            buttonDeletePatient_MVN.UseVisualStyleBackColor = true;
            buttonDeletePatient_MVN.Click += DeleteRow_MVN_Click;
            // 
            // buttonAddPatient_MVN
            // 
            buttonAddPatient_MVN.Location = new Point(357, 17);
            buttonAddPatient_MVN.Margin = new Padding(6);
            buttonAddPatient_MVN.Name = "buttonAddPatient_MVN";
            buttonAddPatient_MVN.Size = new Size(158, 64);
            buttonAddPatient_MVN.TabIndex = 2;
            buttonAddPatient_MVN.Text = "+ Добавить";
            toolTipMain_MVN.SetToolTip(buttonAddPatient_MVN, "Добавить новую запись пациента");
            buttonAddPatient_MVN.UseVisualStyleBackColor = true;
            buttonAddPatient_MVN.Click += AddRow_MVN_Click;
            // 
            // buttonSaveFile_MVN
            // 
            buttonSaveFile_MVN.BackColor = Color.SeaGreen;
            buttonSaveFile_MVN.ForeColor = Color.White;
            buttonSaveFile_MVN.Location = new Point(178, 17);
            buttonSaveFile_MVN.Margin = new Padding(6);
            buttonSaveFile_MVN.Name = "buttonSaveFile_MVN";
            buttonSaveFile_MVN.Size = new Size(158, 64);
            buttonSaveFile_MVN.TabIndex = 1;
            buttonSaveFile_MVN.Text = "Сохранить";
            toolTipMain_MVN.SetToolTip(buttonSaveFile_MVN, "Сохранить таблицу в CSV-файл");
            buttonSaveFile_MVN.UseVisualStyleBackColor = false;
            buttonSaveFile_MVN.Click += SaveCsvFile_MVN_Click;
            // 
            // buttonOpenFile_MVN
            // 
            buttonOpenFile_MVN.BackColor = Color.RoyalBlue;
            buttonOpenFile_MVN.ForeColor = Color.White;
            buttonOpenFile_MVN.Location = new Point(19, 17);
            buttonOpenFile_MVN.Margin = new Padding(6);
            buttonOpenFile_MVN.Name = "buttonOpenFile_MVN";
            buttonOpenFile_MVN.Size = new Size(149, 64);
            buttonOpenFile_MVN.TabIndex = 0;
            buttonOpenFile_MVN.Text = "Открыть";
            toolTipMain_MVN.SetToolTip(buttonOpenFile_MVN, "Загрузить данные из CSV-файла");
            buttonOpenFile_MVN.UseVisualStyleBackColor = false;
            buttonOpenFile_MVN.Click += OpenCsvFile_MVN_Click;
            // 
            // splitContainerMain_MVN
            // 
            splitContainerMain_MVN.Dock = DockStyle.Fill;
            splitContainerMain_MVN.Location = new Point(0, 142);
            splitContainerMain_MVN.Margin = new Padding(6);
            splitContainerMain_MVN.Name = "splitContainerMain_MVN";
            // 
            // splitContainerMain_MVN.Panel1
            // 
            splitContainerMain_MVN.Panel1.Controls.Add(groupBoxGrid_MVN);
            splitContainerMain_MVN.Panel1.Padding = new Padding(15, 17, 15, 17);
            // 
            // splitContainerMain_MVN.Panel2
            // 
            splitContainerMain_MVN.Panel2.Controls.Add(groupBoxAnalytics_MVN);
            splitContainerMain_MVN.Panel2.Padding = new Padding(15, 17, 15, 17);
            splitContainerMain_MVN.Size = new Size(2199, 1141);
            splitContainerMain_MVN.SplitterDistance = 1411;
            splitContainerMain_MVN.SplitterWidth = 7;
            splitContainerMain_MVN.TabIndex = 2;
            // 
            // groupBoxGrid_MVN
            // 
            groupBoxGrid_MVN.Controls.Add(dataGridViewPatients_MVN);
            groupBoxGrid_MVN.Dock = DockStyle.Fill;
            groupBoxGrid_MVN.Location = new Point(15, 17);
            groupBoxGrid_MVN.Margin = new Padding(6);
            groupBoxGrid_MVN.Name = "groupBoxGrid_MVN";
            groupBoxGrid_MVN.Padding = new Padding(6);
            groupBoxGrid_MVN.Size = new Size(1381, 1107);
            groupBoxGrid_MVN.TabIndex = 0;
            groupBoxGrid_MVN.TabStop = false;
            groupBoxGrid_MVN.Text = "База пациентов поликлиники (редактируется напрямую в ячейках):";
            // 
            // dataGridViewPatients_MVN
            // 
            dataGridViewPatients_MVN.AllowUserToAddRows = false;
            dataGridViewPatients_MVN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPatients_MVN.Columns.AddRange(new DataGridViewColumn[] { ColumnNum_MVN, ColumnPatient_MVN, ColumnBirthDate_MVN, ColumnDoctor_MVN, ColumnProfile_MVN, ColumnDiagnosis_MVN, ColumnOutpatient_MVN, ColumnDays_MVN, ColumnDispensary_MVN, ColumnNote_MVN });
            dataGridViewPatients_MVN.Dock = DockStyle.Fill;
            dataGridViewPatients_MVN.Location = new Point(6, 38);
            dataGridViewPatients_MVN.Margin = new Padding(6);
            dataGridViewPatients_MVN.Name = "dataGridViewPatients_MVN";
            dataGridViewPatients_MVN.RowHeadersVisible = false;
            dataGridViewPatients_MVN.RowHeadersWidth = 82;
            dataGridViewPatients_MVN.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPatients_MVN.Size = new Size(1369, 1063);
            dataGridViewPatients_MVN.TabIndex = 0;
            dataGridViewPatients_MVN.CellEndEdit += dataGridViewPatients_MVN_CellEndEdit;
            // 
            // groupBoxAnalytics_MVN
            // 
            groupBoxAnalytics_MVN.Controls.Add(chartPatients_MVN);
            groupBoxAnalytics_MVN.Controls.Add(groupBoxStats_MVN);
            groupBoxAnalytics_MVN.Dock = DockStyle.Fill;
            groupBoxAnalytics_MVN.Location = new Point(15, 17);
            groupBoxAnalytics_MVN.Margin = new Padding(6);
            groupBoxAnalytics_MVN.Name = "groupBoxAnalytics_MVN";
            groupBoxAnalytics_MVN.Padding = new Padding(6);
            groupBoxAnalytics_MVN.Size = new Size(751, 1107);
            groupBoxAnalytics_MVN.TabIndex = 0;
            groupBoxAnalytics_MVN.TabStop = false;
            groupBoxAnalytics_MVN.Text = "Статистика и аналитика:";
            // 
            // chartPatients_MVN
            // 
            chartArea1.Name = "ChartAreaPatients_MVN";
            chartPatients_MVN.ChartAreas.Add(chartArea1);
            chartPatients_MVN.Dock = DockStyle.Fill;
            chartPatients_MVN.Location = new Point(6, 264);
            chartPatients_MVN.Margin = new Padding(6);
            chartPatients_MVN.Name = "chartPatients_MVN";
            series1.ChartArea = "ChartAreaPatients_MVN";
            series1.Color = Color.RoyalBlue;
            series1.Name = "SeriesPatients_MVN";
            chartPatients_MVN.Series.Add(series1);
            chartPatients_MVN.Size = new Size(739, 837);
            chartPatients_MVN.TabIndex = 1;
            // 
            // groupBoxStats_MVN
            // 
            groupBoxStats_MVN.Controls.Add(labelStatMaxTitle_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatMaxVal_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatMinTitle_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatMinVal_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatAvgTitle_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatAvgVal_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatSumTitle_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatSumVal_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatCountTitle_MVN);
            groupBoxStats_MVN.Controls.Add(labelStatCountVal_MVN);
            groupBoxStats_MVN.Dock = DockStyle.Top;
            groupBoxStats_MVN.Location = new Point(6, 38);
            groupBoxStats_MVN.Margin = new Padding(6);
            groupBoxStats_MVN.Name = "groupBoxStats_MVN";
            groupBoxStats_MVN.Padding = new Padding(6);
            groupBoxStats_MVN.Size = new Size(739, 226);
            groupBoxStats_MVN.TabIndex = 0;
            groupBoxStats_MVN.TabStop = false;
            groupBoxStats_MVN.Text = "Сводка по сроку нетрудоспособности:";
            // 
            // labelStatMaxTitle_MVN
            // 
            labelStatMaxTitle_MVN.AutoSize = true;
            labelStatMaxTitle_MVN.Location = new Point(399, 98);
            labelStatMaxTitle_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatMaxTitle_MVN.Name = "labelStatMaxTitle_MVN";
            labelStatMaxTitle_MVN.Size = new Size(189, 32);
            labelStatMaxTitle_MVN.TabIndex = 0;
            labelStatMaxTitle_MVN.Text = "Максимум (дн.):";
            // 
            // labelStatMaxVal_MVN
            // 
            labelStatMaxVal_MVN.AutoSize = true;
            labelStatMaxVal_MVN.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatMaxVal_MVN.Location = new Point(613, 98);
            labelStatMaxVal_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatMaxVal_MVN.Name = "labelStatMaxVal_MVN";
            labelStatMaxVal_MVN.Size = new Size(28, 32);
            labelStatMaxVal_MVN.TabIndex = 1;
            labelStatMaxVal_MVN.Text = "0";
            // 
            // labelStatMinTitle_MVN
            // 
            labelStatMinTitle_MVN.AutoSize = true;
            labelStatMinTitle_MVN.Location = new Point(399, 47);
            labelStatMinTitle_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatMinTitle_MVN.Name = "labelStatMinTitle_MVN";
            labelStatMinTitle_MVN.Size = new Size(182, 32);
            labelStatMinTitle_MVN.TabIndex = 2;
            labelStatMinTitle_MVN.Text = "Минимум (дн.):";
            // 
            // labelStatMinVal_MVN
            // 
            labelStatMinVal_MVN.AutoSize = true;
            labelStatMinVal_MVN.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatMinVal_MVN.Location = new Point(613, 47);
            labelStatMinVal_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatMinVal_MVN.Name = "labelStatMinVal_MVN";
            labelStatMinVal_MVN.Size = new Size(28, 32);
            labelStatMinVal_MVN.TabIndex = 3;
            labelStatMinVal_MVN.Text = "0";
            // 
            // labelStatAvgTitle_MVN
            // 
            labelStatAvgTitle_MVN.AutoSize = true;
            labelStatAvgTitle_MVN.Location = new Point(19, 149);
            labelStatAvgTitle_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatAvgTitle_MVN.Name = "labelStatAvgTitle_MVN";
            labelStatAvgTitle_MVN.Size = new Size(227, 32);
            labelStatAvgTitle_MVN.TabIndex = 4;
            labelStatAvgTitle_MVN.Text = "Средний срок (дн.):";
            // 
            // labelStatAvgVal_MVN
            // 
            labelStatAvgVal_MVN.AutoSize = true;
            labelStatAvgVal_MVN.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatAvgVal_MVN.Location = new Point(269, 149);
            labelStatAvgVal_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatAvgVal_MVN.Name = "labelStatAvgVal_MVN";
            labelStatAvgVal_MVN.Size = new Size(28, 32);
            labelStatAvgVal_MVN.TabIndex = 5;
            labelStatAvgVal_MVN.Text = "0";
            // 
            // labelStatSumTitle_MVN
            // 
            labelStatSumTitle_MVN.AutoSize = true;
            labelStatSumTitle_MVN.Location = new Point(19, 98);
            labelStatSumTitle_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatSumTitle_MVN.Name = "labelStatSumTitle_MVN";
            labelStatSumTitle_MVN.Size = new Size(153, 32);
            labelStatSumTitle_MVN.TabIndex = 6;
            labelStatSumTitle_MVN.Text = "Сумма дней:";
            // 
            // labelStatSumVal_MVN
            // 
            labelStatSumVal_MVN.AutoSize = true;
            labelStatSumVal_MVN.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatSumVal_MVN.Location = new Point(269, 98);
            labelStatSumVal_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatSumVal_MVN.Name = "labelStatSumVal_MVN";
            labelStatSumVal_MVN.Size = new Size(28, 32);
            labelStatSumVal_MVN.TabIndex = 7;
            labelStatSumVal_MVN.Text = "0";
            // 
            // labelStatCountTitle_MVN
            // 
            labelStatCountTitle_MVN.AutoSize = true;
            labelStatCountTitle_MVN.Location = new Point(19, 47);
            labelStatCountTitle_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatCountTitle_MVN.Name = "labelStatCountTitle_MVN";
            labelStatCountTitle_MVN.Size = new Size(205, 32);
            labelStatCountTitle_MVN.TabIndex = 8;
            labelStatCountTitle_MVN.Text = "Всего пациентов:";
            // 
            // labelStatCountVal_MVN
            // 
            labelStatCountVal_MVN.AutoSize = true;
            labelStatCountVal_MVN.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatCountVal_MVN.Location = new Point(269, 47);
            labelStatCountVal_MVN.Margin = new Padding(6, 0, 6, 0);
            labelStatCountVal_MVN.Name = "labelStatCountVal_MVN";
            labelStatCountVal_MVN.Size = new Size(28, 32);
            labelStatCountVal_MVN.TabIndex = 9;
            labelStatCountVal_MVN.Text = "0";
            // 
            // statusStripMain_MVN
            // 
            statusStripMain_MVN.ImageScalingSize = new Size(32, 32);
            statusStripMain_MVN.Items.AddRange(new ToolStripItem[] { statusLabelFile_MVN });
            statusStripMain_MVN.Location = new Point(0, 1283);
            statusStripMain_MVN.Name = "statusStripMain_MVN";
            statusStripMain_MVN.Padding = new Padding(2, 0, 26, 0);
            statusStripMain_MVN.Size = new Size(2199, 42);
            statusStripMain_MVN.TabIndex = 3;
            // 
            // statusLabelFile_MVN
            // 
            statusLabelFile_MVN.Name = "statusLabelFile_MVN";
            statusLabelFile_MVN.Size = new Size(214, 32);
            statusLabelFile_MVN.Text = "Файл не загружен";
            // 
            // ColumnNum_MVN
            // 
            ColumnNum_MVN.HeaderText = "№";
            ColumnNum_MVN.MinimumWidth = 10;
            ColumnNum_MVN.Name = "ColumnNum_MVN";
            ColumnNum_MVN.Width = 40;
            // 
            // ColumnPatient_MVN
            // 
            ColumnPatient_MVN.HeaderText = "ФИО пациента";
            ColumnPatient_MVN.MinimumWidth = 10;
            ColumnPatient_MVN.Name = "ColumnPatient_MVN";
            ColumnPatient_MVN.Width = 200;
            // 
            // ColumnBirthDate_MVN
            // 
            ColumnBirthDate_MVN.HeaderText = "Дата рождения";
            ColumnBirthDate_MVN.MinimumWidth = 10;
            ColumnBirthDate_MVN.Name = "ColumnBirthDate_MVN";
            ColumnBirthDate_MVN.Width = 200;
            // 
            // ColumnDoctor_MVN
            // 
            ColumnDoctor_MVN.HeaderText = "ФИО врача";
            ColumnDoctor_MVN.MinimumWidth = 10;
            ColumnDoctor_MVN.Name = "ColumnDoctor_MVN";
            ColumnDoctor_MVN.Width = 200;
            // 
            // ColumnProfile_MVN
            // 
            ColumnProfile_MVN.HeaderText = "Специализация";
            ColumnProfile_MVN.MinimumWidth = 10;
            ColumnProfile_MVN.Name = "ColumnProfile_MVN";
            ColumnProfile_MVN.Width = 200;
            // 
            // ColumnDiagnosis_MVN
            // 
            ColumnDiagnosis_MVN.HeaderText = "Диагноз";
            ColumnDiagnosis_MVN.MinimumWidth = 10;
            ColumnDiagnosis_MVN.Name = "ColumnDiagnosis_MVN";
            ColumnDiagnosis_MVN.Width = 200;
            // 
            // ColumnOutpatient_MVN
            // 
            ColumnOutpatient_MVN.HeaderText = "Амбулаторно";
            ColumnOutpatient_MVN.MinimumWidth = 10;
            ColumnOutpatient_MVN.Name = "ColumnOutpatient_MVN";
            ColumnOutpatient_MVN.Width = 200;
            // 
            // ColumnDays_MVN
            // 
            ColumnDays_MVN.HeaderText = "Срок нетруд. (дн.)";
            ColumnDays_MVN.MinimumWidth = 10;
            ColumnDays_MVN.Name = "ColumnDays_MVN";
            ColumnDays_MVN.Width = 200;
            // 
            // ColumnDispensary_MVN
            // 
            ColumnDispensary_MVN.HeaderText = "Диспансерный учет";
            ColumnDispensary_MVN.MinimumWidth = 10;
            ColumnDispensary_MVN.Name = "ColumnDispensary_MVN";
            ColumnDispensary_MVN.Width = 200;
            // 
            // ColumnNote_MVN
            // 
            ColumnNote_MVN.HeaderText = "Примечание";
            ColumnNote_MVN.MinimumWidth = 10;
            ColumnNote_MVN.Name = "ColumnNote_MVN";
            ColumnNote_MVN.Width = 200;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2199, 1325);
            Controls.Add(splitContainerMain_MVN);
            Controls.Add(panelTools_MVN);
            Controls.Add(menuStripMain_MVN);
            Controls.Add(statusStripMain_MVN);
            MainMenuStrip = menuStripMain_MVN;
            Margin = new Padding(6);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 7 | Вариант 6: Поликлиника | Михайлов В. Н.";
            menuStripMain_MVN.ResumeLayout(false);
            menuStripMain_MVN.PerformLayout();
            panelTools_MVN.ResumeLayout(false);
            panelTools_MVN.PerformLayout();
            splitContainerMain_MVN.Panel1.ResumeLayout(false);
            splitContainerMain_MVN.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_MVN).EndInit();
            splitContainerMain_MVN.ResumeLayout(false);
            groupBoxGrid_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatients_MVN).EndInit();
            groupBoxAnalytics_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartPatients_MVN).EndInit();
            groupBoxStats_MVN.ResumeLayout(false);
            groupBoxStats_MVN.PerformLayout();
            statusStripMain_MVN.ResumeLayout(false);
            statusStripMain_MVN.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.MenuStrip menuStripMain_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemFile_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemOpen_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemSave_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemExit_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemEdit_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemAddRow_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemDeleteRow_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemHelp_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemManual_MVN;
        private System.Windows.Forms.ToolStripMenuItem menuItemAbout_MVN;
        private System.Windows.Forms.Panel panelTools_MVN;
        private System.Windows.Forms.Button buttonOpenFile_MVN;
        private System.Windows.Forms.Button buttonSaveFile_MVN;
        private System.Windows.Forms.Button buttonAddPatient_MVN;
        private System.Windows.Forms.Button buttonDeletePatient_MVN;
        private System.Windows.Forms.Label labelSearch_MVN;
        private System.Windows.Forms.TextBox textBoxSearch_MVN;
        private System.Windows.Forms.Button buttonSearch_MVN;
        private System.Windows.Forms.Label labelFilter_MVN;
        private System.Windows.Forms.ComboBox comboBoxFilterSpec_MVN;
        private System.Windows.Forms.Label labelSort_MVN;
        private System.Windows.Forms.ComboBox comboBoxSortCol_MVN;
        private System.Windows.Forms.Button buttonSortAsc_MVN;
        private System.Windows.Forms.Button buttonSortDesc_MVN;
        private System.Windows.Forms.Button buttonResetView_MVN;
        private System.Windows.Forms.SplitContainer splitContainerMain_MVN;
        private System.Windows.Forms.GroupBox groupBoxGrid_MVN;
        private System.Windows.Forms.DataGridView dataGridViewPatients_MVN;
        private System.Windows.Forms.GroupBox groupBoxAnalytics_MVN;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPatients_MVN;
        private System.Windows.Forms.GroupBox groupBoxStats_MVN;
        private System.Windows.Forms.Label labelStatMaxTitle_MVN;
        private System.Windows.Forms.Label labelStatMaxVal_MVN;
        private System.Windows.Forms.Label labelStatMinTitle_MVN;
        private System.Windows.Forms.Label labelStatMinVal_MVN;
        private System.Windows.Forms.Label labelStatAvgTitle_MVN;
        private System.Windows.Forms.Label labelStatAvgVal_MVN;
        private System.Windows.Forms.Label labelStatSumTitle_MVN;
        private System.Windows.Forms.Label labelStatSumVal_MVN;
        private System.Windows.Forms.Label labelStatCountTitle_MVN;
        private System.Windows.Forms.Label labelStatCountVal_MVN;
        private System.Windows.Forms.StatusStrip statusStripMain_MVN;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelFile_MVN;
        private System.Windows.Forms.OpenFileDialog openFileDialogCsv_MVN;
        private System.Windows.Forms.SaveFileDialog saveFileDialogCsv_MVN;
        private System.Windows.Forms.ToolTip toolTipMain_MVN;
        private DataGridViewTextBoxColumn ColumnNum_MVN;
        private DataGridViewTextBoxColumn ColumnPatient_MVN;
        private DataGridViewTextBoxColumn ColumnBirthDate_MVN;
        private DataGridViewTextBoxColumn ColumnDoctor_MVN;
        private DataGridViewTextBoxColumn ColumnProfile_MVN;
        private DataGridViewTextBoxColumn ColumnDiagnosis_MVN;
        private DataGridViewTextBoxColumn ColumnOutpatient_MVN;
        private DataGridViewTextBoxColumn ColumnDays_MVN;
        private DataGridViewTextBoxColumn ColumnDispensary_MVN;
        private DataGridViewTextBoxColumn ColumnNote_MVN;
    }
}