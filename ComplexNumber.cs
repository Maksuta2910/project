using System;

namespace Lab16_ComplexNumbers
{
    public class ComplexNumber
    {
        // 1. ПОЛЯ (приватні)
        private double re;
        private double im;

        // 2. ВЛАСТИВОСТІ
        public double Re
        {
            get { return re; }
            set { re = value; }
        }

        public double Im
        {
            get { return im; }
            set { im = value; }
        }

        // 3. КОНСТРУКТОРИ

        // За замовчуванням
        public ComplexNumber()
        {
            this.re = 0;
            this.im = 0;
        }

        // З параметрами
        public ComplexNumber(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        // Копіювання
        public ComplexNumber(ComplexNumber other)
        {
            this.re = other.re;
            this.im = other.im;
        }

        // 4. СТАТИЧНИЙ ЕЛЕМЕНТ
        public static ComplexNumber Zero => new ComplexNumber(0, 0);

        // 5. МЕТОДИ

        // Модуль числа
        public double Modulus() => Math.Sqrt(re * re + im * im);

        // Піднесення до ступеня n
        public ComplexNumber Power(int n)
        {
            double r = this.Modulus();
            double phi = Math.Atan2(im, re);
            double rN = Math.Pow(r, n);
            return new ComplexNumber(
                rN * Math.Cos(n * phi),
                rN * Math.Sin(n * phi)
            );
        }
        // 6. ДЕСТРУКТОР (фіналізатор)
        ~ComplexNumber()
        {
            // Викликається автоматично при видаленні об'єкта з пам'яті
        }

        // 7. МЕТОДИ ДЛЯ ОПЕРАЦІЙ

        // Додавання
        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(this.re + other.re, this.im + other.im);
        }

        // Віднімання
        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(this.re - other.re, this.im - other.im);
        }

        // Множення
        public ComplexNumber Multiply(ComplexNumber other)
        {
            double newRe = this.re * other.re - this.im * other.im;
            double newIm = this.re * other.im + this.im * other.re;
            return new ComplexNumber(newRe, newIm);
        }

        // Ділення
        public ComplexNumber Divide(ComplexNumber other)
        {
            double denominator = other.re * other.re + other.im * other.im;
            if (Math.Abs(denominator) < 1e-10) throw new DivideByZeroException("Ділення на нуль!");

            double newRe = (this.re * other.re + this.im * other.im) / denominator;
            double newIm = (this.im * other.re - this.re * other.im) / denominator;
            return new ComplexNumber(newRe, newIm);
        }

        // Вивід у текстовому форматі
        public override string ToString()
        {
            return $"{re:F2} {(im >= 0 ? "+" : "-")} {Math.Abs(im):F2}i";
        }
    }
}