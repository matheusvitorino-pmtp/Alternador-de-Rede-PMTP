using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public static class Branding
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public static Icon LoadAppIcon()
        {
            try
            {
                using (Image brasao = LoadBrasao())
                {
                    if (brasao == null)
                    {
                        return SystemIcons.Application;
                    }

                    using (Bitmap bitmap = new Bitmap(64, 64, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.Clear(Color.Transparent);
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.SmoothingMode = SmoothingMode.HighQuality;
                            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            graphics.DrawImage(brasao, 0, 0, 64, 64);
                        }

                        IntPtr handle = bitmap.GetHicon();
                        try
                        {
                            using (Icon temporary = Icon.FromHandle(handle))
                            {
                                return (Icon)temporary.Clone();
                            }
                        }
                        finally
                        {
                            DestroyIcon(handle);
                        }
                    }
                }
            }
            catch
            {
                return SystemIcons.Application;
            }
        }

        public static Image LoadBrasao()
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("AlternadorRedePMTP.brasao.png"))
                {
                    if (stream != null)
                    {
                        using (Bitmap bitmap = new Bitmap(stream))
                        {
                            return new Bitmap(bitmap);
                        }
                    }
                }
            }
            catch
            {
            }

            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "brasao.png");
                if (File.Exists(path))
                {
                    using (Bitmap bitmap = new Bitmap(path))
                    {
                        return new Bitmap(bitmap);
                    }
                }
            }
            catch
            {
            }

            return null;
        }
    }
}
