namespace FilmRental.AbstractFactory.Presentation;

using System.Text;
using FilmRental.AbstractFactory.Application;
using FilmRental.AbstractFactory.Domain;
using FilmRental.AbstractFactory.Factories;

/// <summary>
/// Консольное представление: интерактивное меню и демонстрационный сценарий.
/// </summary>
public sealed class ConsoleApplication
{
    private readonly FilmCatalog _catalog;
    private readonly FilmFactoryProvider _factories;
    private readonly FilmRentalService _service;

    public ConsoleApplication(
        FilmCatalog catalog,
        FilmFactoryProvider factories,
        FilmRentalService service)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(factories);
        ArgumentNullException.ThrowIfNull(service);

        _catalog = catalog;
        _factories = factories;
        _service = service;
    }

    public void Run(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (args.Any(arg => arg.Equals("--demo", StringComparison.OrdinalIgnoreCase)))
        {
            RunDemo();
            return;
        }

        RunInteractive();
    }

    // ------------------------------------------------------------------
    // демонстрационный сценарий для отчёта и автоматической проверки
    // ------------------------------------------------------------------

    private void RunDemo()
    {
        PrintHeader();
        PrintCatalog();
        PrintLanguages();

        Console.WriteLine("--- Сценарий 1. Аренда фильма №1 на русском языке ---");
        var package = _service.Rent(1, Language.Russian);
        PrintPackage(package);

        Console.WriteLine();
        Console.WriteLine("--- Сценарий 2. Смена языка звуковой дорожки на английский ---");
        package = _service.ChangeAudioLanguage(package, Language.English);
        Console.WriteLine("Клиент сменил язык дорожки — субтитры переключились автоматически:");
        PrintPackage(package);

        Console.WriteLine();
        Console.WriteLine("--- Сценарий 3. Смена языка субтитров на французский ---");
        package = _service.ChangeSubtitleLanguage(package, Language.French);
        Console.WriteLine("Клиент сменил язык субтитров — дорожка переключилась автоматически:");
        PrintPackage(package);

        Console.WriteLine();
        Console.WriteLine("--- Сценарий 4. Аренда фильма №3 сразу на французском языке ---");
        var amelie = _service.Rent(3, Language.French);
        PrintPackage(amelie);

        Console.WriteLine();
        Console.WriteLine("--- Сценарий 5. Проверка ошибок ---");
        TryRent(99, Language.Russian);
        TryGetFactory((Language)99);

        Console.WriteLine();
        Console.WriteLine("Демонстрация завершена: все комплекты согласованы по языку.");
    }

    private void TryRent(int filmId, Language language)
    {
        try
        {
            _service.Rent(filmId, language);
        }
        catch (Exception exception) when (
            exception is KeyNotFoundException or ArgumentOutOfRangeException)
        {
            Console.WriteLine($"Ожидаемый отказ: {exception.Message}");
        }
    }

    private void TryGetFactory(Language language)
    {
        try
        {
            _factories.Get(language);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine(
                $"Ожидаемый отказ: язык с кодом {(int)language} не поддерживается.");
        }
    }

    // ------------------------------------------------------------------
    // интерактивное меню
    // ------------------------------------------------------------------

    private void RunInteractive()
    {
        PrintHeader();
        FilmPackage? current = null;

        while (true)
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("  1 — арендовать фильм");
            Console.WriteLine("  2 — сменить язык звуковой дорожки");
            Console.WriteLine("  3 — сменить язык субтитров");
            Console.WriteLine("  0 — выход");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (choice == "0")
            {
                Console.WriteLine("До свидания!");
                return;
            }

            switch (choice)
            {
                case "1":
                    RentFromMenu(ref current);
                    break;
                case "2":
                case "3":
                    ChangeLanguageFromMenu(ref current, choice);
                    break;
                default:
                    Console.WriteLine("Неизвестное действие. Введите 0, 1, 2 или 3.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private void RentFromMenu(ref FilmPackage? current)
    {
        PrintCatalog();
        var filmId = ReadInt("Введите код фильма: ");
        PrintLanguages();
        var language = ReadLanguage();

        try
        {
            current = _service.Rent(filmId, language);
            Console.WriteLine("Комплект сформирован:");
            PrintPackage(current);
        }
        catch (Exception exception) when (
            exception is KeyNotFoundException or ArgumentOutOfRangeException)
        {
            Console.WriteLine($"Отказ: {exception.Message}");
        }
    }

    private void ChangeLanguageFromMenu(ref FilmPackage? current, string action)
    {
        if (current is null)
        {
            Console.WriteLine("Сначала арендуйте фильм (пункт 1).");
            return;
        }

        PrintLanguages();
        var language = ReadLanguage();

        current = action == "2"
            ? _service.ChangeAudioLanguage(current, language)
            : _service.ChangeSubtitleLanguage(current, language);

        Console.WriteLine(action == "2"
            ? "Язык звуковой дорожки изменён; субтитры переключены автоматически:"
            : "Язык субтитров изменён; звуковая дорожка переключена автоматически:");
        PrintPackage(current);
    }

    // ------------------------------------------------------------------
    // вывод и ввод
    // ------------------------------------------------------------------

    private void PrintHeader()
    {
        Console.WriteLine(new string('=', 78));
        Console.WriteLine("  КИНОПРОКАТ «КАДР» — паттерн «Абстрактная фабрика»");
        Console.WriteLine(new string('=', 78));
        Console.WriteLine("Звуковая дорожка и субтитры всегда поставляются на одном языке.");
        Console.WriteLine("Язык выбирает клиент, а пару продуктов создаёт фабрика этого языка.");
        Console.WriteLine();
    }

    private void PrintCatalog()
    {
        Console.WriteLine("Доступные фильмы:");
        foreach (var film in _catalog.All)
        {
            Console.WriteLine($"  [{film.Id}] {film.Describe()}");
        }
        Console.WriteLine();
    }

    private void PrintLanguages()
    {
        Console.WriteLine("Доступные языки:");
        foreach (var language in _factories.AvailableLanguages)
        {
            Console.WriteLine($"  [{(int)language}] {language.ToRussianName()} ({language.ToCode()})");
        }
        Console.WriteLine();
    }

    private static void PrintPackage(FilmPackage package)
    {
        Console.WriteLine(package.Describe());
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Нужно целое число. Попробуйте ещё раз.");
        }
    }

    private Language ReadLanguage()
    {
        while (true)
        {
            var value = ReadInt("Введите код языка: ");
            var language = (Language)value;

            if (_factories.AvailableLanguages.Contains(language))
            {
                return language;
            }

            Console.WriteLine("Такого языка нет в прокате. Попробуйте ещё раз.");
        }
    }
}
