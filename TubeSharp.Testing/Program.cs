using System.Text.Json;
using TubeSharp.Json;

namespace TubeSharp.Testing;

public partial class Program
{
    public static async Task Main()
    {
        using YoutubeClient youtube = new();

        //var page = await youtube.Channels.GetVideosAsync("UCvtT19MZW8dq5Wwfu6B0oxw");

        //var json = JsonSerializer.Serialize(page, TubeSharpJsonContext.Default.ChannelVideoPage);

        //Console.WriteLine(json);

        //var page = await youtube.Playlists.GetVideosAsync("PLhQjrBD2T381WAHyx1pq-sBfykqMBI7V4");

        //var json = JsonSerializer.Serialize(page, TubeSharpJsonContext.Default.PlaylistPage);

        //Console.WriteLine(json);

        var page = await youtube.Search.SearchAsync("dotnet");

        var json = JsonSerializer.Serialize(page, TubeSharpJsonContext.Default.SearchPage);

        Console.WriteLine(json);

        //var video = await youtube.Videos.GetYoutubeVideoAsync("dQw4w9WgXcQ");

        //var json = JsonSerializer.Serialize(video, TubeSharpJsonContext.Default.YoutubeVideo);

        //Console.WriteLine(json);
    }
}