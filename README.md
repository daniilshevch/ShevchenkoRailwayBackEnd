# Shevchenko Railway — Backend

Серверна частина системи керування пасажирськими залізничними перевезеннями: пошук поїздів між станціями, вибір місця у вагоні, бронювання та купівля квитків, PDF-квитки з QR-кодом на пошту, а також адміністративна панель для формування розкладу і складу поїздів.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4)
![EF Core](https://img.shields.io/badge/EF_Core-8-512BD4)
![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?logo=mysql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)

> Фронтенд (React + Vite): [ShevchenkoRailwayFrontEnd](https://github.com/daniilshevch/ShevchenkoRailwayFrontEnd) · AI-агент (FastAPI + LangGraph): [ShevchenkoRailwayAgent](https://github.com/daniilshevch/ShevchenkoRailwayAgent)

<!-- TODO: скріншоти інтерфейсу (пошук поїздів, вибір місця, PDF-квиток, адмін-панель) -->

---

## Зміст

- [Можливості](#можливості)
- [Технології](#технології)
- [Архітектура](#архітектура)
- [Доменна модель](#доменна-модель)
- [Ключові механізми](#ключові-механізми)
- [API](#api)
- [Запуск у Docker](#запуск-у-docker)
- [Локальний запуск](#локальний-запуск)
- [Конфігурація](#конфігурація)
- [Структура проєкту](#структура-проєкту)

---

## Можливості

### Для пасажирів
- **Пошук поїздів** між двома станціями на дату — з кількістю вільних місць за типами вагонів (плацкарт, купе, СВ, сидячий) і цінами.
- **Пошук поїздів через станцію** та перегляд повного розкладу рейсу.
- **Схема вагонів рейсу** з вільними та зайнятими місцями саме на обраній ділянці маршруту.
- **Бронювання в два етапи**: тимчасове резервування місця під час оформлення → підтвердження з даними пасажира. Кілька квитків оформлюються **однією транзакцією**.
- **Додаткові послуги**: постільна білизна, багаж, харчування.
- **Особистий кабінет**: активні, архівні квитки та квитки в процесі оформлення; повернення квитка; завантаження PDF; фото профілю.
- **PDF-квиток з QR-кодом** надсилається на пошту одразу після купівлі; при поверненні — лист-квитанція.
- **Реєстрація / вхід** за логіном і паролем (JWT) або **через Google**.

### Для адміністраторів
- CRUD для станцій, поїздів (маршрутів), рейсів, зупинок, пасажирських вагонів і складу поїзда.
- **Призначення рейсів**: створення рейсу на дату з розкладом та/або складом, **копіювання** рейсу на іншу дату, у тому числі з **інвертованим розкладом** (зворотний поїзд), заміна розкладу чи складу.
- Коефіцієнти ціни для маршруту і окремого рейсу.
- Перегляд бронювань рейсу/вагона, згрупованих за станціями посадки або висадки.
- **Режим провідника**: список пасажирів за станціями та позначення квитка як використаного.

### Системні процеси
- Автоматичне видалення тимчасових броней, які не були викуплені вчасно.
- Автоматичне архівування квитків після завершення поїздки.
- Автоматичне застосування міграцій БД при старті (у Docker).

---

## Технології

| Шар | Технології |
|---|---|
| Платформа | .NET 9, ASP.NET Core Web API |
| Дані | Entity Framework Core 8, Pomelo MySQL provider, MySQL 8.0 |
| Автентифікація | JWT Bearer, Google OAuth 2.0, ASP.NET `PasswordHasher` |
| Документи | QuestPDF (PDF-квитки), QRCoder (QR-коди) |
| Пошта | MailKit (Gmail SMTP), SendGrid (альтернативна реалізація) |
| Документація API | Swagger / Swashbuckle (три окремі групи: Admin, Client, System) |
| Розгортання | Docker (multi-stage build), Docker Compose, nginx як reverse proxy |

---

## Архітектура

Рішення складається з двох проєктів:

```
┌──────────────────────────────────────────────────────────────┐
│ RailwayManagementSystemAPI  (ASP.NET Core Web API)           │
│                                                              │
│  ApiControllers ── Admin / Client / System контролери        │
│        │                                                     │
│  ExternalServices ── прикладні сервіси для API:              │
│        │   ClientServices, AdminServices, SystemServices     │
│        │   (автентифікація, ціноутворення, PDF, QR, email,   │
│        │    переклади, фонові задачі)                        │
│  ExternalDTO ── контракти запитів/відповідей API             │
└────────┼─────────────────────────────────────────────────────┘
         ▼
┌──────────────────────────────────────────────────────────────┐
│ RailwayCore  (class library — доменне ядро)                  │
│                                                              │
│  CoreServices ────── фасади: квитки, пошук, призначення рейсів│
│  ExecutiveServices ─ алгоритми: доступність місць, розподіл  │
│                      квитків, копіювання розкладу/складу     │
│  ModelRepositories ─ доступ до даних по сутностях            │
│  Models + Context ── EF Core модель і AppDbContext           │
└──────────────────────────────────────────────────────────────┘
```

- **RailwayCore** нічого не знає про HTTP: тут модель даних, міграції і вся предметна логіка.
- **RailwayManagementSystemAPI** відповідає за HTTP, авторизацію, DTO, інтеграції (пошта, Google, PDF) і фонові сервіси.
- Результати операцій повертаються через `QueryResult` / `QueryResult<T>` (успіх або типізована помилка), які контролери перетворюють на HTTP-відповіді.

---

## Доменна модель

```mermaid
erDiagram
    RAILWAY_BRANCH ||--o{ STATION : has
    RAILWAY_BRANCH ||--o{ TRAIN_ROUTE : operates
    TRAIN_ROUTE ||--o{ TRAIN_ROUTE_ON_DATE : "runs as"
    TRAIN_ROUTE_ON_DATE ||--o{ TRAIN_ROUTE_ON_DATE_ON_STATION : "stops (schedule)"
    STATION ||--o{ TRAIN_ROUTE_ON_DATE_ON_STATION : at
    TRAIN_ROUTE_ON_DATE ||--o{ PASSENGER_CARRIAGE_ON_TRAIN_ROUTE_ON_DATE : "squad"
    PASSENGER_CARRIAGE ||--o{ PASSENGER_CARRIAGE_ON_TRAIN_ROUTE_ON_DATE : "assigned to"
    TRAIN_ROUTE_ON_DATE ||--o{ TICKET_BOOKING : ""
    PASSENGER_CARRIAGE ||--o{ TICKET_BOOKING : ""
    STATION ||--o{ TICKET_BOOKING : "start / end"
    USER ||--o{ TICKET_BOOKING : buys
    USER ||--|| USER_PROFILE : has
    USER_PROFILE ||--o{ IMAGE : has
```

| Сутність | Опис |
|---|---|
| `TrainRoute` | Поїзд як маршрут (напр. «92К»): клас, тип поїздки, швидкість, частота курсування, фірмовість, коефіцієнт ціни. |
| `TrainRouteOnDate` | **Рейс** — конкретне курсування поїзда на дату; має власний коефіцієнт ціни. |
| `TrainRouteOnDateOnStation` | Зупинка рейсу: прибуття/відправлення, відстань від початкової станції, швидкість на ділянці, колія. |
| `PassengerCarriage` | Фізичний вагон: тип (плацкарт/купе/СВ/сидячий), місткість, клас, виробник, оснащення, депо. |
| `PassengerCarriageOnTrainRouteOnDate` | Вагон у складі рейсу: позиція у складі, фактичні зручності, жіночий/дитячий вагон, харчування. |
| `TicketBooking` | Квиток: рейс, вагон, місце, станції посадки/висадки, пасажир, статус, додаткові послуги, `Full_Ticket_Id` (GUID для QR). |
| `Station`, `RailwayBranch` | Станції (з регіоном і українською назвою) та регіональні філії залізниці. |
| `User`, `UserProfile`, `Image` | Користувач з роллю (`Administrator`, `General_User`, `Carriage_Assistant`, `Station_Assistant`), пільгами та фото профілю. |

---

## Ключові механізми

### Життєвий цикл квитка

```mermaid
stateDiagram-v2
    [*] --> Booking_In_Progress: Initialize-Ticket-Booking<br/>(місце тимчасово зарезервоване)
    Booking_In_Progress --> Booked_And_Active: Complete-Ticket-Booking<br/>(дані пасажира, PDF на пошту)
    Booking_In_Progress --> [*]: скасування або<br/>сплив час резервування
    Booked_And_Active --> Returned: повернення квитка
    Booked_And_Active --> Booked_And_Used: провідник перевірив квиток
    Booked_And_Active --> Archived: поїздка завершилась
    Booked_And_Used --> Archived: поїздка завершилась
```

- Тривалість тимчасового резервування задається параметром `RailwaySystemFunctioning:BookingExpirationTimeInMinutes`.
- `ExpiredTicketBookingsRemovingService` (hosted service) щохвилини видаляє прострочені резервування.
- `TicketBookingArchivatorService` (hosted service) періодично переводить квитки завершених поїздок у статус `Archived`.

### Вільні місця на ділянці маршруту

Місце вважається вільним **для конкретної пари станцій**, а не для всього рейсу: один і той самий диван можуть по черзі займати різні пасажири на різних ділянках. `RouteAlgorithmService` ділить упорядкований список зупинок рейсу на три секції відносно бажаних станцій посадки та висадки, і бронювання перевіряється на перетин з цільовою ділянкою. Те саме розбиття застосовується пакетно для кількох рейсів одразу під час пошуку.

### Ціноутворення

Ціна квитка (`PricingService`) розраховується як добуток:

```
ціна = відстань
     × (середня швидкість на ділянці / 100)
     × коефіцієнт маршруту
     × коефіцієнт рейсу
     × коефіцієнт типу вагона   (СВ 2 · купе 1 · плацкарт 0.5)
     × коефіцієнт класу вагона  (S 2 · A 1.5 · B 1.1 · C 0.75)
```

Коефіцієнти маршруту та рейсу адміністратор змінює через API, що дозволяє, наприклад, підвищувати ціну на святкові дати.

### Квитки: PDF, QR і пошта

- `PdfTicketGeneratorService` формує PDF за допомогою QuestPDF; QR-код (QRCoder) містить `Full_Ticket_Id` квитка, який провідник використовує для перевірки.
- `GmailSmtpTicketSender` надсилає квитки (кілька квитків одного замовлення — одним листом) та квитанції про повернення за HTML-шаблонами з `ExternalServices/SystemServices/EmailServices/HtmlTemplate`.

### Автентифікація та ролі

- Реєстрація і вхід повертають **JWT**; паролі зберігаються як хеш (`PasswordHasher`).
- **Google OAuth**: `login-with-google` → Google → `signin-google` → `login/google/callback`. Бекенд створює або знаходить користувача, видає JWT і передає його фронтенду короткоживучою cookie `temp_token`.
- Адміністративні ендпоінти захищені `[Authorize(Roles = "Administrator")]`.

### Локалізація

`TranslationServices` перекладають назви станцій, типів вагонів, статусів квитків і буквені коди поїздів українською за JSON-словниками з `TranslationServices/Dictionaries`.

---

## API

Swagger UI доступний у середовищі `Development` за адресою `/swagger` і розділений на три документи.

### Client API (`/Client-API`)

| Група | Ендпоінти |
|---|---|
| Автентифікація | `POST register`, `POST login`, `GET login-with-google`, `GET login/google/callback` |
| Пошук поїздів (`/TrainSearch`) | пошук між станціями з місцями/без місць, через станцію, повна інформація про рейс з бронюваннями, розклад рейсу |
| Бронювання (`/CompleteTicketBookingProcessing`) | `Initialize-Ticket-Booking`, `Initialize-Multiple-Ticket-Bookings`, `Complete-Ticket-Booking`, `Complete-Multiple-Ticket-Bookings-As-Transaction`, `Cancel-Ticket-Booking-Reservation` |
| Квитки користувача | усі / активні / архівні / в процесі оформлення, `return-ticket-for-current-user/{id}`, `download-ticket-pdf` |
| Профіль | `get-user-profile-info`, завантаження та отримання фото профілю |

### Admin API (`/Admin-API`, роль `Administrator`)

| Група | Ендпоінти |
|---|---|
| Станції | `create-station`, `get-station-by-id`, `get-station-by-title`, `get-stations`, `update-station`, `delete-station` |
| Поїзди (маршрути) | `add-train-route`, `get-train-routes`, `get-train-route`, `update-train-route`, `delete-train-route` |
| Рейси | `add-train-race`, `get-races-for-train-route`, `update-train-race-price-coefficient`, `delete-train-race` |
| Зупинки рейсу | `add-train-stop-for-train-race`, `get-train-stops-for-train-race`, `update-train-stop`, `delete-train-stop` |
| Вагони | `add-` / `copy-` / `get-` / `update-` / `delete-passenger-carriage`, `get-passenger-carriages` |
| Склад поїзда | `assign-carriage-to-train-race-squad`, `get-carriage-assignments-for-train-race`, `update-` / `delete-carriage-assignment` |
| Бронювання | бронювання рейсу або вагона, згруповані за станцією посадки чи висадки |
| Призначення рейсів (`/TrainAssignment`) | `Assign-Train-With-Schedule[-And-Squad]`, `Copy-Train-With-Schedule`, `Copy-Train-With-Inverted-Schedule`, `Copy-Train-With-Squad`, `Change-Train-Schedule`, `Change-Train-Squad` |
| Провідник | `get-grouped-ticket-bookings-by-stations-for-train-race/{id}`, `set-ticket-status-as-used/{full_ticket_id}` |

---

## Запуск у Docker

Рекомендований спосіб. Повний стек (MySQL + бекенд + AI-агент + фронтенд на nginx) описано в `docker-compose.yml` у кореневій папці, де лежать усі три репозиторії:

```
ShevchenkoRailwayCollection/
├── docker-compose.yml
├── .env.example
├── ShevchenkoRailwayAgent/
├── ShevchenkoRailwayBackEnd/     ← цей репозиторій
└── ShevchenkoRailwayFrontEnd/
```

1. Скопіюйте `.env.example` у `.env` і заповніть значення (паролі MySQL, JWT-ключ, Google OAuth, Gmail SMTP, ключ LLM для AI-агента: `OPENAI_API_KEY` або `GOOGLE_API_KEY`).
2. Запустіть:
   ```bash
   docker compose up -d --build
   ```
3. Відкрийте `http://localhost:50994`. Бекенд доступний через nginx за префіксом `/api` (напр. `http://localhost:50994/api/Client-API/...`).

Корисні команди:

```bash
docker compose logs -f backend   # логи бекенду
docker compose down              # зупинити (дані БД зберігаються у volume)
docker compose down -v           # зупинити і ВИДАЛИТИ базу даних
```

Особливості образу бекенду (`Dockerfile`):
- multi-stage збірка (`sdk:9.0` → `aspnet:9.0`), запуск від непривілейованого користувача;
- шрифти DejaVu з fontconfig-аліасом `Verdana` для QuestPDF (`docker/fonts/verdana-alias.conf`);
- міграції застосовуються автоматично (`Database__ApplyMigrationsOnStartup=true`);
- за nginx бекенд читає `X-Forwarded-*` заголовки (`ReverseProxy__Enabled=true`), тому посилання, redirect URI Google та Swagger працюють під префіксом `/api`;
- часовий пояс контейнера — `Europe/Kyiv`.

> Для входу через Google у Google Cloud Console має бути зареєстрований redirect URI `http://localhost:50994/api/signin-google`.

Swagger у Docker вмикається через `BACKEND_ENVIRONMENT=Development` у `.env` → `http://localhost:50994/api/swagger`.

---

## Локальний запуск

**Потрібно:** .NET 9 SDK, MySQL 8.0.

1. Створіть `RailwayManagementSystemAPI/RailwayManagementSystemAPI/appsettings.Development.json` (файл у `.gitignore`) з параметрами з розділу [Конфігурація](#конфігурація).
2. Додайте туди рядок підключення до MySQL:
   ```json
   "ConnectionStrings": {
     "RailwayDatabase": "Server=localhost;Port=3306;Database=RailwayManagementSystem;User=root;Password=<пароль>;"
   }
   ```
   Замість цього можна задати змінну середовища `ConnectionStrings__RailwayDatabase`.
3. Застосуйте міграції:
   ```bash
   dotnet ef database update --project RailwayCore/RailwayCore --startup-project RailwayManagementSystemAPI/RailwayManagementSystemAPI
   ```
4. Запустіть API:
   ```bash
   dotnet run --project RailwayManagementSystemAPI/RailwayManagementSystemAPI --launch-profile https
   ```
   API: `https://localhost:7230`, Swagger: `https://localhost:7230/swagger`.

Фронтенд у режимі розробки (`npm run dev`) за замовчуванням звертається саме до `https://localhost:7230`.

---

## Конфігурація

Параметри задаються в `appsettings.*.json` або змінними середовища (`:` → `__`, напр. `JwtAuthentication__SecretKey`).

| Параметр | Опис |
|---|---|
| `ConnectionStrings:RailwayDatabase` | Рядок підключення до MySQL (обов'язковий; без нього API не стартує) |
| `JwtAuthentication:Issuer` / `Audience` / `SecretKey` | Параметри JWT |
| `Authentication:Google:ClientId` / `ClientSecret` | OAuth-клієнт Google |
| `GmailSmtp:Email` / `AppPassword` | Обліковий запис Gmail і пароль застосунку для надсилання квитків |
| `SendGrid:ApiKey` / `Email` | Налаштування SendGrid (альтернативний відправник) |
| `RailwaySystemFunctioning:BookingExpirationTimeInMinutes` | Тривалість тимчасового резервування місця |
| `Database:ApplyMigrationsOnStartup` | Застосовувати міграції при старті (`true` у Docker) |
| `ReverseProxy:Enabled` | Довіряти `X-Forwarded-*` заголовкам і вимкнути HTTPS-редирект (за nginx) |

---

## Структура проєкту

```
ShevchenkoRailwayBackEnd/
├── Dockerfile
├── docker/fonts/                       # fontconfig-аліас Verdana → DejaVu Sans
├── RailwayCore/RailwayCore/            # доменне ядро (class library)
│   ├── Context/                        # AppDbContext
│   ├── Migrations/                     # міграції EF Core
│   ├── Models/                         # сутності та enum-и
│   ├── InternalDTO/
│   └── InternalServices/
│       ├── CoreServices/               # фасади: квитки, пошук, призначення рейсів
│       ├── ExecutiveServices/          # алгоритми бронювання, пошуку, копіювання рейсів
│       ├── ModelRepositories/          # репозиторії сутностей
│       └── SystemServices/             # QueryResult, логування
└── RailwayManagementSystemAPI/RailwayManagementSystemAPI/   # Web API
    ├── Program.cs
    ├── ApiControllers/
    │   ├── AdminControllers/           # CRUD, призначення рейсів, провідник
    │   ├── ClientControllers/          # автентифікація, пошук, бронювання, кабінет
    │   └── SystemControllers/
    ├── ExternalDTO/                    # контракти API
    └── ExternalServices/
        ├── AdminServices/
        ├── ClientServices/
        └── SystemServices/
            ├── CodeBaseServices/       # конфігурація DI, auth, Swagger, CORS, proxy
            ├── EmailServices/          # Gmail SMTP / SendGrid + HTML-шаблони
            ├── TicketFormationServices/# ціни, PDF, QR, фонові задачі
            └── TranslationServices/    # словники і перекладачі
```

---

## Автор

**Daniil Shevchenko** — [@daniilshevch](https://github.com/daniilshevch)
