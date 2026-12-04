# ВышBuild

Приём домашних работ с проверкой 

Стек: C#, ASP.NET Core Minimal API, EF Core, PostgreSQL, Docker.

## Запуск
```
docker compose up --build
```
Swagger: http://localhost:8080/swagger

### Тесты
```
dotnet test
```

## Архитектура

```
src/
    FileStoring/    Хранение файлов.
    FileAnalysis/   Проверка, сдачи и отчёты.
    Gateway/        Единая точка входа
tests/
    FileStoring.Tests
    FileAnalysis.Tests
```

| Сервис | Ответственность |
|---|---|
| Store | сохранить и отдать файл |
| Analyze | проверить файл, сохранить сдачу и отчёт, отдать отчёты |
| Gateway | принять запрос клиента, вызвать сервисы, перевести их ошибки |

## API

| Метод | Путь | Что делает |
|---|---|---|
| POST | `/submissions` | форма: `studentName`, `assignmentId`, `file`. Сохраняет файл и запускает проверку |
| GET | `/submissions/{id}/report` | отчёт по сдаче |
| GET | `/assignments/{assignmentId}/reports` | сводка по заданию: `total`, `passed`, `failed` и отчёты |
| GET | `/assignments/{assignmentId}/reports/view` | лог сборок |

Внутренние API:

| Сервис | Метод | Путь |
|---|---|---|
| Store | POST | `/artifacts` |
| Store | GET | `/artifacts/{id}`, `/artifacts/{id}/metadata` |
| Analyze | POST | `/submissions` |
| Analyze | GET | `/submissions/{id}/report`, `/assignments/{assignmentId}/reports` |

## Обязательные вопросы

### Как разрезаны ответственности Store / Analyze / Gateway?
Store ничего не знает о сдачах и проверках, Analyze не хранит файлы, Gateway ничего не хранит.

### Сценарий сдачи end-to-end
1. Клиент -> Gateway `POST /submissions`
2. Gateway -> Store `POST /artifacts`. Store сохраняет файл и метаданные, возвращает `id`.
3. Gateway -> Analyze `POST /submissions` с `artifactId`.
4. Analyze -> Store `GET /artifacts/{id}`, скачивает файл.
5. Analyze проверяет файл, сохраняет сдачу с отчётом и возвращает отчёт.
6. Gateway возвращает клиенту `201` с отчётом.

### Что происходит, если Store или Analyze недоступен?
Клиент получает 503 с ProblemDetails.
Если Analyze упал после сохранения файла, файл остаётся в Store без сдачи. Студент отправляет работу ещё раз.

### Какой алгоритм проверки и почему?

1. 0 байт -> Failed
2. zip, который не открывается -> Failed
3. zip, но внутри есть исходник -> Passed
4. исходник -> Passed

Исходник определяется по расширению, список задаётся в `appsettings.json` в Analyze.

### Что сделал ИИ, а что изменили вы?
ИИ помогал написать docker-compose и Dockerfile (отвечал на вопросы как лучше сделать), а также помогал подобрать тесты

## Тесты
7 тестов для Store и Analyze
