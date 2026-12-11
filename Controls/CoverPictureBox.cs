using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// PictureBox that fills its bounds with a cover-fit image and optional teal overlay.
/// The image is painted in OnPaint so transparent child labels remain readable.
/// </summary>
public class CoverPictureBox : PictureBox
{
    private Color _overlayColor = Color.FromArgb(165, 11, 79, 74);

    public CoverPictureBox()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        SizeMode = PictureBoxSizeMode.Zoom;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color OverlayColor
    {
        get => _overlayColor;
        set
        {
            if (_overlayColor == value) return;
            _overlayColor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs pe)
    {
        Graphics graphics = pe.Graphics;

        using (SolidBrush background = new(BackColor))
        {
            graphics.FillRectangle(background, ClientRectangle);
        }

        if (Image is not null && ClientSize.Width > 0 && ClientSize.Height > 0)
        {
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.SmoothingMode = SmoothingMode.HighQuality;

            float scale = Math.Max(
                (float)ClientSize.Width / Image.Width,
                (float)ClientSize.Height / Image.Height);

            int width = (int)Math.Ceiling(Image.Width * scale);
            int height = (int)Math.Ceiling(Image.Height * scale);
            int x = (ClientSize.Width - width) / 2;
            int y = (ClientSize.Height - height) / 2;

            graphics.DrawImage(Image, new Rectangle(x, y, width, height));
        }

        if (OverlayColor.A > 0)
        {
            using SolidBrush overlay = new(OverlayColor);
            graphics.FillRectangle(overlay, ClientRectangle);
        }
    }
}
