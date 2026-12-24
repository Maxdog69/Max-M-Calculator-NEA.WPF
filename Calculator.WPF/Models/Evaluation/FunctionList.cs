using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Calculator.WPF.Models.Evaluation
{
    public static class FunctionLookup
    {

        public static List<string> Names => _Functions.Keys.ToList();

        private static readonly Dictionary<string, Func<Fraction, Fraction>> _Functions = new Dictionary<string, Func<Fraction, Fraction>>

        {
            {"sin", FunctionList.sin},
            {"cos", FunctionList.cos},
            {"tan", FunctionList.tan},
            {"sqrt", FunctionList.sqrt },
            {"ln", FunctionList.ln },
            {"log", FunctionList.log10 },
        };

        public static Func<Fraction, Fraction> FetchFunction(string name)
        {
            try
            {
                return _Functions[name];
            }
            catch
            {
                throw new InvalidOperationException("invalid function");
            }
        }


    }

    public static class FunctionList
    {
        const double pi = 3.141592653589793; // also hardcoded want to fix

        public static Fraction sin(Fraction arg)
        {
            double theta = arg.Magnitude;

            theta = theta % (2 * pi);
            if (theta > pi)
            {
                theta -= 2 * pi;
            }
            else if (theta < -pi)
            {
                theta += 2 * pi;
            }
            //theta has been reduced to [-pi, pi]

            if (theta > pi / 2)
            {
                theta = pi - theta;
            }
            else if (theta < - pi / 2)
            {
                theta = -pi - theta;
            }

            //theta reduced to [-pi/2, pi/2] using symmetric identity sin(pi - x) = sin(x)

            double term = theta;
            double sum = theta;

            for (int i = 1; i < 10; i++)
            {
                term *= (-theta * theta) / ((2*i +1) * (2*i));
                sum += term;
            } // iterative taylor series addition

            return MathTools.convertDoubleToFrac(sum);

        }


        public static Fraction cos(Fraction arg)
        {
         
            Fraction sinArg = MathTools.convertDoubleToFrac(pi/2 - arg.Magnitude);
            

            return sin(sinArg);
        }
        public static Fraction tan(Fraction arg)
        {
            return sin(arg) / cos(arg);
        }

        public static Fraction sqrt(Fraction arg)
        {

            double x = arg.Magnitude;

            if (x < 0)
            {
                throw new InvalidOperationException("negative root");
            }

            // scale a into [1, 4), using sqrt(4m) = 2sqrt(m)
            double scale = 1;
            while (x >= 4)
            { 
                x /= 4;
                scale *= 2;
            }

            while (x < 1)
            {
                x *= 4;
                scale /= 2;
            }

            // apply newton raphson in smaller range
            double g = (x + 1) / 2;
            for (int i = 0; i < 6; i++)
            {
                g = (g + x / g) / 2;
            }

            return MathTools.convertDoubleToFrac(g * scale);
        }

        public static Fraction ln(Fraction arg)
        {
            double x = arg.Magnitude;

            if (x <= 0)
            {
                throw new InvalidOperationException("nonpositive logarithm");
            }

            const double Ln2 = 0.6931471805599453;
            const double Sqrt2 = 1.4142135623730951;

            // reduce x to m in [1/√2, √2]
            int k = 0;
            while (x > Sqrt2) { x /= 2; k++; }
            while (x < Sqrt2 / 2) { x *= 2; k--; }

            // sum the iterative series
            double y = (x - 1) / (x + 1);
            double power = y, sum = y;
            for (int n = 3; n <= 25; n += 2)
            {
                power *= y * y;
                sum += power / n;
            }

            return MathTools.convertDoubleToFrac(2 * sum + k * Ln2);
        }

        public static Fraction log10(Fraction arg)
        {
            Fraction ln10 = ln(new Fraction(10, 1));

            return ln(arg) / ln10;
        }

    }
}
