using System;
using System.Collections.Generic;
using Blast.API.Controllers.Speech;
using Blast.API.Core.Controllers.Keyboard;
using Blast.API.Core.Controllers.Speech;
using Blast.API.Core.Hotkeys;
using Blast.API.Core.Interfaces;
using Blast.API.Core.Search;
using Blast.API.Hotkeys;
using Blast.API.Search;
using Blast.Core.Interfaces;

namespace QuickNotes.Fluent.Plugin.Tests;

/// <summary>
/// No-op implementations for unit tests. SearchApplicationSettingsPage constructor
/// requires several singletons to be initialized.
/// </summary>
internal sealed class NoOpHotkeyManager : IHotkeyManager
{
    public void ToggleKeyHook(KeyHookType keyHookType, bool keyHook) { }
    public KeyState GetKeyState(VirtualKey virtualKey) => default;
    public bool CanRegisterHotkey(List<VirtualKey> hotkeys) => true;
    public bool IsHotkeyRegistered(Hotkey hotkey) => false;
    public bool RegisterHotkey(Hotkey hotkey) => true;
    public bool UnregisterHotkey(Hotkey hotkey) => true;
#pragma warning disable CS0067
    public event EventHandler<Hotkey>? HotkeyPressed;
    public event EventHandler<KeyPressedEventArgs>? KeyPressed;
    public event EventHandler<KeyPressedEventArgs>? KeyPressedSynchronous;
    public event EventHandler<MousePressedEventArgs>? MousePressed;
#pragma warning restore CS0067
    public void Dispose() { }
}

internal sealed class NoOpSpeechController : ISpeechController
{
    public bool UseSFX => false;
    public bool IsEnabled => false;
    public void RepeatLastSpeak() { }
    public void QueueSpeak(string text, bool cancelPrevious = false, bool waitForSpeech = false, bool allowCancel = true) { }
    public void CancelAll() { }
    public void DescribeSearchResult(ISearchResult searchResult, ICollection<ISearchResult> searchResults) { }
    public void DescribeSearchOperation(ISearchOperation searchOperation, bool cancelPrevious = true, bool waitForSpeech = false, bool speakKeyGesture = true) { }
#pragma warning disable CS0067
    public event EventHandler<bool>? OnSpeechModeToggled;
#pragma warning restore CS0067
}

internal sealed class NoOpSearchWindowController : ISearchWindowController
{
    public bool IsLoaded => false;
    public bool IsHotkeyControlInFocus => false;
    public IViewWindow Instance => null!;
    public void OpenSearchWindow() { }
    public void CleanSearchOperationsForId(string id) { }
    public void SetSelectedResult(ISearchResult searchResult) { }
    public void TriggerSearchResult(ISearchResult searchResult, ISearchOperation? searchOperation = null) { }
#pragma warning disable CS0067
    public event EventHandler? OnSearchWindowHidden;
    public event EventHandler? OnFinishLoading;
#pragma warning restore CS0067
}

/// <summary>
/// xUnit collection fixture that initializes required singletons once for all tests.
/// </summary>
public sealed class HotkeyFixture
{
    public HotkeyFixture()
    {
        HotkeyManager.HotkeyManagerInstance = new NoOpHotkeyManager();
        SpeechControllerUtils.SpeechController = new NoOpSpeechController();
        SearchWindow.SearchWindowControllerInstance = new NoOpSearchWindowController();
    }
}

[CollectionDefinition("HotkeyInitialized")]
public class HotkeyCollection : ICollectionFixture<HotkeyFixture> { }
