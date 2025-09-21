using ChoiEditor.Core.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChoiEditor.Core.Tests.Models;

/// <summary>
/// TextBufferクラスのテスト
/// </summary>
[TestClass]
public class TextBufferTests
{
    /// <summary>
    /// 空のテキストバッファのテスト
    /// </summary>
    [TestMethod]
    public void Constructor_EmptyBuffer_HasOneEmptyLine()
    {
        // Arrange & Act
        var buffer = new TextBuffer();

        // Assert
        Assert.AreEqual(1, buffer.LineCount);
        Assert.AreEqual(string.Empty, buffer.GetLine(0));
        Assert.IsTrue(buffer.IsEmpty);
    }

    /// <summary>
    /// 行の挿入テスト
    /// </summary>
    [TestMethod]
    public void InsertLine_ValidIndex_Success()
    {
        // Arrange
        var buffer = new TextBuffer();

        // Act
        buffer.InsertLine(0, "Hello");
        buffer.InsertLine(1, "World");

        // Assert
        Assert.AreEqual(3, buffer.LineCount);
        Assert.AreEqual("Hello", buffer.GetLine(0));
        Assert.AreEqual("World", buffer.GetLine(1));
        Assert.AreEqual(string.Empty, buffer.GetLine(2));
    }

    /// <summary>
    /// 無効なインデックスでの行挿入テスト
    /// </summary>
    [TestMethod]
    public void InsertLine_InvalidIndex_ThrowsException()
    {
        // Arrange
        var buffer = new TextBuffer();

        // Act & Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => buffer.InsertLine(-1, "Test"));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => buffer.InsertLine(2, "Test"));
    }

    /// <summary>
    /// 行の削除テスト
    /// </summary>
    [TestMethod]
    public void RemoveLine_ValidIndex_Success()
    {
        // Arrange
        var buffer = new TextBuffer();
        buffer.InsertLine(1, "Hello");
        buffer.InsertLine(2, "World");

        // Act
        buffer.RemoveLine(1);

        // Assert
        Assert.AreEqual(2, buffer.LineCount);
        Assert.AreEqual(string.Empty, buffer.GetLine(0));
        Assert.AreEqual("World", buffer.GetLine(1));
    }

    /// <summary>
    /// 最後の行を削除した場合のテスト
    /// </summary>
    [TestMethod]
    public void RemoveLine_LastLine_KeepsOneEmptyLine()
    {
        // Arrange
        var buffer = new TextBuffer();

        // Act
        buffer.RemoveLine(0);

        // Assert
        Assert.AreEqual(1, buffer.LineCount);
        Assert.AreEqual(string.Empty, buffer.GetLine(0));
    }

    /// <summary>
    /// 全テキストの設定と取得テスト
    /// </summary>
    [TestMethod]
    public void SetAllText_ValidText_Success()
    {
        // Arrange
        var buffer = new TextBuffer();
        var text = "Hello\r\nWorld\nTest";

        // Act
        buffer.SetAllText(text);

        // Assert
        Assert.AreEqual(3, buffer.LineCount);
        Assert.AreEqual("Hello", buffer.GetLine(0));
        Assert.AreEqual("World", buffer.GetLine(1));
        Assert.AreEqual("Test", buffer.GetLine(2));
    }

    /// <summary>
    /// 全テキストの取得テスト
    /// </summary>
    [TestMethod]
    public void GetAllText_ValidBuffer_ReturnsCorrectText()
    {
        // Arrange
        var buffer = new TextBuffer();
        buffer.SetLine(0, "Hello");
        buffer.InsertLine(1, "World");

        // Act
        var text = buffer.GetAllText("\n");

        // Assert
        Assert.AreEqual("Hello\nWorld", text);
    }

    /// <summary>
    /// バッファクリアのテスト
    /// </summary>
    [TestMethod]
    public void Clear_Buffer_ResetsToOneEmptyLine()
    {
        // Arrange
        var buffer = new TextBuffer();
        buffer.SetAllText("Hello\nWorld");

        // Act
        buffer.Clear();

        // Assert
        Assert.AreEqual(1, buffer.LineCount);
        Assert.AreEqual(string.Empty, buffer.GetLine(0));
        Assert.IsTrue(buffer.IsEmpty);
    }
}
