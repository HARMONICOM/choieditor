using System.Text.Json;
using ChoiEditor.Core.Models;
using Microsoft.Extensions.Logging;

namespace ChoiEditor.Core.Services;

/// <summary>
/// 設定サービスの実装
/// </summary>
public class ConfigurationService : IConfigurationService
{
    private readonly ILogger<ConfigurationService> _logger;
    private ApplicationSettings? _cachedSettings;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="logger">ロガー</param>
    public ConfigurationService(ILogger<ConfigurationService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<ApplicationSettings> LoadSettingsAsync()
    {
        if (_cachedSettings != null)
            return _cachedSettings;

        try
        {
            var settingsPath = GetSettingsFilePath();
            if (!File.Exists(settingsPath))
            {
                _logger.LogInformation("設定ファイルが存在しません。デフォルト設定を使用します。");
                _cachedSettings = GetDefaultSettings();
                return _cachedSettings;
            }

            var json = await File.ReadAllTextAsync(settingsPath);
            _cachedSettings = JsonSerializer.Deserialize<ApplicationSettings>(json) ?? GetDefaultSettings();
            _logger.LogInformation("設定ファイルを読み込みました: {SettingsPath}", settingsPath);

            return _cachedSettings;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "設定ファイルの読み込みに失敗しました");
            _cachedSettings = GetDefaultSettings();
            return _cachedSettings;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> SaveSettingsAsync(ApplicationSettings settings)
    {
        try
        {
            var settingsPath = GetSettingsFilePath();
            var directory = Path.GetDirectoryName(settingsPath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(settings, options);
            await File.WriteAllTextAsync(settingsPath, json);

            _cachedSettings = settings;
            _logger.LogInformation("設定ファイルを保存しました: {SettingsPath}", settingsPath);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "設定ファイルの保存に失敗しました");
            return false;
        }
    }

    /// <inheritdoc/>
    public ApplicationSettings GetDefaultSettings()
    {
        return new ApplicationSettings
        {
            Window = new WindowSettings
            {
                Width = 800,
                Height = 600,
                X = -1,
                Y = -1,
                RestoreSize = true,
                RestorePosition = true,
                Zoom = 1.0,
                Transparency = 0.0
            },
            Editor = new EditorSettings
            {
                FontFamily = "MS Gothic",
                FontSize = 12,
                FontStyle = EditorFontStyle.Regular,
                ShowLineNumbers = true,
                ShowRuler = true,
                HighlightCurrentLine = true,
                ShowMatchingBrackets = true,
                ShowFullWidthSpace = true,
                WordWrap = true,
                UseSpacesForTabs = true,
                TabSize = 4
            },
            Theme = new ThemeSettings
            {
                Mode = ThemeMode.Light,
                Colors = new ColorSettings
                {
                    Background = "#FFFFFF",
                    Foreground = "#000000",
                    Selection = "#ADD6FF",
                    LineNumber = "#808080",
                    CurrentLine = "#F5F5F5",
                    Syntax = new SyntaxColors
                    {
                        Keyword = "#0000FF",
                        Comment = "#008000",
                        String = "#FF0000",
                        Number = "#000080"
                    }
                }
            },
            RecentFiles = new List<string>()
        };
    }

    /// <inheritdoc/>
    public string GetSettingsFilePath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "ChoiEditor", "settings.json");
    }

    /// <inheritdoc/>
    public Task<bool> ResetSettingsAsync()
    {
        try
        {
            var settingsPath = GetSettingsFilePath();
            if (File.Exists(settingsPath))
            {
                File.Delete(settingsPath);
            }

            _cachedSettings = null;
            _logger.LogInformation("設定をリセットしました");

            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "設定のリセットに失敗しました");
            return Task.FromResult(false);
        }
    }
}

/// <summary>
/// 最近使用したファイル管理サービスの実装
/// </summary>
public class RecentFileService : IRecentFileService
{
    private readonly IConfigurationService _configurationService;
    private readonly ILogger<RecentFileService> _logger;
    private List<string> _recentFiles = new();
    private int _maxCount = 10;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="configurationService">設定サービス</param>
    /// <param name="logger">ロガー</param>
    public RecentFileService(IConfigurationService configurationService, ILogger<RecentFileService> logger)
    {
        _configurationService = configurationService;
        _logger = logger;
        _ = LoadRecentFilesAsync();
    }

    /// <inheritdoc/>
    public List<string> GetRecentFiles()
    {
        return _recentFiles.ToList();
    }

    /// <inheritdoc/>
    public void AddRecentFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
            return;

        // 既存のアイテムを削除
        _recentFiles.Remove(filePath);

        // 先頭に追加
        _recentFiles.Insert(0, filePath);

        // 最大数を超えた場合は削除
        if (_recentFiles.Count > _maxCount)
        {
            _recentFiles.RemoveRange(_maxCount, _recentFiles.Count - _maxCount);
        }

        _ = SaveRecentFilesAsync();
        _logger.LogInformation("最近使用したファイルに追加: {FilePath}", filePath);
    }

    /// <inheritdoc/>
    public void RemoveRecentFile(string filePath)
    {
        if (_recentFiles.Remove(filePath))
        {
            _ = SaveRecentFilesAsync();
            _logger.LogInformation("最近使用したファイルから削除: {FilePath}", filePath);
        }
    }

    /// <inheritdoc/>
    public void ClearRecentFiles()
    {
        _recentFiles.Clear();
        _ = SaveRecentFilesAsync();
        _logger.LogInformation("最近使用したファイルをクリア");
    }

    /// <inheritdoc/>
    public void SetMaxCount(int maxCount)
    {
        if (maxCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCount));

        _maxCount = maxCount;

        if (_recentFiles.Count > maxCount)
        {
            _recentFiles.RemoveRange(maxCount, _recentFiles.Count - maxCount);
            _ = SaveRecentFilesAsync();
        }
    }

    private async Task LoadRecentFilesAsync()
    {
        try
        {
            var settings = await _configurationService.LoadSettingsAsync();
            _recentFiles = settings.RecentFiles.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "最近使用したファイルの読み込みに失敗しました");
        }
    }

    private async Task SaveRecentFilesAsync()
    {
        try
        {
            var settings = await _configurationService.LoadSettingsAsync();
            settings.RecentFiles = _recentFiles.ToList();
            await _configurationService.SaveSettingsAsync(settings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "最近使用したファイルの保存に失敗しました");
        }
    }
}
