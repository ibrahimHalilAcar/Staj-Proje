using System.Windows;

namespace RenkSecici
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            // Ayarları yükle
            AlwaysOnTopCheckBox.IsChecked = Properties.Settings.Default.AlwaysOnTop;
            StartMinimizedCheckBox.IsChecked = Properties.Settings.Default.StartMinimized;
            ShowPreviewCheckBox.IsChecked = Properties.Settings.Default.ShowPreview;
            AutoCopyCheckBox.IsChecked = Properties.Settings.Default.AutoCopy;
            
            if (Properties.Settings.Default.Sensitivity >= 0 && Properties.Settings.Default.Sensitivity < SensitivityComboBox.Items.Count)
                SensitivityComboBox.SelectedIndex = Properties.Settings.Default.Sensitivity;
            else
                SensitivityComboBox.SelectedIndex = 1;
            
            if (Properties.Settings.Default.DarkTheme)
                DarkThemeRadio.IsChecked = true;
            else
                LightThemeRadio.IsChecked = true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Ayarları kaydet
            Properties.Settings.Default.AlwaysOnTop = AlwaysOnTopCheckBox.IsChecked ?? false;
            Properties.Settings.Default.StartMinimized = StartMinimizedCheckBox.IsChecked ?? false;
            Properties.Settings.Default.ShowPreview = ShowPreviewCheckBox.IsChecked ?? false;
            Properties.Settings.Default.AutoCopy = AutoCopyCheckBox.IsChecked ?? false;
            Properties.Settings.Default.Sensitivity = SensitivityComboBox.SelectedIndex;
            Properties.Settings.Default.DarkTheme = DarkThemeRadio.IsChecked ?? false;
            
            Properties.Settings.Default.Save();
            
            // Ana pencereye ayarları uygula
            var mainWindow = Owner as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.Topmost = Properties.Settings.Default.AlwaysOnTop;
            }
            
            MessageBox.Show("Ayarlar kaydedildi!", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

