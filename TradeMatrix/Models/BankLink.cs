using CommunityToolkit.Mvvm.ComponentModel;

namespace TradeMatrix.Models;

public partial class BankLink : ObservableObject
{
    [ObservableProperty]
    private string _bankName = string.Empty;

    [ObservableProperty]
    private string _accountMask = string.Empty;

    [ObservableProperty]
    private bool _autopayEnabled;
}
