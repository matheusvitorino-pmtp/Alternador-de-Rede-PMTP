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

        public static Panel CreateHeaderBrand()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.Transparent;
            panel.Margin = new Padding(0);

            PictureBox brasao = new PictureBox();
            brasao.Image = LoadBrasao();
            brasao.Size = new Size(64, 64);
            brasao.Location = new Point(0, 2);
            brasao.SizeMode = PictureBoxSizeMode.Zoom;
            brasao.BackColor = Color.Transparent;
            panel.Controls.Add(brasao);

            Label name = new Label();
            name.Text = "Prefeitura de Três Pontas";
            name.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            name.ForeColor = Color.White;
            name.AutoSize = true;
            name.Location = new Point(76, 4);
            panel.Controls.Add(name);

            Label unit = new Label();
            unit.Text = "Divisão de Tecnologia da Informação";
            unit.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular);
            unit.ForeColor = Color.FromArgb(205, 228, 214);
            unit.AutoSize = true;
            unit.Location = new Point(76, 26);
            panel.Controls.Add(unit);

            Label internalUse = new Label();
            internalUse.Text = "USO INTERNO";
            internalUse.Font = new Font("Segoe UI", 7.2F, FontStyle.Bold);
            internalUse.ForeColor = Color.FromArgb(166, 210, 181);
            internalUse.AutoSize = true;
            internalUse.Location = new Point(76, 45);
            panel.Controls.Add(internalUse);

            return panel;
        }
    }
}
