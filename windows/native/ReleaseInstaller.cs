using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ManiFlix;

// The standalone NSIS package shares the desktop release, not Velopack's package index.
internal sealed record ReleaseInstaller(Version Version, long Size, string Sha256)
{
    const string Repository = "Maniakov132414/ManiFlix-Desktop";
    const string Name = "ManiFlix-Setup.exe";
    static readonly HttpClient client = new() { Timeout = TimeSpan.FromSeconds(20) };
    static ReleaseInstaller() => client.DefaultRequestHeaders.UserAgent.ParseAdd(Catalog.Agent);
    internal static bool Installed
    {
        get
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "ManiFlix");
            return string.Equals(Environment.ProcessPath, Path.Combine(folder, "ManiFlix.exe"), StringComparison.OrdinalIgnoreCase)
                && File.Exists(Path.Combine(folder, "Uninstall.exe"));
        }
    }
    internal static ReleaseInstaller? Parse(JsonElement release, Version current)
    {
        string tag = release.S("tag_name");
        if (release.Field("draft").ValueKind != JsonValueKind.False || release.Field("prerelease").ValueKind != JsonValueKind.False ||
            !Regex.IsMatch(tag, @"^v[0-9]+\.[0-9]+\.[0-9]+\z") || !Version.TryParse(tag[1..], out var version) || tag != "v" + version)
            throw new InvalidDataException("Expected a stable desktop release");
        if (version <= current) return null;
        var file = release.Rows("assets").Single(x => x.S("name") == Name);
        var digest = file.S("digest");
        if (!file.Field("size").TryGetInt64(out long size) || size is <= 0 or > 300 * 1024 * 1024 ||
            !Regex.IsMatch(digest, @"^sha256:[0-9a-fA-F]{64}\z")) throw new InvalidDataException("Invalid installer metadata");
        return new(version, size, digest[7..]);
    }
    internal static async Task<ReleaseInstaller?> Latest()
    {
        var release = await client.GetFromJsonAsync<JsonElement>($"https://api.github.com/repos/{Repository}/releases/latest");
        return Parse(release, typeof(Boot).Assembly.GetName().Version!);
    }
    internal async Task VerifyAndCopy(Stream source, Stream output, Action<int> progress, CancellationToken ct)
    {
        var chunk = new byte[81920];
        long total = 0;
        int percent = -1;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        while (await source.ReadAsync(chunk, ct).ConfigureAwait(false) is int bytes && bytes > 0)
        {
            total += bytes;
            if (total > Size) throw new InvalidDataException();
            hash.AppendData(chunk, 0, bytes);
            await output.WriteAsync(chunk.AsMemory(0, bytes), ct).ConfigureAwait(false);
            int value = (int)(100 * total / Size);
            if (value != percent) progress(percent = value);
        }
        if (total != Size || !Convert.ToHexString(hash.GetHashAndReset()).Equals(Sha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Installer verification failed");
    }
    internal async Task Launch(Action<int> progress)
    {
        if (!Installed) throw new InvalidOperationException();
        using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        var url = $"https://github.com/{Repository}/releases/download/v{Version}/{Name}";
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, limit.Token);
        response.EnsureSuccessStatusCode();
        if (response.RequestMessage?.RequestUri?.Scheme != Uri.UriSchemeHttps) throw new InvalidDataException();
        var path = Path.Combine(Path.GetTempPath(), $"ManiFlix-Setup-{Guid.NewGuid():N}.exe");
        try
        {
            using var input = await response.Content.ReadAsStreamAsync(limit.Token);
            await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
                await VerifyAndCopy(input, output, progress, limit.Token);
            using var installer = Process.Start(new ProcessStartInfo(path, $"/UPDATE={Environment.ProcessId}") {
                UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(path)!
            }) ?? throw new InvalidOperationException();
        }
        catch { File.Delete(path); throw; }
    }
}
