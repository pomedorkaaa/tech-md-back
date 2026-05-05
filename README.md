# TechMoldova Backend API

Бэкенд для платформы TechMoldova - IT-платформа для поиска работы и найма разработчиков в Молдове.

## 🚀 Быстрый старт

### Что нужно установить

1. **.NET SDK 10.0** - [Скачать здесь](https://dotnet.microsoft.com/download)
2. **Docker Desktop** - [Скачать здесь](https://www.docker.com/products/docker-desktop)

### Запуск проекта

1. **Клонируйте репозиторий** (если ещё не сделали):
```bash
cd /путь/к/проекту/tech-md-back
```

2. **Запустите базу данных**:
```bash
docker-compose up -d
```
Это запустит SQL Server в Docker контейнере.

3. **Запустите API**:
```bash
dotnet run --project tech-md-back.API
```

4. **Откройте Swagger** (документация API):
   - HTTP: http://localhost:5041/swagger
   - HTTPS: https://localhost:7035/swagger

Готово! API работает 🎉

## 📁 Структура проекта

```
tech-md-back/
├── tech-md-back.API/           # Контроллеры, точка входа
├── tech-md-back.BusinessLogic/ # Бизнес-логика, сервисы
├── tech-md-back.DataAccess/    # База данных, репозитории
├── tech-md-back.Domain/        # Модели данных (сущности)
├── tech-md-back.Model/         # DTO (объекты для API)
└── docker-compose.yml          # Конфигурация базы данных
```

## 🗄️ База данных

### Информация о подключении

- **Тип**: SQL Server (Azure SQL Edge)
- **Хост**: localhost
- **Порт**: 1434
- **База данных**: TechMoldovaDb
- **Пользователь**: sa
- **Пароль**: YourStrong!Password123

### Работа с миграциями

**Что такое миграция?**
Миграция - это способ синхронизировать структуру базы данных с вашими C# классами. Когда вы меняете модели данных, создаёте миграцию, и EF Core автоматически обновляет таблицы в базе.

**Создать новую миграцию** (после изменения моделей):
```bash
dotnet ef migrations add ИмяМиграции --project tech-md-back.DataAccess --startup-project tech-md-back.API
```

**Применить миграции к базе данных**:
```bash
dotnet ef database update --project tech-md-back.DataAccess --startup-project tech-md-back.API
```

**Откатить последнюю миграцию**:
```bash
dotnet ef migrations remove --project tech-md-back.DataAccess --startup-project tech-md-back.API
```

**Пересоздать базу данных с нуля**:
```bash
docker-compose down -v
docker-compose up -d
dotnet ef database update --project tech-md-back.DataAccess --startup-project tech-md-back.API
```

## 🛠️ Полезные команды

### Сборка проекта
```bash
dotnet build
```

### Запуск проекта
```bash
dotnet run --project tech-md-back.API
```

### Восстановление пакетов
```bash
dotnet restore
```

### Очистка проекта
```bash
dotnet clean
```

### Остановить базу данных
```bash
docker-compose down
```

### Посмотреть логи базы данных
```bash
docker logs techmoldova-mssql
```

## 🌐 API Endpoints

После запуска все endpoints доступны по адресу `http://localhost:5041/api/`

### Основные маршруты:

- **`/api/user`** - Регистрация, вход, профиль пользователя
- **`/api/company`** - Управление компаниями
- **`/api/job`** - Вакансии
- **`/api/task`** - Задачи для программирования
- **`/api/application`** - Заявки на вакансии
- **`/api/conversation`** - Чаты
- **`/api/message`** - Сообщения
- **`/api/testresult`** - Результаты тестов
- **`/api/savedsnippet`** - Сохранённые фрагменты кода
- **`/api/activitylog`** - Логи активности
- **`/api/health`** - Проверка здоровья API

Полная документация доступна в Swagger UI.

## 🔧 Настройка

### Изменить порт API

Отредактируйте `tech-md-back.API/appsettings.Development.json`:
```json
"Kestrel": {
  "Endpoints": {
    "Http": {
      "Url": "http://0.0.0.0:5041"  // Измените порт здесь
    }
  }
}
```

### Изменить строку подключения к базе

Отредактируйте `tech-md-back.API/appsettings.Development.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=10.211.55.2,1434;Database=TechMoldovaDb;User Id=sa;Password=YourStrong!Password123;TrustServerCertificate=True"
}
```

### Настроить CORS (разрешённые домены)

Отредактируйте `tech-md-back.API/appsettings.Development.json`:
```json
"AllowedOrigins": [
  "http://localhost:5173",  // Добавьте свои домены
  "http://localhost:3000"
]
```

## ❗ Решение проблем

### База данных не запускается
```bash
# Проверьте статус контейнера
docker ps -a

# Перезапустите контейнер
docker restart techmoldova-mssql

# Посмотрите логи
docker logs techmoldova-mssql
```

### Ошибка подключения к базе данных
1. Убедитесь, что Docker контейнер запущен: `docker ps`
2. Проверьте, что порт 1434 свободен: `lsof -i :1434`
3. Проверьте строку подключения в `appsettings.Development.json`

### Ошибки миграций
```bash
# Удалите все миграции и создайте заново
rm -rf tech-md-back.DataAccess/Migrations
dotnet ef migrations add InitialCreate --project tech-md-back.DataAccess --startup-project tech-md-back.API
dotnet ef database update --project tech-md-back.DataAccess --startup-project tech-md-back.API
```

### Порт уже занят
```bash
# Найдите процесс на порту 5041
lsof -i :5041

# Остановите процесс (замените PID на номер из предыдущей команды)
kill -9 PID
```

## 📦 Технологии

- **ASP.NET Core 10.0** - Web API фреймворк
- **Entity Framework Core 10.0** - ORM для работы с базой данных
- **SQL Server (Azure SQL Edge)** - База данных
- **AutoMapper 16.1** - Маппинг объектов
- **Swashbuckle 10.1** - Swagger документация
- **Docker** - Контейнеризация базы данных

## 📝 Версия

**Текущая версия**: v1.5

## 🤝 Разработка

### Архитектура

Проект использует многослойную архитектуру:

1. **API Layer** - Контроллеры, обработка HTTP запросов
2. **Business Logic Layer** - Сервисы, бизнес-логика
3. **Data Access Layer** - Репозитории, работа с БД
4. **Domain Layer** - Сущности базы данных
5. **Model Layer** - DTO для API

### Соглашения

- Используйте `tech_md_back.*` для namespaces (с подчёркиванием)
- Enum'ы хранятся как строки в базе данных
- Все контроллеры имеют префикс `/api/`
- Используйте миграции для изменения схемы БД

## 📞 Поддержка

Если возникли проблемы:
1. Проверьте раздел "Решение проблем" выше
2. Убедитесь, что все зависимости установлены
3. Проверьте логи: `docker logs techmoldova-mssql`

---

**Удачи в разработке! 🚀**
