# ZooMuseum Telegram Bot — Этап 1

Телеграм-бот для Зоологического музея Кыргызской Республики.  
**Стек:** C# .NET 8 · ASP.NET Core · MediatR (CQRS-lite) · Telegram.Bot · OpenAI API

---

## Архитектура

```
ZooMuseum.Domain          ← Сущности: Specimen, VisitorSession, перечисления
ZooMuseum.Application     ← CQRS: команды, запросы, интерфейсы портов (без зависимостей)
ZooMuseum.Infrastructure  ← Реализации: OpenAI, Telegram pipeline, хранилища
ZooMuseum.Bot             ← ASP.NET Core Web API: единственная точка входа (Webhook)
```

### Ключевые архитектурные решения

| Аспект | Решение |
|---|---|
| Обработка update | `UpdateDispatcher` — единая точка, intent-based dispatch |
| Классификация intent | `IntentClassifier` — правило-based, без LLM, быстрый |
| Бизнес-логика | MediatR CQRS: каждый сценарий = отдельная команда/запрос |
| AI | Stateless Chat Completions (не Assistants API) + ручной контекст |
| История диалога | `VisitorSession` хранит последние 10 обменов |
| Хранилище (этап 1) | In-memory; этап 2 — EF Core + PostgreSQL |

---

## Структура файлов

```
src/
├── ZooMuseum.Domain/
│   ├── Entities/
│   │   ├── Specimen.cs           ← Экспонат музея
│   │   └── VisitorSession.cs     ← Сессия посетителя с историей диалога
│   └── Enums/
│       └── IncomingIntent.cs     ← Типы намерений пользователя
│
├── ZooMuseum.Application/
│   ├── Common/
│   │   ├── BotContracts.cs       ← IBotCommand, IBotQuery, BotReply
│   │   └── Ports.cs              ← ISpecimenStore, ISessionStore, IAiResponder
│   ├── Conversation/
│   │   ├── WelcomeVisitorCommand.cs   ← /start → приветствие
│   │   ├── AskFreeQuestionCommand.cs  ← AI-ответ с контекстом
│   │   └── ShowFaqCommand.cs          ← Статичный FAQ
│   └── Exhibits/
│       ├── ResolveQrCodeCommand.cs    ← QR → карточка экспоната с AI-рассказом
│       └── SearchSpecimenQuery.cs     ← Текстовый поиск
│
├── ZooMuseum.Infrastructure/
│   ├── AiGateway/
│   │   └── OpenAiChatResponder.cs     ← Chat Completions API
│   ├── Persistence/
│   │   ├── InMemorySpecimenStore.cs   ← 5 экспонатов (seed)
│   │   └── InMemorySessionStore.cs    ← ConcurrentDictionary
│   ├── TelegramPipeline/
│   │   ├── IntentClassifier.cs        ← Классификатор намерений
│   │   ├── UpdateDispatcher.cs        ← Маршрутизатор → MediatR
│   │   └── TelegramOutbox.cs          ← Отправка ответов
│   └── InfrastructureModule.cs        ← DI регистрация
│
└── ZooMuseum.Bot/
    ├── Controllers/
    │   └── WebhookEntrypoint.cs       ← POST /webhook
    ├── Program.cs
    └── appsettings.json
```

---

## Запуск

1. Задайте конфигурацию в `appsettings.json`:
   ```json
   {
     "Telegram": { "BotToken": "...", "WebhookUrl": "https://your-domain.com" },
     "OpenAi": { "ApiKey": "...", "Model": "gpt-4o-mini" }
   }
   ```

2. Запустите:
   ```bash
   dotnet run --project src/ZooMuseum.Bot
   ```

---

## Этапы разработки

- [x] **Этап 1** — Ядро: CQRS, intent dispatch, AI-ответы, QR, поиск, in-memory хранилище
- [ ] **Этап 2** — EF Core + PostgreSQL, миграции, CRUD для экспонатов
- [ ] **Этап 3** — Inline keyboard, OCR для этикеток, аналитика обращений
- [ ] **Этап 4** — Docker + docker-compose, production-конфигурация
