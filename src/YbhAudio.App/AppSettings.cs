using System.IO;
using System.Text.Json;

namespace YbhAudio.App;

/// <summary>记住上次的设备、音量和文件，下次打开直接接着用。</summary>
public sealed class AppSettings
{
    public string? VirtualSpeakerId { get; set; }
    public string? SpeakerId { get; set; }
    public string? MicId { get; set; }

    public double SystemVolume { get; set; } = 1.0;
    public double FileVolume { get; set; } = 1.0;
    public double MicVolume { get; set; } = 1.0;

    public string? LastFilePath { get; set; }
    public bool Loop { get; set; }
    public bool MonitorFile { get; set; } = true;

    public static string Directory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YBH", "AudioBroadcaster");

    public static string FilePath => Path.Combine(Directory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (System.IO.File.Exists(FilePath))
            {
                var json = System.IO.File.ReadAllText(FilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                if (loaded != null)
                {
                    return loaded;
                }
            }
        }
        catch
        {
            // 配置文件损坏时回落到默认值
        }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            System.IO.Directory.CreateDirectory(Directory);
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(FilePath, json);
        }
        catch
        {
            // 保存失败不影响使用
        }
    }
}
