# Requirements Document

## Introduction

Микросервис Task Management System на C#/.NET предоставляет REST API для управления задачами двух типов: отчёты об ошибках (BugReportTask) и запросы на новые функции (FeatureRequestTask). Система реализует объектно-ориентированную иерархию задач, событийную модель завершения задач, фильтрацию через LINQ и развёртывание в Docker.

## Glossary

- **System**: микросервис Task Management System в целом
- **BaseTask**: абстрактный базовый класс задачи с полями Id, Title, CreatedAt, IsCompleted
- **BugReportTask**: конкретный тип задачи, наследник BaseTask, содержащий уровень критичности
- **FeatureRequestTask**: конкретный тип задачи, наследник BaseTask, содержащий оценку трудозатрат
- **TaskFilterService**: статический класс с LINQ-методами фильтрации коллекций задач
- **ITaskRepository**: интерфейс репозитория для хранения и получения задач
- **TaskController**: Web API контроллер, обрабатывающий HTTP-запросы к задачам
- **OnTaskCompleted**: событие, возникающее при завершении задачи
- **SeverityLevel**: перечисление уровней критичности ошибки (Low, Medium, High, Critical)
- **EstimatedHours**: количество часов, оцениваемых для реализации функции

## Requirements

### Requirement 1: Базовая модель задачи

**User Story:** As a developer, I want a base task abstraction, so that I can define shared properties and behaviour for all task types.

#### Acceptance Criteria

1. THE BaseTask SHALL expose a read-only Id property of type Guid, assigned once at construction time.
2. THE BaseTask SHALL expose a read-only CreatedAt property of type DateTime, assigned once at construction time.
3. THE BaseTask SHALL expose a Title property of type string that can be set after construction.
4. THE BaseTask SHALL expose an IsCompleted property of type bool, initially set to false.
5. THE BaseTask SHALL declare a delegate type TaskCompletedHandler with signature `void (BaseTask task)`.
6. THE BaseTask SHALL declare an event OnTaskCompleted of type TaskCompletedHandler.
7. WHEN CompleteTask() is called on a BaseTask instance, THE BaseTask SHALL set IsCompleted to true and raise the OnTaskCompleted event passing itself as the argument.
8. IF CompleteTask() is called on a BaseTask instance where IsCompleted is already true, THEN THE BaseTask SHALL not raise the OnTaskCompleted event a second time.

---

### Requirement 2: Тип задачи — отчёт об ошибке

**User Story:** As a QA engineer, I want to create bug report tasks with a severity level, so that I can prioritise defect resolution.

#### Acceptance Criteria

1. THE BugReportTask SHALL inherit from BaseTask.
2. THE BugReportTask SHALL expose a SeverityLevel property of type SeverityLevel enum (values: Low, Medium, High, Critical).
3. WHEN a BugReportTask is constructed, THE BugReportTask SHALL require a non-null, non-empty Title and a valid SeverityLevel value.
4. IF a null or empty Title is provided to the BugReportTask constructor, THEN THE BugReportTask SHALL throw an ArgumentException.

---

### Requirement 3: Тип задачи — запрос на функцию

**User Story:** As a product manager, I want to create feature request tasks with an estimated effort, so that I can plan development capacity.

#### Acceptance Criteria

1. THE FeatureRequestTask SHALL inherit from BaseTask.
2. THE FeatureRequestTask SHALL expose an EstimatedHours property of type decimal.
3. WHEN a FeatureRequestTask is constructed, THE FeatureRequestTask SHALL require a non-null, non-empty Title and an EstimatedHours value greater than zero.
4. IF a null or empty Title is provided to the FeatureRequestTask constructor, THEN THE FeatureRequestTask SHALL throw an ArgumentException.
5. IF an EstimatedHours value less than or equal to zero is provided, THEN THE FeatureRequestTask SHALL throw an ArgumentOutOfRangeException.

---

### Requirement 4: Фильтрация задач

**User Story:** As a developer, I want LINQ-based filtering utilities, so that I can query task collections without duplicating logic.

#### Acceptance Criteria

