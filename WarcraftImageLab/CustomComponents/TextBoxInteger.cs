using Avalonia.Controls;
using System;

namespace WarcraftImageLab.CustomComponents
{
    /// <summary>
    /// A text box that only accepts whole numbers. Invalid input reverts to the last valid number.
    /// </summary>
    public class TextBoxInteger : TextBox
    {
        // Use the regular TextBox theme for this subclass.
        protected override Type StyleKeyOverride => typeof(TextBox);

        public TextBoxInteger()
        {
            TextChanged += TextBoxInteger_TextChanged;
        }

        int previousNumber = 1;
        private void TextBoxInteger_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (int.TryParse(Text, out int newNumber))
            {
                previousNumber = newNumber;
            }
            else
            {
                Text = previousNumber.ToString();
            }
        }
    }
}
