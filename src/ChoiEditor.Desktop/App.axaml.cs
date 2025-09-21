using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ChoiEditor.Core.Services;
using ChoiEditor.UI.ViewModels;
using ChoiEditor.UI.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ChoiEditor.Desktop;

/// <summary>
/// アプリケーションクラス
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// 初期化
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// フレームワーク初期化完了時の処理
    /// </summary>
    /// <param name="e">イベント引数</param>
    public override void OnFrameworkInitializationCompleted()
    {
        // 依存性注入コンテナの設定
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // メインウィンドウの作成
            var mainViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow(mainViewModel);
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// サービスの設定
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    private static void ConfigureServices(IServiceCollection services)
    {
        // ログの設定
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // Core Servicesの登録
        services.AddSingleton<IConfigurationService, ConfigurationService>();
        services.AddSingleton<IRecentFileService, RecentFileService>();
        services.AddSingleton<IFileService, FileService>();

        // ViewModelsの登録
        services.AddTransient<MainWindowViewModel>();
    }

}
