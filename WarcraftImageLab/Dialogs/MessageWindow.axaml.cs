using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace WarcraftImageLab.Dialogs
{
    public partial class MessageWindow : Window
    {
        public MessageWindow() : this(string.Empty, string.Empty)
        {
        }

        public MessageWindow(string title, string message)
        {
            InitializeComponent();

            this.Title = title;
            this.textBlockMessage.Text = message;
        }

        private void btnOk_Click(object? sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                this.Close();
        }
    }
}
