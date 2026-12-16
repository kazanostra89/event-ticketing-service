## Проект
* REST Web-API для управления событиями

## Структура решения
* `EventTicketingService.Api` - основной проект REST Web-API:
  * `Controllers/` - HTTP-эндпоинты `EventsController`
  * `DTOs/Request/` - модели запросов `EventRequest`, `CreateEventRequest`, `EventFilter`, `PaginationFilter`
  * `DTOs/Response/` - модели ответов `EventResponse`, `PaginatedResult`
  * `Exceptions/` - прикладные исключения `NotFoundException` и `DomainValidationException`
  * `Middleware/` - глобальный обработчик исключений `GlobalExceptionHandlingMiddleware`
  * `Models/` - доменные сущности `Event`
  * `Repositories/` - хранилище данных в памяти `EventRepository` и интерфейс `IEventRepository`
  * `Services/` - бизнес-логика `EventService`, преобразование моделей `EventMapper` и интерфейсы (`Services/Interfaces/`)
* `EventTicketingService.Tests` - проект модульных тестов (xUnit + Moq):
  * `EventServiceTests.cs` - тесты бизнес-логики сервиса `EventService` (CRUD, фильтрация, пагинация, обработка исключений)

## Запуск проекта

### Версия .NET
* .NET 10.0 SDK

### Через .NET CLI

Перейти в папку проекта `EventTicketingService.Api`:
```bash
cd EventTicketingService/EventTicketingService.Api
```

Выполните сборку и запуск:
```bash
dotnet build
dotnet run
```

После запуска документация Swagger UI будет доступна по адресу:
* HTTP: `http://localhost:5007/swagger`
* HTTPS (при запуске с профилем `https`): `https://localhost:7176/swagger`

### Через Visual Studio
1. Открыть файл решения `EventTicketingService.slnx`
2. Убедиться, что проект `EventTicketingService.Api` выбран в качестве запускаемого
3. Выбрать профиль запуска `https` или `http`
4. Нажать `F5`, браузер автоматически откроет страницу Swagger UI

## Запуск тестов

### Через .NET CLI

Перейти в папку решения `EventTicketingService`:
```bash
cd EventTicketingService
```

Запустить все модульные тесты:
```bash
dotnet test
```

Запустить тесты конкретной категории (`CRUD`, `Filtering`, `Pagination`, `Exceptions`):
```bash
dotnet test --filter "Category=CRUD"
```

### Через Visual Studio
1. Открыть файл решения `EventTicketingService.slnx`
2. Убедиться, что выбран проект `EventTicketingService.Tests`
3. Открыть окно `Обозреватель тестов`
4. Нажать `Запустить все тесты в представлении`
5. Для просмотра по группам выбрать `Группировать по/Признаки`

## Документация API (`/api/Events`)

### Эндпоинты

| Метод | Маршрут | Описание | Коды ответов |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Events` | Получить список всех событий с фильтрацией (`EventFilter`) и пагинацией (`PaginationFilter`) | `200`, `400` |
| `GET` | `/api/Events/{id}` | Получить событие по идентификатору (`Guid`) | `200`, `404` |
| `POST` | `/api/Events` | Создать новое событие (`CreateEventRequest`) | `201`, `400` |
| `PUT` | `/api/Events/{id}` | Обновить событие по идентификатору (`Guid`, `EventRequest`) | `200`, `400`, `404` |
| `DELETE` | `/api/Events/{id}` | Удалить событие по идентификатору (`Guid`) | `204`, `404` |

### Параметры фильтрации и пагинации (`GET /api/Events`)

Все query-параметры являются необязательными:

| Параметр | Тип | Значение по умолчанию | Описание |
| :--- | :--- | :--- | :--- |
| `title` | `string` | `null` | Поиск по подстроке в названии события (регистронезависимое) |
| `from` | `DateTimeOffset` | `null` | События, которые начинаются не раньше указанной даты |
| `to` | `DateTimeOffset` | `null` | События, которые заканчиваются не позже указанной даты |
| `page` | `int` | `1` | Страница, которую необходимо вернуть |
| `pageSize` | `int` | `10` | Количество элементов на странице (от `1` до `50` по умолчанию) |

### Пример тела запроса (`POST /api/Events` и `PUT /api/Events/{id}`)

```JSON
{
  "title": "Наименование события",
  "description": "Описание события",
  "startAt": "2027-02-01T07:34:57.743Z",
  "endAt": "2027-02-02T07:34:57.743Z"
}
```
### Пример запроса с фильтрацией и пагинацией

```http
GET /api/Events?title=Выступление&from=2027-01-01T10:00:00Z&page=1&pageSize=10
```

### Пример ответа при ошибке (`404 Not Found` - `ProblemDetails`)

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Ресурс не найден!",
  "status": 404,
  "detail": "Не найдено событие по id: 00000000-0000-0000-0000-000000000000",
  "traceId": "00-106db61e5cb244ffa507bad493bed192-025a7665751a4c79-00"
}
```

