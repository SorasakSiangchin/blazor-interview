using MudBlazor;

namespace BlazorInterview.Themes;

/// <summary>
/// Centralized theme configuration for the Blazor Interview application.
/// Provides a custom MudBlazor theme with purple-blue primary and green secondary colors.
/// </summary>
public static class CustomTheme
{
    /// <summary>
    /// Gets the custom MudTheme configuration with professional color palette and typography.
    /// </summary>
    public static MudTheme Theme { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            // Primary: Purple-blue gradient base color
            Primary = "#677EEA",
            PrimaryDarken = "#5568D3",
            PrimaryLighten = "#8596F2",
            PrimaryContrastText = "#FFFFFF",

            // Secondary: Green for action buttons
            Secondary = "#10B981",
            SecondaryDarken = "#059669",
            SecondaryLighten = "#34D399",
            SecondaryContrastText = "#FFFFFF",

            // Tertiary: Purple accent (for the gradient)
            Tertiary = "#764BA2",
            TertiaryDarken = "#5F3C82",
            TertiaryLighten = "#9370C1",
            TertiaryContrastText = "#FFFFFF",

            // Background colors
            Background = "#FFFFFF",
            BackgroundGray = "#F9FAFB",
            BackgroundGrey = "#F9FAFB",
            Surface = "#FFFFFF",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#1F2937",
            DrawerIcon = "#6B7280",

            // AppBar colors
            AppbarBackground = "#677EEA",
            AppbarText = "#FFFFFF",

            // Text colors
            TextPrimary = "#1F2937",
            TextSecondary = "#6B7280",
            TextDisabled = "#9CA3AF",

            // Action colors
            ActionDefault = "#6B7280",
            ActionDisabled = "#D1D5DB",
            ActionDisabledBackground = "#F3F4F6",

            // Divider
            Divider = "#E5E7EB",
            DividerLight = "#F3F4F6",

            // Tables
            TableLines = "#E5E7EB",
            TableStriped = "#F9FAFB",
            TableHover = "rgba(103, 126, 234, 0.04)",

            // Hover effects
            HoverOpacity = 0.06,

            // Other semantic colors
            Info = "#3B82F6",
            InfoDarken = "#2563EB",
            InfoLighten = "#60A5FA",
            InfoContrastText = "#FFFFFF",

            Success = "#10B981",
            SuccessDarken = "#059669",
            SuccessLighten = "#34D399",
            SuccessContrastText = "#FFFFFF",

            Warning = "#F59E0B",
            WarningDarken = "#D97706",
            WarningLighten = "#FBBF24",
            WarningContrastText = "#FFFFFF",

            Error = "#EF4444",
            ErrorDarken = "#DC2626",
            ErrorLighten = "#F87171",
            ErrorContrastText = "#FFFFFF",

            Dark = "#1F2937",
            DarkDarken = "#111827",
            DarkLighten = "#374151",
            DarkContrastText = "#FFFFFF",

            // Overlay
            OverlayDark = "rgba(33, 33, 33, 0.4980392156862745)",
            OverlayLight = "rgba(255, 255, 255, 0.4980392156862745)"
        },

