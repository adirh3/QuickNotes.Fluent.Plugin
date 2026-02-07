using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Blast.Core;
using Blast.Core.Interfaces;
using Blast.Core.Objects;
using Blast.Core.Results;

namespace QuickNotes.Fluent.Plugin;

public sealed class QuickNotesSearchApp : ISearchApplication
{
    private const string SearchAppName = "Quick Notes";
    private const string MainTag = "notes";

    private readonly List<ISearchOperation> _noteOperations;
    private readonly List<ISearchOperation> _createOperations;
    private readonly List<SearchTag> _defaultTags;
    private readonly SearchApplicationInfo _applicationInfo;
    private readonly QuickNotesSettingsPage _settingsPage;

    public QuickNotesSearchApp()
    {
        _noteOperations = new List<ISearchOperation>
        {
            QuickNotesOperation.Edit,
            QuickNotesOperation.Delete
        };

        _createOperations = new List<ISearchOperation>
        {
            QuickNotesOperation.SaveNote
        };

        _defaultTags = new List<SearchTag>
        {
            new()
            {
                Name = MainTag,
                Description = "Search & create quick notes",
                IconGlyph = "\uE8A5"
            }
        };

        _applicationInfo = new SearchApplicationInfo(
            SearchAppName,
            "Quickly create, search and manage lightweight notes from your search bar",
            _noteOperations)
        {
            SearchTagOnly = true,
            MinimumSearchLength = 0,
            MinimumTagSearchLength = 0,
            SearchEmptyTextEmptyTag = false,
            IsProcessSearchEnabled = false,
            IsProcessSearchOffline = false,
            SearchAllTime = ApplicationSearchTime.Fast,
            ApplicationIconGlyph = "\uE8A5",
            DefaultSearchTags = _defaultTags,
            SearchTagName = MainTag,
            SearchTagDescription = "search & create quick notes"
        };

        try
        {
            _settingsPage = new QuickNotesSettingsPage(_applicationInfo);
            _applicationInfo.SettingsPage = _settingsPage;
        }
        catch
        {
            // Test / headless context
        }
    }

    public ValueTask LoadSearchApplicationAsync() => ValueTask.CompletedTask;

    public SearchApplicationInfo GetApplicationInfo() => _applicationInfo;

    public async IAsyncEnumerable<ISearchResult> SearchAsync(
        SearchRequest searchRequest,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || searchRequest.SearchType == SearchType.SearchProcess)
            yield break;

        if (!searchRequest.SearchedTag.Contains(MainTag, StringComparison.OrdinalIgnoreCase))
            yield break;

        if (_settingsPage == null)
            yield break;

        string searchedText = searchRequest.DisplayedSearchText?.Trim() ?? string.Empty;
        int maxResults = _settingsPage.MaxNotesDisplayed;

        var matchedNotes = _settingsPage.SearchNotes(searchedText, maxResults);
        bool anyMatch = false;

        foreach (var (note, score) in matchedNotes)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            anyMatch = true;
            yield return new QuickNotesSearchResult(
                note, searchedText, score, _noteOperations, _defaultTags);
        }

        if (!string.IsNullOrEmpty(searchedText) && _settingsPage.ShowCreateSuggestion)
        {
            double createScore = anyMatch ? 0.5 : 10;
            yield return new QuickNotesSearchResult(
                searchedText, searchedText, createScore, _createOperations, _defaultTags);
        }
    }

    public ValueTask<IHandleResult> HandleSearchResult(ISearchResult searchResult)
    {
        if (searchResult is not QuickNotesSearchResult noteResult || _settingsPage == null)
            return ValueTask.FromResult<IHandleResult>(new HandleResult(false, false));

        if (noteResult.SelectedOperation is not QuickNotesOperation operation)
        {
            if (noteResult.IsCreateNew)
                return ValueTask.FromResult<IHandleResult>(HandleCreateNote(noteResult));
            // Default Enter on existing note: no-op (user can Ctrl+C to copy via built-in copy)
            return ValueTask.FromResult<IHandleResult>(new HandleResult(false, false));
        }

        HandleResult result = operation.NoteOperation switch
        {
            NoteOperationType.CreateNote => HandleCreateNote(noteResult),
            NoteOperationType.EditNote => HandleEditNote(noteResult),
            NoteOperationType.DeleteNote => HandleDeleteNote(noteResult),
            _ => new HandleResult(false, false)
        };

        return ValueTask.FromResult<IHandleResult>(result);
    }

    private HandleResult HandleCreateNote(QuickNotesSearchResult noteResult)
    {
        string text = noteResult.OriginalSearchText;
        if (string.IsNullOrWhiteSpace(text))
            return new HandleResult(false, false);

        _settingsPage.CreateNote(text);

        return new HandleResult(true, true)
        {
            SearchRequest = new SearchRequest(string.Empty, MainTag, SearchType.SearchAll)
        };
    }

    private HandleResult HandleEditNote(QuickNotesSearchResult noteResult)
    {
        if (noteResult.Note == null)
            return new HandleResult(false, false);

        string editText = noteResult.Note.Title;
        _settingsPage.DeleteNote(noteResult.Note.Id);
        noteResult.RemoveResult = true;

        return new HandleResult(true, true)
        {
            SearchRequest = new SearchRequest(editText, MainTag, SearchType.SearchAll)
        };
    }

    private HandleResult HandleDeleteNote(QuickNotesSearchResult noteResult)
    {
        if (noteResult.Note == null)
            return new HandleResult(false, false);

        bool deleted = _settingsPage.DeleteNote(noteResult.Note.Id);
        if (deleted)
            noteResult.RemoveResult = true;

        return new HandleResult(deleted, deleted)
        {
            SearchRequest = deleted
                ? new SearchRequest(string.Empty, MainTag, SearchType.SearchAll)
                : null
        };
    }

    public ValueTask<ISearchResult> GetSearchResultForId(object searchObjectId)
    {
        if (searchObjectId is not string noteId || _settingsPage == null)
            return ValueTask.FromResult<ISearchResult>(null);

        NoteItem note = _settingsPage.FindNote(noteId);
        if (note == null)
            return ValueTask.FromResult<ISearchResult>(null);

        return ValueTask.FromResult<ISearchResult>(
            new QuickNotesSearchResult(note, string.Empty, 1.0, _noteOperations, _defaultTags));
    }
}
