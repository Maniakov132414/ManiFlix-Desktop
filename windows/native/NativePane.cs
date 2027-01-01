using System.Windows;
using System.Windows.Controls;

namespace ManiFlix;

public partial class Shell
{
    bool privateTrack;
    void TogglePrivate()
    {
        privateMode = !privateMode;
        if (privateMode && current != null) privateTrack = true;
        Title = privateMode ? T("ManiFlix  ·  Ẩn danh", "ManiFlix  ·  Private") : "ManiFlix";
        Notify(privateMode ? T("Đã tạm dừng lưu lịch sử nghe và xem", "Listening and viewing history paused")
            : T("Sẽ lưu lịch sử từ bài hoặc phim tiếp theo", "History resumes with the next track or film"));
    }
    void OpenOrder()
    {
        var body = Sheet(T("Ưu tiên nền", "Background order"));
        Setting(body, "AutoMix", Switch("AutoMix", prefs.AutoMix, ChangeAutoMix));
        var label = T("Tạm dừng lưu lịch sử", "Pause history");
        Setting(body, label, Switch(label, privateMode, TogglePrivate));
        RenderPriority(body);
    }
}
