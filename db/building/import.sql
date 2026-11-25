/* =====================================================================
   ООО «СтройМастер» — Продажа строительных материалов
   Скрипт создания базы данных (SQL Server 2022/2025)
   Нормализация: 3НФ, ссылочная целостность обеспечена внешними ключами
   ===================================================================== */
USE master;
GO
IF DB_ID(N'BuildingMaterialsShopDB') IS NOT NULL
BEGIN
    ALTER DATABASE [BuildingMaterialsShopDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [BuildingMaterialsShopDB];
END
GO
CREATE DATABASE [BuildingMaterialsShopDB];
GO
USE [BuildingMaterialsShopDB];
GO

/* ---------- Справочники ---------- */
CREATE TABLE Roles (
    RoleID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);

CREATE TABLE Users (
    UserID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    RoleID   INT NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Login    NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles (RoleID)
);

CREATE TABLE Units (
    UnitID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    Name   NVARCHAR(20) NOT NULL CONSTRAINT UQ_Units_Name UNIQUE
);

CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    Name       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);

CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
    Name       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE
);

CREATE TABLE Manufacturers (
    ManufacturerID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY,
    Name           NVARCHAR(150) NOT NULL CONSTRAINT UQ_Manufacturers_Name UNIQUE
);

/* ---------- Товары ---------- */
CREATE TABLE Products (
    ProductID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Article      NVARCHAR(20) NOT NULL CONSTRAINT UQ_Products_Article UNIQUE,
    Name         NVARCHAR(300) NOT NULL,
    UnitID       INT NOT NULL,
    Price        DECIMAL(10,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    SupplierID   INT NOT NULL,
    ManufacturerID INT NOT NULL,
    CategoryID   INT NOT NULL,
    Discount     DECIMAL(5,2) NOT NULL CONSTRAINT DF_Products_Discount DEFAULT (0) CONSTRAINT CK_Products_Discount CHECK (Discount BETWEEN 0 AND 100),
    Stock        INT NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0) CONSTRAINT CK_Products_Stock CHECK (Stock >= 0),
    Description  NVARCHAR(MAX) NULL,
    PhotoPath    NVARCHAR(260) NULL,
    CONSTRAINT FK_Products_Units FOREIGN KEY (UnitID) REFERENCES Units (UnitID),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierID) REFERENCES Suppliers (SupplierID),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerID) REFERENCES Manufacturers (ManufacturerID),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES Categories (CategoryID)
);
CREATE INDEX IX_Products_Name ON Products (Name);
CREATE INDEX IX_Products_Category ON Products (CategoryID);

/* ---------- Заказы ---------- */
CREATE TABLE PickupPoints (
    PickupPointID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PickupPoints PRIMARY KEY,
    PostalCode    NVARCHAR(10) NULL,
    Address       NVARCHAR(200) NOT NULL
);

CREATE TABLE OrderStatuses (
    StatusID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatuses PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL CONSTRAINT UQ_OrderStatuses_Name UNIQUE
);

CREATE TABLE Orders (
    OrderID       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderNumber   INT NOT NULL CONSTRAINT UQ_Orders_Number UNIQUE,
    OrderDate     DATE NOT NULL,
    DeliveryDate  DATE NOT NULL,
    PickupPointID INT NOT NULL,
    UserID        INT NOT NULL,
    ReceiveCode   NVARCHAR(10) NOT NULL,
    StatusID      INT NOT NULL,
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointID) REFERENCES PickupPoints (PickupPointID),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users (UserID),
    CONSTRAINT FK_Orders_Statuses FOREIGN KEY (StatusID) REFERENCES OrderStatuses (StatusID),
    CONSTRAINT CK_Orders_Dates CHECK (DeliveryDate >= OrderDate)
);

CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderID     INT NOT NULL,
    ProductID   INT NOT NULL,
    Quantity    INT NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID) REFERENCES Orders (OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductID) REFERENCES Products (ProductID),
    CONSTRAINT UQ_OrderItems UNIQUE (OrderID, ProductID)
);

