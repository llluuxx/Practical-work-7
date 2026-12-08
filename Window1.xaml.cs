using System;
using System.Windows;

namespace Practical_work_7
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            int number;
            if (!int.TryParse(NumberBox.Text, out number) || number < 1000 || number > 9999)
            {
                MessageBox.Show("Введите четырёхзначное число (от 1000 до 9999)!");
                return;
            }

            int firstPart = number / 100;
            int secondPart = number % 100;

            if (firstPart == secondPart)
            {
                ResultText.Text =
                    "Число: " + number + "\n\n" +
                    "Первые две цифры: " + firstPart + "\n" +
                    "Последние две цифры: " + secondPart + "\n\n" +
                    "Верно: использованы два одинаковых двузначных числа.";
            }
            else
            {
                ResultText.Text =
                    "Число: " + number + "\n\n" +
                    "Первые две цифры: " + firstPart + "\n" +
                    "Последние две цифры: " + secondPart + "\n\n" +
                    "Неверно: двузначные числа разные.";
            }
        }
    }
}