        PaletteDark = new PaletteDark
        {
            // Primary: Purple-blue gradient base color
            Primary = "#8596F2",
            PrimaryDarken = "#677EEA",
            PrimaryLighten = "#A5B4F5",
            PrimaryContrastText = "#FFFFFF",

            // Secondary: Green for action buttons
            Secondary = "#34D399",
            SecondaryDarken = "#10B981",
            SecondaryLighten = "#6EE7B7",
            SecondaryContrastText = "#FFFFFF",

            // Tertiary: Purple accent
            Tertiary = "#9370C1",
            TertiaryDarken = "#764BA2",
            TertiaryLighten = "#B298D4",
            TertiaryContrastText = "#FFFFFF",

            // Background colors for dark mode
            Background = "#121212",
            BackgroundGray = "#1E1E1E",
            BackgroundGrey = "#1E1E1E",
            Surface = "#1E1E1E",
            DrawerBackground = "#1E1E1E",
            DrawerText = "#E5E7EB",
            DrawerIcon = "#9CA3AF",

            // AppBar colors
            AppbarBackground = "#677EEA",
            AppbarText = "#FFFFFF",

            // Text colors
            TextPrimary = "#E5E7EB",
            TextSecondary = "#9CA3AF",
            TextDisabled = "#6B7280",

            // Action colors
            ActionDefault = "#9CA3AF",
            ActionDisabled = "#4B5563",
            ActionDisabledBackground = "#374151",

            // Divider
            Divider = "#374151",
            DividerLight = "#4B5563",

            // Tables
            TableLines = "#374151",
            TableStriped = "#1E1E1E",
            TableHover = "rgba(133, 150, 242, 0.08)",

            // Hover effects
            HoverOpacity = 0.08,

            // Other semantic colors
            Info = "#60A5FA",
            InfoDarken = "#3B82F6",
            InfoLighten = "#93C5FD",
            InfoContrastText = "#FFFFFF",

            Success = "#34D399",
            SuccessDarken = "#10B981",
            SuccessLighten = "#6EE7B7",
            SuccessContrastText = "#FFFFFF",

            Warning = "#FBBF24",
            WarningDarken = "#F59E0B",
            WarningLighten = "#FCD34D",
            WarningContrastText = "#000000",

            Error = "#F87171",
            ErrorDarken = "#EF4444",
            ErrorLighten = "#FCA5A5",
            ErrorContrastText = "#FFFFFF",

            Dark = "#E5E7EB",
            DarkDarken = "#D1D5DB",
            DarkLighten = "#F3F4F6",
            DarkContrastText = "#000000",

            // Overlay
            OverlayDark = "rgba(33, 33, 33, 0.4980392156862745)",
            OverlayLight = "rgba(255, 255, 255, 0.4980392156862745)"
        },

        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "8px",
            DrawerWidthLeft = "260px",
            DrawerWidthRight = "260px",
            AppbarHeight = "64px"
        },

        Typography = new Typography
        {
            Default = new Default
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "0.875rem",
                FontWeight = 400,
                LineHeight = 1.43,
                LetterSpacing = "0.01071em"
            },
            H1 = new H1
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "6rem",
                FontWeight = 300,
                LineHeight = 1.167,
                LetterSpacing = "-0.01562em"
            },
            H2 = new H2
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "3.75rem",
                FontWeight = 300,
                LineHeight = 1.2,
                LetterSpacing = "-0.00833em"
            },
            H3 = new H3
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "3rem",
                FontWeight = 400,
                LineHeight = 1.167,
                LetterSpacing = "0em"
            },
            H4 = new H4
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "2.125rem",
                FontWeight = 500,
                LineHeight = 1.235,
                LetterSpacing = "0.00735em"
            },
            H5 = new H5
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "1.5rem",
                FontWeight = 500,
                LineHeight = 1.334,
                LetterSpacing = "0em"
            },
            H6 = new H6
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "1.25rem",
                FontWeight = 600,
                LineHeight = 1.6,
                LetterSpacing = "0.0075em"
            },
            Body1 = new Body1
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "1rem",
                FontWeight = 400,
                LineHeight = 1.5,
                LetterSpacing = "0.00938em"
            },
            Body2 = new Body2
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "0.875rem",
                FontWeight = 400,
                LineHeight = 1.43,
                LetterSpacing = "0.01071em"
            },
            Button = new Button
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "0.875rem",
                FontWeight = 600,
                LineHeight = 1.75,
                LetterSpacing = "0.02857em",
                TextTransform = "uppercase"
            },
            Caption = new Caption
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "0.75rem",
                FontWeight = 400,
                LineHeight = 1.66,
                LetterSpacing = "0.03333em"
            },
            Subtitle1 = new Subtitle1
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "1rem",
                FontWeight = 500,
                LineHeight = 1.75,
                LetterSpacing = "0.00938em"
            },
            Subtitle2 = new Subtitle2
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "0.875rem",
                FontWeight = 600,
                LineHeight = 1.57,
                LetterSpacing = "0.00714em"
            },
            Overline = new Overline
            {
                FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                FontSize = "0.75rem",
                FontWeight = 500,
                LineHeight = 2.66,
                LetterSpacing = "0.08333em",
                TextTransform = "uppercase"
            }
        },

        Shadows = new Shadow
        {
            Elevation = new[]
            {
                "none",
                "0px 2px 1px -1px rgba(0,0,0,0.2),0px 1px 1px 0px rgba(0,0,0,0.14),0px 1px 3px 0px rgba(0,0,0,0.12)",
                "0px 3px 1px -2px rgba(0,0,0,0.2),0px 2px 2px 0px rgba(0,0,0,0.14),0px 1px 5px 0px rgba(0,0,0,0.12)",
                "0px 3px 3px -2px rgba(0,0,0,0.2),0px 3px 4px 0px rgba(0,0,0,0.14),0px 1px 8px 0px rgba(0,0,0,0.12)",
                "0px 2px 4px -1px rgba(0,0,0,0.2),0px 4px 5px 0px rgba(0,0,0,0.14),0px 1px 10px 0px rgba(0,0,0,0.12)",
                "0px 3px 5px -1px rgba(0,0,0,0.2),0px 5px 8px 0px rgba(0,0,0,0.14),0px 1px 14px 0px rgba(0,0,0,0.12)",
                "0px 3px 5px -1px rgba(0,0,0,0.2),0px 6px 10px 0px rgba(0,0,0,0.14),0px 1px 18px 0px rgba(0,0,0,0.12)",
                "0px 4px 5px -2px rgba(0,0,0,0.2),0px 7px 10px 1px rgba(0,0,0,0.14),0px 2px 16px 1px rgba(0,0,0,0.12)",
                "0px 5px 5px -3px rgba(0,0,0,0.2),0px 8px 10px 1px rgba(0,0,0,0.14),0px 3px 14px 2px rgba(0,0,0,0.12)",
                "0px 5px 6px -3px rgba(0,0,0,0.2),0px 9px 12px 1px rgba(0,0,0,0.14),0px 3px 16px 2px rgba(0,0,0,0.12)",
                "0px 6px 6px -3px rgba(0,0,0,0.2),0px 10px 14px 1px rgba(0,0,0,0.14),0px 4px 18px 3px rgba(0,0,0,0.12)",
                "0px 6px 7px -4px rgba(0,0,0,0.2),0px 11px 15px 1px rgba(0,0,0,0.14),0px 4px 20px 3px rgba(0,0,0,0.12)",
                "0px 7px 8px -4px rgba(0,0,0,0.2),0px 12px 17px 2px rgba(0,0,0,0.14),0px 5px 22px 4px rgba(0,0,0,0.12)",
                "0px 7px 8px -4px rgba(0,0,0,0.2),0px 13px 19px 2px rgba(0,0,0,0.14),0px 5px 24px 4px rgba(0,0,0,0.12)",
                "0px 7px 9px -4px rgba(0,0,0,0.2),0px 14px 21px 2px rgba(0,0,0,0.14),0px 5px 26px 4px rgba(0,0,0,0.12)",
                "0px 8px 9px -5px rgba(0,0,0,0.2),0px 15px 22px 2px rgba(0,0,0,0.14),0px 6px 28px 5px rgba(0,0,0,0.12)",
                "0px 8px 10px -5px rgba(0,0,0,0.2),0px 16px 24px 2px rgba(0,0,0,0.14),0px 6px 30px 5px rgba(0,0,0,0.12)",
                "0px 8px 11px -5px rgba(0,0,0,0.2),0px 17px 26px 2px rgba(0,0,0,0.14),0px 6px 32px 5px rgba(0,0,0,0.12)",
                "0px 9px 11px -5px rgba(0,0,0,0.2),0px 18px 28px 2px rgba(0,0,0,0.14),0px 7px 34px 6px rgba(0,0,0,0.12)",
                "0px 9px 12px -6px rgba(0,0,0,0.2),0px 19px 29px 2px rgba(0,0,0,0.14),0px 7px 36px 6px rgba(0,0,0,0.12)",
                "0px 10px 13px -6px rgba(0,0,0,0.2),0px 20px 31px 3px rgba(0,0,0,0.14),0px 8px 38px 7px rgba(0,0,0,0.12)",
                "0px 10px 13px -6px rgba(0,0,0,0.2),0px 21px 33px 3px rgba(0,0,0,0.14),0px 8px 40px 7px rgba(0,0,0,0.12)",
                "0px 10px 14px -6px rgba(0,0,0,0.2),0px 22px 35px 3px rgba(0,0,0,0.14),0px 8px 42px 7px rgba(0,0,0,0.12)",
                "0px 11px 14px -7px rgba(0,0,0,0.2),0px 23px 36px 3px rgba(0,0,0,0.14),0px 9px 44px 8px rgba(0,0,0,0.12)",
                "0px 11px 15px -7px rgba(0,0,0,0.2),0px 24px 38px 3px rgba(0,0,0,0.14),0px 9px 46px 8px rgba(0,0,0,0.12)"
            }
        },

        ZIndex = new ZIndex
        {
            Drawer = 1100,
            AppBar = 1200,
            Dialog = 1300,
            Popover = 1400,
            Snackbar = 1500,
            Tooltip = 1600
        }
    };

    /// <summary>
    /// CSS class for gradient header background (purple-blue gradient).
    /// </summary>
    public const string GradientHeaderClass = "gradient-header-bg";

    /// <summary>
    /// Inline style for gradient header background (purple-blue gradient).
    /// Use this for inline styling when CSS class is not available.
    /// </summary>
    public const string GradientHeaderStyle = "background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);";
}
