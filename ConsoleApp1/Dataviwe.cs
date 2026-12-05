
using Guna.UI2.WinForms;
using SmartControls;
using SmartControls.Components;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public class Form3 : Form
    {
        private DataGridView dgv;
        private string path;

        public Form3(string filePath)
        {
            path = filePath;

            this.Text = "Saved Courses";
            this.Size = new Size(750, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#0F172A");

            dgv = new DataGridView()
            {
                Size = new Size(680, 330),
                Location = new Point(25, 25),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect
            };

            dgv.Columns.Add("Course", "Course Name");
            dgv.Columns.Add("Hours", "Credit Hours");
            dgv.Columns.Add("Grade", "Grade Point");

            this.Controls.Add(dgv);

            LoadData();
        }

        private void LoadData()
        {
            if (!File.Exists(path))
                return;

            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(',');

                if (parts.Length != 3)
                    continue;

                dgv.Rows.Add(
                    parts[0],
                    parts[1],
                    parts[2]
                );
            }
        }
    }
}
