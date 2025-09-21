using ChoiEditor.Core.Models;

namespace ChoiEditor.Core.Services;

/// <summary>
/// 設定サービスのインターフェース
/// </summary>
public interface IConfigurationService
{
    /// <summary>
    /// 設定を読み込み
    /// </summary>
    /// <returns>アプリケーション設定</returns>
    Task<ApplicationSettings> LoadSettingsAsync();

    /// <summary>
    /// 設定を保存
    /// </summary>
    /// <param name="settings">アプリケーション設定</param>
    /// <returns>保存成功フラグ</returns>
    Task<bool> SaveSettingsAsync(ApplicationSettings settings);

    /// <summary>
    /// デフォルト設定を取得
    /// </summary>
    /// <returns>デフォルト設定</returns>
    ApplicationSettings GetDefaultSettings();

    /// <summary>
    /// 設定ファイルのパスを取得
    /// </summary>
    /// <returns>設定ファイルパス</returns>
    string GetSettingsFilePath();

    /// <summary>
    /// 設定をリセット
    /// </summary>
    /// <returns>リセット成功フラグ</returns>
    Task<bool> ResetSettingsAsync();
}

/// <summary>
/// 最近使用したファイル管理サービスのインターフェース
/// </summary>
public interface IRecentFileService
{
    /// <summary>
    /// 最近使用したファイル一覧を取得
    /// </summary>
    /// <returns>ファイルパス一覧</returns>
    List<string> GetRecentFiles();

    /// <summary>
    /// ファイルを最近使用したファイルに追加
    /// </summary>
    /// <param name="filePath">ファイルパス</param>
    void AddRecentFile(string filePath);

    /// <summary>
    /// 最近使用したファイルを削除
    /// </summary>
    /// <param name="filePath">ファイルパス</param>
    void RemoveRecentFile(string filePath);

    /// <summary>
    /// 最近使用したファイル一覧をクリア
    /// </summary>
    void ClearRecentFiles();

    /// <summary>
    /// 最大保持数を設定
    /// </summary>
    /// <param name="maxCount">最大保持数</param>
    void SetMaxCount(int maxCount);
}
