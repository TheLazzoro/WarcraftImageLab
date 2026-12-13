using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace WarcraftImageLab.Export
{
    public partial class SettingsWebPControl : UserControl
    {
        Settings? settings;

        public SettingsWebPControl()
        {
            InitializeComponent();

            settings = Settings.Load();
            sliderQuality.Value = SettingsJpgControl.SliderPositionFromQuality(settings.QualityWebP);
            UpdateQuality();
        }

        private void sliderQuality_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            UpdateQuality();
        }

        private void UpdateQuality()
        {
            if (settings == null)
                return;

            settings.QualityWebP = (int)sliderQuality.Value * 10;
            textblockQuality.Text = (settings.QualityWebP / 10).ToString();
        }
    }
}
