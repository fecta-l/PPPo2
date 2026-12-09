namespace FilmRental.AbstractFactory.Composition;

using FilmRental.AbstractFactory.Application;
using FilmRental.AbstractFactory.Factories;
using FilmRental.AbstractFactory.Presentation;

/// <summary>
/// Композиционный корень: единственное место, где создаются конкретные фабрики.
/// Остальной код зависит только от интерфейса IFilmFactory и абстрактных продуктов.
/// </summary>
public static class AppComposition
{
    public static ConsoleApplication Create()
    {
        var catalog = FilmCatalog.CreateDefault();

        var factories = new FilmFactoryProvider(new IFilmFactory[]
        {
            new RussianFilmFactory(),
            new EnglishFilmFactory(),
            new FrenchFilmFactory()
        });

        var service = new FilmRentalService(catalog, factories);
        return new ConsoleApplication(catalog, factories, service);
    }
}
