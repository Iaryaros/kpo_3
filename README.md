ВышBuild — ДЗ №3 по КПО

Учебный CI-лайт для приёма домашних работ: студент грузит файл, система сохраняет артефакт, синхронно прогоняет эвристику на собираемость и формирует build report. Преподаватель запрашивает сводку по заданию.

Запуск

docker compose up --build

Swagger сервисов: http://localhost:5010/swagger (Store), http://localhost:5011/swagger (Analyze), http://localhost:5012/swagger (Gateway). Клиент ходит только в Gateway (5012).

Локально без Docker, нужен .NET 10 SDK:

dotnet build VyshBuild.slnx
dotnet run --project FileStoringService/FileStoringService.Host
dotnet run --project FileAnalysisService/FileAnalysisService.Host
dotnet run --project ApiGateway/ApiGateway.Host

Как устроено

Три микросервиса, каждый — 5 проектов c архитектурой(Models/UseCases/Infrastructure/Presentation/Host)

FileStoringService — только файлы: сохраняет на диск, хранит метаданные, отдаёт по id. Роуты: POST /artifacts (multipart), GET /artifacts/{id}, GET /artifacts/{id}/content.

FileAnalysisService — только анализ и отчёты: тянет файл из Store по HTTP, прогоняет эвристику, хранит build report. Роуты: POST /analyze, GET /reports/{id}, GET /assignments/{assignmentId}/reports.

ApiGateway — единая точка входа: принимает запрос клиента, синхронно вызывает Store (сохранить) и Analyze (проверить), собирает ответ. Роуты: POST /submissions (multipart), GET /assignments/{assignmentId}/reports.

Взаимодействие: Межсервисные вызовы синхронные, через Refit (типизированный HTTP-клиент, семинар 11). Интерфейс с атрибутом [Get]/[Post], адаптер реализует порт из UseCases, BaseAddress из конфига. Контейнеры ходят друг к другу по имени сервиса (http://file-storing-service:8080).

Хранилище: Файлы — локальный диск (volume), метаданные — in-process JSON (JsonStorage из семинара 09). Без БД и миграций — честно для прототипа.

1. На какие сервисы разделить и зачем Gateway

Store, Analyze и Gateway. Store знает только про файлы и ничего про задания, студентов и сборку — его можно переиспользовать и масштабировать отдельно. Analyze знает только про анализ и отчёты, не хранит файлы. Gateway — единая точка входа: клиент не знает про внутренние сервисы, оркестрация сценария «сохранить → проверить» в одном месте, там же сквозная обработка ошибок. Без Gateway клиенту пришлось бы самому обращаться в Store и Analyze, что является утечкой архитектуры.

2. End-to-end сценарий

1) Студент отправляет файл в POST /submissions (multipart: studentId, assignmentId, file).
2) Gateway вызывает Store POST /artifacts — Store сохраняет файл на диск, пишет метаданные, возвращает artifactId.
3) Gateway вызывает Analyze POST /analyze с artifactId.
4) Analyze тянет байты файла из Store через GET /artifacts/{id}/content, прогоняет эвристику, сохраняет build report, возвращает reportId и статус.
5) Gateway сохраняет запись о сдаче и отвечает клиенту.
6) Преподававтель GET /assignments/{assignmentId}/reports, получает сводку статусов по всем сдачам задания.

3. Что если Store или Analyze недоступны

Все вызовы обёрнуты. Refit-адаптеры бросают типизированное UpstreamServiceException
Store недоступен из Gateway — 503 {error: file storing service unavailable}.
Analyze недоступен из Gateway — 503 {error: analysis service unavailable}.
Store недоступен из Analyze — Analyze возвращает 502 {error: artifact fetch failed}, Gateway пробрасывает его.
Артефакт не найден — 404.

4. Алгоритм сборки/эвристики

Файл 0 байт — Failed, детали: File is empty. Если первые байты — сигнатура PK (ZIP-архив) — открываем архив и ищем внутри .csproj, .sln или .slnx: нашли — Success, нет — Failed. Прочее ненулевое — Success (эвристика «похоже на проект»).

5. Роль ИИ

ИИ использовался для помощи в написании интерфесов Dockerfile, Postman, Readme, комментариев в коде, а также исправления логических ошибок