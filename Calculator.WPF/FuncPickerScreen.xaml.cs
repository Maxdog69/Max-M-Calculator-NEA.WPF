using Calculator.WPF.Models.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Calculator.WPF
{
    /// <summary>
    /// Interaction logic for FuncPickerScreen.xaml
    /// </summary>
    public partial class FunctionPickerScreen : Window
    {
        public string SelectedFunction { get; private set; }

        public FunctionPickerScreen()
        {
            InitializeComponent();

            foreach (string name in FunctionLookup.Names)
            {
                Button button = new Button();
                button.Content = name;
                button.Tag = name;
                button.Width = 70;
                button.Height = 35;
                button.Margin = new Thickness(5);
                button.Click += Function_Click;
                functionPanel.Children.Add(button);
            }
        }

        private void Function_Click(object sender, RoutedEventArgs e)
        {
            SelectedFunction = (string)((Button)sender).Tag;
            DialogResult = true;   // this also closes the window, same as VarStoreScreen
        }
    }
}
