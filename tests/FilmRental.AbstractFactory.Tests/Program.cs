using System.Text;
using FilmRental.AbstractFactory.Application;
using FilmRental.AbstractFactory.Domain;
using FilmRental.AbstractFactory.Domain.Products;
using FilmRental.AbstractFactory.Factories;

Console.OutputEncoding = Encoding.UTF8;

var tests = new List<(string Name, Action Run)>
{
    ("Русская фабрика создаёт дорожку и субтитры на русском языке", () =>
    {
        var factory = new RussianFilmFactory();
        var audio = factory.CreateAudioTrack();
        var subtitles = factory.CreateSubtitleTrack();

        AssertEqual(Language.Russian, factory.Language, "язык фабрики");
        AssertEqual(Language.Russian, audio.Language, "язык дорожки");
        AssertEqual(Language.Russian, subtitles.Language, "язык субтитров");
        AssertEqual("AC-3", audio.Format, "формат дорожки");
        AssertEqual("SRT", subtitles.Format, "формат субтитров");
    }),

    ("Английская фабрика создаёт согласованную пару продуктов", () =>
    {
        var factory = new EnglishFilmFactory();
        var audio = factory.CreateAudioTrack();
        var subtitles = factory.CreateSubtitleTrack();

        AssertEqual(Language.English, factory.Language, "язык фабрики");
        AssertEqual(Language.English, audio.Language, "язык дорожки");
        AssertEqual(Language.English, subtitles.Language, "язык субтитров");
        AssertEqual("DTS", audio.Format, "формат дорожки");
        Assert(subtitles.ForHearingImpaired, "английские субтитры должны быть версией SDH");
    }),

    ("Французская фабрика создаёт согласованную пару продуктов", () =>
    {
        var factory = new FrenchFilmFactory();
        var audio = factory.CreateAudioTrack();
        var subtitles = factory.CreateSubtitleTrack();

        AssertEqual(Language.French, factory.Language, "язык фабрики");
        AssertEqual(Language.French, audio.Language, "язык дорожки");
        AssertEqual(Language.French, subtitles.Language, "язык субтитров");
        AssertEqual("AAC", audio.Format, "формат дорожки");
        AssertEqual("VTT", subtitles.Format, "формат субтитров");
    }),

    ("Провайдер возвращает фабрику запрошенного языка", () =>
    {
        var provider = NewProvider();
        var languages = new[] { Language.Russian, Language.English, Language.French };

        foreach (var language in languages)
        {
            AssertEqual(language, provider.Get(language).Language, $"фабрика для языка {language}");
        }
    }),

    ("Провайдер отклоняет неизвестный язык", () =>
    {
        Throws<ArgumentOutOfRangeException>(
            () => NewProvider().Get((Language)99),
            "неизвестный язык должен быть отклонён");
    }),

    ("Сервис аренды возвращает согласованный комплект для всех фильмов и языков", () =>
    {
        var service = NewService();
        var languages = new[] { Language.Russian, Language.English, Language.French };
        var checkedCount = 0;

        foreach (var film in FilmCatalog.CreateDefault().All)
        {
            foreach (var language in languages)
            {
                var package = service.Rent(film.Id, language);

                AssertEqual(film.Id, package.Film.Id, "код фильма");
                AssertEqual(language, package.Audio.Language, "язык дорожки");
                AssertEqual(language, package.Subtitles.Language, "язык субтитров");
                AssertEqual(package.Audio.Language, package.Subtitles.Language, "языки продуктов");
                checkedCount++;
            }
        }

        AssertEqual(15, checkedCount, "число проверенных комплектов");
    }),

    ("Смена языка звуковой дорожки автоматически меняет субтитры", () =>
    {
        var service = NewService();
        var package = service.Rent(1, Language.Russian);

        var changed = service.ChangeAudioLanguage(package, Language.English);

        AssertEqual(Language.English, changed.Audio.Language, "язык новой дорожки");
        AssertEqual(Language.English, changed.Subtitles.Language, "язык новых субтитров");
        AssertEqual(1, changed.Film.Id, "фильм не должен меняться");
    }),

    ("Смена языка субтитров автоматически меняет звуковую дорожку", () =>
    {
        var service = NewService();
        var package = service.Rent(1, Language.Russian);

        var changed = service.ChangeSubtitleLanguage(package, Language.French);

        AssertEqual(Language.French, changed.Audio.Language, "язык новой дорожки");
        AssertEqual(Language.French, changed.Subtitles.Language, "язык новых субтитров");
        AssertEqual(1, changed.Film.Id, "фильм не должен меняться");
    }),

    ("Нельзя собрать комплект из продуктов разных языков", () =>
    {
        var film = FilmCatalog.CreateDefault().All[0];

        Throws<InvalidOperationException>(
            () => new FilmPackage(film, new RussianAudioTrack(), new EnglishSubtitleTrack()),
            "смешивание языков должно запрещаться");
    }),

    ("Неизвестный фильм не выдаётся в прокат", () =>
    {
        Throws<KeyNotFoundException>(
            () => NewService().Rent(99, Language.Russian),
            "фильм с несуществующим кодом должен быть отклонён");
    }),

    ("Разные фабрики создают разные классы продуктов", () =>
    {
        var provider = NewProvider();
        var russian = provider.Get(Language.Russian);
        var english = provider.Get(Language.English);
        var french = provider.Get(Language.French);

        Assert(
            russian.CreateAudioTrack().GetType() != english.CreateAudioTrack().GetType() &&
            english.CreateAudioTrack().GetType() != french.CreateAudioTrack().GetType(),
            "звуковые дорожки разных языков должны быть разными классами");

        Assert(
            russian.CreateSubtitleTrack().GetType() != english.CreateSubtitleTrack().GetType() &&
            english.CreateSubtitleTrack().GetType() != french.CreateSubtitleTrack().GetType(),
            "субтитры разных языков должны быть разными классами");
    }),

    ("Все фильмы каталога доступны на всех языках", () =>
    {
        var service = NewService();
        var catalog = FilmCatalog.CreateDefault();
        var languages = NewProvider().AvailableLanguages;

        AssertEqual(3, languages.Count, "число доступных языков");

        foreach (var film in catalog.All)
        {
            foreach (var language in languages)
            {
                var package = service.Rent(film.Id, language);
                AssertEqual(film.Title, package.Film.Title, "название фильма");
            }
        }
    })
};

var passed = 0;
foreach (var (name, run) in tests)
{
    try
    {
        run();
        passed++;
        Console.WriteLine($"[OK]   {name}");
    }
    catch (Exception exception)
    {
        Console.WriteLine($"[FAIL] {name}");
        Console.WriteLine($"       {exception.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"Пройдено тестов: {passed} из {tests.Count}.");
return passed == tests.Count ? 0 : 1;

static FilmFactoryProvider NewProvider() =>
    new(new IFilmFactory[]
    {
        new RussianFilmFactory(),
        new EnglishFilmFactory(),
        new FrenchFilmFactory()
    });

static FilmRentalService NewService() =>
    new(FilmCatalog.CreateDefault(), NewProvider());

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertEqual<T>(T expected, T actual, string message)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException(
            $"{message}: ожидалось «{expected}», получено «{actual}».");
    }
}

static void Throws<TException>(Action action, string message)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }
    catch (Exception exception)
    {
        throw new InvalidOperationException(
            $"{message}: получено {exception.GetType().Name}, " +
            $"ожидалось {typeof(TException).Name}.");
    }

    throw new InvalidOperationException(
        $"{message}: исключение {typeof(TException).Name} не было брошено.");
}
