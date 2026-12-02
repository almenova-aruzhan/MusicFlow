namespace MusicFlow.Tests;

[TestFixture]
[Category("Regression")]
public class PlaylistServiceTests
{
    private PlaylistService _service = null!;

    [SetUp]
    public void SetUp() => _service = new PlaylistService();

    [Test, Category("Smoke")]
    public void Create_Valid_PlaylistAdded()
    {
        var p = _service.Create(TestData.User(), "Для учебы");
        Assert.Multiple(() =>
        {
            Assert.That(p.Name, Is.EqualTo("Для учебы"));
            Assert.That(_service.Playlists, Has.Count.EqualTo(1));
        });
    }

    [Test]
    public void Create_EmptyName_Throws() =>
        Assert.Throws<ArgumentException>(() => _service.Create(TestData.User(), "  "));

    [Test]
    public void Create_DuplicateName_Throws()
    {
        _service.Create(TestData.User(), "Chill");
        Assert.Throws<InvalidOperationException>(() => _service.Create(TestData.User(), "chill"));
    }

    [Test, Category("Smoke")]
    public void AddTrack_Valid_Added()
    {
        var p = _service.Create(TestData.User(), "Mix");
        _service.AddTrack(p, TestData.Song());
        Assert.That(p.Tracks, Has.Count.EqualTo(1));
    }

    [Test]
    public void AddTrack_Duplicate_Throws()
    {
        var p = _service.Create(TestData.User(), "Mix");
        _service.AddTrack(p, TestData.Song("A"));
        Assert.Throws<InvalidOperationException>(() => _service.AddTrack(p, TestData.Song("A")));
    }

    [Test]
    public void AddTrack_ExplicitForTeen_Throws()
    {
        var p = _service.Create(TestData.User(age: 15), "Mix");
        Assert.Throws<InvalidOperationException>(() => _service.AddTrack(p, TestData.Song(isExplicit: true)));
    }

    [Test]
    public void AddTrack_FreeLimit_51stThrows()
    {
        var p = _service.Create(TestData.User(plan: Plan.Free), "Free");
        for (int i = 0; i < PlaylistService.FreeLimit; i++) _service.AddTrack(p, TestData.Song($"S{i}"));
        Assert.Throws<InvalidOperationException>(() => _service.AddTrack(p, TestData.Song("Extra")));
    }

    [Test]
    public void AddTrack_Premium_NoLimit()
    {
        var p = _service.Create(TestData.User(plan: Plan.Premium), "Big");
        for (int i = 0; i < 60; i++) _service.AddTrack(p, TestData.Song($"S{i}"));
        Assert.That(p.Tracks, Has.Count.EqualTo(60));
    }

    [Test]
    public void RemoveTrack_Removes()
    {
        var p = _service.Create(TestData.User(), "Mix");
        var s = TestData.Song();
        _service.AddTrack(p, s);
        Assert.That(_service.RemoveTrack(p, s), Is.True);
    }

    [Test]
    public void TotalDuration_Formatted()
    {
        var p = _service.Create(TestData.User(), "Long");
        _service.AddTrack(p, new Track("A", "X", 3600));
        _service.AddTrack(p, new Track("B", "X", 125));
        Assert.That(_service.TotalDuration(p), Is.EqualTo("1:02:05"));
    }
}
