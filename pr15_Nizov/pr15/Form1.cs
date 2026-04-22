namespace pr15
{
    public partial class Form1 : Form
    {
        IndexEntry index = new IndexEntry();
        public Form1()
        {
            InitializeComponent();
            ShowList();
        }
        void ShowList()
        {
            listBox1.Items.Clear();
            foreach (var entry in index.GetAll())
            {
                listBox1.Items.Add(entry.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Введите слово и страницы!");
                return;
            }

            List<int> pages = new List<int>();
            string[] numbers = textBox2.Text.Split(',');

            foreach (string num in numbers)
            {
                int page;
                if (int.TryParse(num.Trim(), out page))
                {
                    if (pages.Count < 10)
                        pages.Add(page);
                }
            }

            if (pages.Count == 0)
            {
                MessageBox.Show("Введите корректные номера страниц!");
                return;
            }

            index.Add(textBox1.Text, pages);
            ShowList();
            textBox1.Text = "";
            textBox2.Text = "";
            MessageBox.Show("Добавлено!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Введите слово!");
                return;
            }

            List<int> pages = index.FindPages(textBox1.Text);

            if (pages != null)
            {
                string result = "Страницы: ";
                for (int i = 0; i < pages.Count; i++)
                {
                    result += pages[i];
                    if (i < pages.Count - 1)
                        result += ", ";
                }
                MessageBox.Show(result);
            }
            else
            {
                MessageBox.Show("Слово не найдено!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Введите слово!");
                return;
            }
            if (index.Delete(textBox1.Text))
            {
                ShowList();
                textBox1.Text = "";
                textBox2.Text = "";
                MessageBox.Show("Удалено!");
            }
            else
            {
                MessageBox.Show("Слово не найдено!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы|*.txt";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    index.LoadFromFile(openFileDialog1.FileName);
                    ShowList();
                    MessageBox.Show("Загрузка выполнена!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Текстовые файлы|*.txt";
            saveFileDialog1.FileName = "index.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    index.SaveToFile(saveFileDialog1.FileName);
                    MessageBox.Show("Сохранение выполнено!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}
