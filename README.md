## Отчет
*Выполнил Андреев Никита Алексеевич*

## Запуск

```zsh
docker compose up --build
```

После запуска доступны:

| Сервис | Адрес на машине | Swagger |
|---|---|---|
| Gateway | http://localhost:5003 | http://localhost:5003/swagger |
| Store | http://localhost:5001 | http://localhost:5001/swagger |
| Analyze | http://localhost:5002 | http://localhost:5002/swagger |
Также реализована визуализация отчета. Для доступа к ней перейдите по ссылке: `http://localhost:5003/assignments/<тут id (название) домашки>/reports/view`. Например: http://localhost:5003/assignments/hw2/reports/view

Клиент ходит только в Gateway. Порты Store и Analyze опубликованы для отладки и более удобной проверки проверяющим) (например, чтобы скачать файл по `GET /artifacts/{id}`).

## API Gateway

Роли студента и преподавателя не разделены по эндпоинтам и тегам в Swagger.

| Роль (тег в Swagger) | Эндпоинт | Что делает |
|---|---|---|
| Student | `POST /submissions` | форма: `studentName`, `assignmentId`, `file`. Сохраняет файл, запускает проверку, возвращает результат |
| Teacher | `GET /assignments/{assignmentId}/reports` | отчёты по всем сдачам задания: статус и флаг «успешно / нет» |
| Teacher | GET /assignments/{assignmentId}/reports/view | HTML-страница со сводкой: карточки сдач, зелёные для успешных и красные для неуспешных |
Страницу можно открыть прямо в браузере, это визуализация отчёта (карточка билда для каждой сдачи). Как это сделать описано под таблицей в разделе `Запуск`.

Коды ответов Gateway:

| Код | Когда                                                                                                                                   |
|---|-----------------------------------------------------------------------------------------------------------------------------------------|
| 200 | всё прошло. Если проверка не пройдена, это тоже 200 с `isSuccess: false`, поскольку это результат проверки, а не ошибка работы сервисов |
| 400 | клиент прислал плохие данные: нет файла, пустое имя студента или задания                                                                |
| 503 | Store или Analyze недоступен, не ответил за 10 секунд или вернул ошибку                                                                 |

## Как разрезаны ответственности

| Сервис | Отвечает за                                                                                                                        | Данные |
|---|------------------------------------------------------------------------------------------------------------------------------------|---|
| **Store** | только хранение и выдача файлов (артефактов)                                                                                       | `artifacts.json` с метаданными и папка `files/` (файл лежит под именем `Guid`), том `store_data` |
| **Analyze** | проверка «на сборку», хранение и выдача отчётов                                                                                    | `reports.json`, том `analyze_data` |
| **Gateway** | единая точка входа, маршрутизация, оркестрация сценария «сохранить -> проанализировать», перевод ошибок сервисов в понятные ответы | нет |

У каждого сервиса своё хранилище и свой том. Общей БД нет, сервисы связаны только по HTTP. Analyze не обращается к Store: нужные ему данные (имя файла и размер) приходят в запросе, а их Gateway берёт из ответа Store.

### API сервисов

Store:

| Метод | Путь | Описание |
|---|---|---|
| POST | `/artifacts` | multipart-форма с полем `file`, возвращает `id`, `fileName`, `sizeBytes`, `uploadedAt` |
| GET | `/artifacts/{id}` | скачать файл по `id` (404, если нет) |

Analyze:

| Метод | Путь | Описание |
|---|---|---|
| POST | `/reports` | JSON `studentName`, `assignmentId`, `artifactId`, `fileName`, `fileSize`: проверить сдачу и сохранить отчёт |
| GET | `/assignments/{assignmentId}/reports` | отчёты по заданию |
| GET | `/reports` | все отчёты |

## Сценарий сдачи end-to-end

```mermaid
sequenceDiagram
    participant C as Клиент
    participant G as Gateway
    participant S as Store
    participant A as Analyze
    C->>G: POST /submissions (studentName, assignmentId, file)
    G->>G: проверка входных данных
    G->>S: POST /artifacts (file)
    S-->>G: id, fileName, sizeBytes
    G->>A: POST /reports (studentName, assignmentId, artifactId, fileName, fileSize)
    A->>A: проверка и сохранение отчёта
    A-->>G: reportId, status, isSuccess, details
    G-->>C: artifactId, reportId, status, isSuccess, details
```

Пошагово:

1. Клиент отправляет форму в Gateway.
2. Gateway проверяет, что есть файл, имя студента и задание. Если нет, отвечает 400, в сервисы не ходит.
3. Gateway вызывает Store и получает `id`, имя и размер сохранённого файла.
4. Gateway вызывает Analyze и передаёт данные о сдаче и файле.
5. Analyze проверяет файл, сохраняет отчёт и возвращает результат.
6. Gateway собирает ответ клиенту.