/* ---------- Заполнение справочников ---------- */
INSERT INTO Roles (RoleName) VALUES (N'Администратор'), (N'Менеджер'), (N'Авторизированный клиент');

INSERT INTO OrderStatuses (StatusName) VALUES (N'Новый'), (N'Завершен'), (N'Отменен');

INSERT INTO Units (Name) VALUES (N'шт.');

INSERT INTO Categories (Name) VALUES (N'Защита лица, глаз, головы'), (N'Общестроительные материалы'), (N'Ручной инструмент'), (N'Стеновые и фасадные материалы'), (N'Сухие строительные смеси и гидроизоляция');

INSERT INTO Suppliers (Name) VALUES (N'Armero'), (N'Delta'), (N'Hesler'), (N'Husqvarna'), (N'KILIMGRIN'), (N'Knauf'), (N'MixMaster'), (N'RUIZ'), (N'Vinylon'), (N'Weber'), (N'Wenzo Roma'), (N'ВОЛМА'), (N'Изостронг'), (N'Исток'), (N'ЛСР'), (N'М500'), (N'Павловский завод');

INSERT INTO Manufacturers (Name) VALUES (N'Armero'), (N'Delta'), (N'Hesler'), (N'Husqvarna'), (N'KILIMGRIN'), (N'Knauf'), (N'MixMaster'), (N'RUIZ'), (N'Vinylon'), (N'Weber'), (N'Wenzo Roma'), (N'ВОЛМА'), (N'Изостронг'), (N'Исток'), (N'ЛСР'), (N'М500'), (N'Павловский завод');

/* ---------- Пользователи ---------- */
INSERT INTO Users (RoleID, FullName, Login, Password) VALUES
((SELECT RoleID FROM Roles WHERE RoleName = N'Администратор'), N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Администратор'), N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Администратор'), N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Менеджер'), N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Менеджер'), N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Менеджер'), N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Никифорова Весения Николаевна', N'1qz4kw@mail.com', N'gynQMT'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');

