using Avalonia;
using Avalonia.Controls;

namespace WarcraftImageLab.CustomComponents
{
    /// <summary>
    /// A list box with a fixed column header row, styled like WPF's ListView with a GridView.
    /// The header sits inside the list border, and the vertical scroll bar runs alongside it.
    /// </summary>
    public class GridListBox : ListBox
    {
        public static readonly StyledProperty<object?> HeaderProperty =
            AvaloniaProperty.Register<GridListBox, object?>(nameof(Header));

        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }
    }
}
