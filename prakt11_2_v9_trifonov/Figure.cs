using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt11_2_v9_trifonov
{
    public abstract class Figure
    {
        
        public Figure() { }

        public abstract double Getpl();
        public abstract double Getpm();
        public abstract string GetInfo();
    }

    public class Rectangle : Figure
    {
        private double s;
        private double v;

        public Rectangle(double shir, double vis)
        {
            s = shir;
            v = vis;
        }

        public override double Getpl()
        {
            return s * v;
        }

        public override double Getpm()
        {
            return 2 * (s + v);
        }

        public override string GetInfo()
        {
            return "Прямоугольник: ширина=" + s + ", высота=" + v + ", Площадь=" + Getpl() + ", Периметр=" + Getpm();
        }
    }

    public class Circle : Figure
    {
        private double r;

        public Circle(double radius)
        {
            r = radius;
        }

        public override double Getpl()
        {
            return 3.14 * r * r; 
        }

        public override double Getpm()
        {
            return 2 * 3.14 * r;
        }

        public override string GetInfo()
        {
            return "Круг: радиус=" + r + ", Площадь=" + Getpl() + ", Периметр=" + Getpm();
        }
    }

    public class Triangle : Figure
    {
        private double a;
        private double b;
        private double c;

        public Triangle(double stora, double storb, double storc)
        {
            a = stora;
            b = storb;
            c = storc;
        }

        public override double Getpl()
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public override double Getpm()
        {
            return a + b + c;
        }

        public override string GetInfo()
        {
            return "Треугольник: стороны " + a + ", " + b + ", " + c + ", Площадь=" + Getpl() + ", Периметр=" + Getpm();
        }
    }
}
