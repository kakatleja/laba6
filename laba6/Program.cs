using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Основной класс программы с меню для работы с котами и дробями.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Главная точка входа программы.
        /// Показывает главное меню выбора задачи и запускает соответствующие методы.
        /// </summary>
        private static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nВыберите задачу:");
                Console.WriteLine("1 - Коты");
                Console.WriteLine("2 - Дроби");
                Console.WriteLine("0 - Выход");

                var choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": CatsMenu(); break;
                    case "2": FractionsMenu(); break;
                    default: Console.WriteLine("Некорректный выбор"); break;
                }
            }
        }

        /// <summary>
        /// Меню работы с котами.
        /// Позволяет:
        /// - посмотреть готовый пример с котами и игрушками,
        /// - создать своих котов и игрушки и заставить их мяукать.
        /// </summary>
        private static void CatsMenu()
        {
            Console.WriteLine("\n--- Работа с котами ---");
            Console.WriteLine("1 - Посмотреть готовый пример");
            Console.WriteLine("2 - Создать своих котов и игрушки и помяукать");

            var choice = Console.ReadLine();
            switch (choice)
            {
                /// <summary>
                /// Готовый пример: Барсик, Мурзик, Персик и игрушка Плюшик.
                /// Отображает их мяуканье и статистику.
                /// </summary>
                case "1":
                    Console.WriteLine();
                    var barsik = new Cat("Барсик");
                    var murzik = new Cat("Мурзик");
                    var persik = new Cat("Персик");
                    var toy = new ToyCat("Плюшик");

                    barsik.Meow();
                    barsik.Meow(3);
                    murzik.Meow();
                    persik.Meow(2);
                    toy.Meow();

                    Console.WriteLine($"\nБарсик мяукнул всего: {barsik.MeowCount} раз");
                    Console.WriteLine($"Мурзик мяукнул всего: {murzik.MeowCount} раз");
                    Console.WriteLine($"Персик мяукнул всего: {persik.MeowCount} раз");
                    break;

                /// <summary>
                /// Пользователь создаёт своих котов и игрушки.
                /// Каждый кот мяукает заданное количество раз.
                /// В конце выводится статистика мяуканий котов.
                /// </summary>
                case "2":
                    var meowers = new List<IMeow>();
                    var meowCounts = new Dictionary<Cat, int>();

                    while (true)
                    {
                        Console.Write("\nСоздать (1 - кот, 2 - игрушка, 0 - готово): ");
                        string type = Console.ReadLine();
                        if (type == "0") break;

                        Console.Write("Введите имя: ");
                        string name = Console.ReadLine();

                        if (type == "1")
                        {
                            var cat = new Cat(name);
                            Console.Write("Сколько раз кот должен мяукать: ");
                            if (!int.TryParse(Console.ReadLine(), out int n) || n < 0) n = 1;
                            meowers.Add(cat);
                            meowCounts[cat] = n;
                        }
                        else if (type == "2")
                        {
                            var toyCat = new ToyCat(name);
                            meowers.Add(toyCat);
                        }
                        else
                        {
                            Console.WriteLine("Некорректный выбор");
                        }
                    }

                    Console.WriteLine("\n--- Все мяукающие объекты мяукают ---");
                    foreach (var m in meowers)
                    {
                        if (m is Cat c)
                        {
                            c.Meow(meowCounts[c]);
                        }
                        else
                        {
                            m.Meow();
                        }
                    }

                    Console.WriteLine("\n--- Статистика мяуканий котов ---");
                    foreach (var m in meowers)
                    {
                        if (m is Cat c)
                            Console.WriteLine($"{c.Name} мяукнул всего: {c.MeowCount} раз");
                    }
                    break;

                default:
                    Console.WriteLine("Некорректный выбор");
                    break;
            }
        }

        /// <summary>
        /// Меню работы с дробями.
        /// Позволяет:
        /// - посмотреть готовый пример всех функций дробей,
        /// - проверить работу дробей с вводом своих значений.
        /// </summary>
        private static void FractionsMenu()
        {
            Console.WriteLine("\n--- Работа с дробями ---");
            Console.WriteLine("1 - Готовый пример (все пункты)");
            Console.WriteLine("2 - Свои дроби (проверить всё вручную)");

            var choice = Console.ReadLine();

            switch (choice)
            {
                /// <summary>
                /// Готовый пример работы с дробями.
                /// Показывает арифметические операции, суммирование, деление, вычитание, клонирование и Value.
                /// </summary>
                case "1":
                    Fraction f1 = new Fraction(1, 3);
                    Fraction f2 = new Fraction(2, 3);
                    Fraction f3 = new Fraction(3, 4);

                    Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
                    Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
                    Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
                    Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

                    Console.WriteLine($"{f1} + 2 = {f1 + 2}");
                    Console.WriteLine($"{f1} * 3 = {f1 * 3}");

                    Console.WriteLine($"f1.Sum(f2).Div(f3).Minus(5) = {f1.Sum(f2).Div(f3).Minus(5)}");

                    Fraction clone = (Fraction)f1.Clone();
                    Console.WriteLine($"Клон f1: {clone}");
                    Console.WriteLine($"f1.Equals(clone) = {f1.Equals(clone)}");

                    Console.WriteLine($"Вещественное значение f1 = {f1.Value}");

                    f1.SetNumerator(5);
                    f1.SetDenominator(6);
                    Console.WriteLine($"После изменения f1 = {f1}");
                    Console.WriteLine($"Новое Value = {f1.Value}");
                    break;

                /// <summary>
                /// Пользователь вводит свои дроби и целые числа для проверки всех функций.
                /// </summary>
                case "2":
                    Console.Write("Введите числитель первой дроби: ");
                    int n1 = int.Parse(Console.ReadLine());
                    Console.Write("Введите знаменатель первой дроби: ");
                    int d1 = int.Parse(Console.ReadLine());

                    Console.Write("Введите числитель второй дроби: ");
                    int n2 = int.Parse(Console.ReadLine());
                    Console.Write("Введите знаменатель второй дроби: ");
                    int d2 = int.Parse(Console.ReadLine());

                    Fraction a = new Fraction(n1, d1);
                    Fraction b = new Fraction(n2, d2);

                    Console.WriteLine($"{a} + {b} = {a + b}");
                    Console.WriteLine($"{a} - {b} = {a - b}");
                    Console.WriteLine($"{a} * {b} = {a * b}");
                    Console.WriteLine($"{a} / {b} = {a / b}");

                    Console.Write("Введите целое число: ");
                    int x = int.Parse(Console.ReadLine());
                    Console.WriteLine($"{a} + {x} = {a + x}");

                    Console.WriteLine($"a.Sum(b).Minus({x}) = {a.Sum(b).Minus(x)}");

                    Fraction copy = (Fraction)a.Clone();
                    Console.WriteLine($"Клон a: {copy}");
                    Console.WriteLine($"a.Equals(copy) = {a.Equals(copy)}");

                    Console.WriteLine($"Value a = {a.Value}");

                    Console.Write("Новый числитель для a: ");
                    a.SetNumerator(int.Parse(Console.ReadLine()));
                    Console.Write("Новый знаменатель для a: ");
                    a.SetDenominator(int.Parse(Console.ReadLine()));

                    Console.WriteLine($"Обновлённая дробь a = {a}");
                    Console.WriteLine($"Новое Value = {a.Value}");
                    break;

                default:
                    Console.WriteLine("Некорректный выбор");
                    break;
            }
        }
    }
}
