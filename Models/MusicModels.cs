namespace WhiteKeyNamesTrainer.Models;

/// <summary>
/// One of the 7 natural (white) keys, identified by its letter name A-G.
/// </summary>
public class NaturalNoteInfo
{
    /// <summary>Letter name, e.g. "C".</summary>
    public string Letter { get; init; } = string.Empty;

    /// <summary>Semitone offset from C within an octave (0, 2, 4, 5, 7, 9, 11).</summary>
    public int SemitoneFromC { get; init; }

    /// <summary>Position of this letter within the 7-note natural sequence, C=0 .. B=6.</summary>
    public int LetterIndex { get; init; }

    /// <summary>MIDI note number for this letter in the given octave (octave 4 => middle C = 60).</summary>
    public int MidiNoteForOctave(int octave) => 12 * (octave + 1) + SemitoneFromC;
}

/// <summary>Direction of white-key playback/teaching.</summary>
public enum PlaybackDirection
{
    Ascending,
    Descending,
    AscendingThenDescending
}

/// <summary>
/// A single step (white key) in a natural-note sequence being taught: its MIDI note number,
/// letter name, and octave.
/// </summary>
public class NoteStep
{
    public int MidiNote { get; init; }
    public string Letter { get; init; } = string.Empty;
    public int Octave { get; init; }
    public bool IsTonic { get; init; }

    /// <summary>Display label combining letter and octave, e.g. "C4".</summary>
    public string DisplayLabel => $"{Letter}{Octave}";
}

/// <summary>Represents a connected Web MIDI output device, mirrored from JS.</summary>
public class MidiDeviceInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
}

/// <summary>Outcome of the most recent flashcard-quiz guess.</summary>
public enum QuizFeedback
{
    None,
    Correct,
    Incorrect
}

/// <summary>Which direction the flashcard quiz tests: recognizing a highlighted key,
/// or locating the key that matches a given letter name.</summary>
public enum QuizMode
{
    /// <summary>A key is highlighted (unlabeled); the learner names it.</summary>
    NameTheKey,

    /// <summary>A letter name is shown; the learner finds and clicks the matching key.</summary>
    FindTheKey
}
