using Calculator.WPF.Models.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Calculator.WPF.Models.Editing
{
    public abstract class Node
    {

        public Row ParentRow { get; set; }

        public virtual IReadOnlyList<Row> Slots => Array.Empty<Row>();

        public abstract string ToLaTex(Cursor cursor);
        public string ToLaTex() => ToLaTex(null); // maybe unecessary
        public abstract void Flatten(List<RPNToken> output);

        public virtual bool isApproximate => false;

    }


    public class FractionNode : Node
    {
        private readonly Row[] _slots;

        public Row Numerator { get; } = new();
        public Row Denominator { get; } = new();

        public FractionNode()
        {
            Numerator.Owner = this;
            Denominator.Owner = this;
            _slots = new[] { Numerator, Denominator };
        }

        public override IReadOnlyList<Row> Slots => _slots;

        public override bool isApproximate =>
            Numerator.ContainsApproximate() || Denominator.ContainsApproximate();

        public override string ToLaTex(Cursor cursor) =>
            $@"\frac{{{Numerator.ToLaTex(cursor)}}}{{{Denominator.ToLaTex(cursor)}}}";

        public override void Flatten(List<RPNToken> output)
        {
            if (Numerator.Nodes.Count == 0 || Denominator.Nodes.Count == 0)
                throw new FormatException("Fraction has an empty part");

            // ( (numerator) / (denominator) ), so the whole thing acts as one number/operand
            output.Add(new LeftParenToken());
            output.Add(new LeftParenToken());
            Numerator.Flatten(output);
            output.Add(new RightParenToken());
            output.Add(new OperatorToken('/', 2));
            output.Add(new LeftParenToken());
            Denominator.Flatten(output);
            output.Add(new RightParenToken());
            output.Add(new RightParenToken());
        }
    }

    public class VariableNode : Node
    {
        private readonly string _name;
        private VariableNode(string name) => _name = name;

        public static VariableNode X() => new VariableNode("x");

        public override string ToLaTex(Cursor cursor) => $" {_name} "; // whitepsace cause latex is weird like that

        public override void Flatten(List<RPNToken> output) =>
            output.Add(new VariableToken(_name));
    }


    public class PowerNode : Node
    {
        private readonly Row[] _slots;
        public Row Exponent { get; } = new();
        public PowerNode()
        {
            Exponent.Owner = this;
            _slots = new[] { Exponent };
        }

        public override IReadOnlyList<Row> Slots => _slots;

        public override bool isApproximate => Exponent.ContainsApproximate();

        public override string ToLaTex(Cursor cursor)
        {
            return $"^{{{Exponent.ToLaTex(cursor)}}}";
        }

        public override void Flatten(List<RPNToken> output)
        {
            if (Exponent.Nodes.Count == 0)
            {
                throw new InvalidOperationException("Empty exponent");
            }

            output.Add(new OperatorToken('^', 3, false)); // exponentitaion is right assosciative
            output.Add(new LeftParenToken());
            Exponent.Flatten(output);
            output.Add(new RightParenToken());
        }


    }

    public class DigitNode : Node
    {

        public char Digit { get; }


        public DigitNode(char digit)
        {
            Digit = digit;
        }

        public override void Flatten(List<RPNToken> output)
        {
            // do nothing
        }

        public override string ToLaTex(Cursor cursor)
        {
            return Digit.ToString();
        }
    }

    public class ConstantNode : Node
    {
        private string _latex;
        private double _value;


        public bool isApproximate;

        public ConstantNode(string latex, double value, bool Approximate = true)
        {
            _latex = latex;
            _value = value;
            isApproximate = Approximate;
        }

        public static ConstantNode PI() => new(@"\pi ", FunctionList.pi);
        public static ConstantNode E() => new(" e ", MathTools.exp(1));

        public override string ToLaTex(Cursor cursor)
        {
            return _latex;
        }

        public override void Flatten(List<RPNToken> output)
        {
            output.Add(new NumberToken(_value));
        }

    }

    public class OperatorNode : Node
    {
        public char Symbol { get; } // +, -, *, /

        public OperatorNode(char symbol)
        {
            Symbol = symbol;
        }


        public override string ToLaTex(Cursor cursor)
        {
            if (Symbol == '*')
            {
                return @"\times";
            }
            else if (Symbol == '/')
            {
                return @"\div";
            }
            else if (Symbol == '%')
            {
                return @"\,\mathrm{mod}\,";
            }
            else if (Symbol == 'C' || Symbol == 'P')
            {
                return @"\,\mathrm{" + Symbol + @"}\,";
            }
            else
            {
                return Symbol.ToString();
            }
        }

        public override void Flatten(List<RPNToken> output)
        {
            if (Symbol == '+' || Symbol == '-')
            {
                output.Add(new OperatorToken(Symbol, 0));
            }
            else if (Symbol == '*' || Symbol == '/' || Symbol == '%')
            {
                output.Add(new OperatorToken(Symbol, 1));
            }
            else if (Symbol == 'C' || Symbol == 'P')
            {
                output.Add(new OperatorToken(Symbol, 2));
            }

        }

    }

    public class ParenNode : Node
    {
        public char Symbol { get; }


        public ParenNode(char symbol)
        {
            Symbol = symbol;
        }

        public override string ToLaTex(Cursor cursor)
        {
            return Symbol.ToString();
        }

        public override void Flatten(List<RPNToken> output)
        {
            if (Symbol == '(')
            {
                output.Add(new LeftParenToken());
            }
            else
            {
                output.Add(new RightParenToken());
            }
        }

    }

    public class FunctionNode : Node
    {
        private readonly string _identifier;                 // the id for FunctionLookup 
        private readonly Func<string, string> _wrap;        
        private readonly Row[] _slots;

        public Row Argument { get; } = new();

        private FunctionNode(string identifier, Func<string, string> wrap)
        {
            _identifier = identifier;
            _wrap = wrap;
            Argument.Owner = this;
            _slots = new[] { Argument };
        }

        private static FunctionNode Named(string id, string latexName)
        {
            return new(id, inner => $@"{latexName}\left({inner}\right)");
        }


        public static FunctionNode FromName(string id)
        {

            if (id == "SQRT") { return new("SQRT", inner => $@"\sqrt{{{inner}}}"); }

            else if (id == "ABS") { return new("ABS", inner => $@"||{inner}||\,"); }

            else if (id == "FIB") { return Named("FIB", @"\mathrm{Fib}\, "); }

            else if (id == "FLOOR") { return new("FLOOR", inner => $@"\lfloor {inner}\rfloor"); }

            else if (id == "CEIL") { return new("CEIL", inner => $@"\lceil {inner}\rceil"); }

            else if (id == "FACT") { return new("FACT", inner => $@"({inner})!\, "); }

            else if (id == "PIX") { return Named("PIX", @"\pi^{*} "); }
            else if (id == "PH") { return Named("PH", @"\mathrm{pH}\, "); }

            else if (id=="LOG") { return Named("LOG", @"\mathrm{log_{10}}\, "); }



            else if (id.Length >= 3 && id.Substring(0,3) == "ARC") { return Named(id,$@"\mathrm{{{id.ToLower().Substring(3)}}}^{{-1}}\, " ); } // prefer to use ^-1 rather than arc in favour of compactness



            else if (FunctionLookup.Names.Contains(id))
            {
                return Named(id, @"\mathrm{" + id.ToLower() + @"}\, ");
            }

            else { throw new InvalidOperationException("Unknown function"); }
        }


        public override IReadOnlyList<Row> Slots => _slots;

        public override bool isApproximate => true; 

        public override string ToLaTex(Cursor cursor) => _wrap(Argument.ToLaTex(cursor));

        public override void Flatten(List<RPNToken> output)
        {
            if (Argument.Nodes.Count == 0)
                throw new FormatException("Function has no argument");

            output.Add(new FuncToken(_identifier));
            output.Add(new LeftParenToken());
            Argument.Flatten(output);
            output.Add(new RightParenToken());
        }
    }


}
