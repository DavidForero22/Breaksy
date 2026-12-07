using System.Windows;

namespace Breaksy.Views;

/// <summary>
/// Warning window centered on screen (Strict interruption level).
/// Closes automatically when the block state ends.
/// </summary>
public partial class TimeUpWindow : Window
{
    public TimeUpWindow(bool canExtend)
    {
        InitializeComponent();

        MessageText.Text = Services.LocalizationService.Get(canExtend ? "timeup.can_extend" : "timeup.no_extend");
    }
}
