namespace testestestestest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int N) || N < 1)
            {
                MessageBox.Show("¬ведите корректное целое число больше 0");
                return;
            }
            int sum = 0;
            for (int i = 1; i <= N; i++) 
            {
                sum += i; 
            }
            MessageBox.Show($"—умма чисел от 1 до {N} равна {sum}");
        }
    } 
}
