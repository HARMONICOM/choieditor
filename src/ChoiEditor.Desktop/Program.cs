using Avalonia;
using Avalonia.ReactiveUI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ChoiEditor.Desktop;

/// <summary>
/// プログラムのエントリーポイント
/// </summary>
internal class Program
{
    /// <summary>
    /// メインメソッド
    /// </summary>
    /// <param name="args">コマンドライン引数</param>
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            // 未処理例外をログに出力
            Console.WriteLine($"未処理例外が発生しました: {ex}");
            throw;
        }
    }

    /// <summary>
    /// Avaloniaアプリケーションを構築
    /// </summary>
    /// <returns>AppBuilder</returns>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace()
            .UseReactiveUI();
}
