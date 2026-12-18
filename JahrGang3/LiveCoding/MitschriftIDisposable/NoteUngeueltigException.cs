public class NoteUngeueltigException : Exception
{
    public int Note { get; init; }

    public NoteUngeueltigException(string name, int note) : base($"Note {note} für {name} ist ungültig.")
    {
        Note = note;
    }
}
