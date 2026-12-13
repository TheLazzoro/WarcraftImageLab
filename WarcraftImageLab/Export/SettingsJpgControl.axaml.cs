using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace WarcraftImageLab.Export
{
    public partial class SettingsJpgControl : UserControl
    {
        Settings? settings;

        public SettingsJpgControl()
        {
            InitializeComponent();

            settings = Settings.Load();
            sliderQuality.Value = SliderPositionFromQuality(settings.QualityJPG);
            UpdateQuality();
        }

        /// <summary>
        /// The quality is stored as slider position * 10 (10-100). The default value (5) is a slider position.
        /// </summary>
        internal static int SliderPositionFromQuality(int quality)
        {
            return quality > 10 ? quality / 10 : quality;
        }

        private void sliderQuality_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            UpdateQuality();
        }

        private void UpdateQuality()
        {
            if (settings == null)
                return;

            settings.QualityJPG = (int)sliderQuality.Value * 10;
            textblockQuality.Text = (settings.QualityJPG / 10).ToString();
        }
    }
}
