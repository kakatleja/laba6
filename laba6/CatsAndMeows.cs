using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab6
{
    /// <summary>
    /// Интерфейс для объектов, способных мяукать.
    /// </summary>
    public interface IMeow
    {
        /// <summary>
        /// Метод для мяуканья.
        /// </summary>
        void Meow();
    }

    /// <summary>
    /// Класс Кот, реализующий интерфейс IMeow.
    /// </summary>
    public class Cat : IMeow
    {
        /// <summary>
        /// Имя кота.
        /// </summary>
        public string Name { get; private set; }

        private int meowCount = 0;

        /// <summary>
        /// Сколько раз кот помяукал.
        /// </summary>
        public int MeowCount => meowCount;

        /// <summary>
        /// Конструктор кота с указанием имени.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя кота не может быть пустым");
            Name = name;
        }

        /// <summary>
        /// Приведение кота к строке.
        /// </summary>
        /// <returns>Строка вида "кот: Имя".</returns>
        public override string ToString() => $"кот: {Name}";

        /// <summary>
        /// Мяукает один раз.
        /// </summary>
        public void Meow()
        {
            meowCount++;
            Console.WriteLine($"{Name}: мяу!");
        }

        /// <summary>
        /// Мяукает N раз.
        /// </summary>
        /// <param name="n">Количество мяуканий.</param>
        public void Meow(int n)
        {
            if (n <= 0) return;
            meowCount += n;
            Console.WriteLine($"{Name}: {string.Join("-", new string[n].Select(_ => "мяу"))}!");
        }
    }

    /// <summary>
    /// Класс-помощник для работы с мяукающими объектами.
    /// </summary>
    public static class MeowHelper
    {
        /// <summary>
        /// Вызывает метод Meow у каждого объекта из коллекции.
        /// </summary>
        /// <param name="meowers">Коллекция объектов, реализующих IMeow.</param>
        public static void MakeMeow(IEnumerable<IMeow> meowers)
        {
            foreach (var m in meowers)
            {
                m.Meow();
            }
        }
    }

    /// <summary>
    /// Класс игрушечного кота, реализующего IMeow.
    /// </summary>
    public class ToyCat : IMeow
    {
        /// <summary>
        /// Имя игрушечного кота.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Конструктор игрушечного кота.
        /// </summary>
        /// <param name="name">Имя игрушки.</param>
        public ToyCat(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Мяукает игрушка.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{Name} (игрушка): мяу!");
        }
    }
}
