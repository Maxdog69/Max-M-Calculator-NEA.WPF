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
    /// Interaction logic for GraphRangeScreen.xaml
    /// </summary>
    public partial class GraphRangeScreen : Window
    {

        private const double ZoomFactor = 2;

        public double XMin { get; private set; }
        public double XMax { get; private set; }
        public double YMin { get; private set; }
        public double YMax { get; private set; }

        public GraphRangeScreen(double xMin, double xMax, double yMin, double yMax)
        {
            InitializeComponent();
            XMinInputField.Text = xMin.ToString();
            XMaxInputField.Text = xMax.ToString();
            YMinInputField.Text = yMin.ToString();
            YMaxInputField.Text = yMax.ToString();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(XMinInputField.Text, out double xMin) ||
                !double.TryParse(XMaxInputField.Text, out double xMax) ||
                !double.TryParse(YMinInputField.Text, out double yMin) ||
                !double.TryParse(YMaxInputField.Text, out double yMax))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }
            if (xMin >= xMax || yMin >= yMax)
            {
                MessageBox.Show("Min must be less than max.");
                return;
            }

            XMin = xMin; XMax = xMax; YMin = yMin; YMax = yMax;
            DialogResult = true;   // closes the dialog
        }

        private void TrigPresetButton_Click(object sender, RoutedEventArgs e) // HARDCODED VALUES
        {
            bool radians = SettingsUtilities.ReadSetting("AngleMode") == "rad";
            if (radians)
            {
                XMinInputField.Text = "-7.8539816";
                XMaxInputField.Text = "7.8539816";
                YMinInputField.Text = "-1.5";
                YMaxInputField.Text = "1.5";
            }
            else
            {
                XMinInputField.Text = "-580";
                XMaxInputField.Text = "580";
                YMinInputField.Text = "-1.5";
                YMaxInputField.Text = "1.5";
            }
        }

        private void StandardPresetButton_Click(object sender, RoutedEventArgs e)
        {
            XMinInputField.Text = "-10";
            XMaxInputField.Text = "10";
            YMinInputField.Text = "-10";
            YMaxInputField.Text = "10";
        }

        private void ZoomOutButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                XMinInputField.Text = Convert.ToString(ZoomFactor * Convert.ToDouble(XMinInputField.Text));
                XMaxInputField.Text = Convert.ToString(ZoomFactor * Convert.ToDouble(XMaxInputField.Text));
                YMinInputField.Text = Convert.ToString(ZoomFactor * Convert.ToDouble(YMinInputField.Text));
                YMaxInputField.Text = Convert.ToString(ZoomFactor * Convert.ToDouble(YMaxInputField.Text));
            }
            catch
            {
                MessageBox.Show("Current dimensions invalid");
            }

        }

        private void ZoomInButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                XMinInputField.Text = Convert.ToString( (1/ZoomFactor) * Convert.ToDouble(XMinInputField.Text));
                XMaxInputField.Text = Convert.ToString( (1 / ZoomFactor) * Convert.ToDouble(XMaxInputField.Text));
                YMinInputField.Text = Convert.ToString( (1 / ZoomFactor) * Convert.ToDouble(YMinInputField.Text));
                YMaxInputField.Text = Convert.ToString( (1 / ZoomFactor) * Convert.ToDouble(YMaxInputField.Text));
            }
            catch
            {
                MessageBox.Show("Current dimensions invalid");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
