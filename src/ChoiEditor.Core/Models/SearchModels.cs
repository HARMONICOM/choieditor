namespace ChoiEditor.Core.Models;

/// <summary>
/// 検索オプション
/// </summary>
public class SearchOptions
{
    /// <summary>
    /// 検索テキスト
    /// </summary>
    public string SearchText { get; set; } = string.Empty;

    /// <summary>
    /// 置換テキスト
    /// </summary>
    public string ReplaceText { get; set; } = string.Empty;

    /// <summary>
    /// 正規表現を使用するか
    /// </summary>
    public bool UseRegularExpression { get; set; } = false;

    /// <summary>
    /// 大文字小文字を区別するか
    /// </summary>
    public bool CaseSensitive { get; set; } = false;

    /// <summary>
    /// 選択範囲内のみ検索するか
    /// </summary>
    public bool SearchInSelection { get; set; } = false;

    /// <summary>
    /// 検索方向
    /// </summary>
    public SearchDirection Direction { get; set; } = SearchDirection.Forward;
}

/// <summary>
/// 検索結果
/// </summary>
public class SearchResult
{
    /// <summary>
    /// 開始行
    /// </summary>
    public int StartLine { get; set; }

    /// <summary>
    /// 開始列
    /// </summary>
    public int StartColumn { get; set; }

    /// <summary>
    /// 終了行
    /// </summary>
    public int EndLine { get; set; }

    /// <summary>
    /// 終了列
    /// </summary>
    public int EndColumn { get; set; }

    /// <summary>
    /// マッチしたテキストの長さ
    /// </summary>
    public int Length { get; set; }

    /// <summary>
    /// マッチしたテキスト
    /// </summary>
    public string MatchedText { get; set; } = string.Empty;
}

/// <summary>
/// 検索方向
/// </summary>
public enum SearchDirection
{
    /// <summary>
    /// 前方検索
    /// </summary>
    Forward,

    /// <summary>
    /// 後方検索
    /// </summary>
    Backward
}
