namespace Forms4
{
    partial class Form1
    {
        private TextBox[] txtInput = new TextBox[5];
        private ListBox listOriginal;
        private ListBox listReversed;

        private void InitializeComponent()
        {
            this.Text = "Задача 4: Реверс массива";
            this.Size = new Size(400, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl = new Label
            {
                Text = "Введите 5 чисел:",
                Location = new Point(20, 20),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            txtInput[0] = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(60, 25),
                Font = new Font("Arial", 10),
                TextAlign = HorizontalAlignment.Center
            };

            txtInput[1] = new TextBox
            {
                Location = new Point(90, 50),
                Size = new Size(60, 25),
                Font = new Font("Arial", 10),
                TextAlign = HorizontalAlignment.Center
            };

            txtInput[2] = new TextBox
            {
                Location = new Point(160, 50),
                Size = new Size(60, 25),
                Font = new Font("Arial", 10),
                TextAlign = HorizontalAlignment.Center
            };

            txtInput[3] = new TextBox
            {
                Location = new Point(230, 50),
                Size = new Size(60, 25),
                Font = new Font("Arial", 10),
                TextAlign = HorizontalAlignment.Center
            };

            txtInput[4] = new TextBox
            {
                Location = new Point(300, 50),
                Size = new Size(60, 25),
                Font = new Font("Arial", 10),
                TextAlign = HorizontalAlignment.Center
            };

            this.Controls.Add(txtInput[0]);
            this.Controls.Add(txtInput[1]);
            this.Controls.Add(txtInput[2]);
            this.Controls.Add(txtInput[3]);
            this.Controls.Add(txtInput[4]);

            Button btnRev = new Button
            {
                Text = "Реверс",
                Location = new Point(150, 90),
                Size = new Size(100, 30),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnRev.Click += reading;

            Label lblOriginal = new Label
            {
                Text = "Исходный массив:",
                Location = new Point(20, 130),
                Size = new Size(120, 20),
                Font = new Font("Arial", 9, FontStyle.Italic)
            };

            listOriginal = new ListBox
            {
                Location = new Point(20, 150),
                Size = new Size(340, 70),
                Font = new Font("Courier New", 10)
            };

            Label lblReversed = new Label
            {
                Text = "Реверсированный массив:",
                Location = new Point(20, 230),
                Size = new Size(150, 20),
                Font = new Font("Arial", 9, FontStyle.Italic)
            };

            listReversed = new ListBox
            {
                Location = new Point(20, 250),
                Size = new Size(340, 70),
                Font = new Font("Courier New", 10)
            };

            this.Controls.Add(lbl);
            this.Controls.Add(btnRev);
            this.Controls.Add(lblOriginal);
            this.Controls.Add(listOriginal);
            this.Controls.Add(lblReversed);
            this.Controls.Add(listReversed);
        }
    }
}