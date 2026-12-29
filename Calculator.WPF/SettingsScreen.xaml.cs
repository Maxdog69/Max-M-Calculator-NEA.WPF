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
            Highlight(AngleMode, DegreeButton, RadiansButton);
            Highlight(RoundingMode, HalfDownButton, HalfEvenButton, HalfUpButton);
            Highlight(ShowGridlines, GridlinesYesButton, GridlinesNoButton);
            Highlight(ConstantPrecision, LowPrecisionButton, DefaultPrecisionButton, HighPrecisionButton);
            Highlight(SaveBetweenSessions, SaveYesButton, SaveNoButton);
        }

        // params lets you pass in any number of buttons
        private void Highlight(string value, params Button[] buttons)
        {
            foreach (Button button in buttons)
            {
                if ((string)button.Tag == value)
                {
                    button.Background = SelectedColour;
                }
                else
                {
                    button.Background = UnSelectedColour;
                }



            }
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
        private void OkClicked(object sender, RoutedEventArgs e)
        {
            SettingsUtilities.ChangeSettings([AngleMode, RoundingMode, ShowGridlines, ConstantPrecision, SaveBetweenSessions]);
            Close();
        }

        private void CancelClicked(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ResetToDefaultsClicked(object sender, RoutedEventArgs e)
        {
            AngleMode = SettingsUtilities.DefaultAngleMode;
            RoundingMode = SettingsUtilities.DefaultRoundingMode;
            ShowGridlines = SettingsUtilities.DefaultShowGridlines;
            ConstantPrecision = SettingsUtilities.DefaultConstantPrecision;
            SaveBetweenSessions = "yes";
            UpdateButtons();

        }
    }
}
