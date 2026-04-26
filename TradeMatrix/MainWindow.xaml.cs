using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using TradeMatrix.ViewModels;

namespace TradeMatrix;

public partial class MainWindow : Window
{
    private const double DrawerWidth = 340;

    private MainViewModel? _drawerVm;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        DataContextChanged += OnDataContextChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => HookDrawer();

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e) => HookDrawer();

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_drawerVm != null)
            _drawerVm.PropertyChanged -= OnVmPropertyChanged;
        _drawerVm = null;
    }

    private void HookDrawer()
    {
        if (_drawerVm != null)
            _drawerVm.PropertyChanged -= OnVmPropertyChanged;

        _drawerVm = DataContext as MainViewModel;
        if (_drawerVm == null)
            return;

        _drawerVm.PropertyChanged += OnVmPropertyChanged;
        ProfileDrawerTransform.BeginAnimation(TranslateTransform.XProperty, null);
        ProfileDrawerTransform.X = _drawerVm.IsProfileDrawerOpen ? 0 : DrawerWidth;
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not MainViewModel vm)
            return;

        if (e.PropertyName == nameof(MainViewModel.IsAuthenticated) && !vm.IsAuthenticated)
        {
            ProfileDrawerTransform.BeginAnimation(TranslateTransform.XProperty, null);
            ProfileDrawerTransform.X = DrawerWidth;
            return;
        }

        if (e.PropertyName == nameof(MainViewModel.IsProfileDrawerOpen))
            AnimateDrawer(vm.IsProfileDrawerOpen);
    }

    private void AnimateDrawer(bool open)
    {
        var anim = new DoubleAnimation
        {
            To = open ? 0 : DrawerWidth,
            Duration = TimeSpan.FromMilliseconds(220),
            EasingFunction = new QuadraticEase
            {
                EasingMode = open ? EasingMode.EaseOut : EasingMode.EaseIn
            }
        };
        ProfileDrawerTransform.BeginAnimation(TranslateTransform.XProperty, anim);
    }
}
