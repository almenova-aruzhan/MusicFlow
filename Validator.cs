using System.Text.RegularExpressions;

namespace MusicFlow;

public static class Validator
{
    public const int MinAge = 13;        // регистрация с 13 лет
    public const int ExplicitAge = 18;   // треки 18+ — с 18 лет
    public const int MaxTrackSec = 3600; // трек не длиннее часа

    private static readonly Regex Email = new(@"^[^@\s]+@[^@\s]+\.[a-z]{2,}$", RegexOptions.IgnoreCase);

    public static bool IsValidEmail(string? email) =>
        !string.IsNullOrWhiteSpace(email) && Email.IsMatch(email.Trim());

    public static bool CanRegister(int age) => age >= MinAge;

    public static bool CanListenExplicit(User user) => user.Age >= ExplicitAge;

    public static bool IsValidTrack(Track track) =>
        !string.IsNullOrWhiteSpace(track.Title) &&
        !string.IsNullOrWhiteSpace(track.Artist) &&
        track.DurationSec > 0 && track.DurationSec <= MaxTrackSec;
}
