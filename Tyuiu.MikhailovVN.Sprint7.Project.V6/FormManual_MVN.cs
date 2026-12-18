using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.MikhailovVN.Sprint7.Project.V6
{
    public partial class FormManual_MVN : Form
    {
        public FormManual_MVN()
        {
            Text = "Руководство пользователя";
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 380);
            Padding = new Padding(15);

            TableLayoutPanel layoutManual_MVN = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutManual_MVN.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutManual_MVN.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TextBox textBoxManualInfo_MVN = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 12),
                BackColor = SystemColors.Window,
                Font = new Font("Segoe UI", 10F),
                Text = "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ:\r\n\r\n" +
                       "1. Загрузка и сохранение: используйте кнопки «Открыть» и «Сохранить» (или меню «Файл») для работы с таблицами в формате CSV (разделитель — точка с запятой).\r\n\r\n" +
                       "2. Редактирование: кликните по любой ячейке таблицы для изменения данных, либо используйте кнопки «+ Добавить» и «- Удалить».\r\n\r\n" +
                       "3. Поиск и фильтрация: введите запрос в поле «Поиск» или выберите должность врача в выпадающем списке «Фильтр». Кнопка «Сброс» возвращает полный список.\r\n\r\n" +
                       "4. Сортировка: выберите столбец и нажмите стрелку ▲ (по возрастанию) или ▼ (по убыванию).\r\n\r\n" +
                       "5. Аналитика: справа автоматически рассчитываются количество пациентов, сумма, среднее, минимум и максимум дней нетрудоспособности, а также строится гистограмма."
            };

            Button buttonCloseManual_MVN = new Button
            {
                Text = "Закрыть",
                AutoSize = true,
                MinimumSize = new Size(110, 35),
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5F),
                DialogResult = DialogResult.OK
            };

            layoutManual_MVN.Controls.Add(textBoxManualInfo_MVN, 0, 0);
            layoutManual_MVN.Controls.Add(buttonCloseManual_MVN, 0, 1);
            Controls.Add(layoutManual_MVN);
        }
    }
}
