using MauiApp2.Models;

namespace MauiApp2.Services;

/// <summary>
/// Локальные данные экранов. Сеть не используется.
/// Пустой список и ошибка загрузки переключаются из меню •••.
/// Слово «ошибка» или «error» в форме или поиске показывает состояние ошибки.
/// </summary>
public sealed class MockDataService
{
    public static MockDataService Current { get; } = new();

    public event Action? DataChanged;

    ListMode _routesMode = ListMode.Data;
    bool _forceSearchError;

    MockDataService()
    {
        User = new UserProfile
        {
            Username = "Username",
            Status = "Status or quote (пишет сам пользователь)",
            Email = "email",
            Avatar = "avatar_dog",
            Pet = new PetProfile
            {
                Name = "Namenamename",
                Age = "ageageageageage",
                Character = "descriptiondescriptiondescriptiondescriptiondescription",
                Photos =
                [
                    new PetPhoto { Image = "cat1" },
                    new PetPhoto { Image = "cat2" },
                    new PetPhoto { Image = "cat3" },
                    new PetPhoto { Image = "cat4" },
                    new PetPhoto { Image = "cat5" },
                    new PetPhoto { Image = "cat6" }
                ]
            }
        };

        Routes =
        [
            new WalkRoute
            {
                Title = "Название маршрута",
                Rating = "4,56",
                Description = "Краткое или не краткое описание чего-нибудь вот такого интересного и красивого в этом месте"
            },
            new WalkRoute
            {
                Title = "Путь к вознесению",
                Rating = "0,01",
                Description = "Краткое или не краткое описание чего-нибудь вот такого интересного и красивого в этом месте, плюс текст вот тут вот сильно-сильно-сильно-сильно-сильно-сильно-сильно-сильно больше, время 4:32 ночи, я хочу спаааааааааааааать"
            },
            new WalkRoute
            {
                Title = "Название маршрута",
                Rating = "3,24",
                Description = "Сложные жизненные ситуации заводят сильных котят в тупики..."
            },
            new WalkRoute
            {
                Title = "Название маршрута",
                Rating = "5,00",
                Description = "Все гул, только хочется найти путь в окне"
            }
        ];
    }

    public UserProfile User { get; }

    public List<WalkRoute> Routes { get; }

    public ListMode RoutesMode
    {
        get => _routesMode;
        set
        {
            _routesMode = value;
            DataChanged?.Invoke();
        }
    }

    public bool ForceSearchError
    {
        get => _forceSearchError;
        set
        {
            _forceSearchError = value;
            DataChanged?.Invoke();
        }
    }

    public IReadOnlyList<WalkRoute> GetRoutes() =>
        RoutesMode == ListMode.Empty ? [] : Routes;

    public IReadOnlyList<WalkRoute> GetMyWalks() => [];

    public SearchResult Search(string? query)
    {
        if (ForceSearchError || IsErrorToken(query ?? ""))
            return SearchResult.Fail("Не удалось выполнить поиск. Проверьте соединение и попробуйте еще раз");

        if (RoutesMode == ListMode.Error)
            return SearchResult.Fail("Не удалось загрузить маршруты. Повторите попытку позже");

        IEnumerable<WalkRoute> source = RoutesMode == ListMode.Empty ? [] : Routes;
        var text = (query ?? "").Trim();
        if (text.Length > 0)
        {
            source = source.Where(route =>
                route.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                route.Description.Contains(text, StringComparison.CurrentCultureIgnoreCase));
        }

        return SearchResult.Ok(source.ToList());
    }

    public OperationResult Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return OperationResult.Fail("Заполните почту и пароль");

        if (IsErrorToken(email) || IsErrorToken(password))
            return OperationResult.Fail("Не удалось войти. Проверьте почту и пароль");

        return OperationResult.Ok();
    }

    public OperationResult Register(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return OperationResult.Fail("Заполните почту и пароль");

        if (password.Trim().Length < 4)
            return OperationResult.Fail("Пароль должен содержать не меньше 4 символов");

        if (IsErrorToken(email) || IsErrorToken(password) || !email.Contains('@'))
            return OperationResult.Fail("Не удалось зарегистрироваться. Проверьте почту и пароль");

        return OperationResult.Ok();
    }

    public OperationResult ValidateRoute(string from, string to, string description, IEnumerable<string> stops)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            return OperationResult.Fail("Не удалось создать маршрут. Заполните поля «Из» и «В»");

        if (IsErrorToken(from) || IsErrorToken(to) || IsErrorToken(description) || stops.Any(IsErrorToken))
            return OperationResult.Fail("Не удалось сохранить маршрут. Попробуйте еще раз");

        return OperationResult.Ok();
    }

    public void AddRoute(string from, string to, string description)
    {
        var text = string.IsNullOrWhiteSpace(description)
            ? "Краткое описание нового маршрута"
            : description.Trim();

        Routes.Insert(0, new WalkRoute
        {
            Title = $"{from.Trim()} — {to.Trim()}",
            Rating = "0,00",
            Description = text
        });

        _routesMode = ListMode.Data;
        DataChanged?.Invoke();
    }

    public OperationResult Recover(string kind, string contact)
    {
        if (kind == "phone")
        {
            if (string.IsNullOrWhiteSpace(contact))
                return OperationResult.Fail("Укажите номер телефона");

            var digits = new string(contact.Where(char.IsDigit).ToArray());
            if (digits.Length < 10 || IsErrorToken(contact))
                return OperationResult.Fail("Не удалось отправить код. Проверьте номер телефона");

            return OperationResult.Ok("Код отправлен. Проверьте сообщения");
        }

        if (string.IsNullOrWhiteSpace(contact))
            return OperationResult.Fail("Укажите почту");

        if (!contact.Contains('@') || IsErrorToken(contact))
            return OperationResult.Fail("Не удалось отправить письмо. Проверьте адрес почты");

        return OperationResult.Ok("Письмо для восстановления отправлено");
    }

    public static bool IsErrorToken(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return value.Contains("error", StringComparison.OrdinalIgnoreCase)
            || value.Contains("ошибка", StringComparison.OrdinalIgnoreCase);
    }
}
