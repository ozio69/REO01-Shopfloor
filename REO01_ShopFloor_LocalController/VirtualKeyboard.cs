using System;
using System.Drawing;
using System.Windows.Forms;

namespace REO01_ShopFloor_LocalController
{
    public partial class VirtualKeyboard : UserControl
    {
        public Control TargetControl { get; set; }

        public VirtualKeyboard()
        {
            InitializeComponent();
            CreateKeyboard();
        }

        private void CreateKeyboard()
        {
            int x = 10, y = 10;
            int buttonWidth = 40, buttonHeight = 40, spacing = 5;

            // A-Z keys
            for (char c = '0'; c <= '9'; c++)
            {
                Button btn = new Button();
                btn.Text = c.ToString();
                btn.Width = buttonWidth;
                btn.Height = buttonHeight;
                btn.Left = x;
                btn.Top = y;
                btn.Click += KeyButton_Click;
                this.Controls.Add(btn);

                x += buttonWidth + spacing;
                if ((c - '0' + 1) % 5 == 0)
                {
                    x = 10;
                    y += buttonHeight + spacing;
                }
            }

            // Backspace button
            Button backspace = new Button();
            backspace.Text = "←"; // Arrow symbol
            backspace.Width = 60;
            backspace.Height = buttonHeight;
            backspace.Left = x;
            backspace.Top = y;
            backspace.Click += Backspace_Click;
            this.Controls.Add(backspace);

            // Clear button
            Button clear = new Button();
            clear.Text = "Clear";
            clear.Width = 60;
            clear.Height = buttonHeight;
            clear.Left = x + 65;
            clear.Top = y;
            clear.Click += Clear_Click;
            this.Controls.Add(clear);
        }

        private void KeyButton_Click(object sender, EventArgs e)
        {
            if (TargetControl is TextBox textBox)
            {
                var btn = sender as Button;
                int selStart = textBox.SelectionStart;
                textBox.Text = textBox.Text.Insert(selStart, btn.Text);
                textBox.SelectionStart = selStart + btn.Text.Length;
            }
        }

        private void Backspace_Click(object sender, EventArgs e)
        {
            if (TargetControl is TextBox textBox && textBox.SelectionStart > 0)
            {
                int selStart = textBox.SelectionStart;
                textBox.Text = textBox.Text.Remove(selStart - 1, 1);
                textBox.SelectionStart = selStart - 1;
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            if (TargetControl is TextBox textBox)
            {
                int selStart = textBox.SelectionStart;
                textBox.Text = "";
                textBox.SelectionStart = selStart + Environment.NewLine.Length;
            }
        }

        private void VirtualKeyboard_Load(object sender, EventArgs e)
        {

        }
    }
}
