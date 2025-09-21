
namespace ChoiEditor.Core.Models;

/// <summary>
/// アプリケーションの設定を管理するクラス
/// </summary>
public class ApplicationSettings
{
    /// <summary>
    /// ウィンドウ設定
    /// </summary>
    public WindowSettings Window { get; set; } = new();

    /// <summary>
    /// エディター設定
    /// </summary>
    public EditorSettings Editor { get; set; } = new();

    /// <summary>
    /// テーマ設定
    /// </summary>
    public ThemeSettings Theme { get; set; } = new();

    /// <summary>
    /// 最近使用したファイル一覧
    /// </summary>
    public List<string> RecentFiles { get; set; } = new();
}

/// <summary>
/// ウィンドウの設定
/// </summary>
public class WindowSettings
{
    /// <summary>
    /// ウィンドウの幅
    /// </summary>
    public int Width { get; set; } = 800;

    /// <summary>
    /// ウィンドウの高さ
    /// </summary>
    public int Height { get; set; } = 600;

    /// <summary>
    /// ウィンドウのX座標（-1 = センター）
    /// </summary>
    public int X { get; set; } = -1;

    /// <summary>
    /// ウィンドウのY座標（-1 = センター）
    /// </summary>
    public int Y { get; set; } = -1;

    /// <summary>
    /// 前回のサイズを復元するか
    /// </summary>
    public bool RestoreSize { get; set; } = true;

    /// <summary>
    /// 前回の位置を復元するか
    /// </summary>
    public bool RestorePosition { get; set; } = true;

    /// <summary>
    /// ズーム倍率
    /// </summary>
    public double Zoom { get; set; } = 1.0;

    /// <summary>
    /// 透過率（0.0 = 不透過、1.0 = 完全透過）
    /// </summary>
    public double Transparency { get; set; } = 0.0;
}

/// <summary>
/// エディターの設定
/// </summary>
public class EditorSettings
{
    /// <summary>
    /// フォントファミリー
    /// </summary>
    public string FontFamily { get; set; } = "MS Gothic";

    /// <summary>
    /// フォントサイズ
    /// </summary>
    public double FontSize { get; set; } = 12;

    /// <summary>
    /// フォントスタイル
    /// </summary>
    public EditorFontStyle FontStyle { get; set; } = EditorFontStyle.Regular;

    /// <summary>
    /// 行番号を表示するか
    /// </summary>
    public bool ShowLineNumbers { get; set; } = true;

    /// <summary>
    /// ルーラーを表示するか
    /// </summary>
    public bool ShowRuler { get; set; } = true;

    /// <summary>
    /// 現在行をハイライトするか
    /// </summary>
    public bool HighlightCurrentLine { get; set; } = true;

    /// <summary>
    /// 対応する括弧をハイライトするか
    /// </summary>
    public bool ShowMatchingBrackets { get; set; } = true;

    /// <summary>
    /// 全角スペースを表示するか
    /// </summary>
    public bool ShowFullWidthSpace { get; set; } = true;

    /// <summary>
    /// 行末で折り返すか
    /// </summary>
    public bool WordWrap { get; set; } = true;

    /// <summary>
    /// タブの代わりにスペースを使用するか
    /// </summary>
    public bool UseSpacesForTabs { get; set; } = true;

    /// <summary>
    /// タブサイズ
    /// </summary>
    public int TabSize { get; set; } = 4;
}

/// <summary>
/// テーマの設定
/// </summary>
public class ThemeSettings
{
    /// <summary>
    /// テーマモード
    /// </summary>
    public ThemeMode Mode { get; set; } = ThemeMode.Light;

    /// <summary>
    /// 色設定
    /// </summary>
    public ColorSettings Colors { get; set; } = new();
}

/// <summary>
/// テーマモード
/// </summary>
public enum ThemeMode
{
    /// <summary>
    /// ライトモード
    /// </summary>
    Light,

    /// <summary>
    /// ダークモード
    /// </summary>
    Dark
}

/// <summary>
/// 色の設定
/// </summary>
public class ColorSettings
{
    /// <summary>
    /// 背景色
    /// </summary>
    public string Background { get; set; } = "#FFFFFF";

    /// <summary>
    /// 文字色
    /// </summary>
    public string Foreground { get; set; } = "#000000";

    /// <summary>
    /// 選択背景色
    /// </summary>
    public string Selection { get; set; } = "#ADD6FF";

    /// <summary>
    /// 行番号色
    /// </summary>
    public string LineNumber { get; set; } = "#808080";

    /// <summary>
    /// 現在行色
    /// </summary>
    public string CurrentLine { get; set; } = "#F5F5F5";

    /// <summary>
    /// シンタックスハイライトの色設定
    /// </summary>
    public SyntaxColors Syntax { get; set; } = new();
}

/// <summary>
/// フォントスタイルの列挙型
/// </summary>
public enum EditorFontStyle
{
    /// <summary>
    /// 標準
    /// </summary>
    Regular,

    /// <summary>
    /// 太字
    /// </summary>
    Bold,

    /// <summary>
    /// 斜体
    /// </summary>
    Italic,

    /// <summary>
    /// 太字斜体
    /// </summary>
    BoldItalic
}

/// <summary>
/// シンタックスハイライトの色設定
/// </summary>
public class SyntaxColors
{
    /// <summary>
    /// キーワード色
    /// </summary>
    public string Keyword { get; set; } = "#0000FF";

    /// <summary>
    /// コメント色
    /// </summary>
    public string Comment { get; set; } = "#008000";

    /// <summary>
    /// 文字列色
    /// </summary>
    public string String { get; set; } = "#FF0000";

    /// <summary>
    /// 数値色
    /// </summary>
    public string Number { get; set; } = "#000080";
}
