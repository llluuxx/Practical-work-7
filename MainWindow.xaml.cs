using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Practical_work_7
{
    public partial class MainWindow : Window
    {
        // Поле хранит текущего созданного рыцаря
        // Пока оно null — операции с рыцарем недоступны
        Knight knight;
        // Конструктор окна: инициализирует компоненты интерфейса (XAML)
        public MainWindow()
        {
            InitializeComponent();
        }
        // Проверяет, что строка является корректным целым числом value — исходная строка; number — результат разбора (out)
        // Возвращает true, если разбор успешен
        private bool CheckNumber(string value, out int number )
        {
            return int.TryParse(value, out number);
        }
        // Проверяет, что рыцарь уже создан
        // Если knight == null — показывает сообщение и возвращает false,
        // иначе возвращает true. Используется как «страховка» в начале большинства обработчиков кнопок
        private bool CheckKnight()
        {
            if (knight == null)
            {
                MessageBox.Show("Сначала создайте рыцаря!");
                return false;
            }
            return true;

        }
        // Создание рыцаря по данным из полей ввода
        // Валидирует: непустые имя и замок, подвиги >= 0, доспехи в диапазоне 0..100, здоровье >= 1
        // При успехе создаёт объект Knight и сохраняет в поле knight
        private void Create_Click(object sender, RoutedEventArgs e)
        {
            int feats, armor, health;

            // Проверка обязательных текстовых полей
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(CastleBox.Text))
            {
                MessageBox.Show("Введите имя и название замка!");
                return;
            }
            // Проверка количества подвигов (неотрицательное целое)
            if (!CheckNumber(FeatsBox.Text, out feats) || feats < 0)
            {
                MessageBox.Show("Количество подвигов должно быть неотрицательным числом!");
                return;
            }
            // Проверка целостности доспехов (0..100)
            if (!CheckNumber(ArmorBox.Text, out armor) ||
                armor < 0 || armor > 100)
            {
                MessageBox.Show("Целостность доспехов должна быть от 0 до 100!");
                return;
            }
            // Проверка здоровья (положительное целое)
            if (!CheckNumber(HealthBox.Text, out health) || health < 1)
            {
                MessageBox.Show("Здоровье должно быть положительным числом!");
                return;
            }
            // Создание рыцаря с обрезанными от пробелов строками
            knight = new Knight(
                NameBox.Text.Trim(),
                CastleBox.Text.Trim(),
                feats, armor, health);

            MessageBox.Show("Рыцарь успешно создан!");
        }
        // Текущее состояние
        // Выводит в ResultText имя, замок, подвиги, доспехи и здоровье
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
        // Совершить подвиг
        // Считывает количество подвигов (>= 1) и вызывает knight.DoFeat(count)
        // Показывает сообщение о списании здоровья и доспехов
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
        // Починка доспехов
        // Считывает процент (0..100), запоминает старое значение, вызывает knight.Repair(percent) и показывает «было/стало».
        private void Repair_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            int percent;

            if (!CheckNumber(RepairBox.Text, out percent) ||
                percent < 0 || percent > 100)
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
        // Отдых в замке
        // Вызывает knight.Rest() (здоровье +20) и сообщает об этом
        private void Rest_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            knight.Rest();

            MessageBox.Show(
                "Рыцарь отдохнул в замке!\n" +
                "Здоровье увеличено на 20.");
        }
        // Перезагрузка
        // Сбрасывает характеристики рыцаря к значениям по умолчанию
        // (Артур / Камелот / 0 / 100 / 100), обновляет поля ввода и показывает информационное сообщение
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
        // Дуэль
        // Открывает модальное окно DuelWindow для выбора исхода
        // Если пользователь закрыл окно (DialogResult == null) — выходим
        // При победе (true) вызывает knight.Duel(true), иначе knight.Duel(false), и показывает соответствующее сообщение
        private void Duel_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckKnight()) return;

            // Открываем окно выбора результата
            DuelWindow duelWindow = new DuelWindow();
            duelWindow.Owner = this;

            bool? result = duelWindow.ShowDialog();

            // Пользователь закрыл окно без выбора — ничего не делаем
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
    }
    // Класс Рыцарь — модель данных с характеристиками и действиями
    public class Knight
    {
        // Имя рыцаря.
        public string Name { get; set; }
        // Название родного замка
        public string Castle { get; set; }
        // Количество совершённых подвигов
        public int Feats { get; set; }
        // Целостность доспехов в процентах (0..100)
        public int Armor { get; set; }
        // Текущее здоровье
        public int Health { get; set; }

        // Конструктор: задаёт начальные значения всех характеристик
        public Knight(string name, string castle,
                      int feats, int armor, int health)
        {
            Name = name;
            Castle = castle;
            Feats = feats;
            Armor = armor;
            Health = health;
        }
        // Совершить подвиг (count штук)
        // Увеличивает Feats на count, уменьшает Health на count*10 и Armor на count*5, не позволяя им уйти ниже нуля
        public void DoFeat(int count)
        {
            Feats += count;
            Health = Math.Max(0, Health - count * 20);
            Armor = Math.Max(0, Armor - count * 5);
        }
        // Починка доспехов на percent процентов
        // Итоговое значение ограничивается сверху 100
        public void Repair(int percent)
        {
            Armor = Math.Min(100, Armor + percent);
        }
        // Отдых в замке: здоровье увеличивается на 20 (без верхнего предела)
        public void Rest()
        {
            Health += 20;
        }
        // Перезагрузка: сброс всех характеристик к значениям по умолчанию
        public void Reset()
        {
            Name = "Артур";
            Castle = "Камелот";
            Feats = 0;
            Armor = 100;
            Health = 100;
        }
        // Дуэль
        // При победе (victory == true) добавляет 1 подвиг
        // В любом случае уменьшает Health на 15 и Armor на 10 (не ниже нуля)
        public void Duel(bool victory)
        {
            if (victory)
                Feats++;

            Health = Math.Max(0, Health - 15);
            Armor = Math.Max(0, Armor - 10);
        }
    }
    // Отдельное модальное окно выбора результата дуэли
    // Возвращает DialogResult = true при победе и false при поражении
    public class DuelWindow : Window
    {
        // Конструктор: программно строит интерфейс окна — заголовок, вопрос и две кнопки («Победа» / «Поражение»)
        public DuelWindow()
        {
            Title = "Результат дуэли";
            Width = 320;
            Height = 190;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            StackPanel panel = new StackPanel();
            panel.Margin = new Thickness(15);

            // Текст-вопрос по центру
            TextBlock text = new TextBlock();
            text.Text = "Как закончилась дуэль?";
            text.FontSize = 15;
            text.FontWeight = FontWeights.Bold;
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.Margin = new Thickness(0, 10, 0, 10);

            // Кнопка «Победа» — закрывает окно с DialogResult = true
            Button victoryButton = new Button();
            victoryButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEF4DB"));
            victoryButton.Content = "Победа";
            victoryButton.Height = 35;
            victoryButton.Margin = new Thickness(0, 3, 0, 3);
            victoryButton.Click += (s, e) =>
            {
                DialogResult = true;
            };

            // Кнопка «Поражение» — закрывает окно с DialogResult = false
            Button defeatButton = new Button();
            defeatButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF4DBDB"));
            defeatButton.Content = "Поражение";
            defeatButton.Height = 35;
            defeatButton.Margin = new Thickness(0, 3, 0, 3);
            defeatButton.Click += (s, e) =>
            {
                DialogResult = false;
            };

            panel.Children.Add(text);
            panel.Children.Add(victoryButton);
            panel.Children.Add(defeatButton);

            Content = panel;
        }
    }
}