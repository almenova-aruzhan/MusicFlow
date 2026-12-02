namespace MusicFlow.Tests;

internal static class TestData
{
    public static User User(int age = 20, Plan plan = Plan.Premium) =>
        new("Молдир", "moldir@mail.kz", age, plan);

    public static Track Song(string title = "Song", bool isExplicit = false) =>
        new(title, "Artist", 200, isExplicit);
}
