using Calculator.WPF.Models.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;
using XamlMath.Utils;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Calculator.WPF.Models
{
    /*
     * Contains a series of miscellenous and potentially useful functions including:
     * 
     * Converting a double to a fraction
     * Prime factorisations of integers
     * Max(a,b) returns the max of two numbers
     * GCD(a,b) returns the gcd of two integers
     * LCM(a,b) returns lcm of two integers
     * ABS(a) returns modulus
     * 
     * 
     * 
     */


    public static class MathTools
    {

        public static Fraction convertDoubleToFrac(double d)
        {
            string digitStr = d.ToString("F15"); // avoids scientific notation for super small numbers

            if (digitStr.Length >= 10)
            {
            digitStr = digitStr.Substring(0, 10); // truncate the number so that the denominator is not too large for an integer to store
            }

            Fraction fr;

            if (digitStr.Contains("."))
            {
                int counter = 0;
                bool passedDP = false;
                foreach (char c in digitStr)
                {

                    if (passedDP)
                    {
                        counter += 1;
                    }
                    if (c == '.')
                    {
                        passedDP = true;
                    }
                }

                digitStr = digitStr.Replace(".", "");


                long numerator = Convert.ToInt64(digitStr);
                long denominator = Convert.ToInt64(MathTools.integerExponentiation(10, counter));

                fr = new Fraction(numerator, denominator);

            }

            else
            {

                fr = new Fraction((long)d, 1);
            }

            fr.simplify();

            return fr;
        }

        public static List<int[]> PrimeFactorisation(int n)
        {

            if (n == 1)
            {
                List<int[]> result = new List<int[]>();
                result.Add([1, 1]);
                //Console.WriteLine($"prime: {result[0][0]}, exponent: {result[0][1]}");
                return result;
            }


            List<int[]> factors = new List<int[]>();

            int[] currentFactorExponentPair = new int[2];
            currentFactorExponentPair = [0, 0];

            while (n % 2 == 0)
            {
                currentFactorExponentPair[0] = 2;
                currentFactorExponentPair[1] += 1;
                n /= 2;
            }

            if (currentFactorExponentPair[0] != 0)
            {
                factors.Add(currentFactorExponentPair);

            }


            int i = 3;
            while (i * i <= n)
            {
                currentFactorExponentPair = [0, 0];

                while (n % i == 0)
                {
                    currentFactorExponentPair[0] = i;
                    currentFactorExponentPair[1] += 1;

                    n /= i;
                }

                if (currentFactorExponentPair[0] != 0)
                {
                    factors.Add(currentFactorExponentPair);

                }

                i += 2;
            }

            if (n > 1)
            {
                factors.Add([n, 1]);
            }

            //foreach (int[] pair in factors)
            //{
            //    Console.WriteLine($"prime: {pair[0]}, exponent: {pair[1]}");
            //}

            return factors;

        }

        public static int MAX(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }

        public static int MIN(int a, int b)
        {
            if (a < b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }

        public static long GCD(long a, long b)
        {
            while (b != 0)
            {
                long temp = a;
                a = b;

                b = temp % b;
            }
            return a;

        }

        public static long LCM(long a, long b)
        {
            return (a * b) / GCD(a, b);
        }

        public static double ABS(double a)
        {
            if (a < 0)
            {
                return -a;
            }
            else
            {
                return a;
            }
        }

        private static double integerExponentiation(double baseNum, long exponent)
        {

            if (exponent == 0)
            {
                if (baseNum == 0)
                {
                    throw new InvalidOperationException("0^0 undefined");
                }

                return 1;
            }

            if (exponent < 0)
            {
                baseNum = 1 / baseNum;
                exponent = -exponent;
            }

            double result = 1;

            while (exponent > 0)
            {
                if (exponent % 2 == 1)
                {
                    result *= baseNum;
                }

                baseNum *= baseNum;
                exponent /= 2;
            }

            return result;

        }


        public static double exp(double x)
        {
            if (x > 250)
            {
                throw new InvalidOperationException("input too large");
            }
            else if (x < -250)
            {
                return 0;
            }
            else if (x == 0)
            {
                return 1;
            }

            int squarings = 0;

            while (ABS(x) > 0.5)
            {
                x /= 2;
                squarings += 1;
            }

            double result = 1.0;
            double term = 1.0;

            for (int n = 1; n <= 100; n++)
            {
                term *= x / n;
                result += term;

                if (ABS(term) < result * 1e-16)
                {
                    break;
                }

            }

            for (int i = 0; i < squarings; i++)
            {
                result *= result;
            }

            return result;


        }


        public static double Power(double basenum, double exponent)
        {

            if (double.IsInteger(exponent))
            {
                return integerExponentiation(basenum, (int)exponent);
            }
            else if (basenum == 0)
            {
                return 0;
            }

            return exp(exponent * FunctionList.ln(basenum));


        }



        public static Fraction FracPower(Fraction basenum, Fraction exponent) // need to get rid of this 
        {
            double b = basenum.Magnitude;
            double e = exponent.Magnitude;


            
            return convertDoubleToFrac(Power(b, e));
        }

        public static double sqrt(double n, int PRECISION_MARKER = 100_000)
        {

            double x0 = 2;

            for (int i = 0; i < PRECISION_MARKER; i++) // babilonian method to calculate square roots
            {
                x0 = 0.5 * (x0 + n / x0);
            }

            return x0;
        }

        public static double Mod(double LHS, double RHS)
        {

            if (!double.IsInteger(LHS) || !double.IsInteger(RHS))
            {
                throw new InvalidOperationException("Modular arithmetic is only defined between integers");
            }
            if (RHS <= 1)
            {
                throw new InvalidOperationException("Invalid base");
            }

            int truncatedRemainder = (int)((long)LHS % (long)RHS);

            if (truncatedRemainder < 0)
            {
                return RHS + truncatedRemainder;
            }
            else
            {
                return truncatedRemainder;
            }

        }

        public static double Combination(double n, double r)
        {

            if (!double.IsInteger(n) || !double.IsInteger(r))
            {
                throw new InvalidOperationException("Arguments must be integers");
            }

            int intN = (int)n;
            int intR = (int)r;

            intR = MIN(intR, intN - intR); // leverages symmetry of choose function to reduce total number of iterations


            if (intR < 0 || intN < 0 || intR > intN)
                throw new ArgumentException("Invalid values");

            double result = 1;

            for (int i = 1; i <= intR; i++)
            {
                result *= (double)(intN - i + 1) / i;
            }

            return result; // maybe use Math.Round(result) ?? not sure why


        }
        public static double Permutation(double n, double r)
        {
            if (!double.IsInteger(n) || !double.IsInteger(r))
            {
                throw new InvalidOperationException("Arguments must be integers");
            }

            int intN = (int)n;
            int intR = (int)r;

            if (r > n || r < 0)
            {
                throw new InvalidOperationException("n should be less than or equal to r");
            }


            double result = 1;

            for (int i = 0; i < intR; i++)
            {
                result *= intN - i;
            }

            return result;

        }


    }


}
