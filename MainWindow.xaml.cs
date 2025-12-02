using Microsoft.Win32;
using System;
using System.Windows;

namespace WpfRegApp
{
    public partial class MainWindow : Window
    {
        private string originalMenuDelay;
        private string originalMenuColor;

        public MainWindow()
        {
            InitializeComponent();

            originalMenuDelay = ReadReg(@"HKEY_CURRENT_USER\Control Panel\Desktop", "MenuShowDelay", "400");
            originalMenuColor = ReadReg(@"HKEY_CURRENT_USER\Control Panel\Colors", "Menu", "240 240 240");

            DelayBox.Text = originalMenuDelay;
            ColorBox.Text = originalMenuColor;

            StatusText.Text = "Original Windows values loaded.";
        }

        private string ReadReg(string path, string key, string def)
        {
            object value = Registry.GetValue(path, key, null);
            return value?.ToString() ?? def;
        }

        private void WriteReg(string path, string key, string value)
        {
            Registry.SetValue(path, key, value, RegistryValueKind.String);
        }

        private void ApplyChanges_Click(object sender, RoutedEventArgs e)
        {
            string newDelay = DelayBox.Text.Trim();
            string newColor = ColorBox.Text.Trim();

            WriteReg(@"HKEY_CURRENT_USER\Control Panel\Desktop", "MenuShowDelay", newDelay);
            WriteReg(@"HKEY_CURRENT_USER\Control Panel\Colors", "Menu", newColor);

            StatusText.Text = "Changes applied. They will revert on app exit.";
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);

            WriteReg(@"HKEY_CURRENT_USER\Control Panel\Desktop", "MenuShowDelay", originalMenuDelay);
            WriteReg(@"HKEY_CURRENT_USER\Control Panel\Colors", "Menu", originalMenuColor);
        }
    }
}
