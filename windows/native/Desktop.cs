using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Velopack;
using Velopack.Sources;

namespace ManiFlix;

internal static class Boot
{
    [STAThread]
    static void Main()
    {
        using var instance = new Mutex(true, @"Local\ManiFlix-" + (App.Test ? Environment.ProcessId.ToString() : "Desktop"), out var first);
        if (!first) return;
        if (!App.Test) VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
        if (App.Test && App.Args.Contains("--software"))
            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }
}

sealed record Session(string Username, string Token)
{
    internal static string Location => Path.Combine(Preferences.Folder, "identity.bin");
    internal void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var data = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(this), null, DataProtectionScope.CurrentUser);
        string tmp = path + "." + Guid.NewGuid().ToString("N");
        try { File.WriteAllBytes(tmp, data); File.Move(tmp, path, true); }
        finally { File.Delete(tmp); }
    }
    internal static Session? Read(string path)
    {
        if (!File.Exists(path)) return null;
        var data = ProtectedData.Unprotect(File.ReadAllBytes(path), null, DataProtectionScope.CurrentUser);
        return JsonSerializer.Deserialize<Session>(data) is { Username.Length: > 0, Token.Length: > 0 } s ? s : null;
    }
}

public partial class Shell
{
    async Task ResumeSession(bool retry = false)
    {
        try
        {
            resumeFailed = false;
            var saved = Session.Read(Session.Location);
            if (saved == null) return;
            using var wait = new CancellationTokenSource(4500);
            var account = await Catalog.Request("auth/me", wait.Token, sessionToken: saved.Token);
            var user = account.Field("user");
            if (!IsLoaded) return;
            if (user.ValueKind == JsonValueKind.Null || user.S("username") != saved.Username)
            {
                if (user.ValueKind == JsonValueKind.Null) File.Delete(Session.Location);
                Catalog.Token = null; return;
            }
            if (retry) SwitchProfile(saved.Username, saved.Token);
            else { username = saved.Username; prefs = Preferences.Load(username); Catalog.Token = saved.Token; }
            adminVisible = AdminLink(user);
            LoadTheme(account);
            ApplyTheme(); Volume.Value = prefs.Volume;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            Catalog.Token = null;
            try { File.Delete(Session.Location); } catch (Exception) { }
        }
        catch (Exception) { Catalog.Token = null; resumeFailed = true; }
    }
    bool resumeFailed;
    void Logout()
    {
        try { File.Delete(Session.Location); }
        catch (Exception) { Notify(T("Không thể xóa phiên trên máy.", "Could not clear the saved session.")); return; }
        adminVisible = false; adminKey = null; resumeFailed = false;
        SwitchProfile("", null); Navigate(Tab.Home);
    }

    readonly bool standalone = !App.Test && ReleaseInstaller.Installed;
    ReleaseInstaller? setup;
    UpdateManager? updates;
    UpdateInfo? available;
    bool checking, installing;
    readonly DispatcherTimer updateTimer = new() { Interval = TimeSpan.FromHours(6) };
    void StartUpdates()
    {
        if (!standalone) updates = new UpdateManager(new GithubSource("https://github.com/Maniakov132414/ManiFlix-Desktop", null, true),
            new UpdateOptions { ExplicitChannel = "native-win" });
        if (!standalone && updates?.IsInstalled != true) return;
        UpdateButton.Click += (_, _) => InstallUpdate();
        updateTimer.Tick += (_, _) => _ = CheckUpdates(false);
        updateTimer.Start();
        _ = CheckUpdates(false);
    }
    async Task CheckUpdates(bool manual)
    {
        if (checking || installing) return;
        if (!standalone && updates == null) { if (manual) Notify(T("Chưa thể kiểm tra cập nhật.", "Could not check for updates.")); return; }
        checking = true;
        try
        {
            if (!standalone && updates?.IsInstalled != true) { if (manual) Notify(T("Cần cài ManiFlix bằng bộ cài.", "Install ManiFlix using the installer.")); return; }
            if (standalone) setup = await ReleaseInstaller.Latest();
            else available = await updates!.CheckForUpdatesAsync();
            if (available == null && setup == null)
            {
                UpdateButton.Visibility = Visibility.Collapsed;
                if (manual) Notify(T("Bạn đang dùng bản mới nhất.", "You're up to date."));
                return;
            }
            UpdateButton.Content = T("Cập nhật ngay", "Update now");
            UpdateButton.ToolTip = "ManiFlix " + (setup?.Version.ToString() ?? available!.TargetFullRelease.Version.ToString());
            UpdateButton.Visibility = Visibility.Visible;
        }
        catch { if (manual) Notify(T("Chưa kiểm tra được bản cập nhật.", "Couldn't check for updates.")); }
        finally { checking = false; }
    }
    async void InstallUpdate()
    {
        if (checking || installing || (setup == null && (updates == null || available == null))) return;
        installing = true; UpdateButton.IsEnabled = false;
        var info = available;
        try
        {
            void Progress(int percent) => Dispatcher.InvokeAsync(() => UpdateButton.Content = $"{percent}%");
            if (setup != null)
            {
                await setup.Launch(Progress);
                Close();
                return;
            }
            await updates!.DownloadUpdatesAsync(info!, Progress);
            SaveProgress(); RememberQueue(); prefs.Save();
            updates.ApplyUpdatesAndRestart(info!.TargetFullRelease);
        }
        catch { Notify(T("Cập nhật thất bại. Bản hiện tại được giữ nguyên.", "Update failed. Your installation is unchanged.")); }
        finally { installing = false; UpdateButton.IsEnabled = true; UpdateButton.Content = T("Cập nhật ngay", "Update now"); }
    }
}
