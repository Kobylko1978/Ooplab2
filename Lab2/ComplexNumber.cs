using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    public class ComplexNumber
    {
        // Поля
        public double Real { get; set; }
        public double Imaginary { get; set; }

        // Конструктор без параметрів
        public ComplexNumber()
        {
            Real = 0;
            Imaginary = 0;
        }

        // Конструктор з double
        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        // Конструктор з int
        public ComplexNumber(int real, int imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        // Додавання
        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(
                Real + other.Real,
                Imaginary + other.Imaginary
            );
        }

        // Віднімання
        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(
                Real - other.Real,
                Imaginary - other.Imaginary
            );
        }

        // Множення
        public ComplexNumber Multiply(ComplexNumber other)
        {
            return new ComplexNumber(
                Real * other.Real - Imaginary * other.Imaginary,
                Real * other.Imaginary + Imaginary * other.Real
            );
        }

        // Красивий вивід
        public override string ToString()
        {
            if (Imaginary >= 0)
                return $"{Real} + {Imaginary}";
            else
                return $"{Real} - {Math.Abs(Imaginary)}";
        }
    }
}
