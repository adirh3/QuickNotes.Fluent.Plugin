using System;
using System.Collections.Generic;
using Blast.Core.Interfaces;
using Blast.Core.Objects;
using Blast.Core.Results;

namespace QuickNotes.Fluent.Plugin;

/// <summary>
/// Search result representing an existing note.
/// </summary>
public sealed class QuickNotesSearchResult : SearchResultBase
{
    private const string SearchAppName = "Quick Notes";

    /// <summary>The underlying note (null for "create new" results).</summary>
    public NoteItem Note { get; }

    /// <summary>Whether this result represents a "create new note" action.</summary>
    public bool IsCreateNew { get; }

    /// <summary>The original text the user typed (used when creating a new note).</summary>
    public string OriginalSearchText { get; }

    public override bool ShouldCacheResult => false;

    /// <summary>Constructor for existing note results.</summary>
    public QuickNotesSearchResult(
        NoteItem note,
        string searchedText,
        double score,
        IList<ISearchOperation> supportedOperations,
        ICollection<SearchTag> tags) : base(
            SearchAppName,
            note.GetDisplayTitle(),
            searchedText,
            "Note",
            score,
            supportedOperations,
            tags)
    {
        Note = note;
        OriginalSearchText = searchedText;
        IsCreateNew = false;

        UseIconGlyph = true;
        IconGlyph = "\uE8A5";
        CanPin = true;
        SearchObjectId = note.Id;
        PinUniqueId = "QuickNotes_" + note.Id;

        DateTime localModified = note.ModifiedUtc.ToLocalTime();
        string dateStr = localModified.ToString("g");
        AdditionalInformation = dateStr;
        ShowAdditionalInformation = true;

        Context = note.Title;
        GroupName = SearchAppName;

        InformationElements = new List<InformationElement>
        {
            new("Created", note.CreatedUtc.ToLocalTime().ToString("g")),
            new("Modified", dateStr)
        };
    }

    /// <summary>Constructor for "create new note" results.</summary>
    public QuickNotesSearchResult(
        string newNoteText,
        string searchedText,
        double score,
        IList<ISearchOperation> supportedOperations,
        ICollection<SearchTag> tags) : base(
            SearchAppName,
            "Save note: " + newNoteText,
            searchedText,
            "New Note",
            score,
            supportedOperations,
            tags)
    {
        Note = null;
        OriginalSearchText = newNoteText;
        IsCreateNew = true;

        UseIconGlyph = true;
        IconGlyph = "\uE710";
        CanPin = false;
        IsSearchGranted = true;
        DisableMachineLearning = true;
        GroupName = SearchAppName;
        AdditionalInformation = "Press Enter to save as a quick note";
        ShowAdditionalInformation = true;
        Context = newNoteText;
    }

    protected override void OnSelectedSearchResultChanged() { }

    private bool Equals(QuickNotesSearchResult other)
    {
        if (IsCreateNew || other.IsCreateNew)
            return IsCreateNew == other.IsCreateNew && ResultName == other.ResultName;
        return Note?.Id == other.Note?.Id;
    }

    public override bool Equals(object obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((QuickNotesSearchResult)obj);
    }

    public override int GetHashCode()
    {
        return Note != null ? Note.Id.GetHashCode() : (OriginalSearchText?.GetHashCode() ?? 0);
    }
}
