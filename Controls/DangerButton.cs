namespace PawsAndPulseMedicalCare.Controls;

/// <summary>White button with a red border for destructive actions.</summary>
public class DangerButton : RoundedButton
{
    public DangerButton()
    {
        NormalBackColor = Theme.CardBackground;
        HoverBackColor = Theme.DangerBackground;
        PressedBackColor = Theme.DangerBorder;
        ForeColor = Theme.Danger;
        BorderColor = Theme.Danger;
        BorderWidth = 1;
        DisabledForeColor = Theme.MutedText;
    }
}
