using Avalonia.Controls;
using WarcraftImageLab.CustomComponents;
using Avalonia.Interactivity;

namespace WarcraftImageLab.Dialogs
{
    /// <summary>
    /// OK/Cancel dialog. Show it with <c>await dialog.ShowDialog&lt;bool&gt;(owner)</c>;
    /// the result is true when OK was clicked.
    /// </summary>
    public partial class DialogWindow : Window
    {
        public bool OK;

        public DialogWindow() : this(string.Empty, string.Empty)
        {
        }

        public DialogWindow(string title, string message)
        {
            InitializeComponent();
            WindowSize.SetOuterSize(this, 370, 170); // Outer size of the WPF window

            this.Title = title;
            this.textBlockMessage.Text = message;
        }

        private void btnOk_Click(object? sender, RoutedEventArgs e)
        {
            OK = true;
            this.Close(true);
        }

        private void btnCancel_Click(object? sender, RoutedEventArgs e)
        {
            this.Close(false);
        }
    }
}
