using System.Text;

namespace ChoiEditor.Core.Models;

/// <summary>
/// ドキュメントのデータモデル
/// </summary>
public class DocumentModel
{
    /// <summary>
    /// ファイルパス
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// ファイル名
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 文字エンコード
    /// </summary>
    public Encoding Encoding { get; set; } = Encoding.UTF8;

    /// <summary>
    /// 改行コード
    /// </summary>
    public string NewLine { get; set; } = Environment.NewLine;

    /// <summary>
    /// BOMがあるか
    /// </summary>
    public bool HasBom { get; set; } = false;

    /// <summary>
    /// 変更されているか
    /// </summary>
    public bool IsModified { get; set; } = false;

    /// <summary>
    /// バイナリファイルか
    /// </summary>
    public bool IsBinary { get; set; } = false;

    /// <summary>
    /// テキストバッファ
    /// </summary>
    public TextBuffer? TextBuffer { get; set; }

    /// <summary>
    /// バイナリバッファ
    /// </summary>
    public BinaryBuffer? BinaryBuffer { get; set; }

    /// <summary>
    /// 最終更新日時
    /// </summary>
    public DateTime LastModified { get; set; }

    /// <summary>
    /// 新しいドキュメントを作成
    /// </summary>
    /// <returns>新しいドキュメント</returns>
    public static DocumentModel CreateNew()
    {
        return new DocumentModel
        {
            FileName = "無題",
            TextBuffer = new TextBuffer(),
            LastModified = DateTime.Now
        };
    }
}

/// <summary>
/// テキストバッファクラス
/// </summary>
public class TextBuffer
{
    private List<string> _lines = new() { string.Empty };

    /// <summary>
    /// 行のリスト
    /// </summary>
    public IReadOnlyList<string> Lines => _lines;

    /// <summary>
    /// 行数
    /// </summary>
    public int LineCount => _lines.Count;

    /// <summary>
    /// 空かどうか
    /// </summary>
    public bool IsEmpty => _lines.Count == 0 || (_lines.Count == 1 && _lines[0].Length == 0);

    /// <summary>
    /// 行を挿入
    /// </summary>
    /// <param name="index">挿入位置</param>
    /// <param name="line">行内容</param>
    public void InsertLine(int index, string line)
    {
        if (index < 0 || index > _lines.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _lines.Insert(index, line);
    }

    /// <summary>
    /// 行を削除
    /// </summary>
    /// <param name="index">削除位置</param>
    public void RemoveLine(int index)
    {
        if (index < 0 || index >= _lines.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _lines.RemoveAt(index);

        // 最低1行は残す
        if (_lines.Count == 0)
            _lines.Add(string.Empty);
    }

    /// <summary>
    /// 行を設定
    /// </summary>
    /// <param name="index">設定位置</param>
    /// <param name="line">行内容</param>
    public void SetLine(int index, string line)
    {
        if (index < 0 || index >= _lines.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _lines[index] = line;
    }

    /// <summary>
    /// 行を取得
    /// </summary>
    /// <param name="index">取得位置</param>
    /// <returns>行内容</returns>
    public string GetLine(int index)
    {
        if (index < 0 || index >= _lines.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return _lines[index];
    }

    /// <summary>
    /// バッファをクリア
    /// </summary>
    public void Clear()
    {
        _lines.Clear();
        _lines.Add(string.Empty);
    }

    /// <summary>
    /// 全テキストを取得
    /// </summary>
    /// <param name="newLine">改行コード</param>
    /// <returns>全テキスト</returns>
    public string GetAllText(string newLine = "\r\n")
    {
        return string.Join(newLine, _lines);
    }

    /// <summary>
    /// 全テキストを設定
    /// </summary>
    /// <param name="text">テキスト</param>
    public void SetAllText(string text)
    {
        _lines.Clear();

        if (string.IsNullOrEmpty(text))
        {
            _lines.Add(string.Empty);
            return;
        }

        // 改行コードで分割
        var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        _lines.AddRange(lines);
    }
}

/// <summary>
/// バイナリバッファクラス
/// </summary>
public class BinaryBuffer
{
    private byte[] _data = Array.Empty<byte>();

    /// <summary>
    /// データ
    /// </summary>
    public byte[] Data => _data;

    /// <summary>
    /// データ長
    /// </summary>
    public int Length => _data.Length;

    /// <summary>
    /// データを設定
    /// </summary>
    /// <param name="data">データ</param>
    public void SetData(byte[] data)
    {
        _data = data ?? Array.Empty<byte>();
    }

    /// <summary>
    /// バイトを取得
    /// </summary>
    /// <param name="index">位置</param>
    /// <returns>バイト値</returns>
    public byte GetByte(int index)
    {
        if (index < 0 || index >= _data.Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        return _data[index];
    }

    /// <summary>
    /// バイトを設定
    /// </summary>
    /// <param name="index">位置</param>
    /// <param name="value">値</param>
    public void SetByte(int index, byte value)
    {
        if (index < 0 || index >= _data.Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        _data[index] = value;
    }

    /// <summary>
    /// バイトを挿入
    /// </summary>
    /// <param name="index">挿入位置</param>
    /// <param name="bytes">挿入するバイト</param>
    public void InsertBytes(int index, byte[] bytes)
    {
        if (index < 0 || index > _data.Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        var newData = new byte[_data.Length + bytes.Length];
        Array.Copy(_data, 0, newData, 0, index);
        Array.Copy(bytes, 0, newData, index, bytes.Length);
        Array.Copy(_data, index, newData, index + bytes.Length, _data.Length - index);
        _data = newData;
    }

    /// <summary>
    /// バイトを削除
    /// </summary>
    /// <param name="index">削除位置</param>
    /// <param name="count">削除数</param>
    public void RemoveBytes(int index, int count)
    {
        if (index < 0 || index >= _data.Length)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (count < 0 || index + count > _data.Length)
            throw new ArgumentOutOfRangeException(nameof(count));

        var newData = new byte[_data.Length - count];
        Array.Copy(_data, 0, newData, 0, index);
        Array.Copy(_data, index + count, newData, index, _data.Length - index - count);
        _data = newData;
    }
}
