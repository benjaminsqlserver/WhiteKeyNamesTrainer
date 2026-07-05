using WhiteKeyNamesTrainer.Models;

namespace WhiteKeyNamesTrainer.Services;

/// <summary>
/// Provides the 7 natural (white) keys A-G and generates ascending/descending
/// sequences of white-key note names spanning one or more octaves.
/// </summary>
public class WhiteKeyService
{
    // Natural notes in pitch order starting at C, with semitone offsets from C.
    private static readonly string[] Letters = { "C", "D", "E", "F", "G", "A", "B" };
    private static readonly int[] SemitoneOffsets = { 0, 2, 4, 5, 7, 9, 11 };

    /// <summary>The 7 natural (white) keys, in pitch order starting at C.</summary>
    public IReadOnlyList<NaturalNoteInfo> Notes { get; } = BuildNotes();

    private static List<NaturalNoteInfo> BuildNotes()
    {
        var list = new List<NaturalNoteInfo>();
        for (int i = 0; i < Letters.Length; i++)
        {
            list.Add(new NaturalNoteInfo
            {
                Letter = Letters[i],
                SemitoneFromC = SemitoneOffsets[i],
                LetterIndex = i
            });
        }
        return list;
    }

    /// <summary>
    /// Builds an ascending run of white keys (octaveSpan octaves, tonic to tonic),
    /// starting at the given letter/octave.
    /// </summary>
    public List<NoteStep> BuildAscending(NaturalNoteInfo startNote, int octave, int octaveSpan)
    {
        int totalSteps = 7 * octaveSpan + 1;
        var steps = new List<NoteStep>();
        for (int i = 0; i < totalSteps; i++)
        {
            int position = startNote.LetterIndex + i;
            int idx = position % 7;
            int octavesAdvanced = position / 7;
            int stepOctave = octave + octavesAdvanced;
            steps.Add(new NoteStep
            {
                MidiNote = 12 * (stepOctave + 1) + SemitoneOffsets[idx],
                Letter = Letters[idx],
                Octave = stepOctave,
                IsTonic = idx == startNote.LetterIndex
            });
        }
        return steps;
    }

    /// <summary>
    /// Builds a descending run of white keys (octaveSpan octaves, tonic down to tonic),
    /// starting at the given letter/octave.
    /// </summary>
    public List<NoteStep> BuildDescending(NaturalNoteInfo startNote, int octave, int octaveSpan)
    {
        int totalSteps = 7 * octaveSpan + 1;
        var steps = new List<NoteStep>();
        for (int i = 0; i < totalSteps; i++)
        {
            int position = startNote.LetterIndex - i;
            int idx = ((position % 7) + 7) % 7;
            int octavesDescended = FloorDiv(position, 7);
            int stepOctave = octave + octavesDescended;
            steps.Add(new NoteStep
            {
                MidiNote = 12 * (stepOctave + 1) + SemitoneOffsets[idx],
                Letter = Letters[idx],
                Octave = stepOctave,
                IsTonic = idx == startNote.LetterIndex
            });
        }
        return steps;
    }

    /// <summary>Builds the full teaching sequence: ascending then descending.</summary>
    public List<NoteStep> BuildAscendingThenDescending(NaturalNoteInfo startNote, int octave, int octaveSpan)
    {
        var asc = BuildAscending(startNote, octave, octaveSpan);
        var desc = BuildDescending(startNote, octave + octaveSpan, octaveSpan);
        var combined = new List<NoteStep>(asc);
        combined.AddRange(desc.Skip(1));
        return combined;
    }

    private static int FloorDiv(int a, int b)
    {
        int q = a / b;
        if ((a % b != 0) && ((a < 0) != (b < 0))) q--;
        return q;
    }
}
