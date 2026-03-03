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

        // Заголовок
        Label lbl = new Label
        {
            Text = "Введите 5 чисел:",
            Location = new Point(20, 20),
            Size = new Size(150, 20),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        // Поля ввода
        for (int i = 0; i < 5; i++)
        {
            txtInput[i] = new TextBox
            {
                Location = new Point(20 + i * 70, 50),
                Size = new Size(60, 25),
                Font = new Font("Arial", 10),
                TextAlign = HorizontalAlignment.Center
            };
            this.Controls.Add(txtInput[i]);
        }

        // Кнопка реверса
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

        // Исходный массив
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

        // Реверсированный массив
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

        // Добавление элементов на форму
        this.Controls.AddRange(new Control[] {
                lbl, btnRev,
                lblOriginal, listOriginal,
                lblReversed, listReversed
            });
        }
    }
}