using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace NovaCenter.GUI
{
    internal static class Branding
    {
        // Embed artwork so deployment does not depend on a loose image file.
        public static void Apply(Form form, PictureBox picture)
        {
            var assembly = Assembly.GetExecutingAssembly();
            Bitmap logo;
            Icon icon;
            using (var stream = assembly.GetManifestResourceStream("NovaCenter.Logo.png"))
            {
                if (stream == null) throw new InvalidOperationException("Missing NOVA logo resource.");
                using (var source = Image.FromStream(stream)) logo = new Bitmap(source);
            }
            try
            {
                using (var stream = assembly.GetManifestResourceStream("NovaCenter.App.ico"))
                {
                    if (stream == null) throw new InvalidOperationException("Missing NOVA icon resource.");
                    using (var source = new Icon(stream)) icon = (Icon)source.Clone();
                }
            }
            catch
            {
                logo.Dispose();
                throw;
            }
            picture.Image = logo;
            form.Icon = icon;
            form.Disposed += (sender, args) =>
            {
                logo.Dispose();
                icon.Dispose();
            };
        }
    }
}
