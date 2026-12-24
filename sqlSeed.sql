SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

SET IDENTITY_INSERT dbo.Users ON;

INSERT INTO dbo.Users
    ([Id], [Nickname], [Email], [Phone], [HashPassword], [Avatar], [Role], [RegisteredAt])
VALUES
    (
        1,
        N'viewer_demo',
        N'viewer@example.com',
        N'+380501234567',
        -- Приклад плейсхолдера хешу для dev-бази; для реального входу згенеруй хеш у C# (наприклад, PasswordHasher<User>)
        N'AQAAAAIAAYagAAAAEExampleDevHashReplaceBeforeAuthTest==',
        NULL,
        0, -- RoleType.Viewer (перевір значення enum у Domain.Enum.RoleType!)
        SYSUTCDATETIME()
    );

SET IDENTITY_INSERT dbo.Users OFF;

-- 1. Спочатку жанри (окремо, бо на них посилається dbo.MediaContents.GenreId)
SET IDENTITY_INSERT dbo.Genres ON;

INSERT INTO dbo.Genres ([Id], [Name])
VALUES
    (1, N'Sci-Fi'),
    (2, N'Drama'),
    (3, N'Thriller'),
    (4, N'Action');

SET IDENTITY_INSERT dbo.Genres OFF;

-- 2. 5 фільмів та 3 серіали в єдиній таблиці dbo.MediaContents (TPH через ContentType)
SET IDENTITY_INSERT dbo.MediaContents ON;

INSERT INTO dbo.MediaContents
    ([Id], [Name], [Description], [ReleaseYear], [Poster], [Trailer], [GenreId], [IsAvailable], [ContentType], [FullVideoUrl])
VALUES
    -- 5 фільмів
    (1, N'Orbital Drift', N'Екіпаж дослідницького судна втрачає зв’язок біля невідомої аномалії.', 2024, N'https://example.com/posters/orbital-drift.jpg', N'https://example.com/trailers/orbital-drift.mp4', 1, 1, N'Movie', N'https://example.com/videos/orbital-drift.mp4'),
    (2, N'Last Winter in Gdansk', N'Історія двох братів, які зустрічаються через п’ятнадцять років.', 2023, N'https://example.com/posters/last-winter.jpg', N'https://example.com/trailers/last-winter.mp4', 2, 1, N'Movie', N'https://example.com/videos/last-winter.mp4'),
    (3, N'Glass Alibi', N'Нічний диспетчер стає свідком злочину через камеру спостереження.', 2025, N'https://example.com/posters/glass-alibi.jpg', NULL, 3, 1, N'Movie', N'https://example.com/videos/glass-alibi.mp4'),
    (4, N'Iron Meridian', N'Спецпідрозділ намагається зупинити контрабанду енергоядер.', 2022, N'https://example.com/posters/iron-meridian.jpg', N'https://example.com/trailers/iron-meridian.mp4', 4, 1, N'Movie', N'https://example.com/videos/iron-meridian.mp4'),
    (5, N'Echoes of Titan', N'Колоністи супутника Сатурна стикаються з технічною кризою під час бурі.', 2024, N'https://example.com/posters/echoes-of-titan.jpg', N'https://example.com/trailers/echoes-of-titan.mp4', 1, 1, N'Movie', N'https://example.com/videos/echoes-of-titan.mp4'),

    -- 3 серіали (FullVideoUrl = NULL, бо відео лежить в Episodes)
    (101, N'Chronicles of Sector 7', N'Науково-фантастичний серіал про станцію на орбіті.', 2024, N'https://example.com/posters/sector-7.jpg', N'https://example.com/trailers/sector-7.mp4', 1, 1, N'Series', NULL),
    (102, N'Cold Harbor', N'Детективна драма у портовому місті.', 2023, N'https://example.com/posters/cold-harbor.jpg', NULL, 2, 1, N'Series', NULL),
    (103, N'Zero Signal', N'Техно-трилер про команду кібербезпеки.', 2025, N'https://example.com/posters/zero-signal.jpg', N'https://example.com/trailers/zero-signal.mp4', 3, 1, N'Series', NULL);

SET IDENTITY_INSERT dbo.MediaContents OFF;

-- 3. Сезони для кожного серіалу
SET IDENTITY_INSERT dbo.Seasons ON;

INSERT INTO dbo.Seasons ([Id], [SeasonNumber], [Name], [Description], [SeriesId])
VALUES
    (1, 1, N'Сезон 1', N'Перший сезон Chronicles of Sector 7', 101),
    (2, 1, N'Сезон 1', N'Перший сезон Cold Harbor', 102),
    (3, 1, N'Сезон 1', N'Перший сезон Zero Signal', 103);

SET IDENTITY_INSERT dbo.Seasons OFF;

-- 4. Серії: 3 серії для першого серіалу, 2 — для другого, 3 — для третього
SET IDENTITY_INSERT dbo.Episodes ON;

INSERT INTO dbo.Episodes ([Id], [EpisodeNumber], [Name], [EpisodeVideoUrl], [SeasonId])
VALUES
    (1, 1, N'Тиша в ефірі', N'https://example.com/videos/s7-s01e01.mp4', 1),
    (2, 2, N'Гравітаційний зсув', N'https://example.com/videos/s7-s01e02.mp4', 1),
    (3, 3, N'Чорний ящик', N'https://example.com/videos/s7-s01e03.mp4', 1),

    (4, 1, N'Приплив', N'https://example.com/videos/ch-s01e01.mp4', 2),
    (5, 2, N'Туман над доками', N'https://example.com/videos/ch-s01e02.mp4', 2),

    (6, 1, N'Пакет 404', N'https://example.com/videos/zs-s01e01.mp4', 3),
    (7, 2, N'Порожній порт', N'https://example.com/videos/zs-s01e02.mp4', 3),
    (8, 3, N'Останній ключ', N'https://example.com/videos/zs-s01e03.mp4', 3);

SET IDENTITY_INSERT dbo.Episodes OFF;

COMMIT TRANSACTION;