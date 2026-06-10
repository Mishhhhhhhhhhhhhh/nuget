# СтройМатериалы — WinForms + SQL Server
## Пошаговая инструкция по созданию приложения

---

## СТРУКТУРА ПАПОК

```
StroiMaterialy/
├── Classes/
│   ├── DbConnection.cs      ← строка подключения (меняй только здесь!)
│   ├── CurrentUser.cs       ← данные текущего пользователя
│   └── AppStyle.cs          ← цвета и шрифт
├── Forms/
│   ├── FormLogin            ← окно входа
│   ├── FormProducts         ← товары (гость / клиент)
│   ├── FormProductsManager  ← товары (менеджер / admin)
│   ├── FormProductEdit      ← добавить / редактировать товар
│   ├── FormOrders           ← список заказов
│   └── FormOrderEdit        ← добавить / редактировать заказ
├── Resources/
│   ├── icon.ico             ← иконка приложения
│   ├── icon.png             ← логотип в шапке
│   ├── picture.png          ← заглушка для товара без фото
│   └── images/              ← фото товаров (jpg/png)
├── Program.cs
└── database_script.sql
```

---

## ШАГ 1 — Создать БД в SSMS

1. Открой **SQL Server Management Studio**
2. **File → New Query** (или Ctrl+N)
3. Скопируй содержимое `database_script.sql` и нажми **F5**
4. База данных `StroiMaterialy` и все таблицы созданы

> Если ошибка подключения — проверь, запущен ли SQL Server:
> Пуск → Services → SQL Server (SQLEXPRESS) → Start

---

## ШАГ 2 — Импорт данных из Excel в SSMS

**Порядок строгий: сначала справочники, потом зависимые таблицы.**

### 2.1 Пункты выдачи
1. ПКМ на `StroiMaterialy` → **Tasks → Import Data**
2. Source: **Microsoft Excel** → выбрать `Пункты_выдачи_import.xlsx`
3. Destination: **SQL Server Native Client** → база `StroiMaterialy`
4. Целевая таблица: `PickupPoints`
5. Column Mappings: колонку с адресом → `Address`

### 2.2 Пользователи (user_import.xlsx)
1. То же самое, файл `user_import.xlsx`
2. Целевая таблица: создай промежуточную или вставь вручную через скрипт:

```sql
-- Пример вставки одного пользователя
INSERT INTO Users (FullName, Login, Password, RoleId)
VALUES (N'Ворсин Петр Евгеньевич', '94d5ous@gmail.com', 'uzWC67',
        (SELECT RoleId FROM Roles WHERE RoleName = N'Администратор'));
```

### 2.3 Товары (Tovar.xlsx)
1. Импортируй в **промежуточную таблицу** `ProductsImport` (создаётся автоматически при импорте)
2. Затем выполни скрипт перекладки:

```sql
INSERT INTO Products (Article, ProductName, Unit, Price, CategoryId,
                      ManufacturerId, SupplierId, Discount, StockQuantity,
                      Description, PhotoPath)
SELECT
    i.[Артикул],
    i.[Наименование товара],
    i.[Единица измерения],
    CAST(i.[Цена] AS DECIMAL(10,2)),
    c.CategoryId,
    m.ManufacturerId,
    s.SupplierId,
    CAST(i.[Действующая скидка] AS INT),
    CAST(i.[Кол-во на складе] AS INT),
    i.[Описание товара],
    i.[Фото]
FROM ProductsImport i
JOIN Categories    c ON c.CategoryName     = i.[Категория товара]
JOIN Manufacturers m ON m.ManufacturerName = i.[Производитель]
JOIN Suppliers     s ON s.SupplierName     = i.[Поставщик];
```

### 2.4 После импорта — исправь типы если нужно
```sql
ALTER TABLE Products ALTER COLUMN Price         DECIMAL(10,2) NOT NULL;
ALTER TABLE Products ALTER COLUMN StockQuantity INT           NOT NULL;
ALTER TABLE Products ALTER COLUMN Discount      INT           NOT NULL;
```

---

## ШАГ 3 — Создать проект WinForms в Visual Studio

