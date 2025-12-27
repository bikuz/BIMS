using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace AMS.Helpers
{
    public static class FileHelper
    {
        public static string GetValidFileName(string fileName)
        {
            // remove any invalid character from the filename.
            fileName = fileName.Trim();
            fileName=fileName.Replace(" ", "_");
            String ret = Regex.Replace(fileName, "[^A-Za-z0-9_. ]+", "");
            return ret.Replace(" ", String.Empty);
        }

        public static string getUniqueFileName(int i, string fullpath, string filename)
        {
            string lstDir = fullpath.Substring(0, fullpath.LastIndexOf('\\'));
            string name = Path.GetFileName(fullpath);
            string path = fullpath;
            if (name != filename)
                path = Path.Combine(lstDir, filename);

            if (System.IO.File.Exists(path))
            {
                string ext = Path.GetExtension(name);
                name = Path.GetFileNameWithoutExtension(name);
                i++;
                filename = getUniqueFileName(i, fullpath, name + "_" + i + ext);
            }
            return filename;
        }

        public static float ResizePhoto(string filepath, string filename)
        {
            var path = Path.Combine(filepath, filename);

            //Image orgImage = Image.FromFile(path);

            using (Image orgImage = Image.FromFile(path))
            {
                float fixedHt = 206f;
                int destHeight, destWidth;
                float reqScale;


                if (orgImage.Height > fixedHt)
                {
                    destHeight = (int)fixedHt;
                    destWidth = (int)(fixedHt / orgImage.Height * orgImage.Width);
                    reqScale = destWidth / fixedHt * 100;
                }
                else
                {
                    destHeight = orgImage.Height;
                    destWidth = orgImage.Width;
                    reqScale = destWidth / destHeight * 100;
                }

                using (Bitmap bmp = new Bitmap(destWidth, destHeight))
                {
                    bmp.SetResolution(orgImage.HorizontalResolution, orgImage.VerticalResolution);

                    using (Graphics gr = Graphics.FromImage(bmp))
                    {
                        gr.DrawImage(orgImage,
                        new Rectangle(0, 0, destWidth, destHeight),
                        new Rectangle(0, 0, orgImage.Width, orgImage.Height),
                        GraphicsUnit.Pixel);

                        var newPath = Path.Combine(filepath, "Thumbnail");
                        if (!Directory.Exists(newPath))
                            Directory.CreateDirectory(newPath);
                        newPath = Path.Combine(newPath, "sml_" + filename);

                        bmp.Save(newPath);
                    }
                }

                return reqScale;
            }


        }
    }
}