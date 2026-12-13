using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;

namespace WarcraftImageLab.ImageProcessing
{
    internal class WC3IconFactory
    {
        /// <summary>
        /// Border images are loaded once and shared. They are only ever read from,
        /// so they can be used from the preview and the export thread at the same time.
        /// </summary>
        private sealed class Borders
        {
            public readonly Image<Rgba32> Classic_Icon_BTN;
            public readonly Image<Rgba32> Classic_Icon_PAS;
            public readonly Image<Rgba32> Classic_Icon_ATC;
            public readonly Image<Rgba32> Classic_Icon_Infocard;
            public readonly Image<Rgba32> Classic_Icon_Infocard_Upgrade;
            public readonly Image<Rgba32> Classic_Icon_DISBTN;
            public readonly Image<Rgba32> Classic_Icon_DISPAS;
            public readonly Image<Rgba32> Classic_Icon_DISATC;
            public readonly Image<Rgba32> Reforged_Icon_BTN;
            public readonly Image<Rgba32> Reforged_Icon_PAS;
            public readonly Image<Rgba32> Reforged_Icon_ATC;
            public readonly Image<Rgba32> Reforged_Icon_Infocard;
            public readonly Image<Rgba32> Reforged_Icon_Infocard_Upgrade;
            public readonly Image<Rgba32> Reforged_Icon_DISBTN;
            public readonly Image<Rgba32> Reforged_Icon_DISPAS;
            public readonly Image<Rgba32> Reforged_Icon_DISATC;

            public Borders()
            {
                string dir = Path.Combine(AppContext.BaseDirectory, "Resources");
                Image<Rgba32> Load(string fileName) => Image.Load<Rgba32>(Path.Combine(dir, fileName));

                Classic_Icon_BTN = Load("Icon_Border.png");
                Classic_Icon_PAS = Load("Icon_Border_Passive.png");
                Classic_Icon_ATC = Load("Icon_Border_Autocast.png");
                Classic_Icon_Infocard = Load("Icon_Border_Attack.png");
                Classic_Icon_Infocard_Upgrade = Load("Icon_Border_Attack_Upgrade.png");
                Classic_Icon_DISBTN = Load("Icon_Border_Disabled.png");
                Classic_Icon_DISPAS = Classic_Icon_DISBTN;
                Classic_Icon_DISATC = Classic_Icon_DISBTN;
                Reforged_Icon_BTN = Load("Reforged_Icon_Border_Button.png");
                Reforged_Icon_PAS = Load("Reforged_Icon_Border_Passive.png");
                Reforged_Icon_ATC = Load("Reforged_Icon_Border_Autocast.png");
                Reforged_Icon_Infocard = Load("Reforged_Icon_Border_Attack.png");
                Reforged_Icon_Infocard_Upgrade = Load("Reforged_Icon_Border_Attack_Upgrade.png");
                Reforged_Icon_DISBTN = Load("Reforged_Icon_Border_Disabled.png");
                Reforged_Icon_DISPAS = Load("Reforged_Icon_Border_Passive_Disabled.png");
                Reforged_Icon_DISATC = Reforged_Icon_DISBTN;
            }
        }

        private static readonly Lazy<Borders> borders = new Lazy<Borders>(() => new Borders());

        private readonly BorderModeEnum graphicsMode;

        public WC3IconFactory(BorderModeEnum graphicsMode)
        {
            this.graphicsMode = graphicsMode;
        }

        internal Image<Rgba32> GetBorder(IconType iconType)
        {
            Borders b = borders.Value;
            bool classic = graphicsMode == BorderModeEnum.Classic;

            switch (iconType)
            {
                case IconType.BTN:
                    return classic ? b.Classic_Icon_BTN : b.Reforged_Icon_BTN;
                case IconType.PAS:
                    return classic ? b.Classic_Icon_PAS : b.Reforged_Icon_PAS;
                case IconType.ATC:
                    return classic ? b.Classic_Icon_ATC : b.Reforged_Icon_ATC;
                case IconType.DISBTN:
                    return classic ? b.Classic_Icon_DISBTN : b.Reforged_Icon_DISBTN;
                case IconType.DISPAS:
                    return classic ? b.Classic_Icon_DISPAS : b.Reforged_Icon_DISPAS;
                case IconType.DISATC:
                    return classic ? b.Classic_Icon_DISATC : b.Reforged_Icon_DISATC;
                case IconType.ATT:
                    return classic ? b.Classic_Icon_Infocard : b.Reforged_Icon_Infocard;
                case IconType.UPG:
                    return classic ? b.Classic_Icon_Infocard_Upgrade : b.Reforged_Icon_Infocard_Upgrade;
                default:
                    return b.Classic_Icon_BTN;
            }
        }
    }
}
