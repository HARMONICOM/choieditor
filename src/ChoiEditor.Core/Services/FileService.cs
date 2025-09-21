using System.Text;
using ChoiEditor.Core.Models;
using Microsoft.Extensions.Logging;

namespace ChoiEditor.Core.Services;

/// <summary>
/// ファイルサービスの実装
/// </summary>
public class FileService : IFileService
{
    private readonly ILogger<FileService> _logger;
    private readonly IRecentFileService _recentFileService;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="logger">ロガー</param>
    /// <param name="recentFileService">最近使用したファイルサービス</param>
    public FileService(ILogger<FileService> logger, IRecentFileService recentFileService)
    {
        _logger = logger;
        _recentFileService = recentFileService;
    }

    /// <inheritdoc/>
    public async Task<DocumentModel> OpenFileAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"ファイルが見つかりません: {filePath}");

            var document = new DocumentModel
            {
                FilePath = filePath,
                FileName = Path.GetFileName(filePath),
                LastModified = File.GetLastWriteTime(filePath)
            };

            // バイナリファイル判定
            if (IsBinaryFile(filePath))
            {
                document.IsBinary = true;
                var binaryData = await File.ReadAllBytesAsync(filePath);
                document.BinaryBuffer = new BinaryBuffer();
                document.BinaryBuffer.SetData(binaryData);
            }
            else
            {
                // エンコード検出
                var (encoding, hasBom) = await DetectEncodingAsync(filePath);
                document.Encoding = encoding;
                document.HasBom = hasBom;

                // テキスト読み込み
                var text = await File.ReadAllTextAsync(filePath, encoding);
                document.TextBuffer = new TextBuffer();
                document.TextBuffer.SetAllText(text);

                // 改行コード検出
                document.NewLine = DetectNewLine(text);
            }

            _recentFileService.AddRecentFile(filePath);
            _logger.LogInformation("ファイルを開きました: {FilePath}", filePath);

            return document;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ファイルのオープンに失敗しました: {FilePath}", filePath);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> SaveFileAsync(DocumentModel document)
    {
        if (string.IsNullOrEmpty(document.FilePath))
            return false;

        return await SaveAsFileAsync(document, document.FilePath);
    }

    /// <inheritdoc/>
    public async Task<bool> SaveAsFileAsync(DocumentModel document, string filePath)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (document.IsBinary && document.BinaryBuffer != null)
            {
                await File.WriteAllBytesAsync(filePath, document.BinaryBuffer.Data);
            }
            else if (document.TextBuffer != null)
            {
                var text = document.TextBuffer.GetAllText(document.NewLine);
                var encoding = document.HasBom ? new UTF8Encoding(true) : document.Encoding;
                await File.WriteAllTextAsync(filePath, text, encoding);
            }

            document.FilePath = filePath;
            document.FileName = Path.GetFileName(filePath);
            document.IsModified = false;
            document.LastModified = DateTime.Now;

            _recentFileService.AddRecentFile(filePath);
            _logger.LogInformation("ファイルを保存しました: {FilePath}", filePath);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ファイルの保存に失敗しました: {FilePath}", filePath);
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> PrintFileAsync(DocumentModel document)
    {
        try
        {
            // TODO: 印刷機能の実装
            // Avalonia UIの印刷機能を使用して実装する予定
            _logger.LogInformation("印刷機能は未実装です");
            await Task.CompletedTask;
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "印刷に失敗しました");
            return false;
        }
    }

    /// <inheritdoc/>
    public bool IsTextFile(string filePath)
    {
        return !IsBinaryFile(filePath);
    }

    /// <inheritdoc/>
    public bool IsBinaryFile(string filePath)
    {
        try
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();

            // 明らかにバイナリファイルの拡張子
            var binaryExtensions = new[]
            {
                ".exe", ".dll", ".zip", ".rar", ".7z", ".tar", ".gz",
                ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".ico",
                ".mp3", ".mp4", ".avi", ".wav", ".wmv", ".mov",
                ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx"
            };

            if (binaryExtensions.Contains(extension))
                return true;

            // ファイルの先頭をチェック
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var buffer = new byte[Math.Min(4096, fs.Length)];
            var bytesRead = fs.Read(buffer, 0, buffer.Length);

            // NUL文字が含まれていればバイナリファイル
            for (int i = 0; i < bytesRead; i++)
            {
                if (buffer[i] == 0)
                    return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "バイナリファイル判定でエラーが発生しました: {FilePath}", filePath);
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<(Encoding encoding, bool hasBom)> DetectEncodingAsync(string filePath)
    {
        try
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var bufferSize = (int)Math.Min(4, fs.Length);
            var buffer = new byte[bufferSize];

            // BOM検出のため確実に指定バイト数を読み取り
            if (bufferSize > 0)
            {
                await fs.ReadExactlyAsync(buffer.AsMemory(0, bufferSize));
            }

            // BOM検出
            if (buffer.Length >= 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF)
                return (new UTF8Encoding(true), true);

            if (buffer.Length >= 2 && buffer[0] == 0xFF && buffer[1] == 0xFE)
                return (Encoding.Unicode, true); // UTF-16LE

            if (buffer.Length >= 2 && buffer[0] == 0xFE && buffer[1] == 0xFF)
                return (Encoding.BigEndianUnicode, true); // UTF-16BE

            // UTF-8検証（BOMなし）
            fs.Seek(0, SeekOrigin.Begin);
            var textBuffer = new byte[Math.Min(8192, fs.Length)];
            var bytesToRead = (int)Math.Min(textBuffer.Length, fs.Length);
            var bytesRead = 0;
            var totalBytesRead = 0;

            // UTF-8検証のため部分読み取りループを実装
            while (totalBytesRead < bytesToRead)
            {
                bytesRead = await fs.ReadAsync(textBuffer.AsMemory(totalBytesRead, bytesToRead - totalBytesRead));
                if (bytesRead == 0) break;
                totalBytesRead += bytesRead;
            }

            bytesRead = totalBytesRead;

            if (IsValidUtf8(textBuffer, bytesRead))
                return (new UTF8Encoding(false), false);

            // デフォルトはShift_JIS（日本語環境を考慮）
            return (Encoding.GetEncoding("shift_jis"), false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "エンコード検出でエラーが発生しました: {FilePath}", filePath);
            return (Encoding.UTF8, false);
        }
    }

    private static bool IsValidUtf8(byte[] buffer, int length)
    {
        int i = 0;
        while (i < length)
        {
            byte b = buffer[i];

            if ((b & 0x80) == 0) // ASCII
            {
                i++;
            }
            else if ((b & 0xE0) == 0xC0) // 2バイト
            {
                if (i + 1 >= length || (buffer[i + 1] & 0xC0) != 0x80)
                    return false;
                i += 2;
            }
            else if ((b & 0xF0) == 0xE0) // 3バイト
            {
                if (i + 2 >= length || (buffer[i + 1] & 0xC0) != 0x80 || (buffer[i + 2] & 0xC0) != 0x80)
                    return false;
                i += 3;
            }
            else if ((b & 0xF8) == 0xF0) // 4バイト
            {
                if (i + 3 >= length || (buffer[i + 1] & 0xC0) != 0x80 || (buffer[i + 2] & 0xC0) != 0x80 || (buffer[i + 3] & 0xC0) != 0x80)
                    return false;
                i += 4;
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    private static string DetectNewLine(string text)
    {
        if (text.Contains("\r\n"))
            return "\r\n";
        if (text.Contains("\n"))
            return "\n";
        if (text.Contains("\r"))
            return "\r";

        return Environment.NewLine;
    }
}
