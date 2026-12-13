using Avalonia.Controls;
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