Сценарий отчётов проще: `GET /assignments/{id}/reports` в Gateway превращается в тот же запрос к Analyze, ответ возвращается клиенту.

**Всё работает синхронно.**

## Технические сценарии обмена между сервисами

### Общие правила взаимодействия

| Правило | Как сделано |
|---|---|
| Кто с кем общается | Клиент → Gateway, Gateway → Store, Gateway → Analyze. Store и Analyze друг друга не вызывают |
| Протокол и формат | HTTP, JSON. Файл передаётся как `multipart/form-data` |
| Тип вызовов | Синхронный: Gateway вызывает сервис и ждёт ответ, прежде чем идти дальше |
| Таймаут | 10 секунд на каждый вызов (`HttpClient.Timeout`, задаётся в `AddInfrastructure`) |
| Адреса сервисов | Берутся из настроек `Services:StoreUrl` и `Services:AnalyzeUrl`. В Docker это `http://store-service:8080` и `http://analyze-service:8080` |
| Состояние Gateway | Gateway ничего не хранит. Всё, что ему нужно между шагами сценария, лежит в переменных внутри одного запроса |

### Сценарий 1. Успешная сдача работы

```mermaid
sequenceDiagram
    participant C as Клиент
    participant G as Gateway
    participant S as Store
    participant A as Analyze
    C->>G: POST /submissions (форма: studentName, assignmentId, file)
    G->>G: проверка studentName, assignmentId, file
    G->>S: POST /artifacts (форма: file)
    S->>S: записать файл под новым Guid, добавить метаданные в artifacts.json
    S-->>G: 200 {id, fileName, sizeBytes, uploadedAt}
    G->>A: POST /reports (JSON: studentName, assignmentId, artifactId, fileName, fileSize)
    A->>A: проверить файл, создать отчёт, добавить в reports.json
    A-->>G: 200 {id, status, isSuccess, details, createdAt}
    G-->>C: 200 {artifactId, reportId, status, isSuccess, details}
```

Сообщения по шагам:

| Шаг | Откуда → куда | Запрос | Ответ |
|---|---|---|---|
| 1 | Клиент → Gateway | `POST /submissions`, `multipart/form-data` с полями `studentName`, `assignmentId`, `file` | см. шаг 6 |
| 2 | внутри Gateway | эндпоинт читает файл в `byte[]`, если у файла нет типа, берёт `application/octet-stream`, и вызывает сценарий. Сценарий проверяет, что имя студента и задание не пустые | при ошибке `400` и `{"error": "..."}`, сервисы не вызываются |
| 3 | Gateway → Store | `POST /artifacts`, `multipart/form-data`, поле `file` с исходным именем и типом | `200`: `{id, fileName, sizeBytes, uploadedAt}` |
| 4 | Gateway → Analyze | `POST /reports`, JSON: `studentName`, `assignmentId`, `artifactId` (это `id` из шага 3), `fileName` и `fileSize` (это `fileName` и `sizeBytes` из шага 3) | `200`: `{id, status, isSuccess, details, createdAt}` |
| 5 | внутри Analyze | проверка по алгоритму из раздела про эвристику и сохранение отчёта | |
| 6 | Gateway → Клиент | собирает ответ из `id` артефакта и данных отчёта | `200`: `{artifactId, reportId, status, isSuccess, details}` |

Что важно:

- **Gateway связывает ответ одного сервиса с запросом другого.** Analyze получает `artifactId`, имя и размер из ответа Store. Сам Analyze в Store не ходит и содержимое файла не получает.
- **Store сохраняет метаданные.** Он запоминает исходное имя файла и тип, поэтому при скачивании (`GET /artifacts/{id}`) файл возвращается с прежним именем.
- **Каждый сервис пишет только в своё хранилище.** Store пишет в `artifacts.json` и папку `files/`, Analyze пишет в `reports.json`. Запись в JSON защищена блокировкой, чтобы два одновременных запроса не затёрли друг друга.

### Сценарий 2. Сдача, которая не прошла проверку

Последовательность вызовов та же, что в сценарии 1. Отличается только результат проверки. Если файл пустой или не `.zip`, Analyze всё равно отвечает `200`:

```json
{
  "artifactId": "6c0f5d0e-3f4e-4d3b-9f43-6d2f1a0b9c11",
  "reportId": "a1b2c3d4-0000-4000-8000-000000000002",
  "status": "Failed",
  "isSuccess": false,
  "details": "Only .zip archives are accepted"
}
```

Это не ошибка системы: файл сохранён, отчёт создан, а результат проверки красный.

### Сценарий 3. Преподаватель запрашивает сводку по заданию

