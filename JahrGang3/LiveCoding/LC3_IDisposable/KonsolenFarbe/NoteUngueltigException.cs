// Eigene Exception: eine Note liegt nicht zwischen 1 und 5.
public class NoteUngueltigException : Exception
{
    public int Note { get; }

    public NoteUngueltigException(string name, int note)
        : base($"Note {note} für {name} ist ungültig")
    {
        Note = note;
    }
}
