namespace MusicFlow.Tests;

/// Тесты на найденную регрессию: граничные значения (ошибка замены >= на >)
[TestFixture]
[Category("Regression")]
public class BoundaryRegressionTests
{
    [Test, Category("Smoke")]
    public void YearDiscount_ExactlyTwelveMonths_Applied() =>
        Assert.That(new SubscriptionCalculator().Total(TestData.User(plan: Plan.Student), 12),
            Is.EqualTo(12384m)); // 1290 * 12 - 20%

    [Test]
    public void YearDiscount_ElevenMonths_NotApplied() =>
        Assert.That(new SubscriptionCalculator().Total(TestData.User(plan: Plan.Student), 11),
            Is.EqualTo(14190m)); // 1290 * 11

    [Test, Category("Smoke")]
    public void Explicit_ExactlyEighteen_Allowed() =>
        Assert.That(Validator.CanListenExplicit(TestData.User(18)), Is.True);
}
