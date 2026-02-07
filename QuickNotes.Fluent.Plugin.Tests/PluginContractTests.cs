using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Blast.Core;
using Blast.Core.Interfaces;
using Blast.Core.Objects;
using Xunit;

namespace QuickNotes.Fluent.Plugin.Tests;

public sealed class PluginContractTests
{
    [Fact]
    public void SearchApp_implements_ISearchApplication_with_parameterless_ctor()
    {
        Type appType = typeof(QuickNotesSearchApp);
        Assert.True(typeof(ISearchApplication).IsAssignableFrom(appType));
        Assert.NotNull(appType.GetConstructor(Type.EmptyTypes));
    }

    [Fact]
    public void SearchApp_constructs_without_runtime()
    {
        var app = new QuickNotesSearchApp();
        SearchApplicationInfo appInfo = app.GetApplicationInfo();
        Assert.NotNull(appInfo);
        Assert.Equal("Quick Notes", appInfo.Name);
    }

    [Fact]
    public async Task SearchAsync_returns_no_results_for_unrelated_tag()
    {
        var app = new QuickNotesSearchApp();
        await app.LoadSearchApplicationAsync();
        var request = new SearchRequest("smoke", "not-the-plugin-tag", SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult _ in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            break;
        }

        Assert.False(yielded);
    }

    [Fact]
    public async Task SearchAsync_returns_process_search_empty()
    {
        var app = new QuickNotesSearchApp();
        await app.LoadSearchApplicationAsync();

        string tag = app.GetApplicationInfo().DefaultSearchTags.First().Name;
        var request = new SearchRequest("test", tag, SearchType.SearchProcess);

        var results = new List<ISearchResult>();
        await foreach (ISearchResult result in app.SearchAsync(request, CancellationToken.None))
        {
            results.Add(result);
        }

        Assert.Empty(results);
    }
}

[Collection("HotkeyInitialized")]
public sealed class SettingsPageNotesTests
{
    private static QuickNotesSettingsPage CreateSettings()
    {
        var info = new SearchApplicationInfo("Quick Notes", "test", new List<ISearchOperation>())
        {
            ApplicationIconGlyph = "\uE8A5",
            AddHotkeySettings = false
        };
        return new QuickNotesSettingsPage(info);
    }

    [Fact]
    public void Create_and_get_all()
    {
        var settings = CreateSettings();
        settings.CreateNote("Buy milk");
        settings.CreateNote("Meeting notes");

        var all = settings.GetAllNotes();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public void Search_by_title()
    {
        var settings = CreateSettings();
        settings.CreateNote("Buy milk");
        settings.CreateNote("Meeting notes");
        settings.CreateNote("Grocery list");

        var results = settings.SearchNotes("milk");
        Assert.True(results.Count >= 1);
        Assert.Contains(results, r => r.Note.Title == "Buy milk");
    }

    [Fact]
    public void Update_note()
    {
        var settings = CreateSettings();
        var note = settings.CreateNote("Original");

        bool updated = settings.UpdateNote(note.Id, newTitle: "Updated title");
        Assert.True(updated);

        var all = settings.GetAllNotes();
        Assert.Contains(all, n => n.Title == "Updated title");
    }

    [Fact]
    public void Delete_note()
    {
        var settings = CreateSettings();
        var note = settings.CreateNote("To be deleted");
        Assert.Single(settings.SavedNotes);

        bool deleted = settings.DeleteNote(note.Id);
        Assert.True(deleted);
        Assert.Empty(settings.SavedNotes);
    }

    [Fact]
    public void Search_empty_query_returns_all()
    {
        var settings = CreateSettings();
        settings.CreateNote("Note A");
        settings.CreateNote("Note B");

        var results = settings.SearchNotes("");
        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void Delete_nonexistent_returns_false()
    {
        var settings = CreateSettings();
        bool deleted = settings.DeleteNote("nonexistent-id");
        Assert.False(deleted);
    }

    [Fact]
    public void Find_note_by_id()
    {
        var settings = CreateSettings();
        var note = settings.CreateNote("Findable");

        var found = settings.FindNote(note.Id);
        Assert.NotNull(found);
        Assert.Equal("Findable", found.Title);
    }

    [Fact]
    public void SavedNotes_setting_is_non_rendered_and_synced()
    {
        var settings = CreateSettings();
        var savedNotesSetting = settings.Settings.FirstOrDefault(s => s.SettingName == nameof(settings.SavedNotes));
        Assert.NotNull(savedNotesSetting);
        Assert.False(savedNotesSetting.RenderSetting);
        Assert.True(savedNotesSetting.CanSyncSetting);
    }
}
