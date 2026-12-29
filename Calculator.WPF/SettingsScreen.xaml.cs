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
    /// Interaction logic for SettingsScreen.xaml
    /// </summary>
    public partial class SettingsScreen : Window
    {
        private readonly Brush SelectedColour = Brushes.Green;
        private readonly Brush UnSelectedColour = Brushes.LightSlateGray;

        private string AngleMode;
        private string RoundingMode;
        private string ShowGridlines;
        private string ConstantPrecision;
        private string SaveBetweenSessions;

        public SettingsScreen()
        {

            InitializeComponent();


            AngleMode = SettingsUtilities.ReadSetting("AngleMode");
            RoundingMode = SettingsUtilities.ReadSetting("RoundingMode");
            ShowGridlines = SettingsUtilities.ReadSetting("ShowGridlines");
            ConstantPrecision = SettingsUtilities.ReadSetting("ConstantPrecision");
            SaveBetweenSessions = SettingsUtilities.ReadSetting("SaveBetweenSessions");

            UpdateButtons();

        }

        private void UpdateButtons()
        {
            if (AngleMode == "deg") { DegreeButton.Background = SelectedColour; RadiansButton.Background = UnSelectedColour; }
            else if (AngleMode == "rad") { DegreeButton.Background = UnSelectedColour; RadiansButton.Background = SelectedColour; }

            if (RoundingMode == "halfup") { HalfUpButton.Background = SelectedColour; HalfEvenButton.Background = UnSelectedColour; HalfDownButton.Background = UnSelectedColour; }
            else if (RoundingMode == "halfeven") { HalfUpButton.Background = UnSelectedColour; HalfEvenButton.Background = SelectedColour; HalfDownButton.Background = UnSelectedColour; }
            else if (RoundingMode == "halfdown") { HalfUpButton.Background = UnSelectedColour; HalfEvenButton.Background = UnSelectedColour; HalfDownButton.Background = SelectedColour; }

            if (ShowGridlines == "yes") { GridlinesYesButton.Background = SelectedColour; GridlinesNoButton.Background = UnSelectedColour; }
            else if (ShowGridlines == "no") { GridlinesYesButton.Background = UnSelectedColour; GridlinesNoButton.Background = SelectedColour; }

            if (ConstantPrecision == "low") { LowPrecisionButton.Background = SelectedColour; DefaultPrecisionButton.Background = UnSelectedColour; HighPrecisionButton.Background = UnSelectedColour; }
            else if (ConstantPrecision == "default") { LowPrecisionButton.Background = UnSelectedColour; DefaultPrecisionButton.Background = SelectedColour; HighPrecisionButton.Background = UnSelectedColour; }
            else if (ConstantPrecision == "high") { LowPrecisionButton.Background = UnSelectedColour; DefaultPrecisionButton.Background = UnSelectedColour; HighPrecisionButton.Background = SelectedColour; }

            if (SaveBetweenSessions == "yes") { SaveYesButton.Background = SelectedColour; SaveNoButton.Background = UnSelectedColour; }
            else if (SaveBetweenSessions == "no") { SaveYesButton.Background = UnSelectedColour; SaveNoButton.Background = SelectedColour; }
        }

        private void AngleModeChanged(object sender, RoutedEventArgs e)
        {
            AngleMode = (string)((Button)sender).Tag;
            UpdateButtons();
        }

        private void RoundingModeChanged(object sender, RoutedEventArgs e)
        {
            RoundingMode = (string)((Button)sender).Tag;
            UpdateButtons();
        }

        private void ShowGridlinesChanged(object sender, RoutedEventArgs e)
        {
            ShowGridlines = (string)((Button)sender).Tag;
            UpdateButtons();
        }

        private void ConstantPrecisionChanged(object sender, RoutedEventArgs e)
        {
            ConstantPrecision = (string)((Button)sender).Tag;
            UpdateButtons();
        }
        private void SaveBetweenSessionsChanged(object sender, RoutedEventArgs e)
        {
            SaveBetweenSessions = (string)((Button)sender).Tag;
            UpdateButtons();
        }

        private void ExitConditionButtonClicked(object sender, RoutedEventArgs e)
        {
            string choice = (string)((Button)sender).Tag;
            if (choice == "ok")
            {
                SettingsUtilities.ChangeSettings([AngleMode, RoundingMode, ShowGridlines, ConstantPrecision, SaveBetweenSessions]);
            }
            Close();

        }

        private void ResetToDefaultsClicked(object sender, RoutedEventArgs e)
        {
            AngleMode = "rad";
            RoundingMode = "halfup";
            ShowGridlines = "yes";
            ConstantPrecision = "default";
            SaveBetweenSessions = "yes";
            UpdateButtons();

        }
    }
}
