using Calculator.WPF.Models;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfMath.Controls;

namespace Calculator.WPF
{
    /// <summary>
    /// Interaction logic for ExpressionHistoryScreen.xaml
    /// </summary>
    public partial class ExpressionHistoryScreen : Window
    {

        private List<FormulaControl> Expressions;
        private List<FormulaControl> Results;

        private MyPriorityQueue<List<string>> ExpressionAnswerPairs;

        private List<Button> PinButtons; 

        public ExpressionHistoryScreen(MyPriorityQueue<List<string>> expressionHistory)
        {
            InitializeComponent();

            Expressions = [Expression1, Expression2, Expression3, Expression4, Expression5, Expression6, Expression7, Expression8, Expression9, Expression10];
            Results = [Answer1, Answer2, Answer3, Answer4, Answer5, Answer6, Answer7, Answer8, Answer9, Answer10];
            PinButtons = [Pin1, Pin2, Pin3, Pin4, Pin5, Pin6, Pin7, Pin8, Pin9, Pin10];
            ExpressionAnswerPairs = expressionHistory;
            UpdateHistoryTable();

        }

        private void UpdateHistoryTable()
        {
            // Clear existing entries
            for (int i = 0; i < 10; i++)
            {
                Expressions[i].Formula = "";
                Results[i].Formula = "";
                PinButtons[i].Content = "Pin";
            }

            // Populate from newest to oldest
            for (int i = 0; i < ExpressionAnswerPairs.Count; i++)
            {
                int index = ExpressionAnswerPairs.Count - 1 - i;

                Expressions[index].Formula = ExpressionAnswerPairs[i][0];
                Results[index].Formula = ExpressionAnswerPairs[i][1];

                if (ExpressionAnswerPairs.IsPinned(i))
                {
                    PinButtons[index].Content = "Unpin";
                }
                else
                {
                    PinButtons[index].Content = "Pin";
                }

            }
        }

        private void PinButton_Click(object sender, RoutedEventArgs e)
        {

            Button button = (Button)sender;

            int displayIndex = Convert.ToInt16(button.Tag);
            int queueIndex = ExpressionAnswerPairs.Count - 1 - displayIndex;

            if (ExpressionAnswerPairs.IsPinned(queueIndex))
            {
                ExpressionAnswerPairs.UnpinAt(queueIndex);
            }
            else
            {
                ExpressionAnswerPairs.PinAt(queueIndex);
            }

            UpdateHistoryTable();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {

            Button button = (Button)sender;

            int displayIndex = Convert.ToInt16(button.Tag);
            int queueIndex = ExpressionAnswerPairs.Count - 1 - displayIndex;

            try
            {
                ExpressionAnswerPairs.RemoveAt(queueIndex);
            }
            catch
            {
            }
            UpdateHistoryTable();
        }


    }
}
