namespace MusicFlow;

/// <summary>Расчет стоимости подписки Music Flow.</summary>
public class SubscriptionCalculator
{
    public const int YearMonths = 12;           // оплата от 12 месяцев — годовая
    public const decimal YearDiscount = 0.20m;  // скидка за годовую оплату 20%
    public const int StudentMaxAge = 25;        // студенческий тариф — до 25 лет включительно

    /// <summary>Цена за месяц, тг.</summary>
    public decimal MonthlyPrice(Plan plan) => plan switch
    {
        Plan.Free => 0m,
        Plan.Student => 1290m,
        Plan.Premium => 2490m,
        Plan.Family => 3990m,
        _ => throw new ArgumentOutOfRangeException(nameof(plan))
    };

    public bool CanUseStudent(User user) => user.Age <= StudentMaxAge;

    /// <summary>Итоговая стоимость подписки на заданное число месяцев.</summary>
    public decimal Total(User user, int months)
    {
        if (months <= 0) throw new ArgumentException("Количество месяцев должно быть больше 0");
        if (user.Plan == Plan.Student && !CanUseStudent(user))
            throw new InvalidOperationException("Студенческий тариф доступен только до 25 лет");

        decimal sum = MonthlyPrice(user.Plan) * months;
        if (months >= YearMonths) sum *= 1 - YearDiscount;
        return Math.Round(sum, 2);
    }
}
