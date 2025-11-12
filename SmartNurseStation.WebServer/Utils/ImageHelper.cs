using System.Drawing;
using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.Constant;
using SmartNurseStation.DBModel.TagTemplate;
using SmartNurseStation.ViewModel.TagValue;

namespace SmartNurseStation.WebServer.Utils;

#pragma warning disable CA1416 // 验证平台兼容性

public class ImageHelper
{
    private readonly QRCoderHelper _qrCoderHelper;
    private readonly IConfiguration _configuration;
    public ImageHelper(QRCoderHelper qrCoderHelper, IConfiguration configuration)
    {
        _qrCoderHelper = qrCoderHelper;
        _configuration = configuration;
    }

    public Image DrawImage(Template template, List<TemplateArea> areaList, Dictionary<string, AreaValue> areaValues)
    {
        Image img = new Bitmap(template.Width, template.Height);
        using var graphics = Graphics.FromImage(img);
        graphics.Clear(Color.White);
        foreach (var area in areaList.OrderBy(o => o.Sort))
        {
            areaValues.TryGetValue(area.ItemKey, out AreaValue? value);

            if (area is TextArea textArea)
            {
                using var partImg = DrawTextArea(textArea, value);
                graphics.DrawImage(partImg, new Point(area.PositionX, area.PositionY));
            }
            else if (area is EnumableTextArea enumableTextArea)
            {
                using var enumTextImg = DrawEnumableTextArea(enumableTextArea, value);
                if (enumTextImg != null)
                {
                    graphics.DrawImage(enumTextImg, new Point(area.PositionX, area.PositionY));
                }
            }
            else if (area is ImageArea imageArea)
            {
                using var imageImg = DrawImageArea(imageArea, value);
                if (imageImg != null)
                {
                    graphics.DrawImage(imageImg, new Point(area.PositionX, area.PositionY));
                }
            }
            else if (area is QrcodeArea qrcodeArea)
            {
                using var qrcodeImg = DrawQrcodeArea(qrcodeArea, value);
                if (qrcodeImg != null)
                {
                    graphics.DrawImage(qrcodeImg, new Point(area.PositionX, area.PositionY));
                }
            }
            else if (area is LineArea lingArea)
            {
                using var lineImg = DrawLineArea(lingArea);
                if (lineImg != null)
                {
                    graphics.DrawImage(lineImg, new Point(area.PositionX, area.PositionY));
                }
            }
        }
        //SaveImg(img);
        return img;
    }

    private string SaveImg(Image img)
    {
        string relativePath = string.Format(Constants.TagImgDirectory, Guid.NewGuid());
        string path = $"{Directory.GetCurrentDirectory()}/{relativePath}";
        string dir = Path.GetDirectoryName(path)!;
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        img.Save(path);
        return relativePath;
    }

    private Image DrawTextArea(TextArea textArea, AreaValue? areaValue)
    {

        string? content = areaValue?.Value??textArea.DefValue;

        if (textArea.IsShowLabel)
        {
            content = $"{ areaValue?.Label}:{content}";
        }
       

        int initialWidth = textArea.Width, initialHeight = textArea.Height;
        Bitmap theBitmap = new Bitmap(initialWidth, initialHeight);
        using Graphics theGraphics = Graphics.FromImage(theBitmap);


        //呈现质量
        theGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        //背景色
        theGraphics.Clear(GetColor(textArea.BackgroundColor));


        using Font font = new Font("黑体", textArea.FontSize, FontStyle.Bold);
        SizeF sizeF = theGraphics.MeasureString(content, font);
        DrawBorder(theBitmap, textArea, theGraphics);

        if (textArea.Width >= textArea.Height && textArea.Width > sizeF.Width)
        {
            theGraphics.DrawString(content, font, GetBrush(textArea.ForegroundColor), new RectangleF(new PointF((textArea.Width - sizeF.Width) / 2, (textArea.Height - sizeF.Height) / 2), new SizeF(textArea.Width - (textArea.Width - sizeF.Width) / 2, textArea.Width - (textArea.Height - sizeF.Height) / 2)));
        }
        else if (textArea.Width <= textArea.Height && textArea.Height > sizeF.Width)
        {
            theGraphics.DrawString(content, font, GetBrush(textArea.ForegroundColor), new RectangleF(new PointF((textArea.Width - sizeF.Height) / 2, 1 + (textArea.Height - sizeF.Width) / 2), new SizeF(sizeF.Height, sizeF.Width)));
        }
        //分两行 情况 两行以上不支持
        else
        {
            theGraphics.DrawString(content, font, GetBrush(textArea.ForegroundColor), new RectangleF(new PointF((textArea.Width - sizeF.Width / 2) / 2, (textArea.Height - sizeF.Height * 2) / 2), new SizeF(textArea.Width - (textArea.Width - sizeF.Width / 2) / 2, textArea.Width - (textArea.Height - sizeF.Height * 2) / 2)));
        }
        return theBitmap;
    }

