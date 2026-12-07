# УП.02.01 — информационные системы торговых предприятий

Учебная практика **УП.02.01** по специальности «Информационные системы и программирование».
Репозиторий содержит три учебные информационные системы, разработанные по единой схеме:
база данных Microsoft SQL Server, WPF-приложение на .NET 10 с доступом к данным через
Entity Framework Core и комплект проектной документации.

| Предметная область | Приложение | База данных | Ветка |
|---|---|---|---|
| Продажа велосипедов | `BicycleShop` | `BicycleShopDB` | `app-bicycles` |
| Продажа игрушек | `ToyShop` | `ToyShopDB` | `app-toys` |
| Продажа строительных материалов | `BuildingMaterialsShop` | `BuildingMaterialsShopDB` | `app-building` |

Во всех трёх системах реализованы: авторизация с разграничением прав, каталог товаров
с подсветкой строк, поиск, сортировка и фильтрация, оформление и редактирование заказов,
а также резервное копирование и восстановление базы данных.

Репозиторий: <https://github.com/skomorokh0v/UP02_2026>

```bash
git clone https://github.com/skomorokh0v/UP02_2026.git
```

## Технологический стек

| Компонент | Назначение |
|---|---|
| Microsoft SQL Server 2022/2025 | Хранение данных, ограничения целостности, резервное копирование |
| .NET 10 / WPF (C#) | Клиентские приложения с графическим интерфейсом |
| Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`) | Объектно-реляционное отображение, LINQ-запросы, транзакции |
| XAML, ResourceDictionary | Словарь стилей и шаблоны элементов управления |
| Git | Контроль версий и ветвление по приложениям |

Слой доступа к данным каждого приложения построен на EF Core: контекст `Data/ShopDbContext.cs`
описывает таблицы и связи, а репозитории `ProductRepository`, `OrderRepository`,
`UserRepository` и `LookupRepository` выполняют LINQ-запросы и сохраняют изменения
через `DbContext`. Контекст настроен под существующую схему (подход Database First),
поэтому скрипты `db/*/schema.sql` остаются источником структуры базы данных.
Сохранение заказа с позициями выполняется в одной транзакции.

## Структура репозитория

```
УП02_2026/
├── README.md
├── УП02_2026.sln              # решение со всеми тремя приложениями
├── db/                        # скрипты создания и заполнения баз данных
│   ├── bicycles/
│   │   ├── schema.sql         # DDL: таблицы, ключи, ограничения, индексы
│   │   └── import.sql         # тестовые данные (3НФ)
│   ├── toys/
│   └── building/
├── src/                       # решения WPF (.NET 10)
│   ├── BicycleShop/
│   ├── ToyShop/
│   └── BuildingMaterialsShop/
├── images/                    # логотипы и изображения предметных областей
└── docs/                      # проектная документация
    ├── er/                    # ER-диаграммы (PDF, PNG)
    ├── flowcharts/            # блок-схемы по ГОСТ 19.701-90 (PDF, PNG)
    ├── usecase/               # диаграммы прецедентов (DRAWIO, PDF, PNG)
    ├── tests/                 # тестовые сценарии (DOCX, PDF)
    ├── backup/                # резервные копии и отчёты о восстановлении
    └── screenshots/           # скриншоты работы приложений
```

## Требования

- Windows 10/11;
- .NET SDK 10.0 (WPF);
- Microsoft SQL Server 2022/2025 (Express или выше), экземпляр `localhost`;
- SQL Server Management Studio или `sqlcmd` — для развёртывания базы.

## Развёртывание базы данных

Скрипты выполняются по порядку: сначала `schema.sql` (создание структуры), затем
`import.sql` (заполнение справочников и тестовыми данными).

```powershell
sqlcmd -S localhost -E -C -i db/bicycles/schema.sql
sqlcmd -S localhost -E -C -i db/bicycles/import.sql
```

Аналогично для `db/toys` и `db/building`. Строка подключения задаётся в файле
`src/<Приложение>/Branding.cs`:

```csharp
public const string ConnectionString =
    "Data Source=localhost;Initial Catalog=BicycleShopDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
```

## Запуск приложений

```powershell
dotnet run --project src/BicycleShop
dotnet run --project src/ToyShop
dotnet run --project src/BuildingMaterialsShop
```

Или открыть `УП02_2026.sln` в Visual Studio и запустить нужный проект.

## Тестовые учётные записи

| Роль | BicycleShopDB | ToyShopDB | BuildingMaterialsShopDB |
|---|---|---|---|
| Администратор | `94d5ous@gmail.com` / `uzWC67` | `94d5ous@gmail.com` / `uzWC67` | `94d5ous@gmail.com` / `uzWC67` |
| Менеджер | `ptec8ym@yahoo.com` / `LdNyos` | `1diph5e@tutanota.com` / `8ntwUp` | `1diph5e@tutanota.com` / `8ntwUp` |
| Авторизированный клиент | `yzls62@outlook.com` / `JlFRCZ` | `5d4zbu@tutanota.com` / `rwVDh9` | `5d4zbu@tutanota.com` / `rwVDh9` |

Гостевой режим доступен без авторизации по кнопке «Продолжить как гость».

## Права доступа

| Возможность | Гость | Клиент | Менеджер | Администратор |
|---|:---:|:---:|:---:|:---:|
| Просмотр каталога | ✔ | ✔ | ✔ | ✔ |
| Поиск, сортировка, фильтрация | — | — | ✔ | ✔ |
| Просмотр заказов | — | — | ✔ | ✔ |
| Добавление и редактирование товаров | — | — | — | ✔ |
| Добавление и редактирование заказов | — | — | — | ✔ |

## Документация

- Отчёт по практике: `Отчет по УП.02.2026 Скоморохов.pdf` (+ `.docx`)
- ER-диаграммы: `docs/er/ER_<domain>.pdf`
- Блок-схемы алгоритмов (ГОСТ 19.701-90): `docs/flowcharts/Flowchart_<domain>.pdf`
- Диаграммы прецедентов: `docs/usecase/<domain>/1 ДиаграммаПрецедентов Скоморохов.pdf` (+ исходник `.drawio`)
- Тестовые сценарии: `docs/tests/<domain>/1 ТестовыеСценарии Скоморохов.pdf` (+ `.docx`)
- Резервное копирование: `docs/backup/<domain>/user 1.bak` и `1 РКБД Скоморохов.pdf`
- Скриншоты интерфейса: `docs/screenshots/<domain>/`

## Ветки

- `main` — полный комплект: все приложения, базы данных и документация;
- `app-bicycles` — приложение `BicycleShop`;
- `app-toys` — приложение `ToyShop`;
- `app-building` — приложение `BuildingMaterialsShop`.

## Примечание

Репозиторий опубликован: <https://github.com/skomorokh0v/UP02_2026>.
Доступ к нему предоставлен руководителю практики (`TGAksenova`) через Collaborators.

## Автор

Студент группы 4ИСИП-423: ______________________ / Скоморохов Усман Сулумбекович /
Руководитель практики: Аксёнова Т. Г.
