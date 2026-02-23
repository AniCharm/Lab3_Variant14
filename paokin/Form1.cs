using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace paokin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, result;

            // Пробуем превратить текст из первого поля в число
            if (!double.TryParse(textBox1.Text, out x))
            {
                MessageBox.Show("Ошибка: '" + textBox1.Text + "' не является числом!", "Ошибка");
                return; // остановить выполнение метода
            }

            // Пробуем превратить текст из второго поля в число
            if (!double.TryParse(textBox2.Text, out y))
            {
                MessageBox.Show("Ошибка: '" + textBox2.Text + "' не является числом!", "Ошибка");
                return;
            }

            // Считаем результат
            result = (52 * x + 36 * y) / 8;

            // Показываем результат в последней метке (label5)
            label5.Text = result.ToString();
        }
    }
}