    private void DrawBorder(Bitmap bitmap, TemplateArea area,Graphics theGraphics)
    {
        if (area.Border > 0)
        {
            int x1 = 0, y1 = 0, x2 = area.Width - 1, y2 = area.Height - 1;
            if ((area.Border & 0b1000) == 0)
            {
                y1--;
            }
            if ((area.Border & 0b0100) == 0)
            {
                x1--;
            }
            if ((area.Border & 0b0010) == 0)
            {
                y2++;
            }
            if ((area.Border & 0b0001) == 0)
            {
                x2++;
            }
            theGraphics.DrawRectangle(new Pen(new SolidBrush(GetColor(area.BorderColor))), new Rectangle(x1, y1, x2 - x1, y2 - y1));
        }
    }
    private Image? DrawEnumableTextArea(EnumableTextArea enumableArea, AreaValue? areaValue)
    {
        string? content = null;

        if (areaValue?.ValueList != null && areaValue.ValueList.Count >= (enumableArea.EnumabelValueIndex + 1))
        {
            content = areaValue.ValueList[enumableArea.EnumabelValueIndex];
        }


        int initialWidth = enumableArea.Width, initialHeight = enumableArea.Height;
        Bitmap theBitmap = new Bitmap(initialWidth, initialHeight);
        using Graphics theGraphics = Graphics.FromImage(theBitmap);
        theGraphics.Clear(GetColor(enumableArea.BackgroundColor));

        //呈现质量
        theGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        //背景色
        theGraphics.Clear(GetColor(enumableArea.BackgroundColor));


        using Font font = new Font("黑体", enumableArea.FontSize, FontStyle.Bold);
        SizeF sizeF = theGraphics.MeasureString(content, font);
        DrawBorder(theBitmap, enumableArea, theGraphics);

        if (enumableArea.Width >= enumableArea.Height && enumableArea.Width > sizeF.Width)
        {
            theGraphics.DrawString(content, font, GetBrush(enumableArea.ForegroundColor), new RectangleF(new PointF((enumableArea.Width - sizeF.Width) / 2, (enumableArea.Height - sizeF.Height) / 2), new SizeF(enumableArea.Width - (enumableArea.Width - sizeF.Width) / 2, enumableArea.Width - (enumableArea.Height - sizeF.Height) / 2)));
        }
        else if (enumableArea.Width <= enumableArea.Height && enumableArea.Height > sizeF.Width)
        {
            theGraphics.DrawString(content, font, GetBrush(enumableArea.ForegroundColor), new RectangleF(new PointF((enumableArea.Width - sizeF.Height) / 2, 1 + (enumableArea.Height - sizeF.Width) / 2), new SizeF(sizeF.Height, sizeF.Width)));
        }
        //分两行 情况 两行以上不支持
        else
        {
            theGraphics.DrawString(content, font, GetBrush(enumableArea.ForegroundColor), new RectangleF(new PointF((enumableArea.Width - sizeF.Width / 2) / 2, (enumableArea.Height - sizeF.Height * 2) / 2), new SizeF(enumableArea.Width - (enumableArea.Width - sizeF.Width / 2) / 2, enumableArea.Width - (enumableArea.Height - sizeF.Height * 2) / 2)));
        }
        return theBitmap;
    }

    private Image? DrawImageArea(ImageArea imageArea, AreaValue? areaValue)
    {
        
        string path = $"{Directory.GetCurrentDirectory()}/wwwroot/tagimg/{imageArea.Path}";
        if (!File.Exists(path))
        {
            return null;
        }
        var canvas = new Bitmap(imageArea.Width, imageArea.Height);
        using Graphics theGraphics = Graphics.FromImage(canvas);
        theGraphics.Clear(GetColor(imageArea.BackgroundColor));
        using var img = new Bitmap(path);
        theGraphics.DrawImage(img, new Point((imageArea.Width - img.Width)/2, (imageArea.Height - img.Height) / 2));
        DrawBorder(canvas, imageArea, theGraphics);
        return canvas;
    }
    private Image? DrawQrcodeArea(QrcodeArea qrcodeArea, AreaValue? areaValue)
    {
        if (string.IsNullOrEmpty(areaValue?.Value))
            return null;
        var canvas = new Bitmap(qrcodeArea.Width, qrcodeArea.Height);
        using Graphics theGraphics = Graphics.FromImage(canvas);
        theGraphics.Clear(GetColor(qrcodeArea.BackgroundColor));
        using var img = _qrCoderHelper.GenerateQRCode(areaValue.Value, null, qrcodeArea.PixelsPerModule);
        theGraphics.DrawImage(img, new Point((qrcodeArea.Width - img.Width) / 2, (qrcodeArea.Height - img.Height) / 2));
        DrawBorder(canvas, qrcodeArea, theGraphics);
        return canvas;
    }

    public Image DrawLineArea(LineArea lineArea)
    {

        var img = new Bitmap(lineArea.Width, lineArea.Height);
        using Graphics theGraphics = Graphics.FromImage(img);
        theGraphics.Clear(GetColor(lineArea.ForegroundColor));
        return img;
    }

    private static Color GetColor(TagColorEnum tagColor)
    {
        switch (tagColor)
        {
            case TagColorEnum.Black:
                return Color.Black;
            case TagColorEnum.White:
                return Color.White;
            case TagColorEnum.Red:
                return Color.Red;
            case TagColorEnum.Transparent:
                return Color.Transparent;
        }
        return Color.Black;
    }
    private static Brush GetBrush(TagColorEnum tagColor)
    {
        switch (tagColor)
        {
            case TagColorEnum.Black:
                return Brushes.Black;
            case TagColorEnum.White:
                return Brushes.White;
            case TagColorEnum.Red:
                return Brushes.Red;
            case TagColorEnum.Transparent:
                return Brushes.Transparent;
        }
        return Brushes.White;
    }





}
