using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.MikhailovVN.Sprint7.Project.V6
{
    public partial class FormAbout_MVN : Form
    {
        public FormAbout_MVN()
        {
            Text = "О программе";
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 240);
            Padding = new Padding(15);

            TableLayoutPanel layoutAbout_MVN = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutAbout_MVN.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutAbout_MVN.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label labelInfoAbout_MVN = new Label
            {
                Text = "Информационно-справочная система «Поликлиника»\n" +
                       "Спринт #7 | Вариант #6\n\n" +
                       "Разработчик: Михайлов Валерий Николаевич\n" +
                       "Группа: ИСТНб-26-1\n" +
                       "ТИУ, 2026 г.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button buttonCloseAbout_MVN = new Button
            {
                Text = "ОК",
                AutoSize = true,
                MinimumSize = new Size(100, 35),
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5F),
                DialogResult = DialogResult.OK
            };

            layoutAbout_MVN.Controls.Add(labelInfoAbout_MVN, 0, 0);
            layoutAbout_MVN.Controls.Add(buttonCloseAbout_MVN, 0, 1);
            Controls.Add(layoutAbout_MVN);
        }
    }
}
