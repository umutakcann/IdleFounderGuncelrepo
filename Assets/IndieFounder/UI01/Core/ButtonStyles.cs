using System;

namespace IndieFounder.UI01
{
    /// <summary>
    /// Button roles from Design System v1.1 §6. Pick by *function*, never by taste:
    /// Primary = commit/spend actions (Start, New Company, Publish, Hire, Purchase, Confirm Upgrade);
    /// Secondary = brand/feature actions (purple); Tertiary = Settings, Details, Back.
    /// </summary>
    public enum ButtonVariant { Primary, Secondary, Tertiary, Success, Warning, Danger, Gold }

    [Flags]
    public enum ControlState
    {
        Default = 0, Hover = 1, Pressed = 2, Selected = 4, Focused = 8, Disabled = 16, Locked = 32, Loading = 64, Error = 128,
    }

    public readonly struct ButtonPalette
    {
        public readonly string Background, Text, UssClass;
        public ButtonPalette(string bg, string text, string cls) { Background = bg; Text = text; UssClass = cls; }
    }

    public static class ButtonStyles
    {
        /// <summary>Corrected pairs (§7). Never white text on green / light red.</summary>
        public static ButtonPalette For(ButtonVariant v)
        {
            switch (v)
            {
                case ButtonVariant.Primary:   return new ButtonPalette(ColorTokens.PrimaryCta, ColorTokens.Background, "if-btn--primary");
                case ButtonVariant.Secondary: return new ButtonPalette(ColorTokens.BrandPurple, ColorTokens.White, "if-btn--secondary");
                case ButtonVariant.Tertiary:  return new ButtonPalette(ColorTokens.Neutral, ColorTokens.White, "if-btn--tertiary");
                case ButtonVariant.Success:   return new ButtonPalette(ColorTokens.Success, ColorTokens.Background, "if-btn--success");
                case ButtonVariant.Warning:   return new ButtonPalette(ColorTokens.Warning, ColorTokens.Background, "if-btn--warning");
                case ButtonVariant.Danger:    return new ButtonPalette(ColorTokens.Danger, ColorTokens.White, "if-btn--danger");
                case ButtonVariant.Gold:      return new ButtonPalette(ColorTokens.Gold, ColorTokens.Background, "if-btn--gold");
                default: throw new ArgumentOutOfRangeException(nameof(v));
            }
        }

        public static readonly ButtonVariant[] AllVariants = (ButtonVariant[])Enum.GetValues(typeof(ButtonVariant));

        /// <summary>A control can only be clicked when it is not disabled, locked or loading.</summary>
        public static bool IsInteractable(ControlState s) =>
            (s & (ControlState.Disabled | ControlState.Locked | ControlState.Loading)) == 0;

        /// <summary>USS state classes, e.g. "is-disabled". Hover/pressed/focus come from USS pseudo-classes.</summary>
        public static string StateClass(ControlState single)
        {
            switch (single)
            {
                case ControlState.Selected: return "is-selected";
                case ControlState.Disabled: return "is-disabled";
                case ControlState.Locked:   return "is-locked";
                case ControlState.Loading:  return "is-loading";
                case ControlState.Error:    return "is-error";
                case ControlState.Focused:  return "is-focused";
                case ControlState.Hover:    return "is-hover";
                case ControlState.Pressed:  return "is-pressed";
                default: return null;
            }
        }

        public static readonly ControlState[] SingleStates =
        {
            ControlState.Hover, ControlState.Pressed, ControlState.Selected, ControlState.Focused,
            ControlState.Disabled, ControlState.Locked, ControlState.Loading, ControlState.Error,
        };
    }
}
