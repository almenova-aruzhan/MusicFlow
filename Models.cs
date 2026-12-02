namespace MusicFlow;

public enum Plan { Free, Student, Premium, Family }

public record Track(string Title, string Artist, int DurationSec, bool IsExplicit = false);

public record User(string Name, string Email, int Age, Plan Plan);

public class Playlist
{
    public string Name { get; init; } = "";
    public User Owner { get; init; } = null!;
    public List<Track> Tracks { get; } = new();
}
