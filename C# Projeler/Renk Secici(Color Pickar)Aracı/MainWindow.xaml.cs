using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace RenkSecici
{
    public partial class MainWindow : Window
    {
        private Color selectedColor = Colors.Black;
        private GlobalHotkey? _hotkey;

        public MainWindow()
        {
            InitializeComponent();
            UpdateColorDisplay(selectedColor);
            
            // Ayarları yükle
            this.Topmost = Properties.Settings.Default.AlwaysOnTop;
            
            // Global hotkey kaydet (Ctrl+U) - SourceInitialized'da yapılacak
            this.SourceInitialized += MainWindow_SourceInitialized;
            this.Closing += MainWindow_Closing;
        }

        private void MainWindow_SourceInitialized(object? sender, EventArgs e)
        {
            try
            {
                _hotkey = new GlobalHotkey(this);
                _hotkey.HotkeyPressed += Hotkey_HotkeyPressed;
            }
            catch (Exception ex)
            {
                // Hotkey kaydedilemezse devam et
                System.Diagnostics.Debug.WriteLine($"Hotkey kayıt hatası: {ex.Message}");
            }
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _hotkey?.Dispose();
        }

        private void Hotkey_HotkeyPressed(object? sender, EventArgs e)
        {
            // Ctrl+U tuşlandığında pencereyi göster/gizle
            Dispatcher.Invoke(() =>
            {
                if (this.Visibility == Visibility.Visible && this.WindowState != WindowState.Minimized)
                {
                    // Pencereyi gizle
                    this.Hide();
                }
                else
                {
                    // Pencereyi göster
                    this.Show();
                    this.WindowState = WindowState.Normal;
                    this.Activate();
                    this.Focus();
                }
            });
        }

        private void PickFromScreen_Click(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = "Ekranda bir yere tıklayın...";
            
            // Overlay penceresi oluştur
            var overlay = new ColorPickerOverlay();
            overlay.ColorPicked += (color) =>
            {
                selectedColor = color;
                UpdateColorDisplay(selectedColor);
                StatusTextBlock.Text = "Renk seçildi!";
                
                if (Properties.Settings.Default.AutoCopy)
                {
                    Clipboard.SetText(HexTextBox.Text);
                    StatusTextBlock.Text = "Renk seçildi ve kopyalandı!";
                }
                
                overlay.Close();
                this.Activate();
            };
            
            overlay.Show();
        }

        private Color? GetColorAtCursor()
        {
            try
            {
                var point = new System.Drawing.Point();
                GetCursorPos(ref point);

                using (var bitmap = new Bitmap(1, 1))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.CopyFromScreen(point, System.Drawing.Point.Empty, new System.Drawing.Size(1, 1));
                    }
                    var pixel = bitmap.GetPixel(0, 0);
                    return Color.FromRgb(pixel.R, pixel.G, pixel.B);
                }
            }
            catch
            {
                return null;
            }
        }

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(ref System.Drawing.Point lpPoint);

        private void UpdateColorDisplay(Color color)
        {
            selectedColor = color;
            
            // HEX
            HexTextBox.Text = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            
            // RGB
            RgbTextBox.Text = $"rgb({color.R}, {color.G}, {color.B})";
            
            // RGB Değerleri
            RTextBox.Text = color.R.ToString();
            GTextBox.Text = color.G.ToString();
            BTextBox.Text = color.B.ToString();
            
            // Renk önizleme
            ColorPreviewBorder.Background = new SolidColorBrush(color);
            
            // Metin rengini ayarla (kontrast için)
            var brightness = (color.R * 0.299 + color.G * 0.587 + color.B * 0.114);
            PreviewTextBlock.Foreground = brightness > 128 ? System.Windows.Media.Brushes.Black : System.Windows.Media.Brushes.White;
        }

        private void CopyHex_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(HexTextBox.Text);
            StatusTextBlock.Text = "HEX kodu panoya kopyalandı!";
        }

        private void CopyRgb_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(RgbTextBox.Text);
            StatusTextBlock.Text = "RGB kodu panoya kopyalandı!";
        }

        private void RgbValue_Changed(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // TextChanged event'i çok sık tetiklenir, bu yüzden debounce ekleyelim
            if (RTextBox == null || GTextBox == null || BTextBox == null)
                return;
                
            try
            {
                if (string.IsNullOrWhiteSpace(RTextBox.Text) || 
                    string.IsNullOrWhiteSpace(GTextBox.Text) || 
                    string.IsNullOrWhiteSpace(BTextBox.Text))
                    return;
                    
                var r = Math.Min(255, Math.Max(0, int.Parse(RTextBox.Text)));
                var g = Math.Min(255, Math.Max(0, int.Parse(GTextBox.Text)));
                var b = Math.Min(255, Math.Max(0, int.Parse(BTextBox.Text)));
                var newColor = Color.FromRgb((byte)r, (byte)g, (byte)b);
                
                // Sonsuz döngüyü önlemek için TextChanged event'ini geçici olarak kaldır
                RTextBox.TextChanged -= RgbValue_Changed;
                GTextBox.TextChanged -= RgbValue_Changed;
                BTextBox.TextChanged -= RgbValue_Changed;
                
                UpdateColorDisplay(newColor);
                
                // Event'leri geri ekle
                RTextBox.TextChanged += RgbValue_Changed;
                GTextBox.TextChanged += RgbValue_Changed;
                BTextBox.TextChanged += RgbValue_Changed;
            }
            catch
            {
                // Geçersiz değer, görmezden gel
            }
        }

        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow();
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();
        }
    }
}

