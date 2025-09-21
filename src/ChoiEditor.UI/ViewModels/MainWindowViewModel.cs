using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Windows.Input;
using ChoiEditor.Core.Models;
using ChoiEditor.Core.Services;
using ReactiveUI;

namespace ChoiEditor.UI.ViewModels;

/// <summary>
/// メインウィンドウのViewModel
/// </summary>
public class MainWindowViewModel : ViewModelBase
{
    private readonly IFileService _fileService;
    private readonly IConfigurationService _configurationService;
    private readonly IRecentFileService _recentFileService;

    private DocumentModel? _currentDocument;
    private string _title = "ChoiEditor";
    private bool _isModified;
    private int _currentLine = 1;
    private int _currentColumn = 1;
    private double _zoomLevel = 1.0;
    private double _fontSize = 12.0;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="fileService">ファイルサービス</param>
    /// <param name="configurationService">設定サービス</param>
    /// <param name="recentFileService">最近使用したファイルサービス</param>
    public MainWindowViewModel(
        IFileService fileService,
        IConfigurationService configurationService,
        IRecentFileService recentFileService)
    {
        _fileService = fileService;
        _configurationService = configurationService;
        _recentFileService = recentFileService;

        // 新規ドキュメントから開始
        _currentDocument = DocumentModel.CreateNew();
        UpdateTitle();

        // コマンドの初期化
        NewFileCommand = ReactiveCommand.CreateFromTask(NewFileAsync);
        OpenFileCommand = ReactiveCommand.CreateFromTask(OpenFileAsync);
        SaveFileCommand = ReactiveCommand.CreateFromTask(SaveFileAsync);
        SaveAsFileCommand = ReactiveCommand.CreateFromTask(SaveAsFileAsync);
        PrintFileCommand = ReactiveCommand.CreateFromTask(PrintFileAsync);
        ExitCommand = ReactiveCommand.Create(Exit);

        UndoCommand = ReactiveCommand.Create(Undo);
        RedoCommand = ReactiveCommand.Create(Redo);
        CutCommand = ReactiveCommand.Create(Cut);
        CopyCommand = ReactiveCommand.Create(Copy);
        PasteCommand = ReactiveCommand.Create(Paste);
        SelectAllCommand = ReactiveCommand.Create(SelectAll);

        FindCommand = ReactiveCommand.Create(Find);
        ReplaceCommand = ReactiveCommand.Create(Replace);

        ZoomInCommand = ReactiveCommand.Create(ZoomIn);
        ZoomOutCommand = ReactiveCommand.Create(ZoomOut);
        ResetZoomCommand = ReactiveCommand.Create(ResetZoom);

        ShowSettingsCommand = ReactiveCommand.Create(ShowSettings);
        ShowAboutCommand = ReactiveCommand.Create(ShowAbout);

        // 最近使用したファイル一覧を初期化
        RecentFiles = new ObservableCollection<string>(_recentFileService.GetRecentFiles());

        // 初期行番号を設定（最低1行）
        UpdateLineNumbers(1);
    }

    #region プロパティ

    /// <summary>
    /// 現在のドキュメント
    /// </summary>
    public DocumentModel? CurrentDocument
    {
        get => _currentDocument;
        set => this.RaiseAndSetIfChanged(ref _currentDocument, value);
    }

    /// <summary>
    /// ウィンドウタイトル
    /// </summary>
    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    /// <summary>
    /// 変更フラグ
    /// </summary>
    public bool IsModified
    {
        get => _isModified;
        set => this.RaiseAndSetIfChanged(ref _isModified, value);
    }

    /// <summary>
    /// 現在の行番号
    /// </summary>
    public int CurrentLine
    {
        get => _currentLine;
        set => this.RaiseAndSetIfChanged(ref _currentLine, value);
    }

    /// <summary>
    /// 現在の列番号
    /// </summary>
    public int CurrentColumn
    {
        get => _currentColumn;
        set => this.RaiseAndSetIfChanged(ref _currentColumn, value);
    }

    /// <summary>
    /// ズームレベル
    /// </summary>
    public double ZoomLevel
    {
        get => _zoomLevel;
        set
        {
            this.RaiseAndSetIfChanged(ref _zoomLevel, value);
            FontSize = 12.0 * value; // ベースフォントサイズ12にズームレベルを適用
        }
    }

    /// <summary>
    /// フォントサイズ（ズーム連動）
    /// </summary>
    public double FontSize
    {
        get => _fontSize;
        set => this.RaiseAndSetIfChanged(ref _fontSize, value);
    }

    /// <summary>
    /// 最近使用したファイル一覧
    /// </summary>
    public ObservableCollection<string> RecentFiles { get; }

    /// <summary>
    /// 行番号一覧
    /// </summary>
    public ObservableCollection<int> LineNumbers { get; } = new();

    private string _selectedText = string.Empty;
    /// <summary>
    /// 選択されたテキスト
    /// </summary>
    public string SelectedText
    {
        get => _selectedText;
        set => this.RaiseAndSetIfChanged(ref _selectedText, value);
    }

    #endregion

    #region コマンド

    /// <summary>
    /// 新規ファイル作成コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> NewFileCommand { get; }

    /// <summary>
    /// ファイルを開くコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> OpenFileCommand { get; }

    /// <summary>
    /// ファイル保存コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> SaveFileCommand { get; }

    /// <summary>
    /// 名前を付けて保存コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> SaveAsFileCommand { get; }

    /// <summary>
    /// 印刷コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> PrintFileCommand { get; }

    /// <summary>
    /// 終了コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ExitCommand { get; }

    /// <summary>
    /// 元に戻すコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> UndoCommand { get; }

    /// <summary>
    /// やり直しコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> RedoCommand { get; }

