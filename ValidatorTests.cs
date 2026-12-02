namespace MusicFlow.Tests;

[TestFixture]
[Category("Regression")]
public class ValidatorTests
{
    [Test, Category("Smoke")]
    public void Email_Valid() => Assert.That(Validator.IsValidEmail("user@musicflow.kz"), Is.True);

    [TestCase("user@mail", false)]
    [TestCase("usermail.kz", false)]
    [TestCase("user @mail.kz", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void Email_Invalid(string? email, bool expected) =>
        Assert.That(Validator.IsValidEmail(email), Is.EqualTo(expected));

    [TestCase(12, false)]
    [TestCase(13, true)]
    [TestCase(30, true)]
    public void CanRegister_ByAge(int age, bool expected) =>
        Assert.That(Validator.CanRegister(age), Is.EqualTo(expected));

    [Test]
    public void Explicit_Adult_Allowed() =>
        Assert.That(Validator.CanListenExplicit(TestData.User(25)), Is.True);

    [Test]
    public void Explicit_Teen_Forbidden() =>
        Assert.That(Validator.CanListenExplicit(TestData.User(15)), Is.False);

    [Test, Category("Smoke")]
    public void Track_Valid() => Assert.That(Validator.IsValidTrack(TestData.Song()), Is.True);

    [TestCase(0, false)]
    [TestCase(3600, true)]
    [TestCase(3601, false)]
    public void Track_Duration(int sec, bool expected) =>
        Assert.That(Validator.IsValidTrack(new Track("T", "A", sec)), Is.EqualTo(expected));
}
