using LibVLCSharp.Shared;
using System.IO;
using System.Net;
using System.Net.Http;
using Player = LibVLCSharp.Shared.MediaPlayer;

namespace ManiFlix;

public partial class Shell
{
    readonly Dictionary<Player, StreamMediaInput> mediaInputs = [];
    CancellationTokenSource? recovery;
    static readonly HttpClient playbackClient = new(new HttpClientHandler { UseCookies = false })
    { Timeout = TimeSpan.FromSeconds(45), MaxResponseContentBufferSize = 64 * 1024 * 1024 };

    // Keep the normal streaming path. For a failed open, retry the same track
    // once via Windows HTTP, with a bounded seekable in-memory input for VLC.
    static async Task<byte[]> ReadTrack(HttpClient client, Entry item, CancellationToken ct)
    {
        if (!item.Id.StartsWith("apple:") || (App.Test && client == playbackClient))
            throw new InvalidOperationException();
        using var req = new HttpRequestMessage(HttpMethod.Get, item.Stream);
        req.Headers.UserAgent.ParseAdd(Catalog.Agent);
        if (Catalog.Token is string token) req.Headers.Authorization = new("Bearer", token);
        using var res = await client.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();
        var format = res.Content.Headers.ContentType?.MediaType;
        if (format?.StartsWith("text/") == true || format?.Contains("json") == true)
            throw new InvalidDataException();
        var data = await res.Content.ReadAsByteArrayAsync(ct);
        if (data.Length == 0 || res.Content.Headers.ContentRange?.Length > data.Length)
            throw new InvalidDataException();
        return data;
    }
    async Task RecoverTrack(Entry entry, HttpClient client)
    {
        using var request = new CancellationTokenSource();
        recovery = request;
        try
        {
            Notify(T("Đang thử lại…", "Retrying…"));
            await Task.Delay(650, request.Token);
            var data = await ReadTrack(client, entry, request.Token);
            request.Token.ThrowIfCancellationRequested();
            recovery = null;
            Toast.Visibility = System.Windows.Visibility.Collapsed;
            Play(entry, buffered: data);
        }
        catch (Exception ex) when (!request.IsCancellationRequested)
        {
            string detail = ex switch
            {
                HttpRequestException { StatusCode: HttpStatusCode.NotFound } => T("Chưa có nguồn cho bài này.", "No source for this track."),
                HttpRequestException { StatusCode: HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden } => T("Nguồn phát từ chối truy cập.", "Access to this track was denied."),
                HttpRequestException { StatusCode: var code } when code != null => T($"Nguồn phát báo lỗi {(int)code}.", $"Source error {(int)code}."),
                OperationCanceledException => T("Nguồn phát phản hồi quá lâu.", "The source timed out."),
                InvalidDataException => T("Dữ liệu âm thanh không hợp lệ.", "Invalid audio data."),
                _ => T("Không kết nối được nguồn phát.", "Could not reach the source.")
            };
            Notify(detail + " " + T("Bấm Phát để thử lại.", "Press Play to retry."));
        }
        catch (Exception) when (request.IsCancellationRequested) { }
        finally { if (recovery == request) recovery = null; }
    }
}
