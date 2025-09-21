using Avalonia.Controls;
using ChoiEditor.UI.ViewModels;

namespace ChoiEditor.UI.Views;

/// <summary>
/// メインウィンドウ
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// ViewModelを設定したコンストラクタ
    /// </summary>
    /// <param name="viewModel">ViewModel</param>
    public MainWindow(MainWindowViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
