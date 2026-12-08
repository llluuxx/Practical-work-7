using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Practical_work_7
{
    public partial class MainWindow : Window
    {
        // Инициализируем null!, чтобы убрать предупреждение CS8618 (nullable)
        Knight knight = null!;

        public MainWindow()
        {
            InitializeComponent();
        }

        private bool CheckNumber(string value, out int number)
        {
            return int.TryParse(value, out number);
        }

        private bool CheckKnight()
        {
            if (knight == null)
            {
                MessageBox.Show("Сначала создайте рыцаря!");
                return false;
            }
            return true;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            int feats, armor, health;

            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(CastleBox.Text))
            {
                MessageBox.Show("Введите имя и название замка!");
                return;
            }

            if (!CheckNumber(FeatsBox.Text, out feats) || feats < 0)
            {
                MessageBox.Show("Количество подвигов должно быть неотрицательным числом!");
                return;
            }

            if (!CheckNumber(ArmorBox.Text, out armor) || armor < 0 || armor > 100)
            {
                MessageBox.Show("Целостность доспехов должна быть от 0 до 100!");
                return;
            }

            if (!CheckNumber(HealthBox.Text, out health) || health < 1)
            {
                MessageBox.Show("Здоровье должно быть положительным числом!");
                return;
            }

            knight = new Knight(
                NameBox.Text.Trim(),
                CastleBox.Text.Trim(),
                feats, armor, health);

            MessageBox.Show("Рыцарь успешно создан!");
        }

        private void State_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            ResultText.Text =
                "Имя: " + knight.Name + "\n\n" +
                "Замок: " + knight.Castle + "\n\n" +
                "Количество подвигов: " + knight.Feats + "\n\n" +
                "Целостность доспехов: " + knight.Armor + "%\n\n" +
                "Здоровье: " + knight.Health;
        }

        private void Feat_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            int count;

            if (!CheckNumber(CountBox.Text, out count) || count < 1)
            {
                MessageBox.Show("Введите целое количество подвигов от 1!");
                return;
            }

            knight.DoFeat(count);

            MessageBox.Show(
                "Рыцарь совершил " + count + " подвиг(ов)!\n" +
                "Здоровье уменьшилось на " + count * 10 + ".\n" +
                "Целостность доспехов уменьшилась на " + count * 5 + "%.");
        }

        private void Repair_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            int percent;

            if (!CheckNumber(RepairBox.Text, out percent) || percent < 0 || percent > 100)
            {
                MessageBox.Show("Введите процент от 0 до 100!");
                return;
            }

            int oldArmor = knight.Armor;

            knight.Repair(percent);

            MessageBox.Show(
                "Починка доспехов выполнена!\n" +
                "Было: " + oldArmor + "%\n" +
                "Стало: " + knight.Armor + "%");
        }

        private void Rest_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            knight.Rest();

            MessageBox.Show(
                "Рыцарь отдохнул в замке!\n" +
                "Здоровье увеличено на 20.");
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            knight.Reset();

            NameBox.Text = knight.Name;
            CastleBox.Text = knight.Castle;
            FeatsBox.Text = knight.Feats.ToString();
            ArmorBox.Text = knight.Armor.ToString();
            HealthBox.Text = knight.Health.ToString();

            MessageBox.Show(
                "Характеристики рыцаря восстановлены!\n\n" +
                "Имя: Артур\n" +
                "Замок: Камелот\n" +
                "Подвиги: 0\n" +
                "Доспехи: 100%\n" +
                "Здоровье: 100");
        }

        private void Duel_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            DuelWindow duelWindow = new DuelWindow();
            duelWindow.Owner = this;

            bool? result = duelWindow.ShowDialog();

            if (result == null)
                return;

            if (result == true)
            {
                knight.Duel(true);

                MessageBox.Show(
                    "Рыцарь одержал победу в дуэли!\n\n" +
                    "Количество подвигов увеличено на 1.\n" +
                    "Здоровье уменьшено на 15.\n" +
                    "Доспехи уменьшены на 10%.");
            }
            else
            {
                knight.Duel(false);

                MessageBox.Show(
                    "Рыцарь проиграл дуэль!\n\n" +
                    "Количество подвигов не изменилось.\n" +
                    "Здоровье уменьшено на 15.\n" +
                    "Доспехи уменьшены на 10%.");
            }
        }
        private void SecondTask_Click(object sender, RoutedEventArgs e)
        {
            Window1 window = new Window1();
            window.Owner = this;
            window.ShowDialog();
        }
    }

    public class Knight
    {
        public string Name { get; set; }
        public string Castle { get; set; }
        public int Feats { get; set; }
        public int Armor { get; set; }
        public int Health { get; set; }

        public Knight(string name, string castle, int feats, int armor, int health)
        {
            Name = name;
            Castle = castle;
            Feats = feats;
            Armor = armor;
            Health = health;
        }

        public void DoFeat(int count)
        {
            Feats += count;
            Health = Math.Max(0, Health - count * 20);
            Armor = Math.Max(0, Armor - count * 5);
        }

        public void Repair(int percent)
        {
            Armor = Math.Min(100, Armor + percent);
        }

        public void Rest()
        {
            Health += 20;
        }

        public void Reset()
        {
            Name = "Артур";
            Castle = "Камелот (Master)";
            Feats = 0;
            Armor = 100;
            Health = 100;
        }

        public void Duel(bool victory)
        {
            if (victory)
                Feats++;

            Health = Math.Max(0, Health - 15);
            Armor = Math.Max(0, Armor - 10);
        }
    }

    public class DuelWindow : Window
    {
        public DuelWindow()
        {
            Title = "Результат дуэли";
            Width = 320;
            Height = 190;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            StackPanel panel = new StackPanel();
            panel.Margin = new Thickness(15);

            TextBlock text = new TextBlock();
            text.Text = "Как закончилась дуэль?";
            text.FontSize = 15;
            text.FontWeight = FontWeights.Bold;
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.Margin = new Thickness(0, 10, 0, 10);

            Button victoryButton = new Button();
            victoryButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEF4DB"));
            victoryButton.Content = "Победа";
            victoryButton.Height = 35;
            victoryButton.Margin = new Thickness(0, 3, 0, 3);
            victoryButton.Click += (s, e) => { DialogResult = true; };

            Button defeatButton = new Button();
            defeatButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF4DBDB"));
            defeatButton.Content = "Поражение";
            defeatButton.Height = 35;
            defeatButton.Margin = new Thickness(0, 3, 0, 3);
            defeatButton.Click += (s, e) => { DialogResult = false; };

            panel.Children.Add(text);
            panel.Children.Add(victoryButton);
            panel.Children.Add(defeatButton);

            Content = panel;
        }
    }
}