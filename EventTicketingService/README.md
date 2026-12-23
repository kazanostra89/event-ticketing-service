## Проект
* REST Web-API для управления событиями

## Структура решения
* `EventTicketingService.Api` - основной проект REST Web-API:
  * `BackgroundServices/` - фоновый обработчик бронирований `BookingProcessingService`
  * `Controllers/` - HTTP-эндпоинты и `BookingsController` и `EventsController`
  * `DTOs/Request/` - модели запросов `EventRequest`, `CreateEventRequest`, `EventFilter`, `PaginationFilter`
  * `DTOs/Response/` - модели ответов `BookingResponse`, `EventResponse` и `PaginatedResult`
  * `Exceptions/` - прикладные исключения `NotFoundException` и `DomainValidationException`
  * `Middleware/` - глобальный обработчик исключений `GlobalExceptionHandlingMiddleware`
  * `Models/` - доменные сущности `Event`, `Booking` и перечисление `BookingStatus`
  * `Repositories/` - хранилища данных в памяти (`EventRepository`, `BookingRepository`) и интерфейсы (`Repositories/Interfaces/`)
  * `Services/` - бизнес-логика (`EventService`, `BookingService`), преобразование моделей (`EventMapper`, `BookingMapper`) и интерфейсы (`Services/Interfaces/`)
* `EventTicketingService.Tests` - проект модульных тестов (xUnit + Moq):
  * `BookingProcessingServiceTests.cs` - тесты фоновой обработки бронирований
  * `BookingServiceTests.cs` - тесты бизнес-логики сервиса `BookingService` (CRUD, обработка исключений)
  * `BookingTests.cs` - тесты валидации доменной модели `Booking`
  * `EventServiceTests.cs` - тесты бизнес-логики сервиса `EventService` (CRUD, фильтрация, пагинация, обработка исключений)
  * `EventTests.cs` - тесты валидации доменной модели `Event`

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

Запустить тесты конкретной категории (`CRUD`, `Filtering`, `Pagination`, `Exceptions`, `BackgroundService`):
```bash
dotnet test --filter "Category=CRUD"
```

### Через Visual Studio
1. Открыть файл решения `EventTicketingService.slnx`
2. Убедиться, что выбран проект `EventTicketingService.Tests`
3. Открыть окно `Обозреватель тестов`
4. Нажать `Запустить все тесты в представлении`
5. Для просмотра по группам выбрать `Группировать по/Признаки`

## Документация API

### Эндпоинты (`/api/events`)

| Метод | Маршрут | Описание | Коды ответов |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/events` | Получить список всех событий с фильтрацией (`EventFilter`) и пагинацией (`PaginationFilter`) | `200`, `400` |
| `GET` | `/api/events/{id}` | Получить событие по идентификатору (`Guid`) | `200`, `404` |
| `POST` | `/api/events` | Создать новое событие (`CreateEventRequest`) | `201`, `400` |
| `POST` | `/api/events/{id}/book` | Забронировать событие (асинхронное создание брони в статусе `Pending`) | `202`, `400`, `404`, `499` |
| `PUT` | `/api/events/{id}` | Обновить событие по идентификатору (`Guid`, `EventRequest`) | `200`, `400`, `404` |
| `DELETE` | `/api/events/{id}` | Удалить событие по идентификатору (`Guid`) | `204`, `404` |

### Параметры фильтрации и пагинации (`GET /api/events`)

Все query-параметры являются необязательными:

| Параметр | Тип | Значение по умолчанию | Описание |
| :--- | :--- | :--- | :--- |
| `title` | `string` | `null` | Поиск по подстроке в названии события (регистронезависимое) |
| `from` | `DateTimeOffset` | `null` | События, которые начинаются не раньше указанной даты |
| `to` | `DateTimeOffset` | `null` | События, которые заканчиваются не позже указанной даты |
| `page` | `int` | `1` | Страница, которую необходимо вернуть |
| `pageSize` | `int` | `10` | Количество элементов на странице (от `1` до `50` по умолчанию) |

### Эндпоинты бронирования (`/api/bookings`)

| Метод | Маршрут | Описание | Коды ответов |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/bookings/{id}` | Получить актуальный статус и данные брони по идентификатору (`Guid`) | `200`, `400`, `404`, `499` |

