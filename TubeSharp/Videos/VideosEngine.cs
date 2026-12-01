using System.Text.Json;
using TubeSharp.Json;
using TubeSharp.Requests;

namespace TubeSharp.Videos;

/// <inheritdoc/>
public sealed class VideosEngine(HttpClient httpClient, string apiKey)
{
    private readonly string _nextUrl =
        $"https://youtubei.googleapis.com/youtubei/v1/next?key={apiKey}&prettyPrint=true" +
        "&fields=" +
        "contents.twoColumnWatchNextResults.results.results.contents(" +
            "videoPrimaryInfoRenderer(title,viewCount,superTitleLink)," +
            "videoSecondaryInfoRenderer(" +
                "owner.videoOwnerRenderer(thumbnail,title,navigationEndpoint,subscriberCountText)," +
                "attributedDescription.content" +
            ")" +
        ")," +
        "engagementPanels.engagementPanelSectionListRenderer(" +
            "panelIdentifier," +
            "header.engagementPanelTitleHeaderRenderer.contextualInfo," +
            "content.structuredDescriptionContentRenderer.items.videoDescriptionHeaderRenderer.factoid(" +
                "factoidRenderer(value.simpleText,label.simpleText,accessibilityText)" +
            ")" +
        ")";

    private readonly string _playerUrl =
        $"https://youtubei.googleapis.com/youtubei/v1/player?key={apiKey}&prettyPrint=true" +
        "&fields=videoDetails.lengthSeconds,videoDetails.thumbnail," +
        "microformat.playerMicroformatRenderer(publishDate,uploadDate)";

    /// <inheritdoc/>
    public async Task<YoutubeVideo?> GetYoutubeVideoAsync(string id, CancellationToken cancellationToken = default)
    {
        var request = new YoutubeVideoRequest(id);

        var nextTask = httpClient.PostAsJsonAsync(_nextUrl, request, InnerTubeJsonContext.Default.YoutubeVideoRequest, cancellationToken);
        var playerTask = httpClient.PostAsJsonAsync(_playerUrl, request, InnerTubeJsonContext.Default.YoutubeVideoRequest, cancellationToken);

        await Task.WhenAll(nextTask, playerTask);

        using var nextResponse = await nextTask;
        using var playerResponse = await playerTask;

        if (!nextResponse.IsSuccessStatusCode || !playerResponse.IsSuccessStatusCode)
            return null;

        await using var nextStream = await nextResponse.Content.ReadAsStreamAsync(cancellationToken);
        await using var playerStream = await playerResponse.Content.ReadAsStreamAsync(cancellationToken);

        using var nextDoc = await JsonDocument.ParseAsync(nextStream, cancellationToken: cancellationToken);
        using var playerDoc = await JsonDocument.ParseAsync(playerStream, cancellationToken: cancellationToken);

#if DEBUG
        var json = await playerResponse.Content.ReadAsStringAsync(cancellationToken);
        File.WriteAllText("response.json", json);
#endif

        return VideoResponseParser.ParseMetadata(id, nextDoc.RootElement, playerDoc.RootElement);
    }
}