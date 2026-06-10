-- ============================================================
--  СтройМатериалы — скрипт создания базы данных
--  Выполни в SQL Server Management Studio (SSMS)
--  Меню: File → New Query → вставь скрипт → F5
-- ============================================================

CREATE DATABASE StroiMaterialy;
GO
USE StroiMaterialy;
GO

-- ── 1. Роли ──────────────────────────────────────────────────
CREATE TABLE Roles (
    RoleId   INT           PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50)  NOT NULL UNIQUE
);

-- ── 2. Пользователи ──────────────────────────────────────────
CREATE TABLE Users (
    UserId   INT           PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Login    NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    RoleId   INT           NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

-- ── 3. Категории ─────────────────────────────────────────────
CREATE TABLE Categories (
    CategoryId   INT           PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

-- ── 4. Производители ─────────────────────────────────────────
CREATE TABLE Manufacturers (
    ManufacturerId   INT           PRIMARY KEY IDENTITY(1,1),
    ManufacturerName NVARCHAR(100) NOT NULL UNIQUE
);

-- ── 5. Поставщики ────────────────────────────────────────────
CREATE TABLE Suppliers (
    SupplierId   INT           PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(100) NOT NULL UNIQUE
);

-- ── 6. Товары ────────────────────────────────────────────────
CREATE TABLE Products (
    ProductId      INT            PRIMARY KEY IDENTITY(1,1),
    Article        NVARCHAR(20)   NOT NULL UNIQUE,
    ProductName    NVARCHAR(200)  NOT NULL,
    Unit           NVARCHAR(20)   NOT NULL,
    Price          DECIMAL(10,2)  NOT NULL CHECK (Price >= 0),
    SupplierId     INT            NOT NULL,
    ManufacturerId INT            NOT NULL,
    CategoryId     INT            NOT NULL,
    Discount       INT            NOT NULL DEFAULT 0 CHECK (Discount >= 0 AND Discount <= 100),
    StockQuantity  INT            NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    Description    NVARCHAR(MAX)  NULL,
    PhotoPath      NVARCHAR(300)  NULL,
    CONSTRAINT FK_Products_Suppliers     FOREIGN KEY (SupplierId)     REFERENCES Suppliers(SupplierId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId),
    CONSTRAINT FK_Products_Categories    FOREIGN KEY (CategoryId)     REFERENCES Categories(CategoryId)
);

-- ── 7. Пункты выдачи ─────────────────────────────────────────
CREATE TABLE PickupPoints (
    PickupPointId INT           PRIMARY KEY IDENTITY(1,1),
    Address       NVARCHAR(200) NOT NULL
);

-- ── 8. Заказы ────────────────────────────────────────────────
CREATE TABLE Orders (
    OrderId       INT           PRIMARY KEY IDENTITY(1,1),
    OrderDate     DATE          NOT NULL,
    DeliveryDate  DATE          NULL,
    PickupPointId INT           NOT NULL,
    UserId        INT           NOT NULL,
    PickupCode    INT           NULL,
    OrderStatus   NVARCHAR(50)  NOT NULL DEFAULT N'Новый',
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(PickupPointId),
    CONSTRAINT FK_Orders_Users        FOREIGN KEY (UserId)        REFERENCES Users(UserId)
);

-- ── 9. Состав заказа ─────────────────────────────────────────
CREATE TABLE OrderItems (
    OrderItemId INT  PRIMARY KEY IDENTITY(1,1),
    OrderId     INT  NOT NULL,
    ProductId   INT  NOT NULL,
    Quantity    INT  NOT NULL CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Orders   FOREIGN KEY (OrderId)   REFERENCES Orders(OrderId),
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

-- ============================================================
--  ЗАПОЛНЕНИЕ СПРАВОЧНИКОВ
--  (данные из твоих Excel-файлов)
-- ============================================================

INSERT INTO Roles (RoleName) VALUES
    (N'Администратор'),
    (N'Менеджер'),
    (N'Авторизированный клиент');

INSERT INTO Categories (CategoryName) VALUES
    (N'Общестроительные материалы'),
    (N'Стеновые и фасадные материалы'),
    (N'Сухие строительные смеси и гидроизоляция'),
    (N'Ручной инструмент'),
    (N'Защита лица, глаз, головы');

INSERT INTO Manufacturers (ManufacturerName) VALUES
    (N'М500'),(N'Изостронг'),(N'Knauf'),(N'MixMaster'),(N'ЛСР'),
    (N'ВОЛМА'),(N'Vinylon'),(N'Павловский завод'),(N'Weber'),(N'Hesler'),
    (N'Armero'),(N'Wenzo Roma'),(N'KILIMGRIN'),(N'Исток'),(N'RUIZ'),
    (N'Husqvarna'),(N'Delta');

INSERT INTO Suppliers (SupplierName) VALUES
    (N'М500'),(N'Изостронг'),(N'Knauf'),(N'MixMaster'),(N'ЛСР'),
    (N'ВОЛМА'),(N'Vinylon'),(N'Павловский завод'),(N'Weber'),(N'Hesler'),
    (N'Armero'),(N'Wenzo Roma'),(N'KILIMGRIN'),(N'Исток'),(N'RUIZ'),
    (N'Husqvarna'),(N'Delta');

-- ============================================================
--  ПОРЯДОК ИМПОРТА ИЗ EXCEL ЧЕРЕЗ SSMS
--  (вместо ручных INSERT ниже)
-- ============================================================
--
--  1. ПКМ на базу данных → Tasks → Import Data
--  2. Data Source: Microsoft Excel → указать файл (Tovar.xlsx и т.д.)
--  3. Destination: SQL Server Native Client → выбрать StroiMaterialy
--  4. Выбрать лист → выбрать целевую таблицу
--  5. В Column Mappings проверить, что типы совпадают
--  После импорта исправить типы если нужно:
--     ALTER TABLE Products ALTER COLUMN Price DECIMAL(10,2) NOT NULL;
--     ALTER TABLE Products ALTER COLUMN StockQuantity INT NOT NULL;
--     ALTER TABLE Products ALTER COLUMN Discount INT NOT NULL;
--
-- ============================================================

-- Порядок импорта Excel-файлов:
--   1. Пункты_выдачи_import.xlsx  → таблица PickupPoints (колонка Address)
--   2. user_import.xlsx           → таблица Users (RoleId подбирать по имени роли)
--   3. Tovar.xlsx                 → таблица Products (SupplierId/ManufacturerId/CategoryId — по имени)
--   4. Заказ_import.xlsx          → таблица Orders + OrderItems
