using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TradeMatrix.ViewModels;

namespace TradeMatrix.Views;

public partial class FeedView : UserControl
{
    public FeedView()
    {
        InitializeComponent();
        AddHandler(MediaElement.MediaEndedEvent, new RoutedEventHandler(OnReelMediaEnded), handledEventsToo: true);
        AddHandler(MediaElement.MediaFailedEvent, new RoutedEventHandler(OnReelMediaFailed), handledEventsToo: true);
    }

    private static void OnReelMediaEnded(object sender, RoutedEventArgs e)
    {
        if (sender is MediaElement me)
        {
            me.Position = TimeSpan.Zero;
            me.Play();
        }
    }

    private static void OnReelMediaFailed(object sender, RoutedEventArgs e)
    {
        if (sender is not MediaElement me)
            return;
        me.Opacity = 0.35;
        me.ToolTip = e is ExceptionRoutedEventArgs ex
            ? $"Video failed to load: {ex.ErrorException.Message}"
            : "Video failed to load.";
    }

    private void FeedView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is not FeedViewModel vm)
            return;

        if (ReelScroll is not { } sv)
            return;

        void SyncHeight()
        {
            var h = Math.Max(360, sv.ViewportHeight);
            if (System.Math.Abs(vm.ReelPanelHeight - h) > 0.5)
                vm.ReelPanelHeight = h;
        }

        SyncHeight();
        sv.SizeChanged += (_, _) => SyncHeight();
        sv.PreviewMouseWheel += (_, ev) => OnPreviewWheel(sv, vm, ev);
    }

    private static void OnPreviewWheel(ScrollViewer sv, FeedViewModel vm, MouseWheelEventArgs e)
    {
        var h = vm.ReelPanelHeight;
        if (h < 120)
            return;

        e.Handled = true;
        var maxOffset = sv.ScrollableHeight;
        var idx = (int)System.Math.Round(sv.VerticalOffset / h);
        var deltaIdx = e.Delta > 0 ? -1 : 1;
        var maxIdx = (int)System.Math.Floor(maxOffset / h + 1e-6);
        maxIdx = System.Math.Max(0, maxIdx);
        var newIdx = System.Math.Clamp(idx + deltaIdx, 0, maxIdx);
        var snapped = System.Math.Clamp(newIdx * h, 0, maxOffset);
        sv.ScrollToVerticalOffset(snapped);
    }
}
