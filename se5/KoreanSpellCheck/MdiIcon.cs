using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace SubtitleEdit.Plugins.KoreanSpellCheck;

/// <summary>
/// Draws one of the few Material Design Icons this plugin uses, sized by <see cref="TemplatedControl.FontSize"/>
/// and filled with the inherited <see cref="TemplatedControl.Foreground"/>.
/// </summary>
/// <remarks>
/// Path data from Material Design Icons by Pictogrammers (https://pictogrammers.com/library/mdi/),
/// Apache License 2.0. Every path uses a 24 x 24 view box.
/// </remarks>
public sealed class MdiIcon : TemplatedControl
{
    private const double ViewBoxSize = 24;

    private static readonly Dictionary<string, string> PathData = new(StringComparer.Ordinal)
    {
        ["mdi-book-open-variant"] = "M12 21.5C10.65 20.65 8.2 20 6.5 20C4.85 20 3.15 20.3 1.75 21.05C1.65 21.1 1.6 21.1 1.5 21.1C1.25 21.1 1 20.85 1 20.6V6C1.6 5.55 2.25 5.25 3 5C4.11 4.65 5.33 4.5 6.5 4.5C8.45 4.5 10.55 4.9 12 6C13.45 4.9 15.55 4.5 17.5 4.5C18.67 4.5 19.89 4.65 21 5C21.75 5.25 22.4 5.55 23 6V20.6C23 20.85 22.75 21.1 22.5 21.1C22.4 21.1 22.35 21.1 22.25 21.05C20.85 20.3 19.15 20 17.5 20C15.8 20 13.35 20.65 12 21.5M12 8V19.5C13.35 18.65 15.8 18 17.5 18C18.7 18 19.9 18.15 21 18.5V7C19.9 6.65 18.7 6.5 17.5 6.5C15.8 6.5 13.35 7.15 12 8M13 11.5C14.11 10.82 15.6 10.5 17.5 10.5C18.41 10.5 19.26 10.59 20 10.78V9.23C19.13 9.08 18.29 9 17.5 9C15.73 9 14.23 9.28 13 9.84V11.5M17.5 11.67C15.79 11.67 14.29 11.93 13 12.46V14.15C14.11 13.5 15.6 13.16 17.5 13.16C18.54 13.16 19.38 13.24 20 13.4V11.9C19.13 11.74 18.29 11.67 17.5 11.67M20 14.57C19.13 14.41 18.29 14.33 17.5 14.33C15.67 14.33 14.17 14.6 13 15.13V16.82C14.11 16.16 15.6 15.83 17.5 15.83C18.54 15.83 19.38 15.91 20 16.07V14.57Z",
        ["mdi-book-plus-outline"] = "M13.09 20C13.21 20.72 13.46 21.39 13.81 22H6C4.89 22 4 21.11 4 20V4C4 2.9 4.89 2 6 2H18C19.11 2 20 2.9 20 4V13.09C19.67 13.04 19.34 13 19 13C18.66 13 18.33 13.04 18 13.09V4H13V12L10.5 9.75L8 12V4H6V20H13.09M20 18V15H18V18H15V20H18V23H20V20H23V18H20Z",
        ["mdi-delete-outline"] = "M6,19A2,2 0 0,0 8,21H16A2,2 0 0,0 18,19V7H6V19M8,9H16V19H8V9M15.5,4L14.5,3H9.5L8.5,4H5V6H19V4H15.5Z",
        ["mdi-file-delimited-outline"] = "M14 2H6C4.9 2 4 2.9 4 4V20C4 21.1 4.9 22 6 22H18C19.1 22 20 21.1 20 20V8L14 2M18 20H6V4H13V9H18V20M10 19L12 15H9V10H15V15L13 19H10",
        ["mdi-keyboard-space"] = "M3 15H5V19H19V15H21V19C21 20.1 20.1 21 19 21H5C3.9 21 3 20.1 3 19V15Z",
        ["mdi-pencil"] = "M20.71,7.04C21.1,6.65 21.1,6 20.71,5.63L18.37,3.29C18,2.9 17.35,2.9 16.96,3.29L15.12,5.12L18.87,8.87M3,17.25V21H6.75L17.81,9.93L14.06,6.18L3,17.25Z",
        ["mdi-pencil-outline"] = "M14.06,9L15,9.94L5.92,19H5V18.08L14.06,9M17.66,3C17.41,3 17.15,3.1 16.96,3.29L15.13,5.12L18.88,8.87L20.71,7.04C21.1,6.65 21.1,6 20.71,5.63L18.37,3.29C18.17,3.09 17.92,3 17.66,3M14.06,6.19L3,17.25V21H6.75L17.81,9.94L14.06,6.19Z",
        ["mdi-plus"] = "M19,13H13V19H11V13H5V11H11V5H13V11H19V13Z",
        ["mdi-spellcheck"] = "M21.59,11.59L13.5,19.68L9.83,16L8.42,17.41L13.5,22.5L23,13M6.43,11L8.5,5.5L10.57,11M12.45,16H14.54L9.43,3H7.57L2.46,16H4.55L5.67,13H11.31L12.45,16Z",
    };

    private static readonly Dictionary<string, Geometry> Geometries = new(StringComparer.Ordinal);

    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<MdiIcon, string?>(nameof(Value));

    static MdiIcon()
    {
        AffectsMeasure<MdiIcon>(FontSizeProperty);
        AffectsRender<MdiIcon>(ValueProperty, ForegroundProperty, FontSizeProperty);
    }

    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    internal static IReadOnlyCollection<string> Names => PathData.Keys;

    internal static Geometry GetGeometry(string name)
    {
        lock (Geometries)
        {
            if (!Geometries.TryGetValue(name, out var geometry))
            {
                geometry = StreamGeometry.Parse(PathData[name]);
                Geometries[name] = geometry;
            }

            return geometry;
        }
    }

    protected override Size MeasureOverride(Size availableSize) => new(FontSize, FontSize);

    public override void Render(DrawingContext context)
    {
        if (Value is not { } name || !PathData.ContainsKey(name) || Foreground is not { } brush)
        {
            return;
        }

        var scale = FontSize / ViewBoxSize;
        using (context.PushTransform(Matrix.CreateScale(scale, scale)))
        {
            context.DrawGeometry(brush, null, GetGeometry(name));
        }
    }
}
