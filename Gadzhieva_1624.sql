-- Скрипт базы данных Gadzhieva_1624
USE [master]
GO
CREATE DATABASE [Gadzhieva_1624]
GO
USE [Gadzhieva_1624]
GO
CREATE TABLE [dbo].[User](
    [ID]       [int] IDENTITY(1,1) NOT NULL,
    [Login]    [nvarchar](30)  NOT NULL,
    [Password] [nvarchar](40)  NOT NULL,
    [Role]     [nvarchar](20)  NOT NULL,
    [FIO]      [nvarchar](100) NULL,
    [Photo]    [nvarchar](255) NULL,
 CONSTRAINT [PK_User] PRIMARY KEY CLUSTERED ([ID] ASC),
 CONSTRAINT [UQ_User_Login] UNIQUE ([Login])
)
GO
INSERT INTO [dbo].[User] ([Login], [Password], [Role], [FIO], [Photo]) VALUES
(N'admin1', N'7AF2D10B73AB7CD8F603937F7697CB5FE432C7FF', N'Администратор', N'Гаджиева Зара Амировна', N'pack://application:,,,/Resources/1.png'),
(N'smirnova', N'2F0802D8A0AC1069147F5BC59D7D544A7BA2A245', N'Администратор', N'Смирнова Елена Викторовна', N'pack://application:,,,/Resources/2.png'),
(N'petrov_a', N'444B00CF8AA8196B32E968BBD978344B49E74DBD', N'Администратор', N'Петров Алексей Николаевич', NULL),
(N'kuzmina', N'3CB22F2E641FDECBCB4E51136776BAA81A033BFD', N'Администратор', N'Кузьмина Ольга Петровна', N'pack://application:,,,/Resources/4.png'),
(N'volkov', N'8576455CE9AF7168DEE2F06ED4ACAA14AA56C189', N'Администратор', N'Волков Дмитрий Сергеевич', NULL),
(N'ivanova', N'226A98726B2C0931A13B27CB3A1E965F73818C6B', N'Пользователь', N'Иванова Анна Сергеевна', N'pack://application:,,,/Resources/6.png'),
(N'sokolov', N'3B9DECDBB5DD229743558364973BD857C28176B8', N'Пользователь', N'Соколов Игорь Андреевич', N'pack://application:,,,/Resources/7.png'),
(N'morozova', N'AC712AFB302E7260E7A913C5095B1A3491231D8A', N'Пользователь', N'Морозова Дарья Ильинична', NULL),
(N'lebedev', N'7863D9010625CFE4F4CEF192247C17B5D0D9C3C4', N'Пользователь', N'Лебедев Максим Олегович', N'pack://application:,,,/Resources/9.png'),
(N'novikova', N'6410EF603D3E1A84517C00C318D00E02736A3B8C', N'Пользователь', N'Новикова Полина Романовна', NULL)
GO
