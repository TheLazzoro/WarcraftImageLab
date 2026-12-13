using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using System;
using WarcraftImageLab.ImageProcessing.Enums;

namespace WarcraftImageLab.Export
{
    public partial class SettingsBLPControl : UserControl
    {
        Settings? settings;

        public SettingsBLPControl()
        {
            InitializeComponent();

            settings = Settings.Load();
            sliderQuality.Value = settings.BlpQuality;
            sliderPalette.Value = settings.BlpPalettedColors;
            textboxMipmapCount.Text = settings.BlpMipmapCount.ToString();

            foreach (BlpType blpType in Enum.GetValues<BlpType>())
            {
                string comboboxText = string.Empty;
                switch (blpType)
                {
                    case BlpType.Compressed:
                        comboboxText = "Compressed (JPEG)";
                        break;
                    case BlpType.Paletted:
                        comboboxText = "Paletted";
                        break;
                }

                comboboxBlpType.Items.Add(new ComboBoxItem
                {
                    Content = comboboxText,
                });
            }
            comboboxBlpType.SelectedIndex = (int)settings.BlpType;
        }

        private void comboboxBlpType_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (settings == null || comboboxBlpType.SelectedIndex < 0)
                return;

            settings.BlpType = (BlpType)comboboxBlpType.SelectedIndex;
            bool compressed = settings.BlpType == BlpType.Compressed;
            textblockQuality.IsVisible = compressed;
            sliderQuality.IsVisible = compressed;
            textblockPalette.IsVisible = !compressed;
            sliderPalette.IsVisible = !compressed;
            UpdateQualityText();
        }

        private void sliderQuality_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (settings == null)
                return;

            settings.BlpQuality = (int)sliderQuality.Value;
            UpdateQualityText();
        }

        private void sliderPalette_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (settings == null)
                return;

            settings.BlpPalettedColors = (int)sliderPalette.Value;
            UpdateQualityText();
        }

        private void UpdateQualityText()
        {
            if (settings == null)
                return;

            switch (settings.BlpType)
            {
                case BlpType.Compressed:
                    textblockQualityNumber.Text = settings.BlpQuality.ToString() + "%";
                    break;
                case BlpType.Paletted:
                    textblockQualityNumber.Text = settings.BlpPalettedColors.ToString() + " colors";
                    break;
            }
        }

        int previousNumber = 1;
        private void textboxMipmapCount_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (settings == null)
                return;

            if (int.TryParse(textboxMipmapCount.Text, out int mipmapCount))
            {
                if (mipmapCount < 1)
                {
                    mipmapCount = 1;
                    textboxMipmapCount.Text = previousNumber.ToString();
                }
                else if (mipmapCount > 15)
                {
                    mipmapCount = 15;
                    textboxMipmapCount.Text = previousNumber.ToString();
                }

                previousNumber = mipmapCount;
                settings.BlpMipmapCount = mipmapCount;
            }
            else
            {
                textboxMipmapCount.Text = previousNumber.ToString();
            }
        }
    }
}
