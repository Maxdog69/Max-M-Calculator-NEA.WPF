using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Documents;

namespace Calculator.WPF.Models.Evaluation
{
    public static class FunctionLookup
    {

        public static List<string> Names => _Functions.Keys.ToList();

        private static readonly Dictionary<string, Func<double, double>> _Functions = new Dictionary<string, Func<double, double>>

        {
            //trig
            {"SIN", FunctionList.sin},
            {"COS", FunctionList.cos},
            {"TAN", FunctionList.tan},
            {"ARCSIN", FunctionList.arcsin }, 
            {"ARCCOS", FunctionList.arccos },
            {"ARCTAN", FunctionList.arctan }, 

            //hyperbolic trig
            {"SINH", FunctionList.sinh }, 
            {"COSH", FunctionList.cosh }, 
            {"TANH", FunctionList.tanh }, 
            {"ARCSINH", FunctionList.arcsinh},
            {"ARCCOSH", FunctionList.arccosh }, 
            {"ARCTANH", FunctionList.arctanh }, 

            //chem
            {"PH", FunctionList.ph },
            {"KELVIN", FunctionList.kelvin}, 
            {"CELSIUS", FunctionList.celsius }, 

            //extra Numeric
            {"ABS", FunctionList.abs }, 
            {"FIB", FunctionList.fib },
            {"FLOOR", FunctionList.floor},
            {"CEIL", FunctionList.ceil },
            {"PIX", FunctionList.pix },
            {"ISPRIME", FunctionList.isprime },

            //stats
            {"FACT", FunctionList.fact },

            // other essential
            {"SQRT", FunctionList.sqrt },
            {"LN", FunctionList.ln },
            {"LOG", FunctionList.log10 },



        };

        public static Func<double, double> FetchFunction(string name)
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

        public static readonly double pi = getPi(); // used verywhere lol
        public static readonly double Ln2 = getLn2(); // used for ln
        //const double Sqrt2 = 1.4142135623730951;
        public static readonly double Sqrt2 = sqrt(2); // used for ln

        //============================================================
        //Helper stuff:
        //============================================================

        private static double getPi()
        {
            string initialAngleMode = SettingsUtilities.ReadSetting("AngleMode");
            SettingsUtilities.ChangeOneSetting("AngleMode", "rad");
            double pi = 16 * arctan(1.0 / 5.0) - 4*arctan(1.0/239.0); // using Machin's formula
            SettingsUtilities.ChangeOneSetting("AngleMode", initialAngleMode);
            return pi;
        }

        static double getLn2(int terms = 25)
        {
            const double u = 1.0 / 3.0;
            const double u2 = u * u;

            double term = u;
            double sum = 0.0;

            for (int k = 0; k < terms; k++)
            {
                sum += term / (2 * k + 1);
                term *= u2;
            }

            return 2.0 * sum;
        }


        //============================================================
        //NORMAL TRIG:
        //============================================================
        public static double sin(double arg)
        {


            bool radians = SettingsUtilities.ReadSetting("AngleMode") == "rad";
            double theta = arg;

            if (!radians)
            {
                theta = theta * (pi / 180);
            }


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

            return sum;

        }


        public static double cos(double arg) // already checks for rad/deg bc it just calls sin
        {
            bool radians = SettingsUtilities.ReadSetting("AngleMode") == "rad";
            if (radians)
            {
                return sin(pi/2 - arg);
            }
            else
            {
                return sin(90 - arg);
            }

        }
        public static double tan(double arg) // since sin and cos both work for rad/deg, so will tan
        {

            if (abs(cos(arg)) < 1e-6)
            {
                throw new InvalidOperationException("Out of domain");
            }
            else
            {
                return sin(arg) / cos(arg);
            }
        }

        public static double arcsin(double arg) 
        {

            bool radians = SettingsUtilities.ReadSetting("AngleMode") == "rad";

            if (arg < -1 || arg > 1)
                throw new InvalidOperationException("out of domain");

            if (radians)
            {
                if (arg == 1) return pi / 2;
                else if (arg == -1) return -pi / 2;
            }
            else
            {
                if (arg == 1) return 90;
                else if (arg == -1) return -90;
            }

            double result = arg;
            double term = arg;

            for (int n = 0; n < 1000; n++)
            {
                term *= arg * arg * (2.0 * n + 1) * (2.0 * n + 1) / (2.0 * (n + 1) * (2.0 * n + 3));

                result += term;

                if (MathTools.ABS(term) < 1e-16)
                    break;
            }

            if (!radians)
            {
                return result * (180 / pi);
            }
            else
            {
                return result;
            }

        }

        public static double arccos(double arg)
        {
            if (-1 > arg || arg > 1)
            {
                throw new InvalidOperationException("out of domain");
            }

            bool radians = SettingsUtilities.ReadSetting("AngleMode") == "rad";

            if (!radians)
            {
                return (90 - arcsin(arg)) ;
            }
            else
            {
                return pi / 2 - arcsin(arg);
            }
        }

