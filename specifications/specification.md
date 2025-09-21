# ちょいエディター ChoiEditor 詳細仕様書

## 目次
1. [概要](#概要)
2. [システムアーキテクチャ](#システムアーキテクチャ)
3. [UI詳細設計](#ui詳細設計)
4. [データ構造](#データ構造)
5. [技術仕様](#技術仕様)
6. [機能仕様](#機能仕様)
7. [パフォーマンス要件](#パフォーマンス要件)
8. [セキュリティ要件](#セキュリティ要件)
9. [テスト仕様](#テスト仕様)
10. [実装ロードマップ](#実装ロードマップ)

## 概要

### プロジェクト概要
ちょいエディター（ChoiEditor）は、軽量で高機能なテキストエディターです。日常的なテキスト編集、ログファイルの確認、簡単なコード編集に特化した使いやすいエディターを提供します。

### 対象ユーザー
- 開発者（ログファイル確認、簡単なコード編集）
- システム管理者（設定ファイル編集、ログ解析）
- 一般ユーザー（テキストファイル編集）

### システム要件
- **OS**: Windows 11 以降
- **メモリ**: 4GB以上
- **CPU**: Celeron以上
- **ストレージ**: 100MB以上の空き容量
- **配布**: Microsoft Store

## システムアーキテクチャ

### アーキテクチャ概要
```
┌─────────────────────────────────────────┐
│                UI Layer                 │
│  (Avalonia UI - MVVM Pattern)          │
├─────────────────────────────────────────┤
│            Service Layer                │
│  ・FileService                         │
│  ・ConfigurationService                │
│  ・SearchService                       │
│  ・ThemeService                        │
├─────────────────────────────────────────┤
│            Core Layer                   │
│  ・TextBuffer                          │
│  ・BinaryBuffer                        │
│  ・SyntaxHighlighter                   │
│  ・UndoRedoManager                     │
├─────────────────────────────────────────┤
│           Data Layer                    │
│  ・Settings Storage                    │
│  ・Temporary Files                     │
│  ・Recent Files                        │
└─────────────────────────────────────────┘
```

### 主要コンポーネント

#### 1. UI Layer
- **MainWindow**: メインウィンドウの管理
- **TextEditorView**: テキスト編集UI
- **BinaryEditorView**: バイナリ編集UI
- **MenuBar**: メニューバーコントロール
- **StatusBar**: ステータスバーコントロール
- **SettingsWindow**: 設定画面

#### 2. Service Layer
- **FileService**: ファイル操作（読み込み、保存、印刷）
- **ConfigurationService**: 設定の管理
- **SearchService**: 検索・置換機能
- **ThemeService**: テーマ管理（ライト/ダーク）
- **RecentFileService**: 最近使用したファイル管理

#### 3. Core Layer
- **TextBuffer**: テキストデータの管理
- **BinaryBuffer**: バイナリデータの管理
- **SyntaxHighlighter**: シンタックスハイライト
- **UndoRedoManager**: 元に戻す/やり直し機能
- **EncodingDetector**: 文字エンコード検出

## UI詳細設計

### メインウィンドウレイアウト
```
┌─────────────────────────────────────────┐
│ [File] [Edit] [View] [Tools] [Help]    │ ← メニューバー
├─────────────────────────────────────────┤
│ 行番号 │ テキスト編集エリア          │
│   1    │ Hello World                │
│   2    │ This is a sample text      │
│   3    │ █                          │ ← カーソル
│        │                            │
│        │                            │
├─────────────────────────────────────────┤
│ UTF-8 │ CRLF │ 行:3 列:1 │ 0x20 │   │ ← ステータスバー
└─────────────────────────────────────────┘
```

### メニュー構成

#### ファイルメニュー
```
ファイル(F)
├─ 新規作成(N)                 Ctrl+N
├─ 開く(O)                     Ctrl+O
├─ 最近使用したファイル(R)      >
│  ├─ C:\path\to\file1.txt
│  ├─ C:\path\to\file2.log
│  └─ 一時保存ファイルを開く
├─ ─────────────────────────
├─ 保存(S)                     Ctrl+S
├─ 名前を付けて保存(A)         Ctrl+Shift+S
├─ ─────────────────────────
├─ 印刷(P)                     Ctrl+P
├─ ─────────────────────────
└─ 終了(X)                     Alt+F4
```

#### 編集メニュー
```
編集(E)
├─ 元に戻す(U)                 Ctrl+Z
├─ やり直し(R)                 Ctrl+Y
├─ ─────────────────────────
├─ 切り取り(T)                 Ctrl+X
├─ コピー(C)                   Ctrl+C
├─ 貼り付け(P)                 Ctrl+V
├─ ─────────────────────────
├─ すべて選択(A)               Ctrl+A
├─ ─────────────────────────
├─ 検索(F)                     Ctrl+F
├─ 置換(H)                     Ctrl+H
├─ ─────────────────────────
├─ 大文字に変換
├─ 小文字に変換
├─ ─────────────────────────
├─ コメントアウト               Ctrl+/
└─ コメント解除                 Ctrl+Shift+/
```

#### 表示メニュー
```
表示(V)
├─ ズームイン(I)               Ctrl++
├─ ズームアウト(O)             Ctrl+-
├─ 元のサイズ(R)               Ctrl+0
├─ ─────────────────────────
├─ 行番号(N)                   ☑
├─ ルーラー(R)                 ☑
├─ ステータスバー(S)           ☑
├─ ─────────────────────────
├─ 折り返し表示(W)             ☑
├─ 全角スペース表示(Z)         ☑
├─ ─────────────────────────
├─ テーマ(T)                   >
│  ├─ ライト
│  └─ ダーク
└─ 背景透過(O)                 >
   ├─ なし
   ├─ 20%
   ├─ 50%
   └─ 80%
```

#### ツールメニュー
```
ツール(T)
├─ 設定(S)                     Ctrl+,
└─ バイナリモード切替(B)       Ctrl+B
```

#### ヘルプメニュー
```
ヘルプ(H)
├─ 使い方ヘルプ(H)             F1
└─ バージョン情報(A)
```

### ステータスバー仕様

#### 表示項目
```
[エンコード] [改行コード] [行:列] [文字コード] [選択情報] [その他]
UTF-8        CRLF         3:15    0x41(A)      5文字選択   透過:50%
```

#### 詳細仕様
- **エンコード**: UTF-8, UTF-16LE, UTF-16BE, UTF-8(BOM)
- **改行コード**: CR, LF, CRLF
- **行:列**: 現在のカーソル位置
- **文字コード**: カーソル位置の文字の16進コード
- **選択情報**: 選択文字数、選択行数
- **その他**: ズーム率、透過率

### 設定ダイアログ

#### 一般設定タブ
```
一般設定
├─ フォント設定
│  ├─ フォント名: [MSゴシック    ▼] [サンプル表示]
│  ├─ フォントサイズ: [12        ▼]
│  └─ フォントスタイル: [通常    ▼]
├─ ウィンドウ設定
│  ├─ 起動時のウィンドウサイズ
│  │  ☑ 前回のサイズを復元
│  │  ☐ 指定サイズ 幅:[800] 高さ:[600]
│  └─ 起動時のウィンドウ位置
│     ☑ 前回の位置を復元
│     ☐ 中央に表示
│     ☐ 指定位置 X:[100] Y:[100]
└─ その他
   ├─ ☑ 終了時に一時ファイルを保存
   └─ 最近使用したファイル保持数: [10]
```

#### エディター設定タブ
```
エディター設定
├─ 表示設定
│  ├─ ☑ 行番号を表示
│  ├─ ☑ ルーラーを表示
│  ├─ ☑ 現在行をハイライト
│  ├─ ☑ 対応する括弧をハイライト
│  ├─ ☑ 全角スペースを表示
│  └─ ☑ 行末で折り返し
├─ インデント設定
│  ├─ タブ文字: ☐Tab文字 ☑スペース
│  └─ インデント幅: [4]
└─ テーマ設定
   ├─ 基本テーマ: ☐ライト ☑ダーク
   └─ 背景透過: [50]%
```

#### 色設定タブ
```
色設定
├─ 基本色
│  ├─ 背景色: [□] [変更...]
│  ├─ 文字色: [■] [変更...]
│  └─ 選択背景色: [□] [変更...]
├─ シンタックスハイライト
│  ├─ キーワード: [■] [変更...]
│  ├─ コメント: [■] [変更...]
│  ├─ 文字列: [■] [変更...]
│  └─ 数値: [■] [変更...]
└─ その他
   ├─ 行番号: [■] [変更...]
   └─ ルーラー: [■] [変更...]
```

## データ構造

### 設定データ構造
```csharp
public class ApplicationSettings
{
    public WindowSettings Window { get; set; } = new();
    public EditorSettings Editor { get; set; } = new();
    public ThemeSettings Theme { get; set; } = new();
    public List<string> RecentFiles { get; set; } = new();
}

public class WindowSettings
{
    public int Width { get; set; } = 800;
    public int Height { get; set; } = 600;
    public int X { get; set; } = -1; // -1 = センター
    public int Y { get; set; } = -1;
    public bool RestoreSize { get; set; } = true;
    public bool RestorePosition { get; set; } = true;
    public double Zoom { get; set; } = 1.0;
    public double Transparency { get; set; } = 0.0;
}

public class EditorSettings
{
    public string FontFamily { get; set; } = "MS Gothic";
    public double FontSize { get; set; } = 12;
    public FontStyle FontStyle { get; set; } = FontStyle.Normal;
    public bool ShowLineNumbers { get; set; } = true;
    public bool ShowRuler { get; set; } = true;
    public bool HighlightCurrentLine { get; set; } = true;
    public bool ShowMatchingBrackets { get; set; } = true;
    public bool ShowFullWidthSpace { get; set; } = true;
    public bool WordWrap { get; set; } = true;
    public bool UseSpacesForTabs { get; set; } = true;
    public int TabSize { get; set; } = 4;
}

public class ThemeSettings
{
    public ThemeMode Mode { get; set; } = ThemeMode.Light;
    public ColorSettings Colors { get; set; } = new();
}

public class ColorSettings
{
    public Color Background { get; set; } = Colors.White;
    public Color Foreground { get; set; } = Colors.Black;
    public Color Selection { get; set; } = Color.FromArgb(255, 173, 214, 255);
    public Color LineNumber { get; set; } = Colors.Gray;
    public Color CurrentLine { get; set; } = Color.FromArgb(255, 245, 245, 245);
    public SyntaxColors Syntax { get; set; } = new();
}

public class SyntaxColors
{
    public Color Keyword { get; set; } = Colors.Blue;
    public Color Comment { get; set; } = Colors.Green;
    public Color String { get; set; } = Colors.Red;
    public Color Number { get; set; } = Colors.DarkBlue;
}
```

### ファイルデータ構造
```csharp
public class DocumentModel
{
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public Encoding Encoding { get; set; } = Encoding.UTF8;
    public string NewLine { get; set; } = Environment.NewLine;
    public bool HasBom { get; set; } = false;
    public bool IsModified { get; set; } = false;
    public bool IsBinary { get; set; } = false;
    public TextBuffer? TextBuffer { get; set; }
    public BinaryBuffer? BinaryBuffer { get; set; }
    public DateTime LastModified { get; set; }
}

public class TextBuffer
{
    private List<string> _lines = new();

    public IReadOnlyList<string> Lines => _lines;
    public int LineCount => _lines.Count;
    public bool IsEmpty => _lines.Count == 0 || (_lines.Count == 1 && _lines[0].Length == 0);

    public void InsertLine(int index, string line) { /* 実装 */ }
    public void RemoveLine(int index) { /* 実装 */ }
    public void SetLine(int index, string line) { /* 実装 */ }
    public string GetLine(int index) { /* 実装 */ }
    public void Clear() { /* 実装 */ }
}

public class BinaryBuffer
{
    private byte[] _data = Array.Empty<byte>();

    public byte[] Data => _data;
    public int Length => _data.Length;

    public void SetData(byte[] data) { /* 実装 */ }
    public byte GetByte(int index) { /* 実装 */ }
    public void SetByte(int index, byte value) { /* 実装 */ }
    public void InsertBytes(int index, byte[] bytes) { /* 実装 */ }
    public void RemoveBytes(int index, int count) { /* 実装 */ }
}
```

### 検索・置換データ構造
```csharp
public class SearchOptions
{
    public string SearchText { get; set; } = string.Empty;
    public string ReplaceText { get; set; } = string.Empty;
    public bool UseRegularExpression { get; set; } = false;
    public bool CaseSensitive { get; set; } = false;
    public bool SearchInSelection { get; set; } = false;
    public SearchDirection Direction { get; set; } = SearchDirection.Forward;
}

public class SearchResult
{
    public int StartLine { get; set; }
    public int StartColumn { get; set; }
    public int EndLine { get; set; }
    public int EndColumn { get; set; }
    public int Length { get; set; }
    public string MatchedText { get; set; } = string.Empty;
}

public enum SearchDirection
{
    Forward,
    Backward
}
```

## 技術仕様

### 開発環境
- **.NET SDK**: 9.0
- **UI フレームワーク**: Avalonia UI 11.1+
- **言語**: C# 12.0
- **IDE**: Visual Studio 2022 または JetBrains Rider
- **パッケージマネージャー**: NuGet

### 使用ライブラリ
```xml
<PackageReference Include="Avalonia" Version="11.1.0" />
<PackageReference Include="Avalonia.Desktop" Version="11.1.0" />
<PackageReference Include="Avalonia.Themes.Fluent" Version="11.1.0" />
<PackageReference Include="Avalonia.ReactiveUI" Version="11.1.0" />
<PackageReference Include="ReactiveUI" Version="20.1.1" />
<PackageReference Include="System.Text.Json" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
```

### プロジェクト構造
```
ChoiEditor/
├── src/
│   ├── ChoiEditor.Core/           # コアロジック
│   │   ├── Models/                # データモデル
│   │   ├── Services/              # サービス層
│   │   └── Utilities/             # ユーティリティ
│   ├── ChoiEditor.UI/             # UI層
│   │   ├── Views/                 # ビュー
│   │   ├── ViewModels/            # ビューモデル
│   │   ├── Controls/              # カスタムコントロール
│   │   └── Converters/            # バリューコンバーター
│   └── ChoiEditor.Desktop/        # デスクトップアプリ
│       ├── Program.cs             # エントリーポイント
│       └── App.axaml              # アプリケーション定義
├── tests/
│   ├── ChoiEditor.Core.Tests/     # コア層テスト
│   └── ChoiEditor.UI.Tests/       # UI層テスト
└── docs/                          # ドキュメント
```

### 依存性注入コンテナ設定
```csharp
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddChoiEditorServices(this IServiceCollection services)
    {
        // Core Services
        services.AddSingleton<IConfigurationService, ConfigurationService>();
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<IRecentFileService, RecentFileService>();

        // Transient Services
        services.AddTransient<ISearchService, SearchService>();
        services.AddTransient<ISyntaxHighlighter, SyntaxHighlighter>();
        services.AddTransient<IUndoRedoManager, UndoRedoManager>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<SettingsWindowViewModel>();

        return services;
    }
}
```

## 機能仕様

### ファイル操作機能

#### ファイル読み込み
```csharp
public interface IFileService
{
    Task<DocumentModel> OpenFileAsync(string filePath);
    Task<bool> SaveFileAsync(DocumentModel document);
    Task<bool> SaveAsFileAsync(DocumentModel document, string filePath);
    Task<bool> PrintFileAsync(DocumentModel document);
    bool IsTextFile(string filePath);
    bool IsBinaryFile(string filePath);
}
```

**実装詳細**:
- ファイル形式判定: 先頭4096バイトをスキャンしてバイナリファイルかどうか判定
- エンコード検出: BOM検出 → UTF-8検証 → CP932フォールバック
- 大容量ファイル対応: 1GB以上のファイルは分割読み込み
- エラーハンドリング: アクセス権限、ファイルロック、容量不足の処理

#### 文字エンコード対応
- **UTF-8**: BOM有り・無し両対応
- **UTF-16**: LE/BE両対応、BOM必須
- **検出精度**: 99%以上（一般的なテキストファイル）

### テキスト編集機能

#### 基本編集操作
```csharp
public interface ITextEditor
{
    void InsertText(int line, int column, string text);
    void DeleteText(int startLine, int startColumn, int endLine, int endColumn);
    void ReplaceText(int startLine, int startColumn, int endLine, int endColumn, string newText);
    void SelectText(int startLine, int startColumn, int endLine, int endColumn);
    void SelectRectangle(int startLine, int startColumn, int endLine, int endColumn);
}
```

#### 元に戻す/やり直し機能
```csharp
public interface IUndoRedoManager
{
    void ExecuteCommand(ICommand command);
    bool CanUndo { get; }
    bool CanRedo { get; }
    void Undo();
    void Redo();
    void Clear();
    void SetMaxHistorySize(int size);
}

public interface ICommand
{
    void Execute();
    void Undo();
    string Description { get; }
}
```

**実装詳細**:
- 履歴サイズ: デフォルト100操作、設定で変更可能
- メモリ効率: 差分のみ保存、圧縮アルゴリズム適用
- 操作結合: 連続する文字入力は一つの操作として扱う

### 検索・置換機能

#### 検索インターフェース
```csharp
public interface ISearchService
{
    Task<List<SearchResult>> FindAllAsync(DocumentModel document, SearchOptions options);
    Task<SearchResult?> FindNextAsync(DocumentModel document, SearchOptions options, int startLine, int startColumn);
    Task<SearchResult?> FindPreviousAsync(DocumentModel document, SearchOptions options, int startLine, int startColumn);
    Task<int> ReplaceAllAsync(DocumentModel document, SearchOptions options);
    Task<bool> ReplaceAsync(DocumentModel document, SearchResult result, string replaceText);
}
```

**正規表現サポート**:
- エンジン: .NET Standard Regex
- サポートパターン: 先読み・後読み、グループ、量詞
- パフォーマンス: タイムアウト設定（5秒）
- エラーハンドリング: 無効な正規表現の検出と通知

### シンタックスハイライト機能

#### ハイライト対象ファイル形式
- **テキスト系**: .txt, .log, .ini, .cfg, .conf
- **プログラミング言語**: .cs, .js, .ts, .html, .css, .xml, .json, .yaml, .yml
- **スクリプト**: .ps1, .bat, .cmd, .sh
- **マークアップ**: .md, .rst

#### ハイライト規則
```csharp
public class SyntaxRule
{
    public string Name { get; set; } = string.Empty;
    public Regex Pattern { get; set; } = null!;
    public Color Foreground { get; set; }
    public Color Background { get; set; }
    public FontWeight Weight { get; set; }
    public FontStyle Style { get; set; }
}

public class LanguageDefinition
{
    public string Name { get; set; } = string.Empty;
    public List<string> FileExtensions { get; set; } = new();
    public List<SyntaxRule> Rules { get; set; } = new();
    public List<string> Keywords { get; set; } = new();
    public string LineComment { get; set; } = string.Empty;
    public string BlockCommentStart { get; set; } = string.Empty;
    public string BlockCommentEnd { get; set; } = string.Empty;
}
```

### バイナリ編集機能

#### バイナリビューワー仕様
- **表示形式**: 16進ダンプ（16バイト/行）
- **編集**: 16進値直接編集
- **同期表示**: バイナリ⇔テキスト双方向同期
- **検索**: バイナリパターン検索対応

```
オフセット  00 01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F  ASCII表示
00000000   48 65 6C 6C 6F 20 57 6F 72 6C 64 21 0D 0A 00 00  Hello World!....
00000010   54 68 69 73 20 69 73 20 61 20 74 65 73 74 2E 00  This is a test..
```

## パフォーマンス要件

### 応答性能目標
- **ファイル読み込み**: 100MB以下は1秒以内、1GB以下は10秒以内
- **テキスト描画**: 60FPS維持、10,000行表示時も滑らか
- **検索**: 1MB当たり100ms以内（正規表現使用時）
- **起動時間**: 初回3秒以内、2回目以降1秒以内

### メモリ使用量目標
- **基本動作**: 50MB以下（空ファイル時）
- **大容量ファイル**: ファイルサイズの1.5倍以下
- **最大ファイルサイズ**: 2GB（32bit環境では500MB）

### 最適化手法
- **仮想化**: 表示行のみレンダリング
- **遅延読み込み**: 必要部分のみメモリ展開
- **差分更新**: 変更部分のみ再描画
- **文字列インターン**: 重複文字列の共有

## セキュリティ要件

### ファイルアクセス制限
- **読み取り専用**: アクセス権限に従った制限
- **一時ファイル**: 暗号化保存、終了時自動削除
- **バックアップ**: ユーザー設定により制御

### プライバシー保護
- **履歴管理**: 機密ファイルパス除外オプション
- **ログ出力**: 個人情報のマスキング
- **ネットワーク**: 外部通信は更新チェックのみ

## テスト仕様

### 単体テスト
```csharp
[TestClass]
public class TextBufferTests
{
    [TestMethod]
    public void InsertLine_ValidIndex_Success()
    {
        // Arrange
        var buffer = new TextBuffer();
        buffer.InsertLine(0, "Hello");

        // Act
        buffer.InsertLine(1, "World");

        // Assert
        Assert.AreEqual(2, buffer.LineCount);
        Assert.AreEqual("World", buffer.GetLine(1));
    }
}
```

### 統合テスト
- **ファイル操作テスト**: 各種エンコードファイルの読み書き
- **UI操作テスト**: 主要機能のE2Eテスト
- **パフォーマンステスト**: 大容量ファイル処理
- **互換性テスト**: Windows各バージョンでの動作確認

### テスト環境
- **CI/CD**: GitHub Actions
- **テストデータ**: 各種エンコード、サイズのサンプルファイル
- **自動化**: リグレッションテスト自動実行

## 実装ロードマップ

### フェーズ1: 基本機能実装（4週間）
- [x] プロジェクト構成
- [ ] 基本UI実装（メインウィンドウ、メニュー、ステータスバー）
- [ ] ファイル読み込み・保存機能
- [ ] 基本テキスト編集機能
- [ ] 設定管理機能

### フェーズ2: 高度編集機能（3週間）
- [ ] 検索・置換機能
- [ ] 元に戻す・やり直し機能
- [ ] シンタックスハイライト
- [ ] 印刷機能
- [ ] 最近使用したファイル管理

### フェーズ3: UI改善・最適化（2週間）
- [ ] テーマシステム（ライト/ダーク）
- [ ] フォント・色設定
- [ ] ウィンドウ状態復元
- [ ] パフォーマンス最適化
- [ ] バイナリエディター機能

### フェーズ4: 品質向上・リリース準備（2週間）
- [ ] 包括的テスト実施
- [ ] バグ修正
- [ ] ドキュメント整備
- [ ] Microsoft Store申請準備
- [ ] インストーラー作成

### フェーズ5: リリース・保守（継続）
- [ ] Microsoft Store公開
- [ ] ユーザーフィードバック収集
- [ ] バグ修正・機能追加
- [ ] 定期アップデート

---

## 付録

### A. 設定ファイル仕様
設定は `%APPDATA%\ChoiEditor\settings.json` に保存されます。

```json
{
  "Window": {
    "Width": 800,
    "Height": 600,
    "X": -1,
    "Y": -1,
    "RestoreSize": true,
    "RestorePosition": true,
    "Zoom": 1.0,
    "Transparency": 0.0
  },
  "Editor": {
    "FontFamily": "MS Gothic",
    "FontSize": 12,
    "FontStyle": "Normal",
    "ShowLineNumbers": true,
    "ShowRuler": true,
    "HighlightCurrentLine": true,
    "ShowMatchingBrackets": true,
    "ShowFullWidthSpace": true,
    "WordWrap": true,
    "UseSpacesForTabs": true,
    "TabSize": 4
  },
  "Theme": {
    "Mode": "Light",
    "Colors": {
      "Background": "#FFFFFF",
      "Foreground": "#000000",
      "Selection": "#ADD6FF",
      "LineNumber": "#808080",
      "CurrentLine": "#F5F5F5"
    }
  },
  "RecentFiles": [
    "C:\\path\\to\\file1.txt",
    "C:\\path\\to\\file2.log"
  ]
}
```

### B. 一時ファイル仕様
一時ファイルは `%TEMP%\ChoiEditor\` に保存されます。
- ファイル名: `temp_YYYYMMDD_HHMMSS.tmp`
- 内容: 編集中のテキスト + メタデータ
- 暗号化: AES-256
- 自動削除: アプリ終了時、7日経過後

### C. ショートカットキー一覧
```
ファイル操作:
Ctrl+N      新規作成
Ctrl+O      開く
Ctrl+S      保存
Ctrl+Shift+S 名前を付けて保存
Ctrl+P      印刷

編集操作:
Ctrl+Z      元に戻す
Ctrl+Y      やり直し
Ctrl+X      切り取り
Ctrl+C      コピー
Ctrl+V      貼り付け
Ctrl+A      すべて選択
Ctrl+F      検索
Ctrl+H      置換
Ctrl+/      コメントアウト

表示操作:
Ctrl++      ズームイン
Ctrl+-      ズームアウト
Ctrl+0      元のサイズ
Ctrl+B      バイナリモード切替

その他:
F1          ヘルプ
Ctrl+,      設定
Alt+F4      終了
```

---

**文書バージョン**: 1.0
**作成日**: 2025年9月21日
**最終更新**: 2025年9月21日
**作成者**: AI Assistant
