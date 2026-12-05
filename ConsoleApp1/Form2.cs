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
    internal class Form2 : Form
    {
        Label cou_name=new Label(), cou_hour=new Label(), cou_deg=new Label();
        Label icon1,Head, detel;
        TextBox name, deg, hour;
       Button add_btn, clear_btn,Cal_btn, viw_btn;
        string path = Path.Combine(Application.StartupPath,"data.txt" );
        private FileStream fs; private StreamWriter sw;
        private double GetGradePoint(double degree)
        {
            // Convert degree to grade point based on a standard scale(SHA)
            if (degree >= 96) return 4.0;
            if (degree >= 92) return 3.7;
            if (degree >= 88) return 3.4;
            if (degree >= 84) return 3.2;
            if (degree >= 80) return 3.0;
            if (degree >= 76) return 2.8;
            if (degree >= 72) return 2.6;
            if (degree >= 68) return 2.4;
            if (degree >= 64) return 2.2;
            if (degree >= 60) return 2.0;
            if (degree >= 55) return 1.5;
            if (degree >= 50) return 1.0;

            return 0.0;
        }
        public Form2()
        {
            Font = new Font("Segoe UI", 26, FontStyle.Regular);
            this.Text = "Form2";
            Width = 1200;
            Height = 1300;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = ColorTranslator.FromHtml("#0F172A");
            set_course();
        }
        public void set_course()
        {

            Guna2GradientPanel rec = new Guna2GradientPanel()
            {
                //Name = "RegistrationCard",
                Size = new Size(830, 550),
                FillColor = ColorTranslator.FromHtml("#083582"),
                FillColor2 = ColorTranslator.FromHtml("#22D3EE"),
                BorderRadius = 30,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#293D60"),
                BackColor = Color.Transparent
            };

            // Shadow
            rec.ShadowDecoration.Enabled = true;
            rec.ShadowDecoration.Color = Color.FromArgb(100, 20, 121, 245);
            rec.ShadowDecoration.Depth = 50;
            rec.ShadowDecoration.Shadow = new Padding(10);
            rec.ShadowDecoration.BorderRadius = 30;

            // Center Card
            rec.Location = new Point(
                (this.ClientSize.Width - rec.Width) / 2,
                (this.ClientSize.Height - rec.Height) / 2
            );

            this.Controls.Add(rec);
            Guna2GradientPanel rec2 = new Guna2GradientPanel()
            {
                //Name = "RegistrationCard",
                Size = new Size(80, 80),
                FillColor = ColorTranslator.FromHtml("#0f77e8"),
                FillColor2 = ColorTranslator.FromHtml("#083582"),
                BorderRadius = 10,
                BorderThickness = 1,
                Location = new Point(200, 50),
                GradientMode = LinearGradientMode.ForwardDiagonal,
                BackColor = Color.Transparent
            };
            rec.Controls.Add(rec2);
            //**************************labela**************************
            icon1 = new Label()
            {
                Text = "🎓",
               Location = new Point(5,10),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Emoji", 30, FontStyle.Regular),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                AutoSize = true
            };
            rec2.Controls.Add(icon1);
            icon1.BringToFront();
            Head = new Label()
            {
                Text = "GPA Calculator",
                Location = new Point(330, 50),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                AutoSize = true
            };
            rec.Controls.Add(Head);
            detel = new Label()
            {
                Text = "Add Data cource's name, hours , degree",
                Location = new Point(330, 100),
                Font = new Font("Segoe UI Emoji", 16, FontStyle.Regular),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                AutoSize = true
            };
            rec.Controls.Add(detel);
            detel.BringToFront();

            cou_name = new Label()
            {
                Text = "Course Name",
                Location = new Point(80, 200),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                AutoSize = true
            };
            rec.Controls.Add(cou_name);
            cou_name.BringToFront();

            cou_hour = new Label()
            {
                Text = "Course Hours",
                Location = new Point(80, 250),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                AutoSize = true
            };
            rec.Controls.Add(cou_hour);
            cou_hour.BringToFront();

            cou_deg = new Label()
            {
                Text = "Course Degree",
                Location = new Point(80, 300),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                AutoSize = true
            };
            rec.Controls.Add(cou_deg);
            cou_deg.BringToFront();

            //**************************TextBox**************************
            name = new TextBox()
            {
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                BackColor = rec.FillColor,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Color.White,
                Location = new Point(280, 210),
                Size = new Size(500, 30),
            };
            rec.Controls.Add(name);
            name.BringToFront();


            hour = new TextBox()
            {
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                BackColor = rec.FillColor,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Color.White,
                Location = new Point(280, 260),
                Size = new Size(500, 30),
            };
            rec.Controls.Add(hour);
            hour.BringToFront();


            deg = new TextBox()
            {
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                BackColor = rec.FillColor,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Color.White,
                Location = new Point(280, 310),
                Size = new Size(500, 30),
            };
            rec.Controls.Add(deg);
            deg.BringToFront();

            //**************************Button**************************
            viw_btn = new Button()
            {
                Text = "View Saved ",
                Location = new Point(230, 400),
                Size = new Size(150, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#3B82F6"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };
            viw_btn.Click += (s, e) =>
            {
                Form3 x = new Form3("data.txt");
                x.ShowDialog();
            };
            rec.Controls.Add(viw_btn);
            viw_btn.BringToFront();

            add_btn = new Button()
            {
                Text = "Add",
                Location = new Point(50, 400),
                Size = new Size(150, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#3B82F6"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold)
            };
            add_btn.Click += (s, e) =>
            {
                double num1 = double.Parse(hour.Text);
                double num2 = double.Parse(deg.Text);
                double point = GetGradePoint(num2);
                path = "data.txt";
                String record = name.Text + "," + hour.Text + "," + point.ToString("F1");
                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                fs.Seek(0, SeekOrigin.End);
                sw = new StreamWriter(fs);
                sw.WriteLine(record);
                sw.Flush();
                fs.Close();
                name.Clear();
                hour.Clear();
                deg.Clear();
            };
            rec.Controls.Add(add_btn);
            add_btn.BringToFront();

            clear_btn= new Button()
            {
                Text = "Clear",
                Location = new Point(400, 400),
                Size = new Size(150, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#3B82F6"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold)
            };
            clear_btn.Click += (s, e) =>
            {
                name.Clear ();
                hour.Clear ();
                deg.Clear ();
            };
            rec.Controls.Add(clear_btn);
            clear_btn.BringToFront();


            Cal_btn = new Button()
            {
                Text = "Calculate",
                Location = new Point(570, 400),
                Size = new Size(150, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#3B82F6"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold)
            };
            Cal_btn.Click += (s, e) =>
            {
                String line;
                double totmultiply = 0;double totalhours = 0;
                StreamReader sr = new StreamReader("data.txt");
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    string courseName = parts[0];

                    double hours = double.Parse(parts[1]);

                    double degree = double.Parse(parts[2]);

                    totmultiply += hours * degree;

                    totalhours += hours;
                }
                double GPA = (double)totmultiply / totalhours;
                CustomMessageBox.ShowMessage("GPA Calculator","Your GPA is: " + GPA.ToString("F1"),this);

                sr.Close();
                File.WriteAllText(path, string.Empty);
            };
            rec.Controls.Add(Cal_btn);
            Cal_btn.BringToFront();
        }
    }
}