### Асинхронный сценарий бронирования
1. Клиент отправляет `POST /api/events/{id}/book`.
2. Сервис мгновенно создаёт бронь в статусе `Pending` и возвращает статус `202 Accepted`, тело `BookingResponse` и заголовок `Location: /api/bookings/{bookingId}`
3. Фоновый сервис `BookingProcessingService` периодически опрашивает хранилище и переводит бронь в статус `Confirmed` с заполнением `ProcessedAt`
4. Клиент может проверить итоговый статус по URL из заголовка `Location` (`GET /api/bookings/{id}`)

### Пример тела запроса (`POST /api/events` и `PUT /api/events/{id}`)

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
GET /api/events?title=Выступление&from=2027-01-01T10:00:00Z&page=1&pageSize=10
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

### Пример ответа при создании брони (`202 Accepted`)

```json
{
  "id": "05edf7aa-88a6-4e52-bb36-5d1a8d7b3281",
  "eventId": "dee75e54-22de-4be0-bc8f-15a82e0f58a6",
  "status": "Pending",
  "createdAt": "2026-12-23T12:45:14.6404558+00:00"
}
```

### Пример ответа после обработки (`200 OK` - `GET /api/bookings/{id}`)

```json
{
  "id": "05edf7aa-88a6-4e52-bb36-5d1a8d7b3281",
  "eventId": "dee75e54-22de-4be0-bc8f-15a82e0f58a6",
  "status": "Confirmed",
  "createdAt": "2026-12-23T12:45:14.6404558+00:00",
  "processedAt": "2026-12-23T12:45:16.7741796+00:00"
}
```

Примечание: в свойствах StartAt и EndAt необходимо явно указывать часовой пояс в формате ISO 8601 (например, Z для UTC или +03:00 / +05:00), так как без указания пояса сервер подставит свой локальный часовой пояс. Все даты внутри сервиса приводятся к UTC (+00:00)

### Формат ответа при ошибках

Все ошибки API возвращаются в едином стандартном формате `Problem Details (RFC 9457)` (`application/problem+json`):

* `400 Bad Request` - ошибка валидации данных (`ValidationProblemDetails`)
* `404 Not Found` - запрашиваемое событие не найдено (`ProblemDetails`)
* `499 Client Closed Request` - запрос отменён клиентом (`ProblemDetails`)
* `500 Internal Server Error` - непредвиденная внутренняя ошибка сервера (`ProblemDetails`)

### Общее (архитектурные решения)
1. В `EventRepository` и `BookingRepository` реализовано хранилище в памяти с синхронизацией доступа (`Lock`), репозитории зарегистрированы в DI как `Singleton`
2. Доменные модели `Event` и `Booking` сделаны неизменяемыми (immutable) с валидацией инвариантов в конструкторе и созданием новых экземпляров при изменении состояния
3. Для работы с датами и временем используется `DateTimeOffset` (в формате UTC)
4. Входящие DTO (`EventRequest`) валидируются атрибутами и `IValidatableObject`, а все ошибки возвращаются в едином стандартном формате RFC 9457 `ProblemDetails`/`ValidationProblemDetails` через глобальный обработчик исключений `GlobalExceptionHandlingMiddleware`
5. Для списка событий (`GET /api/events`) реализованы регистронезависимая фильтрация (`EventFilter`) по наименованию и диапазону дат, а также пагинация (`PaginationFilter`/`PaginatedResult`) в сервисе `EventService` с помощью LINQ
6. Асинхронная обработка бронирований вынесена в фоновый сервис `BookingProcessingService`, корректно обрабатывающий `CancellationToken`
7. Перечисление (`BookingStatus`) сериализуется в JSON в строковом представлении через `JsonStringEnumConverter`, а `null`-поля исключаются (`JsonIgnoreCondition.WhenWritingNull`)


### Для ревью по 3-му спринту
* Исправил необязательные замечания 2-го спринта