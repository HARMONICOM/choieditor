using ChoiEditor.Core.Models;

namespace ChoiEditor.Core.Services;

/// <summary>
/// ファイル操作サービスのインターフェース
/// </summary>
public interface IFileService
{
    /// <summary>
    /// ファイルを開く
    /// </summary>
    /// <param name="filePath">ファイルパス</param>
    /// <returns>ドキュメントモデル</returns>
    Task<DocumentModel> OpenFileAsync(string filePath);

    /// <summary>
    /// ファイルを保存
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <returns>保存成功フラグ</returns>
    Task<bool> SaveFileAsync(DocumentModel document);

    /// <summary>
    /// 名前を付けて保存
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <param name="filePath">ファイルパス</param>
    /// <returns>保存成功フラグ</returns>
    Task<bool> SaveAsFileAsync(DocumentModel document, string filePath);

    /// <summary>
    /// ファイルを印刷
    /// </summary>
    /// <param name="document">ドキュメント</param>
    /// <returns>印刷成功フラグ</returns>
    Task<bool> PrintFileAsync(DocumentModel document);

    /// <summary>
    /// テキストファイルかどうか判定
    /// </summary>
    /// <param name="filePath">ファイルパス</param>
    /// <returns>テキストファイルフラグ</returns>
    bool IsTextFile(string filePath);

    /// <summary>
    /// バイナリファイルかどうか判定
    /// </summary>
    /// <param name="filePath">ファイルパス</param>
    /// <returns>バイナリファイルフラグ</returns>
    bool IsBinaryFile(string filePath);

    /// <summary>
    /// 文字エンコードを検出
    /// </summary>
    /// <param name="filePath">ファイルパス</param>
    /// <returns>文字エンコード情報</returns>
    Task<(System.Text.Encoding encoding, bool hasBom)> DetectEncodingAsync(string filePath);
}
