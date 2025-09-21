using ChoiEditor.Core.Models;

namespace ChoiEditor.Core.Services;

/// <summary>
/// 検索サービスのインターフェース
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// 全体を検索してすべての結果を取得
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <param name="options">検索オプション</param>
    /// <returns>検索結果一覧</returns>
    Task<List<SearchResult>> FindAllAsync(DocumentModel document, SearchOptions options);

    /// <summary>
    /// 次の検索結果を取得
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <param name="options">検索オプション</param>
    /// <param name="startLine">開始行</param>
    /// <param name="startColumn">開始列</param>
    /// <returns>検索結果</returns>
    Task<SearchResult?> FindNextAsync(DocumentModel document, SearchOptions options, int startLine, int startColumn);

    /// <summary>
    /// 前の検索結果を取得
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <param name="options">検索オプション</param>
    /// <param name="startLine">開始行</param>
    /// <param name="startColumn">開始列</param>
    /// <returns>検索結果</returns>
    Task<SearchResult?> FindPreviousAsync(DocumentModel document, SearchOptions options, int startLine, int startColumn);

    /// <summary>
    /// すべてを置換
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <param name="options">検索オプション</param>
    /// <returns>置換した件数</returns>
    Task<int> ReplaceAllAsync(DocumentModel document, SearchOptions options);

    /// <summary>
    /// 指定した検索結果を置換
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <param name="result">検索結果</param>
    /// <param name="replaceText">置換テキスト</param>
    /// <returns>置換成功フラグ</returns>
    Task<bool> ReplaceAsync(DocumentModel document, SearchResult result, string replaceText);
}

/// <summary>
/// テーマサービスのインターフェース
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// 現在のテーマ設定を取得
    /// </summary>
    /// <returns>テーマ設定</returns>
    ThemeSettings GetCurrentTheme();

    /// <summary>
    /// テーマを設定
    /// </summary>
    /// <param name="theme">テーマ設定</param>
    void SetTheme(ThemeSettings theme);

    /// <summary>
    /// テーマモードを変更
    /// </summary>
    /// <param name="mode">テーマモード</param>
    void SetThemeMode(ThemeMode mode);

    /// <summary>
    /// ライトテーマのデフォルト設定を取得
    /// </summary>
    /// <returns>ライトテーマ設定</returns>
    ThemeSettings GetLightTheme();

    /// <summary>
    /// ダークテーマのデフォルト設定を取得
    /// </summary>
    /// <returns>ダークテーマ設定</returns>
    ThemeSettings GetDarkTheme();

    /// <summary>
    /// テーマ変更イベント
    /// </summary>
    event EventHandler<ThemeChangedEventArgs>? ThemeChanged;
}

/// <summary>
/// テーマ変更イベント引数
/// </summary>
public class ThemeChangedEventArgs : EventArgs
{
    /// <summary>
    /// 新しいテーマ設定
    /// </summary>
    public ThemeSettings NewTheme { get; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="newTheme">新しいテーマ設定</param>
    public ThemeChangedEventArgs(ThemeSettings newTheme)
    {
        NewTheme = newTheme;
    }
}
