using System;
using System.Drawing;
using System.IO;

namespace SalonKrasotyApp
{
    
    public static class ImageHelper
    {
        
        public static Image LoadProductImage(string path)
        {
            if (!string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    string p = path.Trim();
                    string full = Path.IsPathRooted(p)
                        ? p
                        : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, p);
                    if (File.Exists(full))
                    {
                        
                        using (Image img = Image.FromFile(full))
                        {
                            return new Bitmap(img);
                        }
                    }
                }
                catch
                {
                    
                }
            }
            return Properties.Resources.beauty_logo;
        }
    }
}
