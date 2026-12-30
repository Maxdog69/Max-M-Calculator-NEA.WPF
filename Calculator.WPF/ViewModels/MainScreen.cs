using Calculator.WPF.Models;
using Calculator.WPF.Models.Editing;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace Calculator.WPF.ViewModels
{
    public class MainScreenViewModel : INotifyPropertyChanged
    {
        private const int MaxExpressionHistory = 2;
        public ObservableCollection<Expression> ExpressionHistory { get; } = new(); // would like to make this a queue ?

        private double RecentAnswer;
        private bool HasRecentAnswer = false;

        public MyPriorityQueue<List<string>> SavedExpressions = new(10);

        private double StoredVar;
        private bool HasStoredVar = false;


        private Expression _currentExpression = new(); 
        public Expression CurrentExpression
        {
            get => _currentExpression;
            set
            {
                _currentExpression = value;
                OnPropertyChanged();
            }
        }

        public ICommand KeyCommand { get; }


        public MainScreenViewModel()
        {
            KeyCommand = new RelayCommand(p => OnKey((string)p));
        }


        public bool AlphaPressed = false;

        private void OnKey(string key)
        {
            if (key == "=") { PressEquals(); } // NOT DONE HISTORY YET WILL SWAP BACK IN
            else if (key == "DEL") { CurrentExpression.Backspace(); }
            else if (key == "LEFT") { CurrentExpression.MoveLeft(); }
            else if (key == "RIGHT") { CurrentExpression.MoveRight(); }
            else if (key == "AC") { CurrentExpression = new Expression(); }
            else if (key == "(") { CurrentExpression.Insert(new ParenNode('(')); }
            else if (key == ")") { CurrentExpression.Insert(new ParenNode(')')); }
            else if (key == "PI") { CurrentExpression.Insert(ConstantNode.PI()); }
            else if (key == "E") { CurrentExpression.Insert(ConstantNode.E()); }
            else if (key == "SD") { ToggleLatestResult(); }
            else if (key == "SIN") { CurrentExpression.Insert(FunctionNode.FromName(key)); }
            else if (key == "COS") { CurrentExpression.Insert(FunctionNode.FromName(key)); }
            else if (key == "TAN") { CurrentExpression.Insert(FunctionNode.FromName(key)); }
            else if (key == "LN") { CurrentExpression.Insert(FunctionNode.FromName(key)); }
            else if (key == "LOG") { CurrentExpression.Insert(FunctionNode.FromName(key)); }
            else if (key == "SQRT") { CurrentExpression.Insert(FunctionNode.FromName(key)); }
            else if (key == "EXP") { CurrentExpression.InsertPower(); }
            else if (key == "SQR") { CurrentExpression.InsertSquare(); }
            else if (key == "FRAC") { CurrentExpression.InsertFraction(); }
            else if (key == "GOEND") { CurrentExpression.MoveEnd(); }
            else if (key == "GOHOME") { CurrentExpression.MoveHome(); }

            else if (key == "NCR") { CurrentExpression.Insert(new OperatorNode('C')); }
            else if (key == "NPR") { CurrentExpression.Insert(new OperatorNode('P')); }

            else if (key == "STORE")
            {
                var VarInput = new VarStoreScreen(StoredVar, HasStoredVar);
                if (VarInput.ShowDialog() == true)
                {
                    StoredVar = VarInput.varValue;
                    HasStoredVar = true;
                }
            }
            

            // THE HISTORY IS EXPERIMENTAL AND IM NOT SURE I NEED IT.
            //else if (key == "HISTORY")
            //{
            //    var historyScreen = new ExpressionHistoryScreen(SavedExpressions);
            //    historyScreen.Show();
            //}

            else if (key == "ANS") 
            {
                if (HasRecentAnswer)
                {
                    CurrentExpression.Insert(new ConstantNode(@" \mathrm{ANS}\,  ", RecentAnswer));
                }
                else
                {
                    return; // want to avoid the final else (dont want to input "A")
                }
            }

            else if (key == "VAR") 
            {
                if (HasStoredVar)
                {
                    CurrentExpression.Insert(new ConstantNode(@" x  ", StoredVar));
                }
                else
                {
                    return; // want to avoid the final else (dont want to input "V")
                }
            }

            else if (key == "FUNC")
            {
                var FunctionPicker = new FunctionPickerScreen();
                if (FunctionPicker.ShowDialog() == true)
                {
                    if (FunctionPicker.SelectedFunction == "CHOOSE")
                    {
                        CurrentExpression.Insert(new OperatorNode('C'));
                    }
                    else if (FunctionPicker.SelectedFunction == "PERMUTE")
                    {
                        CurrentExpression.Insert(new OperatorNode('P'));
                    }
                    else
                    {
                        CurrentExpression.Insert(FunctionNode.FromName(FunctionPicker.SelectedFunction));
                    }

                }
            }


            else if (new[] { "+", "-", "*", "/", "%" }.Contains(key))
            {
                CurrentExpression.Insert(new OperatorNode(key[0]));
            }

            else // key must be a digit/decimal point atp
            {
                CurrentExpression.Insert(new DigitNode(key[0]));
            }
        }

        private void PressEquals()
        {
            if (!CurrentExpression.Compute()) return; // don't add a failed expression to expression history

            RecentAnswer = CurrentExpression.ResultFrac.Magnitude;
            HasRecentAnswer = true;

            CurrentExpression.IsEditing = false;
            ExpressionHistory.Add(CurrentExpression);

            SavedExpressions.Add([CurrentExpression.LaTeX, CurrentExpression.ResultLaTeX]); // current

            while (ExpressionHistory.Count > MaxExpressionHistory)
            {
                ExpressionHistory.RemoveAt(0);
            }

            CurrentExpression = new Expression();

        }
        
        private void ToggleLatestResult()
        {
            if (ExpressionHistory.Count == 0) return;
            ExpressionHistory[ExpressionHistory.Count - 1].ToggleResultFormat();
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
