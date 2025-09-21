using ChoiEditor.Core.Services;
using ChoiEditor.UI.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace ChoiEditor.UI.Tests.ViewModels;

/// <summary>
/// MainWindowViewModelクラスのテスト
/// </summary>
[TestClass]
public class MainWindowViewModelTests
{
    private Mock<IFileService> _mockFileService = null!;
    private Mock<IConfigurationService> _mockConfigurationService = null!;
    private Mock<IRecentFileService> _mockRecentFileService = null!;
    private MainWindowViewModel _viewModel = null!;

    /// <summary>
    /// テスト初期化
    /// </summary>
    [TestInitialize]
    public void Setup()
    {
        _mockFileService = new Mock<IFileService>();
        _mockConfigurationService = new Mock<IConfigurationService>();
        _mockRecentFileService = new Mock<IRecentFileService>();

        _mockRecentFileService.Setup(x => x.GetRecentFiles())
            .Returns(new List<string>());

        _viewModel = new MainWindowViewModel(
            _mockFileService.Object,
            _mockConfigurationService.Object,
            _mockRecentFileService.Object);
    }

    /// <summary>
    /// 初期状態のテスト
    /// </summary>
    [TestMethod]
    public void Constructor_InitialState_IsValid()
    {
        // Assert
        Assert.IsNotNull(_viewModel.CurrentDocument);
        Assert.AreEqual("無題 - ChoiEditor", _viewModel.Title);
        Assert.AreEqual(1, _viewModel.CurrentLine);
        Assert.AreEqual(1, _viewModel.CurrentColumn);
        Assert.AreEqual(1.0, _viewModel.ZoomLevel);
        Assert.IsFalse(_viewModel.IsModified);
    }

    /// <summary>
    /// カーソル位置更新のテスト
    /// </summary>
    [TestMethod]
    public void UpdateCursorPosition_ValidPosition_UpdatesCurrentPosition()
    {
        // Act
        _viewModel.UpdateCursorPosition(10, 5);

        // Assert
        Assert.AreEqual(10, _viewModel.CurrentLine);
        Assert.AreEqual(5, _viewModel.CurrentColumn);
    }

    /// <summary>
    /// 変更フラグ設定のテスト
    /// </summary>
    [TestMethod]
    public void MarkAsModified_NotModified_SetsModifiedFlag()
    {
        // Act
        _viewModel.MarkAsModified();

        // Assert
        Assert.IsTrue(_viewModel.IsModified);
        Assert.AreEqual("無題* - ChoiEditor", _viewModel.Title);
    }

    /// <summary>
    /// ズームイン操作のテスト
    /// </summary>
    [TestMethod]
    public void ZoomInCommand_Execute_IncreasesZoomLevel()
    {
        // Arrange
        var initialZoom = _viewModel.ZoomLevel;

        // Act
        _viewModel.ZoomInCommand.Execute().Subscribe();

        // Assert
        Assert.IsTrue(_viewModel.ZoomLevel > initialZoom);
    }

    /// <summary>
    /// ズームアウト操作のテスト
    /// </summary>
    [TestMethod]
    public void ZoomOutCommand_Execute_DecreasesZoomLevel()
    {
        // Arrange
        _viewModel.ZoomLevel = 2.0;
        var initialZoom = _viewModel.ZoomLevel;

        // Act
        _viewModel.ZoomOutCommand.Execute().Subscribe();

        // Assert
        Assert.IsTrue(_viewModel.ZoomLevel < initialZoom);
    }

    /// <summary>
    /// ズームリセット操作のテスト
    /// </summary>
    [TestMethod]
    public void ResetZoomCommand_Execute_ResetsZoomToDefault()
    {
        // Arrange
        _viewModel.ZoomLevel = 2.0;

        // Act
        _viewModel.ResetZoomCommand.Execute().Subscribe();

        // Assert
        Assert.AreEqual(1.0, _viewModel.ZoomLevel);
    }
}
