/* =====================================================================
   ООО «ВелосипедДрайв» — Продажа велосипедов
   Скрипт создания базы данных (SQL Server 2022/2025)
   Нормализация: 3НФ, ссылочная целостность обеспечена внешними ключами
   ===================================================================== */
USE master;
GO
IF DB_ID(N'BicycleShopDB') IS NOT NULL
BEGIN
    ALTER DATABASE [BicycleShopDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [BicycleShopDB];
END
GO
CREATE DATABASE [BicycleShopDB];
GO
USE [BicycleShopDB];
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

INSERT INTO Categories (Name) VALUES (N'Велосипед взрослый горный'), (N'Велосипед городской взрослый'), (N'Велосипед городской подростковый'), (N'Велосипед детский горный'), (N'Велосипед детский городской');

INSERT INTO Suppliers (Name) VALUES (N'kari'), (N'ВелоСтрана'), (N'ПерспективаГрупп'), (N'Скилс'), (N'ЯндексМаркет');

INSERT INTO Manufacturers (Name) VALUES (N'Aero'), (N'Fizard'), (N'NEXT'), (N'Shimano'), (N'Skill bike'), (N'Slash'), (N'kari');

/* ---------- Пользователи ---------- */
INSERT INTO Users (RoleID, FullName, Login, Password) VALUES
((SELECT RoleID FROM Roles WHERE RoleName = N'Администратор'), N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Администратор'), N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Администратор'), N'Одинцов Серафим Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Менеджер'), N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Менеджер'), N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Менеджер'), N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Никифорова Анна Семеновна', N'yzls62@outlook.com', N'JlFRCZ'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Стелина Евгения Петровна', N'1diph5e@tutanota.com', N'8ntwUp'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Михайлюк Анна Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR'),
((SELECT RoleID FROM Roles WHERE RoleName = N'Авторизированный клиент'), N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');

/* ---------- Товары ---------- */
INSERT INTO Products (Article, Name, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, Stock, Description, PhotoPath) VALUES
(N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 19775.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ВелоСтрана'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Slash'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед взрослый горный'), 30.00, 15, N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'images/products/А112Т4.jpg'),
(N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 19791.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ВелоСтрана'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Slash'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед взрослый горный'), 30.00, 9, N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'images/products/G843H5.jpg'),
(N'D325D4', N'Велосипед городской подростковый серый', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 9919.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ЯндексМаркет'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Shimano'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед городской подростковый'), 5.00, 12, N'Городской подростковый велосипед - идеальный выбор для активного образа жизни!
Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'images/products/D325D4.jpg'),
(N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 16442.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Скилс'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Skill bike'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед городской взрослый'), 15.00, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'images/products/S432T5.jpg'),
(N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 17985.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Скилс'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Skill bike'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед взрослый горный'), 18.00, 50, N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'images/products/F325D4.jpg'),
(N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 17621.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'Скилс'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Skill bike'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед взрослый горный'), 20.00, 0, N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'images/products/G432G6.jpg'),
(N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 13509.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ПерспективаГрупп'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'NEXT'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед взрослый горный'), 4.00, 5, N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'images/products/H542F5.jpg'),
(N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 15212.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ПерспективаГрупп'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Aero'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед детский горный'), 5.00, 4, N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'images/products/C346F5.jpg'),
(N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 15126.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'ПерспективаГрупп'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'Fizard'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед детский горный'), 25.00, 3, N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'images/products/F256G6.jpg'),
(N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', (SELECT UnitID FROM Units WHERE Name = N'шт.'), 6417.00, (SELECT SupplierID FROM Suppliers WHERE Name = N'kari'), (SELECT ManufacturerID FROM Manufacturers WHERE Name = N'kari'), (SELECT CategoryID FROM Categories WHERE Name = N'Велосипед детский городской'), 8.00, 6, N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', NULL);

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
(1, '2023-02-27', '2023-04-20', 1, (SELECT UserID FROM Users WHERE Login = N'wpmrc3do@tutanota.com'), N'901', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(2, '2022-09-28', '2023-04-21', 11, (SELECT UserID FROM Users WHERE Login = N'94d5ous@gmail.com'), N'902', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(3, '2023-03-21', '2023-04-22', 2, (SELECT UserID FROM Users WHERE Login = N'uth4iz@mail.com'), N'903', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(4, '2023-02-20', '2023-04-23', 11, (SELECT UserID FROM Users WHERE Login = N'5d4zbu@tutanota.com'), N'904', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(5, '2023-03-17', '2023-04-24', 2, (SELECT UserID FROM Users WHERE Login = N'wpmrc3do@tutanota.com'), N'905', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(6, '2023-03-01', '2023-04-25', 15, (SELECT UserID FROM Users WHERE Login = N'94d5ous@gmail.com'), N'906', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(7, '2023-02-28', '2023-04-26', 3, (SELECT UserID FROM Users WHERE Login = N'uth4iz@mail.com'), N'907', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Завершен')),
(8, '2023-03-31', '2023-04-27', 19, (SELECT UserID FROM Users WHERE Login = N'5d4zbu@tutanota.com'), N'908', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(9, '2023-04-02', '2023-04-28', 5, (SELECT UserID FROM Users WHERE Login = N'wpmrc3do@tutanota.com'), N'909', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый')),
(10, '2023-04-03', '2023-04-29', 19, (SELECT UserID FROM Users WHERE Login = N'wpmrc3do@tutanota.com'), N'910', (SELECT StatusID FROM OrderStatuses WHERE StatusName = N'Новый'));

/* ---------- Позиции заказов ---------- */
INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES
((SELECT OrderID FROM Orders WHERE OrderNumber = 1), (SELECT ProductID FROM Products WHERE Article = N'А112Т4'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 1), (SELECT ProductID FROM Products WHERE Article = N'G843H5'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 2), (SELECT ProductID FROM Products WHERE Article = N'G843H5'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 2), (SELECT ProductID FROM Products WHERE Article = N'А112Т4'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 3), (SELECT ProductID FROM Products WHERE Article = N'D325D4'), 10),
((SELECT OrderID FROM Orders WHERE OrderNumber = 3), (SELECT ProductID FROM Products WHERE Article = N'S432T5'), 10),
((SELECT OrderID FROM Orders WHERE OrderNumber = 4), (SELECT ProductID FROM Products WHERE Article = N'F325D4'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 4), (SELECT ProductID FROM Products WHERE Article = N'D325D4'), 4),
((SELECT OrderID FROM Orders WHERE OrderNumber = 5), (SELECT ProductID FROM Products WHERE Article = N'G432G6'), 20),
((SELECT OrderID FROM Orders WHERE OrderNumber = 5), (SELECT ProductID FROM Products WHERE Article = N'H542F5'), 20),
((SELECT OrderID FROM Orders WHERE OrderNumber = 6), (SELECT ProductID FROM Products WHERE Article = N'А112Т4'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 6), (SELECT ProductID FROM Products WHERE Article = N'G843H5'), 2),
((SELECT OrderID FROM Orders WHERE OrderNumber = 7), (SELECT ProductID FROM Products WHERE Article = N'C346F5'), 3),
((SELECT OrderID FROM Orders WHERE OrderNumber = 7), (SELECT ProductID FROM Products WHERE Article = N'F256G6'), 3),
((SELECT OrderID FROM Orders WHERE OrderNumber = 8), (SELECT ProductID FROM Products WHERE Article = N'F325D4'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 8), (SELECT ProductID FROM Products WHERE Article = N'G432G6'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 9), (SELECT ProductID FROM Products WHERE Article = N'J532V5'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 9), (SELECT ProductID FROM Products WHERE Article = N'F256G6'), 1),
((SELECT OrderID FROM Orders WHERE OrderNumber = 10), (SELECT ProductID FROM Products WHERE Article = N'F256G6'), 5),
((SELECT OrderID FROM Orders WHERE OrderNumber = 10), (SELECT ProductID FROM Products WHERE Article = N'J532V5'), 5);

GO
PRINT N'База данных успешно создана.';