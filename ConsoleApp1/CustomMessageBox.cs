using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ConsoleApp1
{
    internal class CustomMessageBox : Form
    {
        Guna2GradientPanel card;
        Label titleLabel, messageLabel, iconLabel;
        Guna2Button okButton;

        public CustomMessageBox(string title, string message)
        {
            // Form
            this.Size = new Size(500, 330);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.ShowInTaskbar = false;

            CreateDesign(title, message);
        }

        private void CreateDesign(string title, string message)
        {
            // Card
            card = new Guna2GradientPanel()
            {
                Size = new Size(450, 280),
                Location = new Point(25, 25),

                FillColor = ColorTranslator.FromHtml("#111E38"),
                FillColor2 = ColorTranslator.FromHtml("#16466D"),

                GradientMode =
                    System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal,

                BorderRadius = 25,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#22D3EE")
            };

            // Shadow
            card.ShadowDecoration.Enabled = true;
            card.ShadowDecoration.Color =
                Color.FromArgb(100, 20, 121, 245);

            card.ShadowDecoration.Depth = 30;
            card.ShadowDecoration.Shadow = new Padding(8);
            card.ShadowDecoration.BorderRadius = 25;

            this.Controls.Add(card);

            // Icon
            iconLabel = new Label()
            {
                Text = "✓",
                Location = new Point(195, 20),
                Size = new Size(60, 60),
                Font = new Font("Segoe UI", 35, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#22D3EE"),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(iconLabel);

            // Title
            titleLabel = new Label()
            {
                Text = title,
                Location = new Point(25, 85),
                Size = new Size(400, 40),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(titleLabel);

            // Message
            messageLabel = new Label()
            {
                Text = message,
                Location = new Point(30, 135),
                Size = new Size(390, 45),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#A9B8D0"),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(messageLabel);

            // Button
            okButton = new Guna2Button()
            {
                Text = "OK",
                Location = new Point(130, 205),
                Size = new Size(190, 45),

                BorderRadius = 12,

                FillColor = ColorTranslator.FromHtml("#1479F5"),
                ForeColor = Color.White,

                Font = new Font("Segoe UI", 13, FontStyle.Bold),

                Cursor = Cursors.Hand
            };

            okButton.HoverState.FillColor =
                ColorTranslator.FromHtml("#22D3EE");

            okButton.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            card.Controls.Add(okButton);
        }

        // Show Message
        public static DialogResult ShowMessage(
            string title,
            string message,
            Form parent = null)
        {
            using (CustomMessageBox msg =
                new CustomMessageBox(title, message))
            {
                if (parent != null)
                    return msg.ShowDialog(parent);

                return msg.ShowDialog();
            }
        }
    }
}