1. **Visual Studio → Create new project**
2. Выбрать **Windows Forms App (.NET Framework)** — C#
3. Имя проекта: `StroiMaterialy`
4. Target framework: **.NET Framework 4.7.2** (или выше)

---

## ШАГ 4 — Добавить NuGet-пакет

В Package Manager Console:
```
Install-Package System.Data.SqlClient
```
Или через **Project → Manage NuGet Packages → Browse → System.Data.SqlClient**

---

## ШАГ 5 — Перенести файлы из архива в проект

1. Скопируй папки `Classes/` и `Forms/` в папку проекта
2. В Solution Explorer: **Show All Files** → выдели скопированные файлы → **Include in Project**
3. Скопируй `Resources/` рядом с `.exe` (в папку `bin/Debug/Resources/`)
4. **Важно:** иконки и фото должны лежать в `bin/Debug/Resources/images/`

---

## ШАГ 6 — Настроить строку подключения

Открой `Classes/DbConnection.cs`, найди строку:

```csharp
private static readonly string _connectionString =
    "Server=.\\SQLEXPRESS;Database=StroiMaterialy;Trusted_Connection=True;";
```

**Замени** `.\\SQLEXPRESS` на имя своего сервера из SSMS.
Имя видно в верхней строке SSMS при подключении, например: `DESKTOP-ABC\SQLEXPRESS`

Если SQL Server без именованного экземпляра — используй просто `.`

---

## ШАГ 7 — Установить иконку приложения

1. В Solution Explorer → ПКМ на проект → **Properties**
2. Вкладка **Application** → Icon → выбрать `Resources/icon.ico`

---

## ШАГ 8 — Запустить и проверить

Нажми **F5**. При старте откроется `FormLogin`.

**Тестовые учётные данные** (из user_import.xlsx):

| Роль | Логин | Пароль |
|------|-------|--------|
| Администратор | 94d5ous@gmail.com | uzWC67 |
| Менеджер | (из файла) | (из файла) |
| Клиент | (из файла) | (из файла) |

---

## КАК РАБОТАЕТ АРХИТЕКТУРА

### Строка подключения — один раз
```csharp
// DbConnection.cs — меняешь только здесь
DbConnection.GetConnection()  // используешь везде
```

### Права по роли
```csharp
// CurrentUser.cs — заполняется при входе, проверяется в формах
CurrentUser.IsAdmin      // true если Администратор
CurrentUser.IsManager    // true если Менеджер
CurrentUser.CanEditProducts  // true только для Admin
```

### Стиль — один раз
```csharp
// AppStyle.cs — меняй цвета только здесь
AppStyle.SecondaryBackground  // #DAA520
AppStyle.AccentColor          // #B8860B
AppStyle.DiscountHighlight    // #F4A460
```

---

## ТИПИЧНЫЕ ОШИБКИ И РЕШЕНИЯ

| Ошибка | Причина | Решение |
|--------|---------|---------|
| Cannot open database | Неверное имя сервера | Проверь строку в DbConnection.cs |
| FK constraint violation | Нет записи в родительской таблице | Сначала заполни Roles, Categories и т.д. |
| String truncation | Поле слишком короткое | В БД используй NVARCHAR(MAX) для описаний |
| NULL reference | Передаёшь null вместо DBNull.Value | `(object)переменная ?? DBNull.Value` |
| Дата не вставляется | Передаёшь string вместо DateTime | Используй DateTimePicker, передавай `.Value` |

---

## ПОДСВЕТКА СТРОК (по заданию)

| Условие | Цвет |
|---------|------|
| Нет на складе (кол-во = 0) | Голубой (#87CEEB) |
| Скидка > 12% | Персиковый (#F4A460) |
| Обычный товар | Белый (#FFFFFF) |

Реализовано в методе `ColorizeRows()` в каждой форме списка товаров.

---

## МОДУЛИ — ЧТО КТО ВИДИТ

| Форма | Гость | Клиент | Менеджер | Администратор |
|-------|-------|--------|----------|----------------|
| Список товаров | ✅ (просмотр) | ✅ (просмотр) | ✅ + поиск/фильтр | ✅ + CRUD |
| Кнопки редактирования | ❌ | ❌ | ❌ | ✅ |
| Заказы | ❌ | ❌ | ✅ (просмотр) | ✅ + CRUD |