1. THE TaskFilterService SHALL provide a method GetCompletedTasks that accepts an IEnumerable\<BaseTask\> and returns all tasks where IsCompleted is true.
2. THE TaskFilterService SHALL provide a method GetPendingTasks that accepts an IEnumerable\<BaseTask\> and returns all tasks where IsCompleted is false.
3. THE TaskFilterService SHALL provide a method GetBugReports that accepts an IEnumerable\<BaseTask\> and returns all tasks that are of type BugReportTask.
4. THE TaskFilterService SHALL provide a method GetFeatureRequests that accepts an IEnumerable\<BaseTask\> and returns all tasks that are of type FeatureRequestTask.
5. THE TaskFilterService SHALL provide a method GetBugsByMinSeverity that accepts an IEnumerable\<BaseTask\> and a SeverityLevel threshold, and returns all BugReportTask instances whose SeverityLevel is greater than or equal to the threshold.
6. WHEN any filter method receives a null collection argument, THE TaskFilterService SHALL throw an ArgumentNullException.

---

### Requirement 5: Репозиторий задач

**User Story:** As a developer, I want a repository abstraction for tasks, so that I can decouple storage from business logic.

#### Acceptance Criteria

1. THE System SHALL define an ITaskRepository interface with methods: GetAll, GetById, Add, and Update.
2. WHEN GetById is called with a Guid that does not exist in the repository, THE ITaskRepository SHALL return null.
3. THE System SHALL provide an InMemoryTaskRepository implementation of ITaskRepository that stores tasks in memory.
4. WHEN Add is called with a null task, THE InMemoryTaskRepository SHALL throw an ArgumentNullException.

---

### Requirement 6: Web API — получение задач

**User Story:** As a client application, I want to retrieve all tasks via HTTP, so that I can display them to the user.

#### Acceptance Criteria

1. WHEN a GET request is sent to /api/tasks, THE TaskController SHALL return HTTP 200 with a JSON array of all tasks.
2. WHEN the task collection is empty, THE TaskController SHALL return HTTP 200 with an empty JSON array.

---

### Requirement 7: Web API — создание отчёта об ошибке

**User Story:** As a client application, I want to create a bug report task via HTTP, so that defects can be tracked.

#### Acceptance Criteria

1. WHEN a POST request with a valid JSON body is sent to /api/tasks/bug, THE TaskController SHALL create a BugReportTask, persist it via ITaskRepository, and return HTTP 201 with the created task in the response body.
2. IF the POST request body is missing required fields or contains invalid values, THEN THE TaskController SHALL return HTTP 400 with a descriptive error message.

---

### Requirement 8: Web API — завершение задачи

**User Story:** As a client application, I want to mark a task as completed via HTTP, so that progress can be tracked.

#### Acceptance Criteria

1. WHEN a PUT request is sent to /api/tasks/{id}/complete with a valid Guid, THE TaskController SHALL call CompleteTask() on the matching task and return HTTP 200 with the updated task.
2. IF the Guid in the URL does not match any existing task, THEN THE TaskController SHALL return HTTP 404.
3. IF the task is already completed, THEN THE TaskController SHALL return HTTP 409 with a message indicating the task is already completed.

---

### Requirement 9: Dependency Injection

**User Story:** As a developer, I want ITaskRepository injected via DI, so that implementations can be swapped without changing controller code.

#### Acceptance Criteria

1. THE System SHALL register ITaskRepository with the ASP.NET Core DI container as a singleton.
2. THE TaskController SHALL receive ITaskRepository through constructor injection.
3. WHEN the application starts, THE System SHALL resolve ITaskRepository without errors.

---

### Requirement 10: Контейнеризация

**User Story:** As a DevOps engineer, I want the service packaged in Docker, so that it can be deployed consistently across environments.

#### Acceptance Criteria

1. THE System SHALL include a Dockerfile that builds and runs the ASP.NET Core application using official Microsoft .NET images.
2. THE System SHALL include a docker-compose.yml that defines a service for the application and exposes port 8080 on the host.
3. WHEN `docker-compose up` is executed, THE System SHALL start and respond to HTTP requests on port 8080.
4. THE Dockerfile SHALL use a multi-stage build to minimise the final image size.
