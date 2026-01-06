using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace RenkSecici
{
    public partial class ColorPickerOverlay : Window
    {
        public event Action<Color>? ColorPicked;

        public ColorPickerOverlay()
        {
            InitializeComponent();
            this.MouseDown += Overlay_MouseDown;
            this.KeyDown += Overlay_KeyDown;
            this.MouseMove += Overlay_MouseMove;
        }

        private void Overlay_MouseMove(object sender, MouseEventArgs e)
        {
            // Mouse hareket ederken renk önizlemesi göster (opsiyonel)
        }

        private void Overlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var color = GetColorAtCursor();
            if (color.HasValue)
            {
                ColorPicked?.Invoke(color.Value);
            }
        }

        private void Overlay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                this.Close();
            }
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
    }
}

