using System;
using System.Drawing;
using System.Windows.Forms;

namespace Shoes
{
    internal static class AppIcon
    {
        private static Icon icon;

        public static void Apply(Form form)
        {
            if (icon == null)
            {
                icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            if (icon != null)
            {
                form.Icon = icon;
            }
        }
    }
}
