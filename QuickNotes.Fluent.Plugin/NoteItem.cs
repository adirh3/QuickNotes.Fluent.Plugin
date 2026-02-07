using System;
using System.Text.Json.Serialization;

namespace QuickNotes.Fluent.Plugin;

/// <summary>
/// Represents a single quick note persisted via settings.
/// </summary>
public sealed class NoteItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("createdUtc")]
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("modifiedUtc")]
    public DateTime ModifiedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Returns the display text for this note.
    /// </summary>
    public string GetDisplayTitle()
    {
        return !string.IsNullOrWhiteSpace(Title) ? Title : "(empty note)";
    }
}
