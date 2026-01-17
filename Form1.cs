using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        double num1 = 0, num2 = 0, result = 0;
        string op = "";
        TextBox displayBox;

        public Form1()
        {
            InitializeComponent();
            CreateCalculatorUI();
            this.Text = "简易计算器";
            this.Size = new Size(320, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CreateCalculatorUI()
        {
            // 显示框
            displayBox = new TextBox
            {
                Location = new Point(20, 20),
                Size = new Size(260, 40),
                Font = new Font("微软雅黑", 16),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                Text = "0"
            };
            this.Controls.Add(displayBox);

            // 按钮布局
            (string text, int x, int y)[] buttons = new[]
            {
                ("7",20,80), ("8",95,80), ("9",170,80), ("÷",245,80),
                ("4",20,140), ("5",95,140), ("6",170,140), ("×",245,140),
                ("1",20,200), ("2",95,200), ("3",170,200), ("-",245,200),
                ("0",20,260), (".",95,260), ("=",170,260), ("+",245,260),
                ("C",20,320)
            };

            // 创建按钮并绑定事件
            foreach (var btnInfo in buttons)
            {
                Button btn = new Button
                {
                    Text = btnInfo.text,
                    Location = new Point(btnInfo.x, btnInfo.y),
                    Size = new Size(65, 40),
                    Font = new Font("微软雅黑", 12)
                };
                btn.Click += Btn_Click;
                this.Controls.Add(btn);
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string btnText = btn.Text;

            switch (btnText)
            {
                case "0": case "1": case "2": case "3": case "4":
                case "5": case "6": case "7": case "8": case "9":
                    displayBox.Text = displayBox.Text == "0" ? btnText : displayBox.Text + btnText;
                    break;
                case ".":
                    if (!displayBox.Text.Contains("."))
                        displayBox.Text += ".";
                    break;
                case "+": case "-": case "×": case "÷":
                    num1 = Convert.ToDouble(displayBox.Text);
                    op = btnText;
                    displayBox.Text = "0";
                    break;
                case "=":
                    num2 = Convert.ToDouble(displayBox.Text);
                    if (op == "÷" && num2 == 0)
                    {
                        displayBox.Text = "错误";
                        return;
                    }
                    result = op switch
                    {
                        "+" => num1 + num2,
                        "-" => num1 - num2,
                        "×" => num1 * num2,
                        "÷" => num1 / num2,
                        _ => 0
                    };
                    displayBox.Text = result.ToString();
                    break;
                case "C":
                    displayBox.Text = "0";
                    num1 = num2 = result = 0;
                    op = "";
                    break;
            }
        }
    }
}