using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8_WinForms_Task12
{
    // Базовий клас TTriad (трійка цілих чисел)
    public class TTriad
    {
        protected int first;
        protected int second;
        protected int third;

        public int First { get => first; set => first = value; }
        public int Second { get => second; set => second = value; }
        public int Third { get => third; set => third = value; }

        public TTriad(int first, int second, int third)
        {
            this.first = first;
            this.second = second;
            this.third = third;
        }

        public virtual void Increment()
        {
            first++;
            second++;
            third++;
        }

        public virtual void Decrement()
        {
            first--;
            second--;
            third--;
        }

        public override string ToString() => $"({first}, {second}, {third})";
    }

    // Клас-нащадок TDate ("число.місяць.рік")
    public class TDate : TTriad
    {
        public TDate(int day, int month, int year) : base(day, month, year) { }

        // Перевірка, чи є значення дати допустимими, якщо трактувати їх як час (0-23, 0-59, 0-59)
        public bool IsValidTime()
        {
            return (first >= 0 && first <= 23) &&
                   (second >= 0 && second <= 59) &&
                   (third >= 0 && third <= 59);
        }

        public override string ToString() => $"{first:D2}.{second:D2}.{third}";
    }

    // Клас-нащадок TTime ("години.хвилини.секунди")
    public class TTime : TTriad
    {
        public TTime(int hours, int minutes, int seconds) : base(hours, minutes, seconds) { }

        public override string ToString() => $"{first:D2}:{second:D2}:{third:D2}";
    }

    // Головна форма Windows Forms
    public class MainForm : Form
    {
        private List<TDate> datesList = new List<TDate>();
        private List<TTime> timesList = new List<TTime>();

        private TextBox txtDatesCount;
        private TextBox txtTimesCount;
        private ListBox listBoxResults;
        private Random rand = new Random();

        public MainForm()
        {
            Text = "Лабораторна №8 - Завдання 12 (Windows Forms)";
            Size = new Size(820, 500);
            StartPosition = FormStartPosition.CenterScreen;

            CreateGUI();
        }

        private void CreateGUI()
        {
            FlowLayoutPanel topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 95,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Label lblDates = new Label
            {
                Text = "Кількість дат (n):",
                AutoSize = true,
                Margin = new Padding(0, 10, 4, 0)
            };

            txtDatesCount = new TextBox
            {
                Text = "5",
                Width = 60,
                Margin = new Padding(0, 6, 12, 0)
            };

            Label lblTimes = new Label
            {
                Text = "Кількість часу (m):",
                AutoSize = true,
                Margin = new Padding(0, 10, 4, 0)
            };

            txtTimesCount = new TextBox
            {
                Text = "5",
                Width = 60,
                Margin = new Padding(0, 6, 15, 0)
            };

            Button btnGenerate = CreateButton("1. Згенерувати дані");
            Button btnShowDates = CreateButton("2. Показати дати");
            Button btnProcessDates = CreateButton("3. Обробити дати");
            Button btnShowTimes = CreateButton("4. Показати час");

            btnGenerate.Click += (s, e) => GenerateData();
            btnShowDates.Click += (s, e) => ShowDates();
            btnProcessDates.Click += (s, e) => ProcessDates();
            btnShowTimes.Click += (s, e) => ShowTimes();

            topPanel.Controls.Add(lblDates);
            topPanel.Controls.Add(txtDatesCount);
            topPanel.Controls.Add(lblTimes);
            topPanel.Controls.Add(txtTimesCount);
            topPanel.Controls.Add(btnGenerate);
            topPanel.Controls.Add(btnShowDates);
            topPanel.Controls.Add(btnProcessDates);
            topPanel.Controls.Add(btnShowTimes);

            listBoxResults = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10.5f),
                BorderStyle = BorderStyle.FixedSingle
            };

            Controls.Add(listBoxResults);
            Controls.Add(topPanel);
        }

        private Button CreateButton(string text)
        {
            return new Button
            {
                Text = text,
                AutoSize = true,
                Height = 32,
                Margin = new Padding(4)
            };
        }

        private void GenerateData()
        {
            if (!int.TryParse(txtDatesCount.Text.Trim(), out int n) || n <= 0)
            {
                MessageBox.Show("Введіть коректну додатну кількість дат (n).", "Помилка вводу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDatesCount.Focus();
                return;
            }

            if (!int.TryParse(txtTimesCount.Text.Trim(), out int m) || m <= 0)
            {
                MessageBox.Show("Введіть коректну додатну кількість об'єктів часу (m).", "Помилка вводу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTimesCount.Focus();
                return;
            }

            datesList.Clear();
            timesList.Clear();

            for (int i = 0; i < n; i++)
            {
                int day = rand.Next(1, 32);
                int month = rand.Next(1, 13);
                int year = rand.Next(2000, 2027);
                datesList.Add(new TDate(day, month, year));
            }

            for (int i = 0; i < m; i++)
            {
                int hours = rand.Next(0, 24);
                int minutes = rand.Next(0, 60);
                int seconds = rand.Next(0, 60);
                timesList.Add(new TTime(hours, minutes, seconds));
            }

            listBoxResults.Items.Clear();
            listBoxResults.Items.Add($"Успішно згенеровано {n} дат та {m} об'єктів часу!");
        }

        private void ShowDates()
        {
            listBoxResults.Items.Clear();
            if (datesList.Count == 0)
            {
                listBoxResults.Items.Add("Список дат порожній. Введіть кількість та натисніть '1. Згенерувати дані'.");
                return;
            }

            listBoxResults.Items.Add($"--- СПИСОК ЗГЕНЕРОВАНИХ ДАТ ({datesList.Count} шт.) ---");
            for (int i = 0; i < datesList.Count; i++)
            {
                listBoxResults.Items.Add($"[{i + 1}] {datesList[i]}");
            }
        }

        private void ProcessDates()
        {
            listBoxResults.Items.Clear();
            if (datesList.Count == 0)
            {
                listBoxResults.Items.Add("Список дат порожній. Введіть кількість та натисніть '1. Згенерувати дані'.");
                return;
            }

            listBoxResults.Items.Add("--- ПЕРЕВІРКА ДАТ НА ДОПУСТИМІСТЬ ЯК ЧАС ТА ОБРОБКА ---");
            int decrementedCount = 0;

            for (int i = 0; i < datesList.Count; i++)
            {
                TDate d = datesList[i];
                bool isValid = d.IsValidTime();

                if (!isValid)
                {
                    d.Decrement();
                    decrementedCount++;
                    listBoxResults.Items.Add($"[{i + 1}] Недопустима як час -> зменшено на 1 -> Нове значення: {d}");
                }
                else
                {
                    listBoxResults.Items.Add($"[{i + 1}] Допустима як час -> залишено без змін: {d}");
                }
            }

            listBoxResults.Items.Add("------------------------------------------------------------");
            listBoxResults.Items.Add($"Усього зменшено недопустимих дат: {decrementedCount}");
        }

        private void ShowTimes()
        {
            listBoxResults.Items.Clear();
            if (timesList.Count == 0)
            {
                listBoxResults.Items.Add("Список часу порожній. Введіть кількість та натисніть '1. Згенерувати дані'.");
                return;
            }

            listBoxResults.Items.Add($"--- СПИСОК ОБ'ЄКТІВ ЧАСУ ({timesList.Count} шт.) ---");
            for (int i = 0; i < timesList.Count; i++)
            {
                listBoxResults.Items.Add($"[{i + 1}] {timesList[i]}");
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}