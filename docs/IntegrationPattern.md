# Паттерн интеграции для NotificationService

## Вопрос
Если в будущем нам понадобится NotificationService, который должен отправлять email при срабатывании события OnTaskCompleted, какой паттерн интеграции выбрать и почему?

## Ответ: Асинхронный паттерн с RabbitMQ

Я выбираю **асинхронную интеграцию** с использованием брокера сообщений RabbitMQ по следующим причинам:

### Преимущества асинхронного подхода:
1. **Слабая связанность** - Task Service не зависит от доступности Notification Service
2. **Отказоустойчивость** - при недоступности Notification Service сообщения сохраняются в очереди
3. **Масштабируемость** - можно добавить несколько экземпляров Notification Service
4. **Надежность** - RabbitMQ гарантирует доставку сообщений

### Почему не HTTP/REST:
- Task Service будет ждать ответа, что может привести к задержкам
- При сбое Notification Service, Task Service может вернуть ошибку
- Сложнее добавлять новых подписчиков на события

### Схема интеграции:

```csharp
// В методе CompleteTask() после изменения статуса
rabbitMQChannel.Publish("task.completed", new {
    TaskId = task.Id,
    Title = task.Title,
    CompletedAt = DateTime.UtcNow
});
```

```csharp
// В NotificationService
rabbitMQChannel.Consume("task.completed", message => {
    var taskData = JsonSerializer.Deserialize<TaskCompletedEvent>(message);
    SendEmail(
        $"Задача '{taskData.Title}' выполнена",
        $"Задача с ID {taskData.TaskId} была завершена в {taskData.CompletedAt}"
    );
});
```

```csharp
public class TaskCompletedEvent
{
    public Guid TaskId { get; set; }
    public string Title { get; set; }
    public DateTime CompletedAt { get; set; }
}
```
