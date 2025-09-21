# ChoiEditor（ちょいエディター）

軽量で高機能なテキストエディター

## 概要

ChoiEditor（ちょいエディター）は、ちょっとしたテキストやログ・コードの確認や編集に最適な軽量テキストエディターです。Avalonia UIを使用してC#で開発されており、Windows環境で動作します。

## 特徴

- 🚀 **軽量・高速** - 起動が早く、大容量ファイルにも対応
- 🎨 **シンタックスハイライト** - 多数のプログラミング言語に対応
- 🌙 **ダーク/ライトテーマ** - お好みのテーマを選択可能
- 🔍 **高機能検索・置換** - 正規表現による検索・置換機能
- 📝 **バイナリエディター** - バイナリファイルの編集にも対応
- ⚙️ **高度なカスタマイズ** - フォント、色、動作を細かく設定可能
- 💾 **多様な文字エンコード** - UTF-8、UTF-16、Shift-JISなどに対応

## システム要件

- **OS**: Windows 11 以降
- **メモリ**: 4GB以上
- **CPU**: Celeron以上
- **ストレージ**: 100MB以上の空き容量
- **.NET**: .NET 9.0 ランタイム

## ビルド方法

### 前提条件

- Visual Studio 2022 (17.8以降) または JetBrains Rider
- .NET SDK 9.0以降

### ビルド手順

1. リポジトリをクローン
   ```bash
   git clone https://github.com/HARMONICOM/choieditor.git
   cd choieditor
   ```

2. 依存関係を復元
   ```bash
   dotnet restore
   ```

3. ビルド実行
   ```bash
   dotnet build --configuration Release
   ```

4. アプリケーション実行
   ```bash
   dotnet run --project src/ChoiEditor.Desktop
   ```

### テストの実行

```bash
dotnet test
```

## プロジェクト構造

```
choieditor/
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
└── specifications/                # 仕様書
```

## 主な機能

### ファイル操作
- 新規作成、開く、保存、名前を付けて保存
- 最近使用したファイル（最大10個）
- 印刷機能
- ドラッグ＆ドロップによるファイル読み込み

### テキスト編集
- 基本的な編集機能（切り取り、コピー、貼り付け）
- 元に戻す・やり直し機能（最大100操作）
- 検索・置換（正規表現対応）
- 行・列番号表示
- 現在行のハイライト
- 対応する括弧のハイライト

### 表示機能
- ズームイン・ズームアウト
- 行番号表示
- 折り返し表示
- 全角スペース表示
- ライト・ダークテーマ
- 背景透過機能

### バイナリエディター
- 16進ダンプ表示
- バイナリ編集機能
- ASCII表示との同期

## 設定

設定は以下の場所に保存されます：
```
%APPDATA%\ChoiEditor\settings.json
```

一時ファイルは以下の場所に保存されます：
```
%TEMP%\ChoiEditor\
```

## ショートカットキー

### ファイル操作
- `Ctrl+N` - 新規作成
- `Ctrl+O` - 開く
- `Ctrl+S` - 保存
- `Ctrl+Shift+S` - 名前を付けて保存
- `Ctrl+P` - 印刷

### 編集操作
- `Ctrl+Z` - 元に戻す
- `Ctrl+Y` - やり直し
- `Ctrl+X` - 切り取り
- `Ctrl+C` - コピー
- `Ctrl+V` - 貼り付け
- `Ctrl+A` - すべて選択
- `Ctrl+F` - 検索
- `Ctrl+H` - 置換

### 表示操作
- `Ctrl++` - ズームイン
- `Ctrl+-` - ズームアウト
- `Ctrl+0` - 元のサイズ
- `Ctrl+B` - バイナリモード切替

### その他
- `F1` - ヘルプ
- `Ctrl+,` - 設定
- `Alt+F4` - 終了

## ライセンス

このプロジェクトはMITライセンスの下で公開されています。詳細は[LICENSE](LICENSE)ファイルを参照してください。

## 貢献

プルリクエストやイシューの報告を歓迎します。貢献方法については[CONTRIBUTING.md](CONTRIBUTING.md)を参照してください。

## 作者

- **HARMONICOM** - [GitHub](https://github.com/HARMONICOM)

## 更新履歴

### v1.0.0 (予定)
- 初回リリース
- 基本的なテキスト編集機能
- シンタックスハイライト機能
- 検索・置換機能
- バイナリエディター機能
- 設定管理機能
