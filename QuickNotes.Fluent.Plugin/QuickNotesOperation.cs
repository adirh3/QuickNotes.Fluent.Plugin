using Avalonia.Input;
using Blast.Core.Results;

namespace QuickNotes.Fluent.Plugin;

public enum NoteOperationType
{
    CreateNote,
    EditNote,
    DeleteNote
}

public sealed class QuickNotesOperation : SearchOperationBase
{
    public static readonly QuickNotesOperation SaveNote = new(
        "Save as Note", "Save the typed text as a quick note",
        NoteOperationType.CreateNote, "\uE710",
        new KeyGesture(Key.S, KeyModifiers.Control));

    public static readonly QuickNotesOperation Edit = new(
        "Edit Note", "Edit the note text",
        NoteOperationType.EditNote, "\uE70F",
        new KeyGesture(Key.F2));

    public static readonly QuickNotesOperation Delete = new(
        "Delete Note", "Delete the note permanently",
        NoteOperationType.DeleteNote, "\uE74D",
        new KeyGesture(Key.Delete));

    private QuickNotesOperation(string name, string description,
        NoteOperationType operationType, string iconGlyph, KeyGesture keyGesture)
        : base(name, description, iconGlyph)
    {
        NoteOperation = operationType;
        KeyGesture = keyGesture;
        HideMainWindow = false;
    }

    public NoteOperationType NoteOperation { get; }
}
