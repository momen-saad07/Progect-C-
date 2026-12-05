//using SmartControls.Components;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using Guna.UI2.WinForms;
//using System.Text;
//using System.Threading.Tasks;
//using SmartControls;
//using System.Windows.Forms;
//using Guna.UI2.WinForms.Enums;

//namespace ConsoleApp1
//{
//    internal class Form1 : Form
//    {
//        public Form1()
//        {
//            this.WindowState = FormWindowState.Maximized;
//            this.BackColor = ColorTranslator.FromHtml("#0F172A");
//            dsigen();
//        }
//        Label header;
//        Label well;
//        RoundedButton fr2_btn;
//        private Form2 form2;
//        private void dsigen()
//        {
//            Guna2ShadowPanel shadow = new Guna2ShadowPanel()
//            {
//                Size = new Size(930, 650),
//                Radius = 60,
//                Location = new Point(200, 170),
//                FillColor = ColorTranslator.FromHtml("#22D3EE"),
//                ShadowColor = ColorTranslator.FromHtml("#22D3EE"),
//                ShadowShift = 10,
//            };
//            this.Controls.Add(shadow);

//            RoundedPanel rec = new RoundedPanel()
//            {
//                Size = new Size(830, 550),
//                Location = new Point(50, 50),
//                BorderRadius = 60,
//                BorderThickness = 0,
//                BackColor = ColorTranslator.FromHtml("#22D3EE"),
//                CollapseOnHeaderClick = false,
//                ShowHeader = false,
//                CornerBackColor = ColorTranslator.FromHtml("#22D3EE")
//            };
//            shadow.Controls.Add(rec);
//            rec.BringToFront();


//            header = new Label()
//            {
//                Text = "Hi there! ✋",
//                Location = new Point(310, 80),
//                Font = new Font("cairo", 34, FontStyle.Bold),
//                BackColor = ColorTranslator.FromHtml("#22D3EE"),
//                ForeColor = Color.White,
//                AutoSize = true
//            };
//            rec.Controls.Add(header);
//            header.BringToFront();
//            well =new Label()
//            {
//                Text = "Welcome to My Project!",
//                Location = new Point(230, 180),
//                Font = new Font("Segoe UI", 26, FontStyle.Bold),
//                BackColor = ColorTranslator.FromHtml("#22D3EE"),
//                ForeColor = Color.White,
//                AutoSize = true
//            };
//            rec.Controls.Add(well);
//            well.BringToFront();

//            fr2_btn =  new RoundedButton()
//            {
//                Text = "Let's Get Started!",
//                Location = new Point(260, 280),
//                Size = new Size(300, 70),
//                BorderRadius = 25,
//                BackColor = ColorTranslator.FromHtml("#3B82F6"),
//                ForeColor = Color.White,
//                BorderColor = ColorTranslator.FromHtml("#22CDE2"),
//                Font = new Font("Segoe UI", 16, FontStyle.Bold)
//            };
//            fr2_btn.Click +=(s, e) =>
//            {
//                ShowForm2();
//            };
//            rec.Controls.Add(fr2_btn);
//            fr2_btn.BringToFront();
//        }
//        public void ShowForm2()
//        {
//            form2 = new Form2();
//            form2.Owner = this;
//            form2.FormClosed += (s, e) =>
//            {
//                this.Show();
//            };

//            form2.Show();
//            this.Hide();
//        }
//    }
//}
