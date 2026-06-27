using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;

namespace SystemControl.Connect
{
    public static class Thumbnail
    {
        public static string ThumbnailSmall(string fileName)
        {
            return ThumbnailImage(fileName, "100", "100");
        }
        public static string ThumbnailImage(string fileName)
        {
            return ThumbnailImage(fileName, "250", "250");
        }
        public static string ThumbnailLarge(string fileName)
        {
            return ThumbnailImage(fileName, "500", "500");
        }
        public static string ThumbnailImage(string fileName, string width, string height)
        {
            try
            {
                string fullUrl = HttpContext.Current.Server.MapPath("~" + HttpUtility.UrlDecode(fileName));

                if (File.Exists(fullUrl) && (Path.GetExtension(fileName) == ".jpg" || Path.GetExtension(fileName) == ".jpeg") || Path.GetExtension(fileName) == ".png")
                {
                    string newFile = "/Uploads/_thumbs/" + Path.GetFileNameWithoutExtension(HttpUtility.UrlDecode(fileName)) + "-" + width + "x" + height + Path.GetExtension(fileName);
                    if (!File.Exists(HttpContext.Current.Server.MapPath("~" + newFile)))
                    {
                        //Tạo ra hình ảnh với kích thước mới.
                        try
                        {
                            Bitmap bmpOut = null;
                            Bitmap loBMP = null;

                            byte[] bytes = File.ReadAllBytes(fullUrl);
                            MemoryStream ms = new MemoryStream(bytes);
                            loBMP = (Bitmap)System.Drawing.Image.FromStream(ms);
                            ImageFormat loFormat = loBMP.RawFormat;

                            decimal lnRatio;
                            int lnNewWidth = 0;
                            int lnNewHeight = 0;
                            int lnWidth = Convert.ToInt32(width);
                            int lnHeight = Convert.ToInt32(height);

                            if (loBMP.Width < lnWidth && loBMP.Height < lnHeight)
                                bmpOut = loBMP;

                            if (loBMP.Width > loBMP.Height)
                            {
                                lnRatio = (decimal)lnWidth / loBMP.Width;
                                lnNewWidth = lnWidth;
                                decimal lnTemp = loBMP.Height * lnRatio;
                                lnNewHeight = (int)lnTemp;
                            }
                            else
                            {
                                lnRatio = (decimal)lnHeight / loBMP.Height;
                                lnNewHeight = lnHeight;
                                decimal lnTemp = loBMP.Width * lnRatio;
                                lnNewWidth = (int)lnTemp;
                            }


                            bmpOut = new Bitmap(lnNewWidth, lnNewHeight);
                            Graphics g = Graphics.FromImage(bmpOut);
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                            g.DrawImage(loBMP, 0, 0, lnNewWidth, lnNewHeight);
                            loBMP.Dispose();

                            bmpOut.Save(HttpContext.Current.Server.MapPath("~" + newFile));
                        }
                        catch
                        {
                            newFile = fileName;
                        }
                    }
                    return newFile;
                }
            }
            catch { }
            return fileName;

        }
    }
}
