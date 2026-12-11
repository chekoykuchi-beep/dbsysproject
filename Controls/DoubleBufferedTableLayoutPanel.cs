namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// TableLayoutPanel with double buffering enabled to avoid repaint flicker
/// and stale back-buffer fragments during resize and module switching.
/// </summary>
public class DoubleBufferedTableLayoutPanel : TableLayoutPanel
{
    public DoubleBufferedTableLayoutPanel()
    {
        DoubleBuffered = true;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
    }
}
