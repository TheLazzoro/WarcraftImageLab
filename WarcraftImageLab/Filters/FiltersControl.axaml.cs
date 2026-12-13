using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace WarcraftImageLab.Filters
{
    public partial class FiltersControl : UserControl
    {
        public event Action? OnFiltersChanged;
        Settings settings;

        public FiltersControl()
        {
            InitializeComponent();

            settings = Settings.Load();
            switch (settings.BorderMode)
            {
                case BorderModeEnum.Classic:
                    radBtnClassic.IsChecked = true;
                    break;
                case BorderModeEnum.Reforged:
                    radBtnReforged.IsChecked = true;
                    break;
                default:
                    radBtnNone.IsChecked = true;
                    break;
            }
            EnableWC3IconMenu(settings.BorderMode != BorderModeEnum.None);

            checkBTN.IsChecked = settings.BorderBTN;
            checkPAS.IsChecked = settings.BorderPAS;
            checkATC.IsChecked = settings.BorderATC;
            checkInfocard.IsChecked = settings.BorderInfocard;
            checkInfocardUpgrade.IsChecked = settings.BorderInfocardUpgrade;
            checkDISBTN.IsChecked = settings.BorderDISBTN;
            checkDISPAS.IsChecked = settings.BorderDISPAS;
            checkDISATC.IsChecked = settings.BorderDISATC;

            textboxWidth.Text = settings.WidthNew.ToString();
            textboxHeight.Text = settings.HeightNew.ToString();
        }

        private void radBtnNone_Click(object? sender, RoutedEventArgs e)
        {
            textblockMessage.Text = "";
            settings.BorderMode = BorderModeEnum.None;
            OnFiltersChanged?.Invoke();
        }

        private void radBtnClassic_Click(object? sender, RoutedEventArgs e)
        {
            textblockMessage.Text = "Only applies to 64x64 images.";
            settings.BorderMode = BorderModeEnum.Classic;
            OnFiltersChanged?.Invoke();
        }

        private void radBtnReforged_Click(object? sender, RoutedEventArgs e)
        {
            textblockMessage.Text = "Only applies to 256x256 images.";
            settings.BorderMode = BorderModeEnum.Reforged;
            OnFiltersChanged?.Invoke();
        }

        private void radBtn_IsCheckedChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton && radioButton.IsChecked == true)
            {
                EnableWC3IconMenu(radioButton != radBtnNone);
            }
        }

        private void checkBTN_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderBTN = checkBTN.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkPAS_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderPAS = checkPAS.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkATC_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderATC = checkATC.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkInfocard_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderInfocard = checkInfocard.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkInfocardUpgrade_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderInfocardUpgrade = checkInfocardUpgrade.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkDISBTN_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderDISBTN = checkDISBTN.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkDISPAS_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderDISPAS = checkDISPAS.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void checkDISATC_Click(object? sender, RoutedEventArgs e)
        {
            settings.BorderDISATC = checkDISATC.IsChecked == true;
            OnFiltersChanged?.Invoke();
        }

        private void EnableWC3IconMenu(bool doEnable)
        {
            checkBTN.IsEnabled = doEnable;
            checkPAS.IsEnabled = doEnable;
            checkATC.IsEnabled = doEnable;
            checkInfocard.IsEnabled = doEnable;
            checkInfocardUpgrade.IsEnabled = doEnable;
            checkDISBTN.IsEnabled = doEnable;
            checkDISPAS.IsEnabled = doEnable;
            checkDISATC.IsEnabled = doEnable;
        }

        private void checkboxResize_Click(object? sender, RoutedEventArgs e)
        {
            bool resize = checkboxResize.IsChecked == true;
            settings.Resize = resize;
            textboxWidth.IsEnabled = resize;
            textboxHeight.IsEnabled = resize;
            OnFiltersChanged?.Invoke();
        }

        private void textboxWidth_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (settings == null || !int.TryParse(textboxWidth.Text, out int width))
                return;

            settings.WidthNew = width;
            OnFiltersChanged?.Invoke();
        }

        private void textboxHeight_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (settings == null || !int.TryParse(textboxHeight.Text, out int height))
                return;

            settings.HeightNew = height;
            OnFiltersChanged?.Invoke();
        }
    }
}