    /// <summary>
    /// 切り取りコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> CutCommand { get; }

    /// <summary>
    /// コピーコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> CopyCommand { get; }

    /// <summary>
    /// 貼り付けコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> PasteCommand { get; }

    /// <summary>
    /// すべて選択コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> SelectAllCommand { get; }

    /// <summary>
    /// 検索コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> FindCommand { get; }

    /// <summary>
    /// 置換コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ReplaceCommand { get; }

    /// <summary>
    /// ズームインコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ZoomInCommand { get; }

    /// <summary>
    /// ズームアウトコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ZoomOutCommand { get; }

    /// <summary>
    /// ズームリセットコマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ResetZoomCommand { get; }

    /// <summary>
    /// 設定表示コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ShowSettingsCommand { get; }

    /// <summary>
    /// バージョン情報表示コマンド
    /// </summary>
    public ReactiveCommand<Unit, Unit> ShowAboutCommand { get; }

    #endregion

    #region メソッド

    private Task NewFileAsync()
    {
        // TODO: 未保存の変更がある場合の確認
        CurrentDocument = DocumentModel.CreateNew();
        UpdateTitle();
        return Task.CompletedTask;
    }

    private Task OpenFileAsync()
    {
        // TODO: ファイルダイアログの実装
        // 仮の実装
        try
        {
            // var dialog = new OpenFileDialog();
            // var result = await dialog.ShowAsync();
            // if (result != null)
            // {
            //     CurrentDocument = await _fileService.OpenFileAsync(result[0]);
            //     UpdateTitle();
            // }
            return Task.CompletedTask;
        }
        catch (Exception)
        {
            // TODO: エラーダイアログの表示
            return Task.CompletedTask;
        }
    }

    private async Task SaveFileAsync()
    {
        if (CurrentDocument == null)
            return;

        if (string.IsNullOrEmpty(CurrentDocument.FilePath))
        {
            await SaveAsFileAsync();
            return;
        }

        try
        {
            await _fileService.SaveFileAsync(CurrentDocument);
            IsModified = false;
            UpdateTitle();
        }
        catch (Exception)
        {
            // TODO: エラーダイアログの表示
        }
    }

    private Task SaveAsFileAsync()
    {
        if (CurrentDocument == null)
            return Task.CompletedTask;

        try
        {
            // TODO: ファイル保存ダイアログの実装
            // var dialog = new SaveFileDialog();
            // var result = await dialog.ShowAsync();
            // if (result != null)
            // {
            //     await _fileService.SaveAsFileAsync(CurrentDocument, result);
            //     IsModified = false;
            //     UpdateTitle();
            // }
            return Task.CompletedTask;
        }
        catch (Exception)
        {
            // TODO: エラーダイアログの表示
            return Task.CompletedTask;
        }
    }

    private async Task PrintFileAsync()
    {
        if (CurrentDocument == null)
            return;

        try
        {
            await _fileService.PrintFileAsync(CurrentDocument);
        }
        catch (Exception)
        {
            // TODO: エラーダイアログの表示
        }
    }

    private void Exit()
    {
        // TODO: 未保存の変更がある場合の確認
        // Application.Current?.Shutdown();
    }

    private void Undo()
    {
        // TODO: Undo機能の実装
    }

    private void Redo()
    {
        // TODO: Redo機能の実装
    }

    private void Cut()
    {
        if (CurrentDocument?.TextBuffer != null && SelectedText != null)
        {
            Copy();
            // 選択されたテキストを削除
            // TODO: TextBoxとの連携が必要
        }
    }

    private void Copy()
    {
        if (!string.IsNullOrEmpty(SelectedText))
        {
            // TODO: クリップボードにコピー（ViewとViewModelの分離のため、Viewで実装予定）
        }
    }

    private void Paste()
    {
        // TODO: クリップボードからテキストを取得して挿入（ViewとViewModelの分離のため、Viewで実装予定）
    }

    private void SelectAll()
    {
        // TODO: すべてのテキストを選択（TextBoxとの連携が必要）
    }

    private void Find()
    {
        // TODO: 検索ダイアログの表示
    }

    private void Replace()
    {
        // TODO: 置換ダイアログの表示
    }

    private void ZoomIn()
    {
        ZoomLevel = Math.Min(ZoomLevel * 1.1, 5.0);
    }

    private void ZoomOut()
    {
        ZoomLevel = Math.Max(ZoomLevel / 1.1, 0.1);
    }

    private void ResetZoom()
    {
        ZoomLevel = 1.0;
    }

    private void ShowSettings()
    {
        // TODO: 設定ダイアログの表示
    }

    private void ShowAbout()
    {
        // TODO: バージョン情報ダイアログの表示
    }

    private void UpdateTitle()
    {
        var fileName = CurrentDocument?.FileName ?? "無題";
        var modifiedMark = IsModified ? "*" : "";
        Title = $"{fileName}{modifiedMark} - ChoiEditor";
    }

    /// <summary>
    /// カーソル位置を更新
    /// </summary>
    /// <param name="line">行</param>
    /// <param name="column">列</param>
    public void UpdateCursorPosition(int line, int column)
    {
        CurrentLine = line;
        CurrentColumn = column;
    }

    /// <summary>
    /// 変更フラグを設定
    /// </summary>
    public void MarkAsModified()
    {
        if (!IsModified)
        {
            IsModified = true;
            UpdateTitle();
        }
    }

    /// <summary>
    /// 行番号を更新
    /// </summary>
    /// <param name="lineCount">行数</param>
    public void UpdateLineNumbers(int lineCount)
    {
        LineNumbers.Clear();
        for (int i = 1; i <= Math.Max(1, lineCount); i++)
        {
            LineNumbers.Add(i);
        }
    }

    #endregion
}
