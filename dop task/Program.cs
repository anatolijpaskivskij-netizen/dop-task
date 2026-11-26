using System;
using System.Collections.Generic;

namespace Lab8_AdditionalTask12_Menu
{
    // Базовий клас TTriad (трійка цілих чисел)
    public class TTriad
    {
        protected int first;
        protected int second;
        protected int third;

        public int First
        {
            get => first;
            set => first = value;
        }

        public int Second
        {
            get => second;
            set => second = value;
        }

        public int Third
        {
            get => third;
            set => third = value;
        }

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

        public override string ToString()
        {
            return $"({first}, {second}, {third})";
        }
    }

    // Клас-нащадок TDate ("число.місяць.рік")
    public class TDate : TTriad
    {
        public TDate(int day, int month, int year) : base(day, month, year) { }

        // Перевірка, чи є дата допустимим часом (години: 0-23, хвилини: 0-59, секунди: 0-59)
        public bool IsValidTime()
        {
            return (first >= 0 && first <= 23) &&
                   (second >= 0 && second <= 59) &&
                   (third >= 0 && third <= 59);
        }

        public override string ToString()
        {
            return $"{first:D2}.{second:D2}.{third}";
        }
    }

    // Клас-нащадок TTime ("години.хвилини.секунди")
    public class TTime : TTriad
    {
        public TTime(int hours, int minutes, int seconds) : base(hours, minutes, seconds) { }

        public override string ToString()
        {
            return $"{first:D2}:{second:D2}:{third:D2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random rand = new Random();

            List<TDate> datesList = new List<TDate>();
            List<TTime> timesList = new List<TTime>();

            // Зациклене меню програми
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("     ГОЛОВНЕ МЕНЮ (Завдання 12 - TTriad / TDate)  ");
                Console.WriteLine("==================================================");
                Console.WriteLine("[1] - Згенерувати випадкові дати (n) та час (m)");
                Console.WriteLine("[2] - Вивести список згенерованих дат");
                Console.WriteLine("[3] - Перевірити дати на валідність як час та зменшити невалідні на 1");
                Console.WriteLine("[4] - Вивести список згенерованого часу");
                Console.WriteLine("[Enter] або [Esc] - Вихід з програми");
                Console.WriteLine("==================================================");
                Console.Write("\nОберіть пункт меню (натисніть клавішу): ");

                var keyInfo = Console.ReadKey(true);
                Console.WriteLine();

                // Вихід з програми за допомогою клавіші Enter або Esc
                if (keyInfo.Key == ConsoleKey.Enter || keyInfo.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine("\nРоботу програми завершено. До побачення!");
                    break;
                }

                Console.Clear();

                try
                {
                    switch (keyInfo.KeyChar)
                    {
                        case '1':
                            Console.WriteLine("--- ГЕНЕРАЦІЯ ДАНИХ ---");
                            Console.Write("Введіть кількість дат (n): ");
                            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
                            {
                                Console.WriteLine("Помилка: введіть додатне ціле число.");
                                break;
                            }

                            Console.Write("Введіть кількість об'єктів часу (m): ");
                            if (!int.TryParse(Console.ReadLine(), out int m) || m <= 0)
                            {
                                Console.WriteLine("Помилка: введіть додатне ціле число.");
                                break;
                            }

                            datesList.Clear();
                            timesList.Clear();

                            // Генеруємо n дат
                            for (int i = 0; i < n; i++)
                            {
                                int day = rand.Next(1, 32);
                                int month = rand.Next(1, 13);
                                int year = rand.Next(2000, 2027);
                                datesList.Add(new TDate(day, month, year));
                            }

                            // Генеруємо m об'єктів часу
                            for (int i = 0; i < m; i++)
                            {
                                int hours = rand.Next(0, 24);
                                int minutes = rand.Next(0, 60);
                                int seconds = rand.Next(0, 60);
                                timesList.Add(new TTime(hours, minutes, seconds));
                            }

                            Console.WriteLine($"\nУспішно згенеровано {n} дат та {m} об'єктів часу!");
                            break;

                        case '2':
                            Console.WriteLine("--- СПИСОК ЗГЕНЕРОВАНИХ ДАТ ---");
                            if (datesList.Count == 0)
                            {
                                Console.WriteLine("Список дат порожній. Спочатку виконайте пункт [1].");
                            }
                            else
                            {
                                for (int i = 0; i < datesList.Count; i++)
                                {
                                    Console.WriteLine($"Дата [{i + 1}]: {datesList[i]}");
                                }
                            }
                            break;

                        case '3':
                            Console.WriteLine("--- ПЕРЕВІРКА ТА ОБРОБКА ДАТ ---");
                            if (datesList.Count == 0)
                            {
                                Console.WriteLine("Список дат порожній. Спочатку виконайте пункт [1].");
                            }
                            else
                            {
                                int invalidCount = 0;
                                for (int i = 0; i < datesList.Count; i++)
                                {
                                    var date = datesList[i];
                                    bool isValidAsTime = date.IsValidTime();

                                    Console.WriteLine($"Дата [{i + 1}]: {date} -> Допустима як час? {(isValidAsTime ? "ТАК" : "НІ (зменшуємо на 1)")}");

                                    if (!isValidAsTime)
                                    {
                                        date.Decrement();
                                        invalidCount++;
                                    }
                                }
                                Console.WriteLine($"\nОброблено! Недопустимих дат було: {invalidCount}. Їх значення зменшено на 1.");
                            }
                            break;

                        case '4':
                            Console.WriteLine("--- СПИСОК ОБ'ЄКТІВ ЧАСУ ---");
                            if (timesList.Count == 0)
                            {
                                Console.WriteLine("Список часу порожній. Спочатку виконайте пункт [1].");
                            }
                            else
                            {
                                for (int i = 0; i < timesList.Count; i++)
                                {
                                    Console.WriteLine($"Час [{i + 1}]: {timesList[i]}");
                                }
                            }
                            break;

                        default:
                            Console.WriteLine("Невідомий пункт меню. Будь ласка, оберіть від 1 до 4.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Помилка виконання]: {ex.Message}");
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для повернення до головного меню...");
                Console.ReadKey();
            }
        }
    }
}