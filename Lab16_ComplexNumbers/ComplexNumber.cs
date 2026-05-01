using System;

namespace Lab16_ComplexNumbers
{
    public class ComplexNumber
    {
        private double re;
        private double im;

        public double Re { get { return re; } set { re = value; } }
        public double Im { get { return im; } set { im = value; } }

        public ComplexNumber() { this.re = 0; this.im = 0; }
        public ComplexNumber(double re, double im) { this.re = re; this.im = im; }
        public ComplexNumber(ComplexNumber other) { this.re = other.re; this.im = other.im; }

        public static ComplexNumber Zero => new ComplexNumber(0, 0);

        ~ComplexNumber() { }

        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(this.re + other.re, this.im + other.im);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(this.re - other.re, this.im - other.im);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            double newRe = this.re * other.re - this.im * other.im;
            double newIm = this.re * other.im + this.im * other.re;
            return new ComplexNumber(newRe, newIm);
        }

        public ComplexNumber Divide(ComplexNumber other)
        {
            double denominator = other.re * other.re + other.im * other.im;
            if (Math.Abs(denominator) < 1e-10) throw new DivideByZeroException("Ділення на нуль!");
            double newRe = (this.re * other.re + this.im * other.im) / denominator;
            double newIm = (this.im * other.re - this.re * other.im) / denominator;
            return new ComplexNumber(newRe, newIm);
        }

        public double Modulus() => Math.Sqrt(re * re + im * im);

        public ComplexNumber Power(int n)
        {
            double r = this.Modulus();
            double phi = Math.Atan2(im, re);
            double rN = Math.Pow(r, n);
            return new ComplexNumber(rN * Math.Cos(n * phi), rN * Math.Sin(n * phi));
        }

        public override string ToString() => $"{re:F2} {(im >= 0 ? "+" : "-")} {Math.Abs(im):F2}i";
    }
}