### Пример ответа при ошибке (`400 Bad Request` - `ValidationProblemDetails`)

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": [
      "Наименование события обязательно для заполнения!",
      "Наименование события должно содержать от 3 до 150 символов!"
    ]
  },
  "traceId": "00-eacab73c89084a35bd5b1999ae6a6dbb-55e35d412df0b657-00"
}
```

Примечание: в свойствах StartAt и EndAt необходимо явно указывать часовой пояс в формате ISO 8601 (например, Z для UTC или +03:00 / +05:00), так как без указания пояса сервер подставит свой локальный часовой пояс. Все даты внутри сервиса приводятся к UTC (+00:00)

### Формат ответа при ошибках

Все ошибки API возвращаются в едином стандартном формате `Problem Details (RFC 9457)` (`application/problem+json`):

* `400 Bad Request` - ошибка валидации данных (`ValidationProblemDetails`)
* `404 Not Found` - запрашиваемое событие не найдено (`ProblemDetails`)
* `500 Internal Server Error` - непредвиденная внутренняя ошибка сервера (`ProblemDetails`)

### Общее (архитектурные решения)
1. В `EventRepository` реализовано хранилище в памяти с синхронизацией доступа (`Lock`), репозиторий зарегистрирован в DI как `Singleton`
2. Доменная модель `Event` сделана неизменяемой с валидацией инвариантов в конструкторе и безопасным созданием обновлённой копии при `PUT`
3. Для работы с датами и временем используется `DateTimeOffset` (в формате UTC)
4. Входящие DTO (`EventRequest`) валидируются атрибутами и `IValidatableObject`, а все ошибки возвращаются в едином стандартном формате RFC 9457 `ProblemDetails`/`ValidationProblemDetails` через глобальный обработчик исключений `GlobalExceptionHandlingMiddleware`
5. Для списка событий (`GET /api/Events`) реализованы регистронезависимая фильтрация (`EventFilter`) по наименованию и диапазону дат, а также пагинация (`PaginationFilter`/`PaginatedResult`) в сервисе `EventService` с помощью LINQ


### Для ревью по 2-му спринту
* Исправил необязательные замечания
* Когда делал `GlobalExceptionHandlingMiddleware`, заметил, что в `UseExceptionHandler` у меня ответ при статусе 400 отличался от ответа контроллера при валидации. Поэтому, для статуса 400 создаю сейчас `ValidationProblemDetails`, одинаково в обоих случаях
* Нашел и использую для записи данных в ответ `IProblemDetailsService`. При тестах тип контента сбрасывался у меня, а также не все члены типа `ValidationProblemDetails` сериализовались
* Для атрибутов `ProducesResponseType` пришлось указывать `Content-Type` т.к. он некорректно (отсутствовал верный вариант) отображался в Swagger UI
* DTO `EventFilter` и `PaginationFilter` без поддержки null т.к. при тестировании обнаружил, что он обязательно создает их экземпляры сам, даже если не передаем параметры запроса