using System;
using System.Drawing;
using System.Windows.Forms;

namespace _1._1
{
    public partial class Form1 : Form
    {
        private TextBox[] txtInput = new TextBox[5];
        private ListBox listOriginal, listReversed;

        public Form1()
        {
            this.Text = "Задача 4: Реверс массива";
            this.Size = new Size(400, 350);

            Label lbl = new Label() { Text = "Введите 5 чисел:", Location = new Point(20, 20), Size = new Size(150, 20) };

            for (int i = 0; i < 5; i++)
            {
                txtInput[i] = new TextBox() { Location = new Point(20 + i * 70, 50), Size = new Size(60, 20) };
                this.Controls.Add(txtInput[i]);
            }

            Button btnRev = new Button() { Text = "Реверс", Location = new Point(20, 90), Size = new Size(100, 30) };
            btnRev.Click += BtnRev_Click;

            listOriginal = new ListBox() { Location = new Point(20, 130), Size = new Size(340, 60) };
            listReversed = new ListBox() { Location = new Point(20, 210), Size = new Size(340, 60) };

            this.Controls.Add(lbl);
            this.Controls.Add(btnRev);
            this.Controls.Add(listOriginal);
            this.Controls.Add(listReversed);
        }

        private void BtnRev_Click(object sender, EventArgs e)
        {
            int[] arr = new int[5];
            listOriginal.Items.Clear();

            for (int i = 0; i < 5; i++)
            {
                if (!int.TryParse(txtInput[i].Text, out arr[i]))
                {
                    MessageBox.Show("Ошибка ввода");
                    return;
                }
                listOriginal.Items.Add($"a[{i}] = {arr[i]}");
            }

            listReversed.Items.Clear();
            for (int i = 0; i < 5; i++)
            {
                listReversed.Items.Add($"a[{i}] = {arr[4 - i]}");
            }
        }
    }
}