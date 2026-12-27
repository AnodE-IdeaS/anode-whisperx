// The application object: F-UI "mineral matte" design system on Avalonia Fluent.
// Quiet grey-green surfaces, 5 muted [light, dark] accent pairs, hairline borders
// instead of heavy chrome, and compact 13px Inter + Vazirmatn typography.

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace WhisperLite.App
{
    public class App : Application
    {
        public static string[] Args = new string[0];
        public static bool Demo;

        readonly FluentTheme fluent = new FluentTheme();
        readonly ColorPaletteResources lightPalette = new ColorPaletteResources();
        readonly ColorPaletteResources darkPalette = new ColorPaletteResources();

        // Mutable accent brushes so switching accent repaints immediately in both themes.
        readonly SolidColorBrush lightAcc = new SolidColorBrush(Color.Parse("#4C7A8C"));
        readonly SolidColorBrush lightAccHover = new SolidColorBrush(Color.Parse("#416979"));
        readonly SolidColorBrush lightAccSoft = new SolidColorBrush(Color.Parse("#4C7A8C"), 0.15);
        readonly SolidColorBrush lightAccSoftHover = new SolidColorBrush(Color.Parse("#4C7A8C"), 0.22);
        readonly SolidColorBrush lightAccBorder = new SolidColorBrush(Color.Parse("#4C7A8C"), 0.42);

        readonly SolidColorBrush darkAcc = new SolidColorBrush(Color.Parse("#7FA6B5"));
        readonly SolidColorBrush darkAccHover = new SolidColorBrush(Color.Parse("#91B4C2"));
        readonly SolidColorBrush darkAccSoft = new SolidColorBrush(Color.Parse("#7FA6B5"), 0.16);
        readonly SolidColorBrush darkAccSoftHover = new SolidColorBrush(Color.Parse("#7FA6B5"), 0.24);
        readonly SolidColorBrush darkAccBorder = new SolidColorBrush(Color.Parse("#7FA6B5"), 0.44);

        public override void Initialize()
        {
            Name = "AnodE WhisperX";

            lightPalette.RegionColor = Color.Parse("#F1F2EF");
            darkPalette.RegionColor = Color.Parse("#1F2124");
            fluent.Palettes[ThemeVariant.Light] = lightPalette;
            fluent.Palettes[ThemeVariant.Dark] = darkPalette;
            Styles.Add(fluent);

            var light = new ResourceDictionary
            {
                // F-UI mineral matte light surfaces
                ["AppBackground"] = new SolidColorBrush(Color.Parse("#F1F2EF")),
                ["CardBackground"] = new SolidColorBrush(Color.Parse("#FAFAF8")),
                ["FieldBackground"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["SidebarBackground"] = new SolidColorBrush(Color.Parse("#E4E7E3")),
                ["CardBorder"] = new SolidColorBrush(Color.Parse("#17202326")),      // rgba(32,35,38,0.09)
                ["FieldBorder"] = new SolidColorBrush(Color.Parse("#24202326")),     // rgba(32,35,38,0.14)
                ["FieldBorderHover"] = new SolidColorBrush(Color.Parse("#3D202326")),
                ["InkPrimary"] = new SolidColorBrush(Color.Parse("#202326")),
                ["InkSecondary"] = new SolidColorBrush(Color.Parse("#62676D")),
                ["InkTertiary"] = new SolidColorBrush(Color.Parse("#84888C")),
                ["HoverFill"] = new SolidColorBrush(Color.Parse("#0E202326")),       // 5.5%
                ["SubtleFill"] = new SolidColorBrush(Color.Parse("#1C202326")),      // 11%
                ["SidebarShadow"] = BoxShadows.Parse("0 1 2 0 #0A202326, 0 6 20 0 #0F202326"),

                // Accent & semantic tones (exact F-UI light tokens)
                ["AccentBrush"] = lightAcc,
                ["AccentHoverBrush"] = lightAccHover,
                ["AccentOnBrush"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["AccentSoftBrush"] = lightAccSoft,
                ["AccentSoftHoverBrush"] = lightAccSoftHover,
                ["AccentBorderBrush"] = lightAccBorder,
                ["SuccessBrush"] = new SolidColorBrush(Color.Parse("#6F9273")),
                ["SuccessSoftBrush"] = new SolidColorBrush(Color.Parse("#246F9273")),
                ["WarningBrush"] = new SolidColorBrush(Color.Parse("#B98F45")),
                ["WarningSoftBrush"] = new SolidColorBrush(Color.Parse("#24B98F45")),
                ["ErrorBrush"] = new SolidColorBrush(Color.Parse("#B1625B")),
                ["ErrorSoftBrush"] = new SolidColorBrush(Color.Parse("#24B1625B")),
                ["InfoBrush"] = new SolidColorBrush(Color.Parse("#5C7FA0")),
                ["InfoSoftBrush"] = new SolidColorBrush(Color.Parse("#245C7FA0")),

                // Fluent control overrides so native controls match F-UI seamlessly
                ["ComboBoxBackground"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["ComboBoxBackgroundPointerOver"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["ComboBoxBackgroundPressed"] = new SolidColorBrush(Color.Parse("#FAFAF8")),
                ["ComboBoxBorderBrush"] = new SolidColorBrush(Color.Parse("#24202326")),
                ["ComboBoxBorderBrushPointerOver"] = new SolidColorBrush(Color.Parse("#3D202326")),
                ["ComboBoxDropDownBackground"] = new SolidColorBrush(Color.Parse("#FAFAF8")),
                ["ComboBoxDropDownBorderBrush"] = new SolidColorBrush(Color.Parse("#1F202326")),
                ["ComboBoxForeground"] = new SolidColorBrush(Color.Parse("#202326")),
                ["ComboBoxPlaceHolderForeground"] = new SolidColorBrush(Color.Parse("#62676D")),

                ["ToggleButtonBackground"] = new SolidColorBrush(Color.Parse("#0E202326")),
                ["ToggleButtonBackgroundPointerOver"] = new SolidColorBrush(Color.Parse("#1C202326")),
                ["ToggleButtonBackgroundPressed"] = new SolidColorBrush(Color.Parse("#24202326")),
                ["ToggleButtonBorderBrush"] = new SolidColorBrush(Color.Parse("#17202326")),
                ["ToggleButtonBorderBrushPointerOver"] = new SolidColorBrush(Color.Parse("#24202326")),
                ["ToggleButtonForeground"] = new SolidColorBrush(Color.Parse("#62676D")),
                ["ToggleButtonForegroundPointerOver"] = new SolidColorBrush(Color.Parse("#202326")),
                ["ToggleButtonBackgroundChecked"] = lightAccSoft,
                ["ToggleButtonBackgroundCheckedPointerOver"] = lightAccSoftHover,
                ["ToggleButtonBackgroundCheckedPressed"] = lightAccSoftHover,
                ["ToggleButtonBorderBrushChecked"] = lightAccBorder,
                ["ToggleButtonBorderBrushCheckedPointerOver"] = lightAccBorder,
                ["ToggleButtonForegroundChecked"] = lightAcc,
                ["ToggleButtonForegroundCheckedPointerOver"] = lightAcc,

                ["ToggleSwitchFillOn"] = lightAcc,
                ["ToggleSwitchFillOnPointerOver"] = lightAccHover,
                ["ToggleSwitchFillOnPressed"] = lightAccHover,
                ["ToggleSwitchKnobFillOn"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["ToggleSwitchKnobFillOnPointerOver"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["ToggleSwitchFillOff"] = new SolidColorBrush(Color.Parse("#33202326")),
                ["ToggleSwitchFillOffPointerOver"] = new SolidColorBrush(Color.Parse("#45202326")),
                ["ToggleSwitchStrokeOff"] = Brushes.Transparent,
                ["ToggleSwitchStrokeOffPointerOver"] = Brushes.Transparent,
                ["ToggleSwitchKnobFillOff"] = new SolidColorBrush(Color.Parse("#FAFAF8")),
                ["ToggleSwitchKnobFillOffPointerOver"] = new SolidColorBrush(Color.Parse("#FFFFFF")),

                ["CheckBoxCheckBackgroundFillChecked"] = lightAcc,
                ["CheckBoxCheckBackgroundFillCheckedPointerOver"] = lightAccHover,
                ["CheckBoxCheckBackgroundStrokeChecked"] = lightAcc,
                ["CheckBoxCheckGlyphForegroundChecked"] = new SolidColorBrush(Color.Parse("#FFFFFF")),
                ["CheckBoxCheckBackgroundStrokeUnchecked"] = new SolidColorBrush(Color.Parse("#47202326")),

                ["ProgressBarForeground"] = lightAcc,
                ["ProgressBarBackground"] = new SolidColorBrush(Color.Parse("#1A202326")),

                ["FlyoutPresenterBackground"] = new SolidColorBrush(Color.Parse("#FAFAF8")),
                ["FlyoutPresenterBorderBrush"] = new SolidColorBrush(Color.Parse("#1F202326")),
                ["MenuFlyoutPresenterBackground"] = new SolidColorBrush(Color.Parse("#FAFAF8")),
                ["MenuFlyoutPresenterBorderBrush"] = new SolidColorBrush(Color.Parse("#1F202326")),
                ["ToolTipBackground"] = new SolidColorBrush(Color.Parse("#26292C")),
                ["ToolTipForeground"] = new SolidColorBrush(Color.Parse("#E6E7E4")),
                ["ToolTipBorderBrush"] = new SolidColorBrush(Color.Parse("#1FFFFFFF")),

                ["SystemControlHighlightListLowBrush"] = new SolidColorBrush(Color.Parse("#0E202326")),
                ["SystemControlHighlightListMediumBrush"] = lightAccSoft,
                ["SystemControlHighlightListAccentLowBrush"] = lightAccSoft,
                ["SystemControlHighlightListAccentMediumBrush"] = lightAccSoftHover,
            };

            var dark = new ResourceDictionary
            {
                // F-UI mineral matte dark surfaces
                ["AppBackground"] = new SolidColorBrush(Color.Parse("#1F2124")),
                ["CardBackground"] = new SolidColorBrush(Color.Parse("#26292C")),
                ["FieldBackground"] = new SolidColorBrush(Color.Parse("#2F3236")),
                ["SidebarBackground"] = new SolidColorBrush(Color.Parse("#2A2D31")),
                ["CardBorder"] = new SolidColorBrush(Color.Parse("#13FFFFFF")),      // rgba(255,255,255,0.075)
                ["FieldBorder"] = new SolidColorBrush(Color.Parse("#24FFFFFF")),     // rgba(255,255,255,0.14)
                ["FieldBorderHover"] = new SolidColorBrush(Color.Parse("#3DFFFFFF")),
                ["InkPrimary"] = new SolidColorBrush(Color.Parse("#E6E7E4")),
                ["InkSecondary"] = new SolidColorBrush(Color.Parse("#A0A5AA")),
                ["InkTertiary"] = new SolidColorBrush(Color.Parse("#7B8086")),
                ["HoverFill"] = new SolidColorBrush(Color.Parse("#0FFFFFFF")),       // 6%
                ["SubtleFill"] = new SolidColorBrush(Color.Parse("#1CFFFFFF")),      // 11%
                ["SidebarShadow"] = BoxShadows.Parse("0 1 2 0 #33000000, 0 6 20 0 #40000000"),

                // Accent & semantic tones (exact F-UI dark tokens)
                ["AccentBrush"] = darkAcc,
                ["AccentHoverBrush"] = darkAccHover,
                ["AccentOnBrush"] = new SolidColorBrush(Color.Parse("#15191B")),
                ["AccentSoftBrush"] = darkAccSoft,
                ["AccentSoftHoverBrush"] = darkAccSoftHover,
                ["AccentBorderBrush"] = darkAccBorder,
                ["SuccessBrush"] = new SolidColorBrush(Color.Parse("#8DB092")),
                ["SuccessSoftBrush"] = new SolidColorBrush(Color.Parse("#268DB092")),
                ["WarningBrush"] = new SolidColorBrush(Color.Parse("#CFAA66")),
                ["WarningSoftBrush"] = new SolidColorBrush(Color.Parse("#26CFAA66")),
                ["ErrorBrush"] = new SolidColorBrush(Color.Parse("#CC847C")),
                ["ErrorSoftBrush"] = new SolidColorBrush(Color.Parse("#26CC847C")),
                ["InfoBrush"] = new SolidColorBrush(Color.Parse("#86A6C4")),
                ["InfoSoftBrush"] = new SolidColorBrush(Color.Parse("#2686A6C4")),

                // Fluent control overrides for dark mineral matte
                ["ComboBoxBackground"] = new SolidColorBrush(Color.Parse("#2F3236")),
                ["ComboBoxBackgroundPointerOver"] = new SolidColorBrush(Color.Parse("#34383D")),
                ["ComboBoxBackgroundPressed"] = new SolidColorBrush(Color.Parse("#26292C")),
                ["ComboBoxBorderBrush"] = new SolidColorBrush(Color.Parse("#24FFFFFF")),
                ["ComboBoxBorderBrushPointerOver"] = new SolidColorBrush(Color.Parse("#3DFFFFFF")),
                ["ComboBoxDropDownBackground"] = new SolidColorBrush(Color.Parse("#26292C")),
                ["ComboBoxDropDownBorderBrush"] = new SolidColorBrush(Color.Parse("#1FFFFFFF")),
                ["ComboBoxForeground"] = new SolidColorBrush(Color.Parse("#E6E7E4")),
                ["ComboBoxPlaceHolderForeground"] = new SolidColorBrush(Color.Parse("#A0A5AA")),

                ["ToggleButtonBackground"] = new SolidColorBrush(Color.Parse("#0FFFFFFF")),
                ["ToggleButtonBackgroundPointerOver"] = new SolidColorBrush(Color.Parse("#1CFFFFFF")),
                ["ToggleButtonBackgroundPressed"] = new SolidColorBrush(Color.Parse("#24FFFFFF")),
                ["ToggleButtonBorderBrush"] = new SolidColorBrush(Color.Parse("#14FFFFFF")),
                ["ToggleButtonBorderBrushPointerOver"] = new SolidColorBrush(Color.Parse("#24FFFFFF")),
                ["ToggleButtonForeground"] = new SolidColorBrush(Color.Parse("#A0A5AA")),
                ["ToggleButtonForegroundPointerOver"] = new SolidColorBrush(Color.Parse("#E6E7E4")),
                ["ToggleButtonBackgroundChecked"] = darkAccSoft,
                ["ToggleButtonBackgroundCheckedPointerOver"] = darkAccSoftHover,
                ["ToggleButtonBackgroundCheckedPressed"] = darkAccSoftHover,
                ["ToggleButtonBorderBrushChecked"] = darkAccBorder,
                ["ToggleButtonBorderBrushCheckedPointerOver"] = darkAccBorder,
                ["ToggleButtonForegroundChecked"] = darkAcc,
                ["ToggleButtonForegroundCheckedPointerOver"] = darkAcc,

                ["ToggleSwitchFillOn"] = darkAcc,
                ["ToggleSwitchFillOnPointerOver"] = darkAccHover,
                ["ToggleSwitchFillOnPressed"] = darkAccHover,
                ["ToggleSwitchKnobFillOn"] = new SolidColorBrush(Color.Parse("#15191B")),
                ["ToggleSwitchKnobFillOnPointerOver"] = new SolidColorBrush(Color.Parse("#15191B")),
                ["ToggleSwitchFillOff"] = new SolidColorBrush(Color.Parse("#33FFFFFF")),
                ["ToggleSwitchFillOffPointerOver"] = new SolidColorBrush(Color.Parse("#45FFFFFF")),
                ["ToggleSwitchStrokeOff"] = Brushes.Transparent,
                ["ToggleSwitchStrokeOffPointerOver"] = Brushes.Transparent,
                ["ToggleSwitchKnobFillOff"] = new SolidColorBrush(Color.Parse("#C5C9CE")),
                ["ToggleSwitchKnobFillOffPointerOver"] = new SolidColorBrush(Color.Parse("#E6E7E4")),

                ["CheckBoxCheckBackgroundFillChecked"] = darkAcc,
                ["CheckBoxCheckBackgroundFillCheckedPointerOver"] = darkAccHover,
                ["CheckBoxCheckBackgroundStrokeChecked"] = darkAcc,
                ["CheckBoxCheckGlyphForegroundChecked"] = new SolidColorBrush(Color.Parse("#15191B")),
                ["CheckBoxCheckBackgroundStrokeUnchecked"] = new SolidColorBrush(Color.Parse("#47FFFFFF")),

                ["ProgressBarForeground"] = darkAcc,
                ["ProgressBarBackground"] = new SolidColorBrush(Color.Parse("#1AFFFFFF")),

                ["FlyoutPresenterBackground"] = new SolidColorBrush(Color.Parse("#26292C")),
                ["FlyoutPresenterBorderBrush"] = new SolidColorBrush(Color.Parse("#1FFFFFFF")),
                ["MenuFlyoutPresenterBackground"] = new SolidColorBrush(Color.Parse("#26292C")),
                ["MenuFlyoutPresenterBorderBrush"] = new SolidColorBrush(Color.Parse("#1FFFFFFF")),
                ["ToolTipBackground"] = new SolidColorBrush(Color.Parse("#181A1C")),
                ["ToolTipForeground"] = new SolidColorBrush(Color.Parse("#E6E7E4")),
                ["ToolTipBorderBrush"] = new SolidColorBrush(Color.Parse("#24FFFFFF")),

                ["SystemControlHighlightListLowBrush"] = new SolidColorBrush(Color.Parse("#0FFFFFFF")),
                ["SystemControlHighlightListMediumBrush"] = darkAccSoft,
                ["SystemControlHighlightListAccentLowBrush"] = darkAccSoft,
                ["SystemControlHighlightListAccentMediumBrush"] = darkAccSoftHover,
            };

            var res = new ResourceDictionary();
            res.ThemeDictionaries[ThemeVariant.Light] = light;
            res.ThemeDictionaries[ThemeVariant.Dark] = dark;
            Resources.MergedDictionaries.Add(res);

            AddFuiStyles();
            SetAccent(MainWindow.Accents[0]);
        }

        void AddFuiStyles()
        {
            // Base 13px compact typography across the window
            Styles.Add(new Style(x => x.OfType<Window>())
            {
                Setters =
                {
                    new Setter(TemplatedControl.FontSizeProperty, 13.0),
                    new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("InkPrimary")),
                }
            });

            // Rounded outlined ComboBox (8px radius, 32px compact height, 13px type)
            Styles.Add(new Style(x => x.OfType<ComboBox>())
            {
                Setters =
                {
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(8)),
                    new Setter(Layoutable.MinHeightProperty, 32.0),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(10, 5)),
                    new Setter(TemplatedControl.FontSizeProperty, 13.0),
                }
            });

            // Primary F-UI button (solid muted accent fill + high-contrast on-primary ink)
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-primary"))
            {
                Setters =
                {
                    new Setter(TemplatedControl.BackgroundProperty, new DynamicResourceExtension("AccentBrush")),
                    new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("AccentOnBrush")),
                    new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(0)),
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(8)),
                    new Setter(TemplatedControl.FontWeightProperty, FontWeight.SemiBold),
                    new Setter(TemplatedControl.FontSizeProperty, 13.0),
                    new Setter(Layoutable.MinHeightProperty, 32.0),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(14, 6)),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-primary").Class(":pointerover").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("AccentHoverBrush")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("AccentOnBrush")),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-primary").Class(":pressed").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("AccentHoverBrush")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("AccentOnBrush")),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-primary").Class(":disabled").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("AccentBrush")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("AccentOnBrush")),
                    new Setter(Visual.OpacityProperty, 0.42),
                }
            });

            // Quiet transparent toolbar icon button (.fui-toolbar .v-btn--icon)
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-icon"))
            {
                Setters =
                {
                    new Setter(TemplatedControl.BackgroundProperty, Brushes.Transparent),
                    new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("InkSecondary")),
                    new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(0)),
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(8)),
                    new Setter(Layoutable.WidthProperty, 32.0),
                    new Setter(Layoutable.HeightProperty, 32.0),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(0)),
                    new Setter(ContentControl.HorizontalContentAlignmentProperty, HorizontalAlignment.Center),
                    new Setter(ContentControl.VerticalContentAlignmentProperty, VerticalAlignment.Center),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-icon").Class(":pointerover").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("HoverFill")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("InkPrimary")),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-icon").Class("active"))
            {
                Setters =
                {
                    new Setter(TemplatedControl.BackgroundProperty, new DynamicResourceExtension("AccentSoftBrush")),
                    new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("AccentBrush")),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-icon").Class("active").Class(":pointerover").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("AccentSoftHoverBrush")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("AccentBrush")),
                }
            });

            // Secondary subtle ghost/outlined button (e.g. Edit word list, Dialog cancel)
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-ghost"))
            {
                Setters =
                {
                    new Setter(TemplatedControl.BackgroundProperty, new DynamicResourceExtension("HoverFill")),
                    new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("InkPrimary")),
                    new Setter(TemplatedControl.BorderBrushProperty, new DynamicResourceExtension("CardBorder")),
                    new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(1)),
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(8)),
                    new Setter(TemplatedControl.FontWeightProperty, FontWeight.Medium),
                    new Setter(TemplatedControl.FontSizeProperty, 12.5),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(10, 4)),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-ghost").Class(":pointerover").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("SubtleFill")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("InkPrimary")),
                }
            });

            // Sidebar nav/action item (.fui-si)
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-sidebtn"))
            {
                Setters =
                {
                    new Setter(TemplatedControl.BackgroundProperty, Brushes.Transparent),
                    new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("InkPrimary")),
                    new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(0)),
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(8)),
                    new Setter(TemplatedControl.FontSizeProperty, 13.0),
                    new Setter(TemplatedControl.FontWeightProperty, FontWeight.Medium),
                    new Setter(Layoutable.HeightProperty, 32.0),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(9, 0)),
                    new Setter(Layoutable.HorizontalAlignmentProperty, HorizontalAlignment.Stretch),
                    new Setter(ContentControl.HorizontalContentAlignmentProperty, HorizontalAlignment.Left),
                    new Setter(ContentControl.VerticalContentAlignmentProperty, VerticalAlignment.Center),
                }
            });
            Styles.Add(new Style(x => x.OfType<Button>().Class("fui-sidebtn").Class(":pointerover").Template().OfType<ContentPresenter>())
            {
                Setters =
                {
                    new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension("HoverFill")),
                    new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension("InkPrimary")),
                }
            });

            // Segmented / chip ToggleButton (.fui-seg)
            Styles.Add(new Style(x => x.OfType<ToggleButton>().Class("fui-seg"))
            {
                Setters =
                {
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(8)),
                    new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(1)),
                    new Setter(TemplatedControl.FontSizeProperty, 12.5),
                    new Setter(TemplatedControl.FontWeightProperty, FontWeight.Medium),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(10, 4)),
                    new Setter(Layoutable.MinHeightProperty, 28.0),
                }
            });

            // Queue ListBoxItem: full-bleed hairline rows without default clunky padding
            Styles.Add(new Style(x => x.OfType<ListBoxItem>())
            {
                Setters =
                {
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(0)),
                    new Setter(TemplatedControl.MarginProperty, new Thickness(0)),
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(0)),
                }
            });

            // Clean rounded Flyout presenter
            Styles.Add(new Style(x => x.OfType<FlyoutPresenter>())
            {
                Setters =
                {
                    new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(14)),
                    new Setter(TemplatedControl.PaddingProperty, new Thickness(14)),
                    new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(1)),
                }
            });
        }

        public void SetAccent((Color Light, Color Dark) pair)
        {
            lightPalette.Accent = pair.Light;
            darkPalette.Accent = pair.Dark;

            lightAcc.Color = pair.Light;
            lightAccHover.Color = Shade(pair.Light, -0.10);
            lightAccSoft.Color = pair.Light;
            lightAccSoftHover.Color = pair.Light;
            lightAccBorder.Color = pair.Light;

            darkAcc.Color = pair.Dark;
            darkAccHover.Color = Shade(pair.Dark, 0.10);
            darkAccSoft.Color = pair.Dark;
            darkAccSoftHover.Color = pair.Dark;
            darkAccBorder.Color = pair.Dark;
        }

        static Color Shade(Color c, double delta)
        {
            byte Adjust(byte ch)
            {
                double v = delta < 0 ? ch * (1.0 + delta) : ch + (255 - ch) * delta;
                return (byte)Math.Max(0, Math.Min(255, (int)Math.Round(v)));
            }
            return Color.FromArgb(c.A, Adjust(c.R), Adjust(c.G), Adjust(c.B));
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow(Args, null, Demo);
            base.OnFrameworkInitializationCompleted();
        }
    }
}