```mermaid
sequenceDiagram
    participant T as Преподаватель
    participant G as Gateway
    participant A as Analyze
    T->>G: GET /assignments/hw-1/reports
    G->>G: проверка assignmentId
    G->>A: GET /assignments/hw-1/reports
    A->>A: выбрать отчёты задания (без учёта регистра)
    A-->>G: 200 {assignmentId, reports: [...]}
    G-->>T: 200 {assignmentId, reports: [...]}
```

- В этом сценарии участвуют только Gateway и Analyze. Store не вызывается, потому что в отчётах уже есть всё нужное: имя студента, `artifactId`, дата сдачи, статус и детали.
- Gateway подставляет `assignmentId` в адрес запроса к Analyze через `Uri.EscapeDataString`, поэтому пробелы и спецсимволы в названии задания не ломают адрес.
- Эндпоинт `GET /assignments/{assignmentId}/reports/view` делает тот же вызов в Analyze. Отличие только в том, что Gateway не возвращает JSON, а собирает из ответа HTML-страницу с карточками.
- Если по заданию нет ни одной сдачи, Analyze возвращает `200` с пустым списком `reports`. Это не ошибка.

### Сценарий 4. Store недоступен при сдаче

```mermaid
sequenceDiagram
    participant C as Клиент
    participant G as Gateway
    participant S as Store
    C->>G: POST /submissions
    G->>S: POST /artifacts
    S--xG: нет соединения или нет ответа за 10 секунд
    G-->>C: 503 Store service is unavailable
```

- Gateway ловит ошибку соединения или таймаут в `ResponseReader` и бросает `HttpRequestException` с текстом. Эндпоинт превращает его в `503`.
- До Analyze дело не доходит. Файл не сохранён, отчёта нет, в системе ничего не изменилось. Клиент может просто повторить сдачу.

### Сценарий 5. Analyze недоступен при сдаче

```mermaid
sequenceDiagram
    participant C as Клиент
    participant G as Gateway
    participant S as Store
    participant A as Analyze
    C->>G: POST /submissions
    G->>S: POST /artifacts
    S-->>G: 200 {id, fileName, sizeBytes, uploadedAt}
    G->>A: POST /reports
    A--xG: нет соединения или нет ответа за 10 секунд
    G-->>C: 503 Analyze service is unavailable. The file was saved, artifact id: ...
```

- Это единственный сценарий, где система остаётся в **частично выполненном состоянии**: файл уже лежит в Store, а отчёта нет.
- Gateway не удаляет файл (у Store нет такого эндпоинта) и не пытается повторить вызов. Вместо этого он сообщает клиенту `artifactId`, чтобы было понятно, что именно сохранено.
- Повторная сдача создаст новый артефакт и новый отчёт. «Осиротевший» файл останется в Store. Это сознательное упрощение для MVP, а при развитии системы можно добавить удаление файла в Store или повторную проверку по `artifactId`.

### Сценарий 6. Сервис ответил ошибкой

Если Store или Analyze отвечает кодом, отличным от 2xx (например, `500`), Gateway тоже отдаёт клиенту `503` с текстом `<сервис> service returned error <код>`. Так же обрабатывается пустое тело ответа. Вызов Analyze при запросе отчётов обрабатывается так же: недоступный Analyze даёт `503` и в сценарии 3.

Gateway не пересылает клиенту код и текст ошибки сервиса как есть. Для клиента важно только то, что сервис, от которого зависит запрос, сейчас не работает.

### Сценарий 7. Некорректный запрос клиента

В Gateway можно получить `400` до обращения к сервисам, если:

- в форме нет файла или у файла нет имени;
- пустое `studentName`;
- пустое `assignmentId`.

Ответ: `400` и `{"error": "..."}`. Ни Store, ни Analyze не вызываются, поэтому в них ничего не создаётся.

### Как Gateway переводит ошибки

| Что произошло | Исключение | Что отвечает Gateway |
|---|---|---|
| Клиент прислал плохие данные | `ArgumentException` | `400`, тело `{"error": "<текст>"}` |
| Сервис недоступен, не ответил вовремя, вернул ошибку или пустой ответ | `HttpRequestException` | `503`, тело в формате problem details: `title`, `status` и `detail` с текстом из таблицы выше |

Все проблемы с HTTP-вызовами обрабатываются в одном месте (`ResponseReader`), а решение, какой код вернуть клиенту, принимается в эндпоинтах Presentation. Сценарии (UseCases) про HTTP-коды ничего не знают.

### Время ответа

Вызовы синхронные, поэтому время ответа Gateway складывается из времени ответов сервисов. При сдаче работы он вызывает два сервиса подряд, значит в худшем случае (оба сервиса отвечают на пределе таймаута) клиент ждёт около 20 секунд.

## Что происходит, если Store или Analyze недоступен

