using System;
using System.Collections.Generic;
using System.Linq;
using Blast.API.Search;
using Blast.API.Settings;
using Blast.Core.Objects;

namespace QuickNotes.Fluent.Plugin;

public sealed class QuickNotesSettingsPage : SearchApplicationSettingsPage
{
    public QuickNotesSettingsPage(SearchApplicationInfo searchApplicationInfo)
        : base(searchApplicationInfo)
    {
    }

    [Setting(
        Name = nameof(MaxNotesDisplayed),
        DisplayedName = "Maximum notes shown",
        Description = "Maximum number of notes to display in search results",
        SettingCategoryName = "Display",
        IconGlyph = "\uE8FD",
        DefaultValue = 30,
        MinValue = 5,
        MaxValue = 200)]
    public int MaxNotesDisplayed { get; set; } = 30;

    [Setting(
        Name = nameof(ShowContentPreview),
        DisplayedName = "Show content preview",
        Description = "Display a preview of note content below the title",
        SettingCategoryName = "Display",
        IconGlyph = "\uE8A1",
        DefaultValue = true)]
    public bool ShowContentPreview { get; set; } = true;

    [Setting(
        Name = nameof(ConfirmBeforeDelete),
        DisplayedName = "Confirm before deleting",
        Description = "Show a confirmation before permanently deleting a note",
        SettingCategoryName = "Behavior",
        IconGlyph = "\uE74D",
        DefaultValue = true)]
    public bool ConfirmBeforeDelete { get; set; } = true;

    [Setting(
        Name = nameof(ShowCreateSuggestion),
        DisplayedName = "Suggest creating notes",
        Description = "When no matching notes are found, suggest creating a new note from the search text",
        SettingCategoryName = "Behavior",
        IconGlyph = "\uE710",
        DefaultValue = true)]
    public bool ShowCreateSuggestion { get; set; } = true;

    [Setting(
        Name = nameof(SavedNotes),
        RenderSetting = false,
        CanSyncSetting = true)]
    public List<NoteItem> SavedNotes { get; set; } = new();

    public IReadOnlyList<NoteItem> GetAllNotes()
    {
        return SavedNotes.OrderByDescending(n => n.ModifiedUtc).ToList();
    }

    public IReadOnlyList<(NoteItem Note, double Score)> SearchNotes(string query, int maxResults = 50)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return SavedNotes
                .OrderByDescending(n => n.ModifiedUtc)
                .Take(maxResults)
                .Select(n => (n, 1.0))
                .ToList();
        }

        var results = new List<(NoteItem Note, double Score)>();
        foreach (NoteItem note in SavedNotes)
        {
            string title = note.Title ?? string.Empty;
            double score = ScoreNote(title, query);
            if (score > 0)
                results.Add((note, score));
        }

        return results
            .OrderByDescending(r => r.Score)
            .ThenByDescending(r => r.Note.ModifiedUtc)
            .Take(maxResults)
            .ToList();
    }

    public NoteItem CreateNote(string title)
    {
        var note = new NoteItem
        {
            Title = title?.Trim() ?? string.Empty,
            CreatedUtc = DateTime.UtcNow,
            ModifiedUtc = DateTime.UtcNow
        };

        SavedNotes.Add(note);
        NotifyNotesChanged();
        return note;
    }

    public bool UpdateNote(string noteId, string newTitle)
    {
        NoteItem note = SavedNotes.FirstOrDefault(n => n.Id == noteId);
        if (note == null) return false;

        if (newTitle != null) note.Title = newTitle.Trim();
        note.ModifiedUtc = DateTime.UtcNow;

        NotifyNotesChanged();
        return true;
    }

    public bool DeleteNote(string noteId)
    {
        int removed = SavedNotes.RemoveAll(n => n.Id == noteId);
        if (removed > 0)
        {
            NotifyNotesChanged();
            return true;
        }
        return false;
    }

    public NoteItem FindNote(string noteId)
    {
        return SavedNotes.FirstOrDefault(n => n.Id == noteId);
    }

    private void NotifyNotesChanged()
    {
        OnPropertyChanged(nameof(SavedNotes));
    }

    private static double ScoreNote(string title, string query)
    {
        try
        {
            return title.SearchTokens(query, strictSearch: true);
        }
        catch
        {
            // Fallback for test/headless context where SearchHelper can't initialize
            return title.Contains(query, StringComparison.OrdinalIgnoreCase) ? 1.0 : 0;
        }
    }


}
