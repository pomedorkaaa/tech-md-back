using System;
using System.Collections.Generic;
using System.Linq;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;

namespace tech_md_back.DataAccess.Repositories
{
    /// <summary>
    /// Заполняет базу данных демонстрационными компаниями, вакансиями и тестовыми заданиями.
    /// </summary>
    public static class DatabaseSeeder
    {
        public static void Seed(AppDbContext db)
        {
            // Очистка старых данных: эмодзи, unsplash, неверные логотипы или TechStack с запятыми вместо точек с запятой
            bool needsReSeed = db.Companies.Any(c => 
                c.Logo == "💻" || c.Logo == "🛡️" || c.Logo == "🏦" || c.Logo == "📱" || 
                (c.Logo != null && c.Logo.Contains("unsplash")) ||
                (c.Name == "Endava" && c.Logo != "https://companieslogo.com/img/orig/DAVA-d4ea9241.png?t=1720244491") ||
                (c.Name == "Allied Testing" && (c.Logo == null || !c.Logo.Contains("302502782_570878041499042_8835694456949425438_n"))) ||
                (c.Name == "Deeplace" && (c.Logo == null || !c.Logo.Contains("idJNGOQ024"))) ||
                (c.Name == "Dex Technology" && (c.Logo == null || !c.Logo.Contains("dextechnology_logo")))
            ) || db.Jobs.Any(j => j.TechStack != null && j.TechStack.Contains(","));

            if (needsReSeed)
            {
                db.Applications.RemoveRange(db.Applications);
                db.Jobs.RemoveRange(db.Jobs);
                db.Companies.RemoveRange(db.Companies);
                
                var demoCompanyNames = new[] { "Endava", "Allied Testing", "Deeplace", "Dex Technology" };
                var demoTasks = db.Tasks.Where(t => demoCompanyNames.Contains(t.CompanyName));
                db.Tasks.RemoveRange(demoTasks);
                
                db.SaveChanges();
            }

            // Проверка идемпотентности
            if (db.Companies.Any() && db.Jobs.Any())
            {
                return;
            }

            // 1. Создание компаний
            var companies = new List<Company>
            {
                new Company
                {
                    Name = "Endava",
                    Logo = "https://companieslogo.com/img/orig/DAVA-d4ea9241.png?t=1720244491",
                    Description = "Endava — ведущая международная IT-компания, предоставляющая услуги по проектированию, разработке и поддержке программного обеспечения. Мы помогаем клиентам осуществлять цифровую трансформацию бизнеса.",
                    Location = "Кишинев",
                    EmployeesCount = "1000+",
                    Rating = 4.6,
                    Website = "https://www.endava.com",
                    TechStack = ".NET;Java;React;QA;Angular;Node.js",
                    OpenPositions = 3
                },
                new Company
                {
                    Name = "Allied Testing",
                    Logo = "https://scontent.fkiv2-1.fna.fbcdn.net/v/t39.30808-6/302502782_570878041499042_8835694456949425438_n.jpg?stp=dst-jpg_tt6&cstp=mx580x580&ctp=s580x580&_nc_cat=106&ccb=1-7&_nc_sid=6ee11a&_nc_ohc=27COBl1KE6sQ7kNvwFNicFF&_nc_oc=AdqLvd9SIpvsfm9TkNr9KCtP5qJEgq5E5_9JiQgEqNuVb0UMShSYAAR8JYyHfTm06TQ&_nc_zt=23&_nc_ht=scontent.fkiv2-1.fna&_nc_gid=j2a6WEaauXtpBepUcjejTg&_nc_ss=7b289&oh=00_Af_hIYaiR9Jf1GfGzFb-Ebl40xQFLXK6KuniNh0SjQQBRA&oe=6A311545",
                    Description = "Allied Testing — специализированная компания по обеспечению качества (QA) и тестированию программного обеспечения, сфокусированная в основном на финансовой индуствии и сложных распределенных системах.",
                    Location = "Кишинев",
                    EmployeesCount = "300-500",
                    Rating = 4.2,
                    Website = "https://www.alliedtesting.com",
                    TechStack = "C#;SQL;Python;QA Manual;QA Automation",
                    OpenPositions = 2
                },
                new Company
                {
                    Name = "Deeplace",
                    Logo = "https://cdn.brandfetch.io/idJNGOQ024/w/512/h/512/theme/dark/icon.png?c=1bxid64Mup7aczewSAYMX&t=1780668748573",
                    Description = "Deeplace — системный интегратор и разработчик сложных программных решений в области финтех, корпоративного сектора и электронного правительства (e-Government) в Молдове.",
                    Location = "Кишинев",
                    EmployeesCount = "100-200",
                    Rating = 4.4,
                    Website = "https://deeplace.md",
                    TechStack = "ASP.NET Core;PostgreSQL;Angular;RxJS;DevOps;Docker",
                    OpenPositions = 3
                },
                new Company
                {
                    Name = "Dex Technology",
                    Logo = "https://media.licdn.com/dms/image/v2/C4E0BAQGOHPgGncniYQ/company-logo_200_200/company-logo_200_200/0/1630584372225/dextechnology_logo?e=2147483647&v=beta&t=-LeqNnInrKo_iQSAWyc12jFzhPrp1VnNXhVExcMoI2w",
                    Description = "Dex Technology специализируется на создании инновационных мобильных и веб-приложений. Мы разрабатываем масштабируемые API, стильные интерфейсы и системы реального времени.",
                    Location = "Кишинев",
                    EmployeesCount = "50-100",
                    Rating = 4.5,
                    Website = "https://dex.technology",
                    TechStack = "Swift;SwiftUI;Node.js;Express;MongoDB;WebSocket",
                    OpenPositions = 2
                }
            };

            // Добавляем компании и сохраняем, чтобы получить их Id
            db.Companies.AddRange(companies);
            db.SaveChanges();

            // Извлекаем компании из БД для надежности
            var endava = companies.First(c => c.Name == "Endava");
            var allied = companies.First(c => c.Name == "Allied Testing");
            var deeplace = companies.First(c => c.Name == "Deeplace");
            var dex = companies.First(c => c.Name == "Dex Technology");

            // 2. Создание вакансий со встроенными тестовыми заданиями
            var jobs = new List<Job>
            {
                // Вакансии Endava
                new Job
                {
                    Title = ".NET Developer",
                    CompanyId = endava.Id,
                    Location = "Удаленно / Кишинев",
                    SalaryMin = 25000,
                    SalaryMax = 45000,
                    SalaryCurrency = "MDL",
                    Experience = "От 2 лет",
                    Type = JobType.Remote,
                    Description = "Мы ищем .NET разработчика для участия в разработке крупного корпоративного продукта. Вам предстоит проектировать высокопроизводительные API и интегрировать различные микросервисы.",
                    Requirements = "Отличные знания C#, ASP.NET Core, EF Core, REST API, SQL Server. Понимание принципов Clean Architecture и SOLID.",
                    Benefits = "Медицинская страховка, компенсация абонемента в спортзал, гибкий график работы, курсы и сертификация за счет компании.",
                    TechStack = "C#;ASP.NET Core;EF Core;SQL Server;Redis",
                    TestTaskType = TestTaskType.Algorithm,
                    TestTaskTitle = "Разработка API для библиотеки",
                    TestTaskDescription = "Напишите REST API метод для поиска книг. Необходимо поддержать фильтрацию по жанру, автору и году издания, а также пагинацию. Напишите код функции filterBooks.",
                    TestTaskDifficulty = Difficulty.Medium,
                    TestTaskTimeLimit = 120,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    IsHot = true,
                    ApplicantsCount = 12
                },
                new Job
                {
                    Title = "React Developer",
                    CompanyId = endava.Id,
                    Location = "Гибрид",
                    SalaryMin = 20000,
                    SalaryMax = 40000,
                    SalaryCurrency = "MDL",
                    Experience = "1-3 года",
                    Type = JobType.Hybrid,
                    Description = "Ищем увлеченного frontend-разработчика на проект по созданию современной аналитической панели управления для финансовых директоров.",
                    Requirements = "Опыт коммерческой разработки от 1 года, уверенные знания React, TypeScript, HTML/CSS, опыт работы с Redux Toolkit.",
                    Benefits = "Курсы английского языка, профессиональный рост, современный офис в центре города.",
                    TechStack = "React;TypeScript;Redux Toolkit;Tailwind CSS;Webpack",
                    TestTaskType = TestTaskType.LiveCoding,
                    TestTaskTitle = "Реализация списка задач с фильтрацией",
                    TestTaskDescription = "Создайте React-компонент, который отображает список задач, позволяет добавлять новые задачи, отмечать их выполненными и фильтровать (Все, Активные, Выполненные). Напишите код функции filterTodos.",
                    TestTaskDifficulty = Difficulty.Easy,
                    TestTaskTimeLimit = 60,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    IsHot = false,
                    ApplicantsCount = 8
                },
                new Job
                {
                    Title = "QA Automation Engineer",
                    CompanyId = endava.Id,
                    Location = "Кишинев",
                    SalaryMin = 22000,
                    SalaryMax = 38000,
                    SalaryCurrency = "MDL",
                    Experience = "От 3 лет",
                    Type = JobType.FullTime,
                    Description = "Приглашаем опытного инженера по автоматизации тестирования для покрытия автотестами веб-сервисов и API нашей системы.",
                    Requirements = "Знание C#, NUnit, Selenium WebDriver, опыт построения CI/CD пайплайнов и работы с базами данных.",
                    Benefits = "Удаленная работа или офис на выбор, отличный соцпакет, 25 дней оплачиваемого отпуска.",
                    TechStack = "C#;Selenium;NUnit;SpecFlow;Jenkins",
                    TestTaskType = TestTaskType.Project,
                    TestTaskTitle = "Автоматизация тестирования корзины",
                    TestTaskDescription = "Напишите проект автоматизации на Selenium + NUnit/C# для проверки добавления товаров в корзину интернет-магазина.",
                    TestTaskDifficulty = Difficulty.Medium,
                    TestTaskTimeLimit = 180,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    IsHot = false,
                    ApplicantsCount = 5
                },

                // Вакансии Allied Testing
                new Job
                {
                    Title = "QA Engineer (Manual)",
                    CompanyId = allied.Id,
                    Location = "Кишинев",
                    SalaryMin = 15000,
                    SalaryMax = 25000,
                    SalaryCurrency = "MDL",
                    Experience = "От 1 года",
                    Type = JobType.FullTime,
                    Description = "Ищем QA инженера для проведения ручного и полуавтоматизированного тестирования финансовых систем и API.",
                    Requirements = "Понимание процессов тестирования, опыт работы с SQL, Postman, составления тест-кейсов и баг-репортов.",
                    Benefits = "Бесплатное обучение автоматизации тестирования, корпоративный транспорт, гибкое начало рабочего дня.",
                    TechStack = "SQL;Postman;Jira;Confluence",
                    TestTaskType = TestTaskType.Algorithm,
                    TestTaskTitle = "Нахождение дубликатов в массиве",
                    TestTaskDescription = "Напишите функцию findDuplicates, которая находит дубликаты в массиве чисел. Возвращаемый результат должен быть отсортирован по возрастанию.",
                    TestTaskDifficulty = Difficulty.Easy,
                    TestTaskTimeLimit = 45,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    IsHot = true,
                    ApplicantsCount = 15
                },
                new Job
                {
                    Title = "Junior C# Developer",
                    CompanyId = allied.Id,
                    Location = "Кишинев",
                    SalaryMin = 12000,
                    SalaryMax = 20000,
                    SalaryCurrency = "MDL",
                    Experience = "Без опыта",
                    Type = JobType.FullTime,
                    Description = "Отличная возможность для выпускников вузов начать карьеру в сфере разработки ПО. Мы обучаем и помогаем развиваться профессионально.",
                    Requirements = "Базовые знания C#, понимание ООП, структур данных и базовых алгоритмов. Желание учиться.",
                    Benefits = "Наставничество с первого дня, быстрый карьерный рост, медицинская страховка.",
                    TechStack = "C#;.NET;MS SQL Server;Git",
                    TestTaskType = TestTaskType.Algorithm,
                    TestTaskTitle = "Слияние двух отсортированных массивов",
                    TestTaskDescription = "Напишите функцию mergeSortedArrays для слияния двух отсортированных числовых массивов в один отсортированный массив.",
                    TestTaskDifficulty = Difficulty.Easy,
                    TestTaskTimeLimit = 30,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    IsHot = false,
                    ApplicantsCount = 23
                },

                // Вакансии Deeplace
                new Job
                {
                    Title = "ASP.NET Core Developer",
                    CompanyId = deeplace.Id,
                    Location = "Удаленно / Кишинев",
                    SalaryMin = 30000,
                    SalaryMax = 50000,
                    SalaryCurrency = "MDL",
                    Experience = "От 3 лет",
                    Type = JobType.Remote,
                    Description = "Мы разрабатываем крупные проекты государственного значения и финтех-решения. Ищем сильного бэкенд-разработчика на ASP.NET Core.",
                    Requirements = "Глубокие знания ASP.NET Core API, EF Core, PostgreSQL, паттернов проектирования, опыт оптимизации запросов.",
                    Benefits = "Стабильность, полностью официальное трудоустройство, премии по результатам проектов.",
                    TechStack = "ASP.NET Core;PostgreSQL;Dapper;Redis;Docker",
                    TestTaskType = TestTaskType.Project,
                    TestTaskTitle = "Сервис сокращения ссылок",
                    TestTaskDescription = "Разработайте сервис на ASP.NET Core, который принимает длинный URL и возвращает короткий. Должна быть сохранена статистика переходов.",
                    TestTaskDifficulty = Difficulty.Medium,
                    TestTaskTimeLimit = 240,
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    IsHot = true,
                    ApplicantsCount = 6
                },
                new Job
                {
                    Title = "Frontend Angular Developer",
                    CompanyId = deeplace.Id,
                    Location = "Гибрид",
                    SalaryMin = 25000,
                    SalaryMax = 45000,
                    SalaryCurrency = "MDL",
                    Experience = "От 2 лет",
                    Type = JobType.Hybrid,
                    Description = "Ищем разработчика для поддержки и развития интерфейсов государственных и банковских систем на Angular.",
                    Requirements = "Отличные знания Angular, TypeScript, RxJS, адаптивной верстки, опыт работы со стейт-менеджерами.",
                    Benefits = "Просторный офис, дружная команда, участие в ИТ-конференциях за счет компании.",
                    TechStack = "Angular;RxJS;NgRx;TypeScript;SCSS",
                    TestTaskType = TestTaskType.Algorithm,
                    TestTaskTitle = "Форматирование валюты",
                    TestTaskDescription = "Напишите функцию formatCurrency для красивого форматирования числовых значений валюты в молдавских леях (MDL).",
                    TestTaskDifficulty = Difficulty.Easy,
                    TestTaskTimeLimit = 40,
                    CreatedAt = DateTime.UtcNow.AddDays(-4),
                    IsHot = false,
                    ApplicantsCount = 9
                },
                new Job
                {
                    Title = "DevOps Engineer",
                    CompanyId = deeplace.Id,
                    Location = "Удаленно",
                    SalaryMin = 35000,
                    SalaryMax = 60000,
                    SalaryCurrency = "MDL",
                    Experience = "От 3 лет",
                    Type = JobType.Remote,
                    Description = "Ищем инженера для оптимизации облачной инфраструктуры и построения стабильных пайплайнов доставки кода в прод.",
                    Requirements = "Опыт работы с Docker, Kubernetes, CI/CD (GitLab/GitHub Actions), Linux-администрированием и мониторингом.",
                    Benefits = "Полностью удаленная работа, гибкий график, современная рабочая техника за счет компании.",
                    TechStack = "Docker;Kubernetes;GitLab CI;Prometheus;AWS",
                    TestTaskType = TestTaskType.Project,
                    TestTaskTitle = "Настройка CI/CD пайплайна",
                    TestTaskDescription = "Напишите конфигурационный файл CI/CD для автоматической сборки, тестирования и деплоя контейнеризованного Node.js приложения.",
                    TestTaskDifficulty = Difficulty.Hard,
                    TestTaskTimeLimit = 180,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    IsHot = false,
                    ApplicantsCount = 4
                },

                // Вакансии Dex Technology
                new Job
                {
                    Title = "iOS Developer",
                    CompanyId = dex.Id,
                    Location = "Гибрид",
                    SalaryMin = 28000,
                    SalaryMax = 48000,
                    SalaryCurrency = "MDL",
                    Experience = "От 2 лет",
                    Type = JobType.Hybrid,
                    Description = "Ищем iOS разработчика для участия в создании стильного мобильного приложения в сфере e-commerce.",
                    Requirements = "Опыт коммерческой iOS разработки от 2 лет, Swift, SwiftUI, понимание принципов Clean Architecture и Combine.",
                    Benefits = "Уютный офис в центре, печеньки, PlayStation, гибкий график, отсутствие бюрократии.",
                    TechStack = "Swift;SwiftUI;Combine;SPM",
                    TestTaskType = TestTaskType.Project,
                    TestTaskTitle = "Клиент погоды на SwiftUI",
                    TestTaskDescription = "Создайте одностраничное приложение погоды, загружающее данные из открытого API и отображающее текущую температуру и прогноз на 5 дней.",
                    TestTaskDifficulty = Difficulty.Medium,
                    TestTaskTimeLimit = 150,
                    CreatedAt = DateTime.UtcNow.AddDays(-6),
                    IsHot = false,
                    ApplicantsCount = 7
                },
                new Job
                {
                    Title = "Node.js Developer",
                    CompanyId = dex.Id,
                    Location = "Удаленно",
                    SalaryMin = 27000,
                    SalaryMax = 46000,
                    SalaryCurrency = "MDL",
                    Experience = "От 2 лет",
                    Type = JobType.Remote,
                    Description = "Разрабатываем высоконагруженные API для мобильных приложений и веба. Ищем NodeJS разработчика в команду бэкенда.",
                    Requirements = "Знание JavaScript/TypeScript, Express/NestJS, опыт работы с MongoDB/PostgreSQL и WebSocket.",
                    Benefits = "Работа в международных проектах, профессиональное развитие, частичная компенсация обучения.",
                    TechStack = "Node.js;TypeScript;NestJS;MongoDB;WebSocket",
                    TestTaskType = TestTaskType.LiveCoding,
                    TestTaskTitle = "Подсчет уникальных сообщений",
                    TestTaskDescription = "Реализуйте функцию countUniqueUsers, возвращающую количество уникальных пользователей из истории чата на WebSocket.",
                    TestTaskDifficulty = Difficulty.Easy,
                    TestTaskTimeLimit = 90,
                    CreatedAt = DateTime.UtcNow.AddDays(-9),
                    IsHot = true,
                    ApplicantsCount = 11
                }
            };

            db.Jobs.AddRange(jobs);
            db.SaveChanges();

            // 3. Создание задач в таблице Tasks (для интеграции с песочницей)
            var tasks = new List<TaskEntity>
            {
                new TaskEntity
                {
                    Title = "Нахождение дубликатов в массиве",
                    Description = "Напишите функцию findDuplicates, которая принимает массив чисел и возвращает новый массив, содержащий только элементы, которые встречаются более одного раза. Результат должен быть отсортирован по возрастанию.",
                    Difficulty = Difficulty.Easy,
                    Category = "Arrays",
                    Tags = """["arrays","algorithms","allied-testing"]""",
                    CompanyName = "Allied Testing",
                    Position = "QA Engineer (Manual)",
                    Examples = """[{"input":"findDuplicates([1, 2, 3, 1, 2])","output":"[1, 2]","explanation":"Числа 1 и 2 повторяются"},{"input":"findDuplicates([1, 2, 3])","output":"[]","explanation":"Нет дубликатов"}]""",
                    Constraints = """["0 <= arr.length <= 1000","-10^6 <= arr[i] <= 10^6"]""",
                    SolvedCount = 142,
                    Language = "JavaScript",
                    FunctionName = "findDuplicates",
                    DefaultCode = "function findDuplicates(arr) {\n  // Напишите ваше решение здесь\n  \n}",
                    TestCases = """[{"args":[[1,2,3,1,2]],"expected":[1,2],"label":"findDuplicates([1,2,3,1,2])"},{"args":[[1,2,3]],"expected":[],"label":"findDuplicates([1,2,3])"},{"args":[[]],"expected":[],"label":"findDuplicates([])"},{"args":[[5,5,5,5]],"expected":[5],"label":"findDuplicates([5,5,5,5])"}]"""
                },
                new TaskEntity
                {
                    Title = "Слияние двух отсортированных массивов",
                    Description = "Напишите функцию mergeSortedArrays, которая принимает два отсортированных массива чисел и объединяет их в один отсортированный массив.",
                    Difficulty = Difficulty.Easy,
                    Category = "Arrays",
                    Tags = """["arrays","algorithms","allied-testing"]""",
                    CompanyName = "Allied Testing",
                    Position = "Junior C# Developer",
                    Examples = """[{"input":"mergeSortedArrays([1, 3, 5], [2, 4, 6])","output":"[1, 2, 3, 4, 5, 6]"}]""",
                    Constraints = """["Массивы отсортированы по возрастанию"]""",
                    SolvedCount = 185,
                    Language = "JavaScript",
                    FunctionName = "mergeSortedArrays",
                    DefaultCode = "function mergeSortedArrays(arr1, arr2) {\n  // Напишите ваше решение здесь\n  \n}",
                    TestCases = """[{"args":[[1,3,5],[2,4,6]],"expected":[1,2,3,4,5,6],"label":"mergeSortedArrays([1,3,5], [2,4,6])"},{"args":[[],[1,2]],"expected":[1,2],"label":"mergeSortedArrays([], [1,2])"},{"args":[[10],[]],"expected":[10],"label":"mergeSortedArrays([10], [])"}]"""
                },
                new TaskEntity
                {
                    Title = "Разработка API для библиотеки",
                    Description = "Напишите функцию filterBooks, которая отфильтрует массив книг по заданному жанру.",
                    Difficulty = Difficulty.Medium,
                    Category = "Filtering",
                    Tags = """["filtering","objects","endava"]""",
                    CompanyName = "Endava",
                    Position = ".NET Developer",
                    Examples = """[{"input":"filterBooks([{\"title\":\"Book 1\",\"genre\":\"Fiction\"},{\"title\":\"Book 2\",\"genre\":\"Sci-Fi\"}], \"Fiction\")","output":"[{\"title\":\"Book 1\",\"genre\":\"Fiction\"}]"}]""",
                    Constraints = "[]",
                    SolvedCount = 98,
                    Language = "JavaScript",
                    FunctionName = "filterBooks",
                    DefaultCode = "function filterBooks(books, genre) {\n  // Напишите ваше решение здесь\n  \n}",
                    TestCases = """[{"args":[[{"title":"Book 1","genre":"Fiction"},{"title":"Book 2","genre":"Sci-Fi"}],"Fiction"],"expected":[{"title":"Book 1","genre":"Fiction"}],"label":"filterBooks"}]"""
                },
                new TaskEntity
                {
                    Title = "Реализация списка задач с фильтрацией",
                    Description = "Напишите функцию filterTodos, которая принимает массив задач и статус ('active', 'completed') и возвращает отфильтрованные задачи.",
                    Difficulty = Difficulty.Easy,
                    Category = "Filtering",
                    Tags = """["filtering","logic","endava"]""",
                    CompanyName = "Endava",
                    Position = "React Developer",
                    Examples = """[{"input":"filterTodos([{\"text\":\"Task 1\",\"completed\":true},{\"text\":\"Task 2\",\"completed\":false}], \"active\")","output":"[{\"text\":\"Task 2\",\"completed\":false}]"}]""",
                    Constraints = "[]",
                    SolvedCount = 112,
                    Language = "JavaScript",
                    FunctionName = "filterTodos",
                    DefaultCode = "function filterTodos(todos, status) {\n  // Напишите ваше решение здесь\n  \n}",
                    TestCases = """[{"args":[[{"text":"Task 1","completed":true},{"text":"Task 2","completed":false}],"active"],"expected":[{"text":"Task 2","completed":false}],"label":"filterTodos active"}]"""
                },
                new TaskEntity
                {
                    Title = "Форматирование валюты",
                    Description = "Напишите функцию formatCurrency, которая принимает числовое значение и код валюты ('MDL', 'USD') и возвращает отформатированную строку с точностью до 2 знаков после запятой, разделяя тысячи пробелом.",
                    Difficulty = Difficulty.Easy,
                    Category = "Strings",
                    Tags = """["strings","formatting","deeplace"]""",
                    CompanyName = "Deeplace",
                    Position = "Frontend Angular Developer",
                    Examples = """[{"input":"formatCurrency(1250.5, 'MDL')","output":"'1 250.50 MDL'"}]""",
                    Constraints = "[]",
                    SolvedCount = 76,
                    Language = "JavaScript",
                    FunctionName = "formatCurrency",
                    DefaultCode = "function formatCurrency(amount, currency) {\n  // Напишите ваше решение здесь\n  \n}",
                    TestCases = """[{"args":[1250.5,"MDL"],"expected":"1 250.50 MDL","label":"formatCurrency(1250.5, 'MDL')"},{"args":[100,"USD"],"expected":"100.00 USD","label":"formatCurrency(100, 'USD')"}]"""
                },
                new TaskEntity
                {
                    Title = "Подсчет уникальных сообщений",
                    Description = "Реализуйте функцию countUniqueUsers, которая принимает массив сообщений из чата и возвращает количество уникальных пользователей.",
                    Difficulty = Difficulty.Easy,
                    Category = "Analytics",
                    Tags = """["analytics","objects","dex-technology"]""",
                    CompanyName = "Dex Technology",
                    Position = "Node.js Developer",
                    Examples = """[{"input":"countUniqueUsers([{\"user\":\"Alice\"}, {\"user\":\"Bob\"}, {\"user\":\"Alice\"}])","output":"2"}]""",
                    Constraints = "[]",
                    SolvedCount = 89,
                    Language = "JavaScript",
                    FunctionName = "countUniqueUsers",
                    DefaultCode = "function countUniqueUsers(messages) {\n  // Напишите ваше решение здесь\n  \n}",
                    TestCases = """[{"args":[[{"user":"Alice"},{"user":"Bob"},{"user":"Alice"}]],"expected":2,"label":"countUniqueUsers"}]"""
                }
            };

            db.Tasks.AddRange(tasks);
            db.SaveChanges();
        }
    }
}