        public static double arctan(double arg) // really innacurate near -1 and 1 :(
        {

            bool radians = SettingsUtilities.ReadSetting("AngleMode") == "rad";

            if (arg == 0)
            {
                return 0;
            }

            if (arg < 0)
            {
                return -arctan(-arg);
            }

            if (arg > 1 && radians)
            {
                return pi / 2 - arctan(1 / arg);
            }
            else if (arg > 1 && !radians)
            {
                return 90 - arctan(1 / arg);
            }

            double result = 0;
            double term = arg;
            double x2 = arg * arg;

            for (int n = 0; n < 1000; n++)
            {
                double addition = term / (2 * n + 1);

                if (n % 2 == 0)
                    result += addition;
                else
                    result -= addition;

                if (MathTools.ABS(addition) < 1e-16)
                    break;

                term *= x2;
            }

            if (!radians)
            {
                return result * (180 / pi);
            }
            else
            {
                return result;
            }
        }

        //============================================================
        //Hyperbolic trig
        //============================================================
        public static double sinh(double arg)
        {
            return (MathTools.exp(arg) - MathTools.exp(-arg)) / 2;

        }
        public static double cosh(double arg)
        {
            return (MathTools.exp(arg) + MathTools.exp(-arg)) / 2;
        }
        public static double tanh(double arg)
        {
            return sinh(arg) / cosh(arg);
        }
        public static double arcsinh(double arg)
        {
            return ln(arg + sqrt(MathTools.Power(arg, 2) + 1));
        }
        public static double arccosh(double arg)
        {
            if (arg < 1)
            {
                throw new InvalidOperationException("Outside of domain");
            }

            return ln(arg + sqrt(MathTools.Power(arg, 2) - 1));
        }
        public static double arctanh(double arg)
        {
            if (arg > 1 || arg < -1)
            {
                throw new InvalidOperationException("Outside of domain");
            }

            return 0.5 * ln((1 + arg) / (1 - arg));

        }

        //============================================================
        //Archie's chemistry
        //============================================================
        public static double ph(double arg) // idk about the domain of this
        {
            return -log10(arg);
        }
        public static double kelvin(double arg) // celsius to kelvin
        {
            if (arg < 273.15)
            {
                throw new InvalidOperationException("Temperature too low");
            }
            return arg + 273.15;
        }
        public static double celsius(double arg) // kelvin to celsius
        {
            if (arg < 0)
            {
                throw new InvalidOperationException("Temperature too low");
            }
            return arg - 273.15;
        }

        //============================================================
        //EXTRA NUMERIC:
        //============================================================

        public static double abs(double arg)
        {
            if (arg < 0)
            {
                return -arg;
            }
            else
            {
                return arg;
            }
        }
        public static double fib(double arg) // this uses recursion though it is objectively a terrible way of doing it but it works for coursework requirements
        {

            if (!double.IsInteger(arg) || arg <= 0 )
            {
                throw new InvalidOperationException("out of domain");
            }


            int n = (int)arg;

            if (n > 40) // domain restriction because this method sucks so much
            {
                throw new InvalidOperationException("input too large");
            }

            if (n == 1 || n == 2)
            {
                return 1;
            }
            else
            {
                return fib(n - 1) + fib(n - 2);
            }


        }
        public static double floor(double arg)
        {
            return (int)arg;
        }
        public static double ceil(double arg)
        {

            int floorArg = (int)arg;

            if (arg > floorArg)
            {
                return floorArg + 1;
            }
            else
            {
                return floorArg;
            }



        }

        public static double pix(double arg)
        {

            // need to do something about domain here because otherwise the graph crashes if you zoom out too much

            if (arg >= 350_000)
            {
                throw new InvalidOperationException("input too large pi(x) will be too slow");
            }

            if (arg <= 0)
            {
                return 0;
            }

            int max = (int)arg;

            int count = 0;

            for (int i = 1; i <= max; i++)
            {
                if (isprime(i) == 1)
                {
                    count += 1;
                }
            }

            return count;


        }
        public static double isprime(double arg) // returns 0 on ANYTHING that isnt a prime (it works for doubles)
        {
            if (!double.IsInteger(arg) || arg <= 1)
            {
                return 0;
            }

            int intArg = (int)arg;

            if (intArg == 2)
            {
                return 1;
            }

            for (int i = 2; i < sqrt(intArg)+1; i++)
            {
                if (intArg % i == 0)
                {
                    return 0;
                }
            }
            return 1;

        }

        //============================================================
        //EXTRA NUMERIC:
        //============================================================

        public static double fact(double arg)
        {


            if (double.IsInteger(arg) && arg >= 0)
            {
                int x = (int)arg;
                if (x == 1 || x == 0)
                {
                    return 1;
                }
                else if (x >= 19)
                {
                    throw new InvalidOperationException("factorial input too large");
                }
                else
                {
                    return arg * fact(arg - 1);
                }


            }
            else throw new InvalidOperationException("Out of domain");
        }


        //============================================================
        //Other essential :
        //============================================================

        public static double sqrt(double arg)
        {

            if (double.IsInfinity(arg))
            {
                throw new InvalidOperationException("Input too large");
            }

            double x = arg;

            if (x < 0)
            {
                throw new InvalidOperationException("negative root");
            }

            // scale x into [1, 4), using sqrt(4m) = 2sqrt(m)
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

            return g * scale;
        }

        public static double ln(double arg)
        {

            if (double.IsInfinity(arg))
            {
                throw new InvalidOperationException("Input too large");
            }

            double x = arg;

            if (x <= 0)
            {
                throw new InvalidOperationException("nonpositive logarithm");
            }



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

            return (2 * sum + k * Ln2);
        }

        public static double log10(double arg)
        {
            double ln10 = ln(10);

            return ln(arg) / ln10;
        }

    }
}
