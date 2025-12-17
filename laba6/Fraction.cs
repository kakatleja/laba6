using System;

namespace Lab6
{
    /// <summary>
    /// Интерфейс для работы с дробями.
    /// </summary>
    public interface IFraction
    {
        /// <summary>
        /// Вещественное значение дроби.
        /// </summary>
        double Value { get; }

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        /// <param name="numerator">Новое значение числителя.</param>
        void SetNumerator(int numerator);

        /// <summary>
        /// Устанавливает знаменатель дроби.
        /// </summary>
        /// <param name="denominator">Новое значение знаменателя (>0).</param>
        void SetDenominator(int denominator);
    }

    /// <summary>
    /// Класс Дробь, поддерживающий арифметику и клонирование.
    /// </summary>
    public class Fraction : ICloneable, IFraction
    {
        private int numerator;
        private int denominator;
        private double? cachedValue = null;

        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public int Numerator { get => numerator; private set { numerator = value; cachedValue = null; } }

        /// <summary>
        /// Знаменатель дроби (должен быть > 0).
        /// </summary>
        public int Denominator { get => denominator; private set { if (value <= 0) throw new ArgumentException("Знаменатель должен быть > 0"); denominator = value; cachedValue = null; } }

        /// <summary>
        /// Вещественное значение дроби (кэшируется).
        /// </summary>
        public double Value
        {
            get
            {
                if (cachedValue == null)
                    cachedValue = (double)Numerator / Denominator;
                return cachedValue.Value;
            }
        }

        /// <summary>
        /// Конструктор дроби.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель (>0).</param>
        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        /// <summary>
        /// Строковое представление дроби.
        /// </summary>
        /// <returns>Строка вида "числитель/знаменатель".</returns>
        public override string ToString() => $"{Numerator}/{Denominator}";

        /// <summary>
        /// Сложение дробей.
        /// </summary>
        public static Fraction operator +(Fraction a, Fraction b) => new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);

        /// <summary>
        /// Вычитание дробей.
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b) => new Fraction(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);

        /// <summary>
        /// Умножение дробей.
        /// </summary>
        public static Fraction operator *(Fraction a, Fraction b) => new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);

        /// <summary>
        /// Деление дробей.
        /// </summary>
        public static Fraction operator /(Fraction a, Fraction b) => new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);

        /// <summary>
        /// Сложение дроби с целым числом.
        /// </summary>
        public static Fraction operator +(Fraction a, int b) => a + new Fraction(b, 1);

        /// <summary>
        /// Вычитание целого числа из дроби.
        /// </summary>
        public static Fraction operator -(Fraction a, int b) => a - new Fraction(b, 1);

        /// <summary>
        /// Умножение дроби на целое число.
        /// </summary>
        public static Fraction operator *(Fraction a, int b) => a * new Fraction(b, 1);

        /// <summary>
        /// Деление дроби на целое число.
        /// </summary>
        public static Fraction operator /(Fraction a, int b) => a / new Fraction(b, 1);

        /// <summary>
        /// Сравнение дробей на равенство.
        /// </summary>
        public override bool Equals(object obj) => obj is Fraction other && Numerator * other.Denominator == Denominator * other.Numerator;

        /// <summary>
        /// Хэш-код дроби.
        /// </summary>
        public override int GetHashCode() => Numerator.GetHashCode() ^ Denominator.GetHashCode();

        /// <summary>
        /// Клонирует дробь.
        /// </summary>
        public object Clone() => new Fraction(Numerator, Denominator);

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        public void SetNumerator(int numerator) => Numerator = numerator;

        /// <summary>
        /// Устанавливает знаменатель дроби (>0).
        /// </summary>
        public void SetDenominator(int denominator) => Denominator = denominator;

        /// <summary>
        /// Суммирует текущую дробь с другой дробью.
        /// </summary>
        public Fraction Sum(Fraction f) => this + f;

        /// <summary>
        /// Делит текущую дробь на другую дробь.
        /// </summary>
        public Fraction Div(Fraction f) => this / f;

        /// <summary>
        /// Вычитает целое число из текущей дроби.
        /// </summary>
        public Fraction Minus(int x) => this - x;
    }
}
