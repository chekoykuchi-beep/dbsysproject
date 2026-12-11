namespace PawsAndPulseMedicalCare.Controls;

/// <summary>White button with a teal border for secondary actions.</summary>
public class SecondaryButton : RoundedButton
{
    public SecondaryButton()
    {
        NormalBackColor = Theme.CardBackground;
        HoverBackColor = Theme.TealTint;
        PressedBackColor = Theme.TealTintStrong;
        ForeColor = Theme.Primary;
        BorderColor = Theme.Primary;
        BorderWidth = 1;
        DisabledForeColor = Theme.MutedText;
    }
}