Gateway ловит ошибки HTTP в `ResponseReader` в `GatewayService.Infrastructure` и превращает любую проблему в `HttpRequestException` с понятным текстом. Эндпоинты отвечают на него кодом 503.

| Ситуация | Что видит клиент | Что осталось в системе |
|---|---|---|
| Store недоступен при сдаче | 503 `Store service is unavailable` | ничего не сохранено, отчёта нет |
| Analyze недоступен при сдаче | 503 `Analyze service is unavailable. The file was saved, artifact id: ...` | файл сохранён в Store, отчёта нет |
| Analyze недоступен при запросе отчётов | 503 `Analyze service is unavailable` | ничего не меняется |
| Сервис не ответил за 10 секунд | 503 `... service did not answer in time` | ничего не меняется |
| Сервис вернул код ошибки | 503 `... service returned error <код>` | ничего не меняется |

Таймаут `HttpClient` задан в `AddInfrastructure` (10 секунд), чтобы клиент не ждал вечно, если сервис завис.

## Алгоритм «проверки на сборку»

Analyze считает сдачу успешной, если выполнены оба условия:

1. файл не пустой (`fileSize > 0`);
2. расширение файла `.zip`.

Если какое-то условие нарушено, отчёт получает статус `Failed`, а в `details` перечисляются все найденные проблемы, например, `File is empty; Only .zip archives are accepted`). Если всё в порядке `details` содержит `All checks passed`.

Список разрешённых расширений (`AllowedExtensions`) лежит в одном месте, поэтому добавить новое правило или язык можно, не трогая остальной код. Analyze проверяет только метаданные, содержимое файла он не читает, поэтому ему не нужен доступ к Store.

## Логика решений

1. **Два бизнес-сервиса с раздельными данными.** У Store и Analyze свои хранилища и свои тома, общей БД нет.
2. **Оркестрирует Gateway.** Сценарий «сохранить -> проанализировать» находится в Gateway, а сервисы друг о друге не знают, поэтому любой из них можно менять отдельно.
3. **Gateway написан вручную на `HttpClient`**. По сути это микросервис с той же, чистой архитектурой, но без Models.
4. **Клиенты сервисов за портами.** Интерфейсы `IStoreClient` и `IAnalyzeClient` лежат в `UseCases` (`GatewayService.UseCases.Clients`), реализации с `HttpClient` в `Infrastructure`. Сценарии ничего не знают про HTTP.
5. **Ошибки.** `ArgumentException` значит «плохие данные от клиента» и превращается в 400. `HttpRequestException` значит «другой сервис не работает» и превращается в 503.
6. **Хранилище за портом.** В Store и Analyze репозитории работают через `IDataStorage`, формат (сейчас JSON-файл с блокировкой на запись) можно заменить, не трогая репозитории и сценарии.

## Архитектура

Каждый сервис построен по Clean Architecture: слои это отдельные проекты, зависимости направлены внутрь, а `Presentation` и `Infrastructure` друг о друге не знают.

| Проект | Слой | Что внутри |
|---|---|---|
| `*.Models` (только Store и Analyze) | Domain | сущности и их инварианты (`Artifact`, `BuildReport`, `Assignment`, `Submission`, `BuildStatus`) |
| `*.UseCases` | Application | сценарии (`*RequestHandler`), `Request` / `Response`, порты (репозитории, в Gateway клиенты сервисов) |
| `*.Infrastructure` | Adapters | Store и Analyze: JSON-хранилище, репозитории, DTO и мапперы. Gateway: `StoreClient`, `AnalyzeClient`, `ResponseReader` |
| `*.Presentation` | Adapters | minimal API эндпоинты |
| `*.Host` | Composition root | `Program.cs`: DI, OpenAPI, Swagger UI |

В каждом проекте слоя есть `ServiceCollectionExtensions.cs` для регистрации его типов в DI (`AddUseCases`, `AddInfrastructure`).

## Роль ИИ

При разработке архитектуры, а также при написании кода самого проекта ИИ **НЕ** использовался.
ИИ (Claude) использовался лишь для красивого оформления отчета (README) по данным, которые я дал ему. Также ИИ был использован для html-верстки в ReportPage, однако логика работы этого файла была сконструирована мной.

## Примечание
В AnalyzeService есть use case ListReports. При разработке мне показалось очень удобным сделать этот use case,
чтобы смотреть какие вообще отчеты лежат в системе. На деле этот use case в приложении не используется, но и удалять
его, на мой взгляд, нет смысла, поскольку он очень удобен для проверки, **а также его можно использовать для дальнейшего
расширения программы, например, сделать функцию в gateway, по которой преподаватель сможет смотерть вообще все когда-либо
сданные работы**. Так что это не нарушение YAGNI, а будущее развитие!