/* ---------- Товары ---------- */
INSERT INTO Products (Article, Name, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, Stock, Description, PhotoPath) VALUES
(N'PMEZMH', N'Цемент', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 440.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'М500'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'М500'), (SELECT CategoryID FROM Categories WHERE Name = N'Общестроительные материалы'), 8.00, 34, N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', N'images/products/PMEZMH.jpg'),
(N'BPV4MM', N'Пленка техническая', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 8.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Изостронг'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Изостронг'), (SELECT CategoryID FROM Categories WHERE Name = N'Общестроительные материалы'), 8.00, 2, N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', N'images/products/BPV4MM.jpg'),
(N'JVL42J', N'Пленка техническая', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 13.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Изостронг'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Изостронг'), (SELECT CategoryID FROM Categories WHERE Name = N'Общестроительные материалы'), 4.00, 34, N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', N'images/products/JVL42J.jpg'),
(N'F895RB', N'Песок строительный', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 102.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Knauf'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Knauf'), (SELECT CategoryID FROM Categories WHERE Name = N'Общестроительные материалы'), 6.00, 7, N'Песок строительный 50 кг', N'images/products/F895RB.jpg'),
(N'3XBOTN', N'Керамзит фракция', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 110.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'MixMaster'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'MixMaster'), (SELECT CategoryID FROM Categories WHERE Name = N'Общестроительные материалы'), 5.00, 21, N'Керамзит фракция 10-20 мм 0,05 куб.м', N'images/products/3XBOTN.jpg'),
(N'3L7RCZ', N'Газобетон', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 7400.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ЛСР'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'ЛСР'), (SELECT CategoryID FROM Categories WHERE Name = N'Стеновые и фасадные материалы'), 2.00, 20, N'Газобетон ЛСР 100х250х625 мм D400', N'images/products/3L7RCZ.jpg'),
(N'S72AM3', N'Пазогребневая плита', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 500.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ВОЛМА'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'ВОЛМА'), (SELECT CategoryID FROM Categories WHERE Name = N'Стеновые и фасадные материалы'), 5.00, 35, N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', N'images/products/S72AM3.jpg'),
(N'2G3280', N'Угол наружный', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 795.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Vinylon'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Vinylon'), (SELECT CategoryID FROM Categories WHERE Name = N'Стеновые и фасадные материалы'), 9.00, 20, N'Угол наружный Vinylon 3050 мм серо-голубой', N'images/products/2G3280.jpg'),
(N'MIO8YV', N'Кирпич', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 30.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ВОЛМА'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'ВОЛМА'), (SELECT CategoryID FROM Categories WHERE Name = N'Стеновые и фасадные материалы'), 9.00, 31, N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', N'images/products/MIO8YV.jpg'),
(N'UER2QD', N'Скоба для пазогребневой плиты', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 25.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Knauf'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Knauf'), (SELECT CategoryID FROM Categories WHERE Name = N'Стеновые и фасадные материалы'), 8.00, 27, N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', N'images/products/UER2QD.jpg'),
(N'ZR70B4', N'Кирпич', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 16.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Павловский завод'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Павловский завод'), (SELECT CategoryID FROM Categories WHERE Name = N'Стеновые и фасадные материалы'), 3.00, 0, N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF', NULL),
(N'LPDDM4', N'Штукатурка гипсовая', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 500.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Knauf'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Knauf'), (SELECT CategoryID FROM Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 6.00, 38, N'Штукатурка гипсовая Knauf Ротбанд 30 кг', NULL),
(N'LQ48MW', N'Штукатурка гипсовая', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 462.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Weber'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Weber'), (SELECT CategoryID FROM Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 6.00, 33, N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг', NULL),
(N'O43COU', N'Шпаклевка', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 750.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ВОЛМА'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'ВОЛМА'), (SELECT CategoryID FROM Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 1.00, 16, N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг', NULL),
(N'M26EXW', N'Клей для плитки, керамогранита и камня', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 340.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Knauf'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Knauf'), (SELECT CategoryID FROM Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 8.00, 0, N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг', NULL),
(N'K0YACK', N'Смесь цементно-песчаная', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 160.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'MixMaster'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'MixMaster'), (SELECT CategoryID FROM Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 8.00, 19, N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг', NULL),
(N'ASPXSG', N'Ровнитель', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 711.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Weber'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Weber'), (SELECT CategoryID FROM Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 10.00, 20, N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг', NULL),
(N'ZKQ5FF', N'Лезвие для ножа', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 65.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Hesler'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Hesler'), (SELECT CategoryID FROM Categories WHERE Name = N'Ручной инструмент'), 6.00, 6, N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)', NULL),
(N'4WZEOT', N'Лезвие для ножа', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 110.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Armero'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Armero'), (SELECT CategoryID FROM Categories WHERE Name = N'Ручной инструмент'), 6.00, 17, N'Лезвие для ножа Armero 18 мм прямое (10 шт.)', NULL),
(N'4JR1HN', N'Шпатель', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 26.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Hesler'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Hesler'), (SELECT CategoryID FROM Categories WHERE Name = N'Ручной инструмент'), 6.00, 7, N'Шпатель малярный 100 мм с пластиковой ручкой', NULL),
(N'Z3XFSP', N'Нож строительный', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 63.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Hesler'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Hesler'), (SELECT CategoryID FROM Categories WHERE Name = N'Ручной инструмент'), 8.00, 5, N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус', NULL),
(N'I6MH89', N'Валик', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 326.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Wenzo Roma'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Wenzo Roma'), (SELECT CategoryID FROM Categories WHERE Name = N'Ручной инструмент'), 12.00, 3, N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', NULL),
(N'83M5ME', N'Кисть', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 122.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Armero'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Armero'), (SELECT CategoryID FROM Categories WHERE Name = N'Ручной инструмент'), 9.00, 26, N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе', NULL),
(N'61PGH3', N'Очки защитные', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 184.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'KILIMGRIN'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'KILIMGRIN'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 6.00, 25, N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами', NULL),
(N'GN6ICZ', N'Каска защитная', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 154.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Исток'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Исток'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 15.00, 8, N'Каска защитная Исток (КАС001О) оранжевая', NULL),
(N'Z3LO0U', N'Очки защитные', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 228.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'RUIZ'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'RUIZ'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 9.00, 11, N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами', NULL),
(N'QHNOKR', N'Маска защитная', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 251.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Исток'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Исток'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 2.00, 22, N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая', NULL),
(N'EQ6RKO', N'Подшлемник', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 36.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Husqvarna'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Husqvarna'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 17.00, 22, N'Подшлемник для каски одноразовый', NULL),
(N'81F1WG', N'Каска защитная', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 1500.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Delta'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Delta'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 2.00, 13, N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая', NULL),
(N'0YGHZ7', N'Очки защитные', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 700.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Husqvarna'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Husqvarna'), (SELECT CategoryID FROM Categories WHERE Name = N'Защита лица, глаз, головы'), 9.00, 36, N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами', NULL);

/* ---------- Пункты выдачи ---------- */
INSERT INTO PickupPoints (PostalCode, Address) VALUES
(N'420151', N'г. Лесной, ул. Вишневая, 32'),
(N'125061', N'г. Лесной, ул. Подгорная, 8'),
(N'630370', N'г. Лесной, ул. Шоссейная, 24'),
(N'400562', N'г. Лесной, ул. Зеленая, 32'),
(N'614510', N'г. Лесной, ул. Маяковского, 47'),
(N'410542', N'г. Лесной, ул. Светлая, 46'),
(N'620839', N'г. Лесной, ул. Цветочная, 8'),
(N'443890', N'г. Лесной, ул. Коммунистическая, 1'),
(N'603379', N'г. Лесной, ул. Спортивная, 46'),
(N'603721', N'г. Лесной, ул. Гоголя, 41'),
(N'410172', N'г. Лесной, ул. Северная, 13'),
(N'614611', N'г. Лесной, ул. Молодежная, 50'),
(N'454311', N'г.Лесной, ул. Новая, 19'),
(N'660007', N'г.Лесной, ул. Октябрьская, 19'),
(N'603036', N'г. Лесной, ул. Садовая, 4'),
(N'394060', N'г.Лесной, ул. Фрунзе, 43'),
(N'410661', N'г. Лесной, ул. Школьная, 50'),
(N'625590', N'г. Лесной, ул. Коммунистическая, 20'),
(N'625683', N'г. Лесной, ул. 8 Марта'),
(N'450983', N'г.Лесной, ул. Комсомольская, 26'),
(N'394782', N'г. Лесной, ул. Чехова, 3'),
(N'603002', N'г. Лесной, ул. Дзержинского, 28'),
(N'450558', N'г. Лесной, ул. Набережная, 30'),
(N'344288', N'г. Лесной, ул. Чехова, 1'),
(N'614164', N'г.Лесной,  ул. Степная, 30'),
(N'394242', N'г. Лесной, ул. Коммунистическая, 43'),
(N'660540', N'г. Лесной, ул. Солнечная, 25'),
(N'125837', N'г. Лесной, ул. Шоссейная, 40'),
(N'125703', N'г. Лесной, ул. Партизанская, 49'),
(N'625283', N'г. Лесной, ул. Победы, 46'),
(N'614753', N'г. Лесной, ул. Полевая, 35'),
(N'426030', N'г. Лесной, ул. Маяковского, 44'),
(N'450375', N'г. Лесной ул. Клубная, 44'),
(N'625560', N'г. Лесной, ул. Некрасова, 12'),
(N'630201', N'г. Лесной, ул. Комсомольская, 17'),
(N'190949', N'г. Лесной, ул. Мичурина, 26');

/* ---------- Заказы ---------- */
INSERT INTO Orders (OrderNumber, OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES
(1, '2025-02-27', '2025-04-20', 1, (SELECT UserID FROM Users WHERE Login = N'5d4zbu@tutanota.com'), N'901', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(2, '2024-09-28', '2025-04-21', 11, (SELECT UserID FROM Users WHERE Login = N'ptec8ym@yahoo.com'), N'902', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(3, '2025-03-21', '2025-04-22', 2, (SELECT UserID FROM Users WHERE Login = N'1qz4kw@mail.com'), N'903', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(4, '2025-02-20', '2025-04-23', 11, (SELECT UserID FROM Users WHERE Login = N'4np6se@mail.com'), N'904', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(5, '2025-03-17', '2025-04-24', 2, (SELECT UserID FROM Users WHERE Login = N'5d4zbu@tutanota.com'), N'905', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(6, '2025-03-01', '2025-04-25', 15, (SELECT UserID FROM Users WHERE Login = N'ptec8ym@yahoo.com'), N'906', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(7, '2025-02-28', '2025-04-26', 3, (SELECT UserID FROM Users WHERE Login = N'1qz4kw@mail.com'), N'907', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(8, '2025-03-31', '2025-04-27', 19, (SELECT UserID FROM Users WHERE Login = N'4np6se@mail.com'), N'908', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(9, '2025-04-02', '2025-04-28', 5, (SELECT UserID FROM Users WHERE Login = N'1qz4kw@mail.com'), N'909', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(10, '2025-04-03', '2025-04-29', 19, (SELECT UserID FROM Users WHERE Login = N'4np6se@mail.com'), N'910', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый'));

/* ---------- Позиции заказов ---------- */
INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES
((SELECT OrderID FROM Orders WHERE OrderNumber = 1), (SELECT ProductID FROM Products WHERE Article = N'PMEZMH'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 1), (SELECT ProductID FROM Products WHERE Article = N'BPV4MM'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 2), (SELECT ProductID FROM Products WHERE Article = N'JVL42J'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 2), (SELECT ProductID FROM Products WHERE Article = N'F895RB'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 3), (SELECT ProductID FROM Products WHERE Article = N'3XBOTN'), 10),
((SELECT OrderID FROM Orders WHERE OrderNumber = 3), (SELECT ProductID FROM Products WHERE Article = N'3L7RCZ'), 10),
((SELECT OrderID FROM Orders WHERE OrderNumber = 4), (SELECT ProductID FROM Products WHERE Article = N'S72AM3'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 4), (SELECT ProductID FROM Products WHERE Article = N'2G3280'), 4),
((SELECT OrderID FROM Orders WHERE OrderNumber = 5), (SELECT ProductID FROM Products WHERE Article = N'MIO8YV'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 5), (SELECT ProductID FROM Products WHERE Article = N'UER2QD'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 6), (SELECT ProductID FROM Products WHERE Article = N'ZR70B4'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 6), (SELECT ProductID FROM Products WHERE Article = N'LPDDM4'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 7), (SELECT ProductID FROM Products WHERE Article = N'LQ48MW'), 10),
((SELECT OrderID FROM Orders WHERE OrderNumber = 7), (SELECT ProductID FROM Products WHERE Article = N'O43COU'), 10),
((SELECT OrderID FROM Orders WHERE OrderNumber = 8), (SELECT ProductID FROM Products WHERE Article = N'M26EXW'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 8), (SELECT ProductID FROM Products WHERE Article = N'K0YACK'), 4),
((SELECT OrderID FROM Orders WHERE OrderNumber = 9), (SELECT ProductID FROM Products WHERE Article = N'ASPXSG'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 9), (SELECT ProductID FROM Products WHERE Article = N'ZKQ5FF'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 10), (SELECT ProductID FROM Products WHERE Article = N'4WZEOT'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 10), (SELECT ProductID FROM Products WHERE Article = N'4JR1HN'), 5);

GO
PRINT N'База данных успешно создана.';