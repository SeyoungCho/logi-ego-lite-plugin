#:package SkiaSharp@3.119.0

// Turns the line-drawn icons in assets/action-icons into filled outlines.
// Options+ fills every shape of an action symbol, so a stroked drawing shows up as a
// solid blob there. Usage, from the repository root:
//   dotnet run tools/outline-icons.cs -- assets/action-icons src/package/actionicons

using System.Globalization;
using System.Xml.Linq;
using SkiaSharp;

var source = args[0];
var target = args[1];
Directory.CreateDirectory(target);

static Single Number(XElement element, String name) =>
    Single.Parse((String?)element.Attribute(name) ?? "0", CultureInfo.InvariantCulture);

var count = 0;
foreach (var file in Directory.GetFiles(source, "*.svg").Order())
{
    using var paint = new SKPaint
    {
        Style = SKPaintStyle.Stroke,
        StrokeWidth = 2,
        StrokeCap = SKStrokeCap.Round,
        StrokeJoin = SKStrokeJoin.Round,
    };

    var merged = new SKPath();
    foreach (var element in XDocument.Load(file).Descendants())
    {
        using var shape = new SKPath();
        switch (element.Name.LocalName)
        {
            case "path":
                shape.AddPath(SKPath.ParseSvgPathData((String?)element.Attribute("d") ?? String.Empty));
                break;
            case "circle":
                shape.AddCircle(Number(element, "cx"), Number(element, "cy"), Number(element, "r"));
                break;
            case "rect":
                var x = Number(element, "x");
                var y = Number(element, "y");
                var rect = new SKRect(x, y, x + Number(element, "width"), y + Number(element, "height"));
                shape.AddRoundRect(rect, Number(element, "rx"), Number(element, "rx"));
                break;
            default:
                continue;
        }

        using var outline = new SKPath();
        paint.GetFillPath(shape, outline, 8);
        var union = merged.Op(outline, SKPathOp.Union);
        merged.Dispose();
        merged = union;
    }

    var rule = merged.FillType == SKPathFillType.EvenOdd ? "evenodd" : "nonzero";
    var svg =
        "<svg width=\"32\" height=\"32\" viewBox=\"0 0 32 32\" fill=\"none\" xmlns=\"http://www.w3.org/2000/svg\">\n"
        + $"<path fill=\"#000000\" fill-rule=\"{rule}\" d=\"{merged.ToSvgPathData()}\"/>\n</svg>\n";
    File.WriteAllText(Path.Combine(target, Path.GetFileName(file)), svg);
    merged.Dispose();
    count++;
}

Console.WriteLine($"{count} icons written to {target}");
