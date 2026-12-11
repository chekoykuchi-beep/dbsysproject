namespace PawsAndPulseMedicalCare.Controls;

/// <summary>Teal filled primary action button.</summary>
public class PrimaryButton : RoundedButton
{
    public PrimaryButton()
    {
        NormalBackColor = Theme.Primary;
        HoverBackColor = Theme.PrimaryDark;
        PressedBackColor = Theme.PrimaryDeep;
        ForeColor = Color.White;
        BorderWidth = 0;
    }
}
