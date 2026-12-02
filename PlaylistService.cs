namespace MusicFlow;

/// <summary>Работа с плейлистами Music Flow.</summary>
public class PlaylistService
{
    public const int FreeLimit = 50; // на бесплатном тарифе — до 50 треков в плейлисте

    private readonly List<Playlist> _playlists = new();
    public IReadOnlyList<Playlist> Playlists => _playlists;

    public Playlist Create(User owner, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название плейлиста не может быть пустым");
        if (!Validator.IsValidEmail(owner.Email))
            throw new ArgumentException("Некорректный email пользователя");
        if (_playlists.Any(p => p.Owner.Email == owner.Email &&
                                p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Плейлист с таким названием уже есть");

        var playlist = new Playlist { Name = name.Trim(), Owner = owner };
        _playlists.Add(playlist);
        return playlist;
    }

    public void AddTrack(Playlist playlist, Track track)
    {
        if (!Validator.IsValidTrack(track))
            throw new ArgumentException("Некорректный трек");
        if (track.IsExplicit && !Validator.CanListenExplicit(playlist.Owner))
            throw new InvalidOperationException("Трек 18+ недоступен пользователю");
        if (playlist.Owner.Plan == Plan.Free && playlist.Tracks.Count >= FreeLimit)
            throw new InvalidOperationException("Лимит бесплатного тарифа: 50 треков");
        if (playlist.Tracks.Contains(track))
            throw new InvalidOperationException("Трек уже есть в плейлисте");
        playlist.Tracks.Add(track);
    }

    public bool RemoveTrack(Playlist playlist, Track track) => playlist.Tracks.Remove(track);

    /// <summary>Общая длительность плейлиста в формате ч:мм:сс.</summary>
    public string TotalDuration(Playlist playlist)
    {
        var t = TimeSpan.FromSeconds(playlist.Tracks.Sum(x => x.DurationSec));
        return $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";
    }
}
