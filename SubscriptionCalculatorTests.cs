namespace MusicFlow.Tests;

[TestFixture]
[Category("Regression")]
public class SubscriptionCalculatorTests
{
    private SubscriptionCalculator _calc = null!;

    [SetUp]
    public void SetUp() => _calc = new SubscriptionCalculator();

    [Test, Category("Smoke")]
    public void Premium_OneMonth_FullPrice() =>
        Assert.That(_calc.Total(TestData.User(plan: Plan.Premium), 1), Is.EqualTo(2490m));

    [Test, Category("Smoke")]
    public void Free_AlwaysZero() =>
        Assert.That(_calc.Total(TestData.User(plan: Plan.Free), 6), Is.EqualTo(0m));

    [Test]
    public void Premium_TwelveMonths_YearDiscount() =>
        Assert.That(_calc.Total(TestData.User(plan: Plan.Premium), 12), Is.EqualTo(23904m)); // 29880 - 20%

    [Test]
    public void Family_SixMonths_NoDiscount() =>
        Assert.That(_calc.Total(TestData.User(plan: Plan.Family), 6), Is.EqualTo(23940m));

    [TestCase(Plan.Student, 1290)]
    [TestCase(Plan.Premium, 2490)]
    [TestCase(Plan.Family, 3990)]
    public void MonthlyPrice_ByPlan(Plan plan, int expected) =>
        Assert.That(_calc.MonthlyPrice(plan), Is.EqualTo((decimal)expected));

    [Test]
    public void Student_Age25_Allowed() =>
        Assert.That(_calc.Total(TestData.User(25, Plan.Student), 1), Is.EqualTo(1290m));

    [Test]
    public void Student_Age26_Forbidden() =>
        Assert.Throws<InvalidOperationException>(() => _calc.Total(TestData.User(26, Plan.Student), 1));

    [TestCase(0)]
    [TestCase(-3)]
    public void Months_NotPositive_Throws(int months) =>
        Assert.Throws<ArgumentException>(() => _calc.Total(TestData.User(), months));
}
