using System.Windows;
using System.Windows.Controls;
using TradeMatrix.ViewModels;

namespace TradeMatrix.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        DataContextChanged += OnDataContextChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => SyncPasswordFromViewModel();

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e) =>
        SyncPasswordFromViewModel();

    private void SyncPasswordFromViewModel()
    {
        if (DataContext is LoginViewModel vm)
            PasswordBox.Password = vm.Password;
    }

    private void PasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Password = PasswordBox.Password;
    }
}
