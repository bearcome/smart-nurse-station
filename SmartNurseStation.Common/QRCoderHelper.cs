using System.Drawing;
using QRCoder;

namespace SmartNurseStation.Common
{
    public class QRCoderHelper
    {
        public Image GenerateQRCode(string content, string? icon = null, int pixelsPerModule = 5)
        {
            using QRCodeGenerator qrGenerator = new QRCodeGenerator();
            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            using QRCode qrcode = new QRCode(qrCodeData);

            if (!string.IsNullOrEmpty(icon))
            {
                using var iconBitMap = CreateIcon(icon!);
                return qrcode.GetGraphic(pixelsPerModule, Color.Black, Color.White, iconBitMap, 15, 6, false);
            }
            else
            {
                // qrcode.GetGraphic 方法可参考最下发“补充说明”
                return qrcode.GetGraphic(pixelsPerModule, Color.Black, Color.White, null, 15, 6, false);
            }
        }

        private Bitmap CreateIcon(string name)
        {
            int initialWidth = 50, initialHeight = 50;
            Bitmap theBitmap = new Bitmap(initialWidth, initialHeight);
            using Graphics theGraphics = Graphics.FromImage(theBitmap);

            //呈现质量
            theGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            //背景色
            theGraphics.Clear(Color.Transparent);

            using Brush b = new SolidBrush(Color.White);
            theGraphics.FillRectangle(b, new Rectangle(0, 0, 50, 50));

            using Font font = new Font("黑体", 28, FontStyle.Bold);
            SizeF sizeF = theGraphics.MeasureString(name, font);

            theGraphics.DrawString(name, font, Brushes.Red, (initialWidth - sizeF.Width) / 2, (initialHeight - sizeF.Height) / 2);

            //string path = "D://temp/image/icon1.png";
            //theBitmap.Save(path);
            return theBitmap;
        }
    }
}
