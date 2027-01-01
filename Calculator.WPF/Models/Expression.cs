using Calculator.WPF.Models.Editing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Runtime.CompilerServices;
using Calculator.WPF.Models.Evaluation;
using System.Windows;

namespace Calculator.WPF.Models
{
    public class Expression : INotifyPropertyChanged
    {
        public Row Root { get; } = new();
        public Cursor Cursor { get; }

        public Expression()
        {
            Cursor = new Cursor(Root);
        }

        private bool CanTakeExponent()
        {
            Node before = Cursor.NodeBefore;
            Node after = Cursor.NodeAfter;

            if (before == null) return false;
            if (before is OperatorNode) return false;
            if (before is ParenNode p && p.Symbol == '(') return false;
            if (before is PowerNode) return false;
            if (after is PowerNode) return false;

            return true;
        }


        // true while this is the expression being typed, false once it is in history
        private bool _isEditing = true;
        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged(nameof(LaTeX));
            }
        }

        public string LaTeX => Root.ToLaTex(IsEditing ? Cursor : null);


        private bool _hasError;
        private bool _hasResult;
        private string _errorMessage;
        private bool _showDecimal;

        private bool _isApproximate;

        public string ResultLaTeX
        {
            get
            {
                if (IsEditing)
                {
                    return "";
                }

                return Format(ResultValue, _showDecimal);

            }
        }

        static string Format(double v, bool forceDecimal) // needs a desperate refactor
        {
            if (!forceDecimal)
            {
                double a = Math.Abs(v), x = a;
                long h0 = 0, h = 1, k0 = 1, k = 0;
                for (int i = 0; i < 40; i++)   // continued fractions
                {
                    double t = Math.Floor(x);
                    if (t > 1e12) break;
                    (h0, h) = (h, (long)t * h + h0);
                    (k0, k) = (k, (long)t * k + k0);
                    if (k > 10000) break;
                    if (Math.Abs(a - (double)h / k) <= 1e-12 * a)
                    {
                        string sign = v < 0 ? "-" : "";
                        return k == 1 ? $"{sign}{h}" : $@"{sign}\frac{{{h}}}{{{k}}}";
                    }
                    x = 1 / (x - t);
                }
            }
            string s = v.ToString("G12");
            int e = s.IndexOf('E');
            return e < 0 ? s : $@"{s[..e]}\times 10^{{{int.Parse(s[(e + 1)..])}}}";
        }

        public double ResultValue { get; private set; }

        public void Insert(Node node)
        {
            Cursor.Insert(node); Refresh();
        }

        public void Backspace()
        {
            Cursor.Backspace(); Refresh();
        }

        public void MoveLeft()
        {
            Cursor.MoveLeft();
            Refresh(); 
        }

        public void MoveRight()
        {
            Cursor.MoveRight(); 
            Refresh(); 
        }

        public void MoveHome()
        {
            Cursor.MoveHome();
            Refresh();
        }

        public void MoveEnd()
        {
            Cursor.MoveEnd();
            Refresh();
        }

        public void InsertPower()
        {
            if (!CanTakeExponent())
            {
                return; // do nothing if the current node is not able to be a base
            }
            Cursor.Insert(new PowerNode());
            Refresh();
        }

        public void InsertFraction()
        {
            var taken = new List<Node>();
            Row row = Cursor.Row;
            int start = Cursor.Index;

            while (start > 0 && row.Nodes[start - 1] is DigitNode)
                start--;

            if (start < Cursor.Index)
            {
                for (int i = start; i < Cursor.Index; i++)
                    taken.Add(row.Nodes[i]);
            }
            else if (start > 0 && (row.Nodes[start - 1] is ConstantNode || row.Nodes[start-1] is VariableNode))
            {
                taken.Add(row.Nodes[start - 1]);                 // a single constant
            }

            // take out of the row
            for (int i = 0; i < taken.Count; i++)
                Cursor.Backspace();

            Cursor.Insert(new FractionNode());               

            foreach (var node in taken)
                Cursor.Insert(node);                         

            if (taken.Count > 0)
                Cursor.MoveRight();                             

            Refresh();
        }

        public void InsertSquare()
        {
            if (!CanTakeExponent())
            {
                return; // do nothing if the current node is not able to be a base
            }
            Cursor.Insert(new PowerNode());
            Cursor.Insert(new DigitNode('2'));
            Cursor.MoveRight();
            Refresh();
        }


        // ---- evaluating ----
        public bool Compute()
        {
            if (Root.Nodes.Count == 0) return false;      // nothing to calculate

            try
            {
                var infix = new List<RPNToken>();        
                Root.Flatten(infix);

                if (infix.OfType<VariableToken>().Any())
                    throw new FormatException("Variable has no value; seek fix later");

                infix = InfixPreprocessor.Prepare(infix);
                var postfix = RPNProcessing.Gen_RPN(infix);   
                ResultValue = RPNProcessing.ComputeRPN(postfix);

                if (double.IsInfinity(ResultValue))
                {
                    throw new InvalidOperationException("Result too large");
                }


                _hasResult = true;
                _hasError = false;
                _isApproximate = Root.ContainsApproximate();
                _showDecimal = _isApproximate;
                OnPropertyChanged(nameof(ResultLaTeX));
                return true;

            }
            catch (Exception error)
            {

                _hasResult = false;
                _hasError = true; // i think alot of this error stuff is a waste of time now since i've opted for messagebox rather than showing error in the result area
                _errorMessage = error.Message;

                MessageBox.Show(error.Message, "Math Error");

                //OnPropertyChanged(nameof(ResultLaTeX)); // this line shows error message i think


                return false;
            }
        }

        public double ComputeFor(double x) // used in graphing
        {
            try
            {
                var infix = new List<RPNToken>();
                Root.Flatten(infix);                          // fresh tokens each call
                infix = InfixPreprocessor.Prepare(infix);

                Fraction xValue = MathTools.convertDoubleToFrac(x);
                foreach (var token in infix)
                    if (token is VariableToken v)
                        v.Value = x;                     // only the throwaway tokens change

                var postfix = RPNProcessing.Gen_RPN(infix);
                return RPNProcessing.ComputeRPN(postfix);
            }
            catch (Exception)
            {
                return double.NaN;                            // "no point here"
            }
        }


        public void Clear()
        {
            Cursor.MoveHome();
            Root.Nodes.Clear();
            Refresh();
        }

        public void ToggleResultFormat() // SD NO LONGER WORKS WITH HISTORY
        {
            if (!_hasResult || _isApproximate) return; // nothing to change into decimal
            _showDecimal = !_showDecimal;

            OnPropertyChanged(nameof(ResultLaTeX));
        }

        private void Refresh()
        {
            _hasResult = false;
            _hasError = false;
            OnPropertyChanged(nameof(LaTeX));
            OnPropertyChanged(nameof(ResultLaTeX));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
