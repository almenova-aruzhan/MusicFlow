# Music Flow — регрессионное тестирование и CI (Лабораторная работа №13)

Music Flow — музыкальный сервис (как Spotify): подписки, плейлисты, проверка пользователей и треков.
Тесты — NUnit, конвейер CI — GitHub Actions. **Ничего устанавливать не нужно: всё делается на сайте GitHub в браузере.**

```
MusicFlow/
├── .github/workflows/tests.yml      ← конвейер CI
├── src/MusicFlow/                   ← код сервиса
│   ├── Models.cs  SubscriptionCalculator.cs  Validator.cs  PlaylistService.cs
└── tests/MusicFlow.Tests/           ← тесты
    ├── SubscriptionCalculatorTests.cs  ValidatorTests.cs  PlaylistServiceTests.cs
```

- `[Category("Regression")]` стоит на каждом классе тестов: это полный набор.
- `[Category("Smoke")]` дополнительно стоит на 6 главных тестах: это быстрая проверка.

## Шаг 1. Загрузить проект на GitHub
1. Зарегистрироваться на https://github.com (если нет аккаунта).
2. Справа вверху нажать **+ → New repository**, ввести имя `MusicFlow`, выбрать **Public** и нажать **Create repository**.
3. На открывшейся странице нажать ссылку **uploading an existing file**.
4. Распаковать архив, открыть папку `MusicFlow` и **перетащить в окно браузера всё её содержимое** (папки `.github`, `src`, `tests` и файлы `README.md`, `.gitignore`). Затем нажать **Commit changes**.
5. Проверить, что в репозитории есть папка `.github`. Если её нет (на Mac она скрыта), нажать **Add file → Create new file**, в поле имени ввести `.github/workflows/tests.yml`, вставить содержимое этого файла из архива и нажать **Commit changes**.

## Шаг 2. Успешный запуск конвейера
Открыть вкладку **Actions**. Запуск `tests` выполняется сам, примерно 1–2 минуты. Должны получиться две зелёные галочки ✅: `Smoke tests` → `Full regression + coverage`.
📸 Скриншот 1: список запусков. 📸 Скриншот 2: открытый job `regression`, шаг *Run regression tests*, где в конце видно `Passed!`.

(Если запуск не начался: Actions → tests → кнопка **Run workflow**.)

## Шаг 3. Внести регрессию
1. Открыть файл `src/MusicFlow/SubscriptionCalculator.cs` и нажать карандаш ✏️ (**Edit**).
2. Найти строку
   ```csharp
   if (months >= YearMonths) sum *= 1 - YearDiscount;
   ```
   и заменить `>=` на `>`.
3. Открыть `src/MusicFlow/Validator.cs` → ✏️ и в строке `user.Age >= ExplicitAge` тоже заменить `>=` на `>`.
4. Каждый раз нажимать **Commit changes**. В сообщении коммита можно написать «Рефакторинг условий».

Во вкладке **Actions** запуск станет красным ❌. Smoke-тесты пройдут, а в полном наборе упадёт `Premium_TwelveMonths_YearDiscount`. Годовая подписка на 12 месяцев больше не получает скидку: ожидалось `23904`, получено `29880`.
📸 Скриншот 3: красный запуск. 📸 Скриншот 4: журнал с `Failed Premium_TwelveMonths_YearDiscount`.

> Для выводов: дымовые тесты ошибку **не заметили**. Вторую ошибку (18-летнему пользователю запретили треки 18+) не заметил **ни один** тест, потому что возраст ровно 18 не проверялся.

## Шаг 4. Исправить и добавить тест на регрессию
1. В обоих файлах вернуть `>=` (✏️ → **Commit changes**).
2. **Add file → Create new file**, имя: `tests/MusicFlow.Tests/BoundaryRegressionTests.cs`, содержимое:
```csharp
namespace MusicFlow.Tests;

/// Регрессия: граничные значения (сломаны при замене >= на >)
[TestFixture]
[Category("Regression")]
public class BoundaryRegressionTests
{
    [Test, Category("Smoke")]
    public void YearDiscount_ExactlyTwelveMonths_Applied() =>
        Assert.That(new SubscriptionCalculator().Total(TestData.User(plan: Plan.Student), 12),
            Is.EqualTo(12384m)); // 1290 * 12 - 20%

    [Test, Category("Smoke")]
    public void Explicit_ExactlyEighteen_Allowed() =>
        Assert.That(Validator.CanListenExplicit(TestData.User(18)), Is.True);
}
```
3. Нажать **Commit changes**. Запуск снова зелёный ✅.
📸 Скриншот 5.

## Шаг 5. Отчёт о покрытии
Открыть последний зелёный запуск. На странице **Summary** есть таблица покрытия кода, а внизу в блоке **Artifacts** лежит архив `coverage-report` (внутри файл `index.html`).
📸 Скриншот 6.
