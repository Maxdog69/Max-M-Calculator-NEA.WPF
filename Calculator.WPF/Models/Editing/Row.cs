using Calculator.WPF.Models.Evaluation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Packaging;
using System.Text;

namespace Calculator.WPF.Models.Editing
{
    public class Row
    {
        public List<Node> Nodes { get; } = new();

        public Node Owner { get; set; }

        private const string CursorMarker = @"\vert";
        private const string EmptySlot = @"\square";
        public bool ContainsApproximate() => Nodes.Any(n => n.isApproximate);

        public void Insert(int index, Node node)
        {
            node.ParentRow = this;
            Nodes.Insert(index, node);
        }


        public string ToLaTex(Cursor cursor)
        {

            bool cursorHere = cursor != null && cursor.Row == this;

            if (Nodes.Count == 0 && Owner != null && !cursorHere)
            {
                return EmptySlot;
            }

            string latex = "";

            for (int i = 0; i <= Nodes.Count; i++)
            {
                if (cursorHere && cursor.Index == i)
                {
                    latex += CursorMarker;
                }
                if (i < Nodes.Count)
                {
                    if (Nodes[i] is PowerNode && (i == 0 || Nodes[i-1] is PowerNode))
                    {
                        latex += "{}";
                    }


                    latex += Nodes[i].ToLaTex(cursor);
                }
            }

            return latex;
        }

        public void Flatten(List<RPNToken> output)
        {
            string digits = "";
            Node previous = null;
            int BracketDepth = 0;

            foreach (Node n in Nodes)
            {
                if (n is PowerNode && previous is PowerNode)
                {
                    throw new InvalidOperationException("Cannot raise a power to another power, use brackets");
                }

                if (n is ParenNode p)
                {
                    if (p.Symbol == '(')
                    {
                        BracketDepth++;
                    }
                    else
                    {
                        BracketDepth--;
                    }

                    if (BracketDepth < 0)
                    {
                        throw new InvalidOperationException("Brackets do not match");                    }

                }

                if (n is DigitNode d)
                {
                    digits += d.Digit;
                }
                else
                {
                    FlushDigits(ref digits, output);
                    n.Flatten(output);
                }
            }

            FlushDigits(ref digits, output);

            if (BracketDepth > 0)
            {
                throw new InvalidOperationException("Brackets do not match");
            }

        }

        private static void FlushDigits(ref string digits, List<RPNToken> output)
        {
            if (digits.Length == 0)
            {
                return;
            }

            string varText = digits;
            digits = "";

            if (double.TryParse(varText, out double value))
            {
                output.Add(new NumberToken(value));
            }
            else
            {
                throw new InvalidOperationException("Invalid number in input");
            }
        }

    }
}
