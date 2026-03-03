namespace Forms4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void reading(object sender, EventArgs e)
        {
            int[] arr = new int[5];

            for (int i = 0; i < 5; i++)
            {
                if (!int.TryParse(txtInput[i].Text, out arr[i]))
                {
                    MessageBox.Show("Ошибка ввода");
                    return;
                }
            }

            listOriginal.Items.Clear();
            for (int i = 0; i < 5; i++)
            {
                listOriginal.Items.Add($"arr[{i}] = {arr[i]}");
            }

            for (int i = 0; i < 5 / 2; i++)
            {
                int temp = arr[i];
                arr[i] = arr[4 - i];
                arr[4 - i] = temp;
            }

            listReversed.Items.Clear();
            for (int i = 0; i < 5; i++)
            {
                listReversed.Items.Add($"arr[{i}] = {arr[i]}");
            }
        }
    }
}