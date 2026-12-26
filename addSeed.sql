SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- 0. Очищення попередніх даних (у зворотному порядку зовнішніх ключів)
DELETE FROM dbo.Episodes;
DELETE FROM dbo.Seasons;
DELETE FROM dbo.MediaContents;
DELETE FROM dbo.Genres;
DELETE FROM dbo.Users;

-- 1. Тестовий користувач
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

-- 2. Жанри (усі 7 жанрів із Media_2.json)
SET IDENTITY_INSERT dbo.Genres ON;

INSERT INTO dbo.Genres ([Id], [Name])
VALUES
    (1, N'Sci-Fi'),
    (2, N'Drama'),
    (3, N'Thriller'),
    (4, N'Action'),
    (5, N'Family'),
    (6, N'Adventure'),
    (7, N'Fantasy');

SET IDENTITY_INSERT dbo.Genres OFF;

-- 3. Усі 28 записів із Media_2.json у dbo.MediaContents (TPH через ContentType)
SET IDENTITY_INSERT dbo.MediaContents ON;

INSERT INTO dbo.MediaContents
    ([Id], [Name], [Description], [ReleaseYear], [Poster], [Trailer], [GenreId], [IsAvailable], [ContentType], [FullVideoUrl])
VALUES
    -- Movie (7 шт.)
    (1, N'Orbital Drift', N'Екіпаж дослідницького судна втрачає зв’язок біля невідомої аномалії.', 2024, N'https://heio.tv/img/posters/orbital-drift.webp?v=1797528983', N'https://example.com/trailers/orbital-drift.mp4', 1, 1, N'Movie', N'https://example.com/videos/orbital-drift.mp4'),
    (2, N'Last Winter in Gdansk', N'Історія двох братів, які зустрічаються через п’ятнадцять років.', 2023, N'https://glasseyepix.com/wp-content/uploads/2014/02/The-Last-Winter-dvd_cover2.jpg', N'https://example.com/trailers/last-winter.mp4', 2, 1, N'Movie', N'https://example.com/videos/last-winter.mp4'),
    (3, N'Glass Alibi', N'Нічний диспетчер стає свідком злочину через камеру спостереження.', 2025, N'https://image.tmdb.org/t/p/original/xT0H4FuhlCi0hilNf9WpXhDXyCR.jpg', NULL, 3, 1, N'Movie', N'https://example.com/videos/glass-alibi.mp4'),
    (4, N'Iron Meridian', N'Спецпідрозділ намагається зупинити контрабанду енергоядер.', 2022, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTNMhWkyKUBEmqecTtav_jQUII0hcQ18DWX7kjZHm8_sv_P3vWQOgXYKFk1&s=10', N'https://example.com/trailers/iron-meridian.mp4', 4, 1, N'Movie', N'https://example.com/videos/iron-meridian.mp4'),
    (5, N'Echoes of Titan', N'Колоністи супутника Сатурна стикаються з технічною кризою під час бурі.', 2024, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRGEICGdUNmWo0XgOaQED1nZbDK3eaRB3gpr6Vu9KgeNQQ5awjTR-DzXEg&s=10', N'https://example.com/trailers/echoes-of-titan.mp4', 1, 1, N'Movie', N'https://example.com/videos/echoes-of-titan.mp4'),
    (6, N'Midnight Harbor', N'Колишній слідчий повертається до рідного міста, щоб розкрити справу десятирічної давнини.', 2024, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTqQXsWOBe0SeaH44S3TUyC2d8m65d4zw98mBTCVPpKCP7uZVep92Qoee2c&s=10', N'https://example.com/trailers/midnight-harbor.mp4', 3, 1, N'Movie', N'https://example.com/videos/midnight-harbor.mp4'),
    (7, N'Solaris Line', N'Перша експедиція до краю Сонячної системи знаходить сигнал штучного походження.', 2025, N'https://cdng.europosters.eu/pod_public/1300/125268.jpg', NULL, 1, 0, N'Movie', NULL),

    -- Series (7 шт.)
    (101, N'Chronicles of Sector 7', N'Науково-фантастичний серіал про станцію на орбіті.', 2024, N'https://m.media-amazon.com/images/M/MV5BMTU0MzA0NTc4Nl5BMl5BanBnXkFtZTgwNTQ1MTAzMjE@._V1_.jpg', N'https://example.com/trailers/sector-7.mp4', 1, 1, N'Series', NULL),
    (102, N'Cold Harbor', N'Детективна драма у портовому місті.', 2023, N'https://m.media-amazon.com/images/M/MV5BNDcxNzE5NzkzNF5BMl5BanBnXkFtZTgwMTI1MzkwMjE@._V1_.jpg', NULL, 2, 1, N'Series', NULL),
    (103, N'Zero Signal', N'Техно-трилер про команду кібербезпеки.', 2025, N'https://m.media-amazon.com/images/M/MV5BZGY0Zjk4ZGMtY2YzYS00OGM0LTk5YjctNzQzNGNiZWI0MWEyXkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg', N'https://example.com/trailers/zero-signal.mp4', 3, 1, N'Series', NULL),
    (104, N'Crown of Ashes', N'Політична драма про боротьбу за владу в трьох королівствах.', 2024, N'https://m.media-amazon.com/images/I/71BihZh9Y6L._UF1000,1000_QL80_.jpg', N'https://example.com/trailers/crown-of-ashes.mp4', 2, 1, N'Series', NULL),
    (105, N'Blackout Protocol', N'Мінісеріал про раптове зникнення електроенергії на цілому континенті.', 2026, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRA8iEK1jqtD9kD67JDEX_DhUyTD6NVkY-zKxfNDztfiVjg4Kcw9km4BYAE&s=10', N'https://example.com/trailers/blackout-protocol.mp4', 4, 1, N'Series', NULL),
    (106, N'Northbound Archive', N'Архівісти на полярній станції знаходять касети з подіями, які ще не сталися.', 2025, N'https://m.media-amazon.com/images/M/MV5BMTEyMTc5MDYwNjJeQTJeQWpwZ15BbWU4MDcxNjgyMDcx._V1_.jpg', N'https://example.com/trailers/northbound-archive.mp4', 1, 1, N'Series', NULL),
    (107, N'Glass Court', N'Юридична драма про команду адвокатів, що веде справи проти корпорацій.', 2026, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRV87bzVozWIMdDVXhW0Hdfr7kodREClrMeEzy-ZW3V6NzZY_n5EybNDok&s=10', NULL, 2, 1, N'Series', NULL),

    -- Animation (7 шт.)
    (201, N'Cloud Bakers', N'Сімейний мультфільм про дракончика й пекаря, які готують десерти над хмарами.', 2023, N'https://i.ytimg.com/vi/qKv7L98o-20/sardefault.jpg?sqp=-oaymwEYCJUDENAFSFqQAgHyq4qpAwcIARUAAIhCovOX_wMOCJLl_tgGGODqBCDgqAE=&rs=AOn4CLCBGyJnx94Mr5kxbInKCVHdaiKpQQ', N'https://example.com/trailers/cloud-bakers.mp4', 5, 1, N'Animation', N'https://example.com/videos/cloud-bakers.mp4'),
    (202, N'Forest Clockwork', N'Пригодницька анімація про лісових механічних істот, що рятують долину.', 2024, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQoI3g2-jIhDenZ7iUvUdPQeBwqQF2r1720eMl3rAQYPJNuQ4SRUTqYyE0&s=10', N'https://example.com/trailers/forest-clockwork.mp4', 6, 1, N'Animation', N'https://example.com/videos/forest-clockwork.mp4'),
    (203, N'Paper Rocket', N'Добра історія про хлопчика, чий паперовий літачок долітає до Місяця.', 2025, N'https://i.pinimg.com/736x/0b/3b/89/0b3b89442b848409975addfbda6c7be0.jpg', NULL, 5, 1, N'Animation', N'https://example.com/videos/paper-rocket.mp4'),
    (204, N'The Lighthouse', N'Маленький доглядач маяка допомагає заблукалим кораблям знайти берег.', 2023, N'https://myhotposters.com/cdn/shop/products/mL3615_1024x1024.jpg?v=1748534304', N'https://example.com/trailers/pocket-lighthouse.mp4', 5, 1, N'Animation', N'https://example.com/videos/pocket-lighthouse.mp4'),
    (205, N'Tin Orchestra', N'Комедійна історія про вуличних музикантів-роботів, що готують річний концерт.', 2024, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR5TAquoO7WsfjWiTUJycMQcBrVxGcZh70R5WKuOzUABlq_z2tEMvRxgz4&s=10', N'https://example.com/trailers/tin-orchestra.mp4', 6, 1, N'Animation', N'https://example.com/videos/tin-orchestra.mp4'),
    (206, N'Moss Valley', N'Пригоди двох лисенят у лісі, де щовесни оживають кам’яні статуї.', 2025, N'https://assets.nintendo.com/image/upload/q_auto/f_auto/store/software/switch/70010000078792/1c9a57c54ca702272ece53780fb4093c0ba0e70dcad0b1434fb05b95ce2d207f', NULL, 5, 1, N'Animation', N'https://example.com/videos/moss-valley.mp4'),
    (207, N'Skyline Gliders', N'Динамічний мультфільм про перегони на планерах між хмарочосами.', 2026, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTduvkHd8ZwJs7Cjat9ASLEve3ArkdzoDOtKZveEgV01f8nrKjhBLcr5khH&s=10', N'https://example.com/trailers/skyline-gliders.mp4', 4, 0, N'Animation', NULL),

    -- Anime (7 шт.)
    (301, N'Neon Ronin', N'Кіберпанк-аніме про самурая, який захищає підземний район Мега-Токіо.', 2024, N'https://thebookcoverdesigner.com/wp-content/uploads/2026/03/t-neon-ronin.jpg', N'https://example.com/trailers/neon-ronin.mp4', 4, 1, N'Anime', N'https://example.com/videos/neon-ronin.mp4'),
    (302, N'Lanterns of Kyoto', N'Атмосферне аніме про реставраторку старих храмів і духів минулого.', 2025, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQxIOzuF7nMj1e9jrtk_O74TItCqyT7IcBCii0LjBH9khlTj_QF8oGOLIQ9&s=10', N'https://example.com/trailers/lanterns-of-kyoto.mp4', 7, 1, N'Anime', NULL),
    (303, N'Starlight Courier', N'Серіал про кур’єрів, що доставляють листи між колоніями на орбіті.', 2026, N'https://cdn.ocmaker.ai/static/ai-image/tool-qwen-poster.jpg', NULL, 1, 1, N'Anime', N'https://example.com/videos/starlight-courier.mp4'),
    (304, N'Banana fish', N'Стімпанк-аніме про інженера, який будує потяг крізь пустелю попелу.', 2023, N'https://m.media-amazon.com/images/I/61sMM696ZpL._AC_UF894,1000_QL80_.jpg', N'https://example.com/trailers/ash-and-brass.mp4', 6, 1, N'Anime', N'https://example.com/videos/ash-and-brass.mp4'),
    (305, N'Midnight Ramen Lab', N'Повсякденне аніме про нічний заклад, де кожна страва розплутує міську таємницю.', 2024, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR-8xErpZAL6nwwCr2BLkW7BuI5OAO3r41ajy5eAnx0QlfjzjxVOJpsov0K&s=10', NULL, 2, 1, N'Anime', N'https://example.com/videos/midnight-ramen-lab.mp4'),
    (306, N'Echoes of Edo', N'Фентезі-екшн про дуелянтів, чиї мечі резонують із древніми печатками.', 2025, N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSL40AhdMrSiRCrDIWqLBjBY6uF-MKprTZmJMaHn2cjAOa-WwwElD2yPdVq&s=10', N'https://example.com/trailers/echoes-of-edo.mp4', 7, 1, N'Anime', NULL),
    (307, N'Orbital Waltz', N'Науково-фантастична драма про пілотів дронів на орбітальній верфі.', 2026, N'https://images.igdb.com/igdb/image/upload/t_720p/coc9r6.jpg', N'https://example.com/trailers/orbital-waltz.mp4', 1, 1, N'Anime', N'https://example.com/videos/orbital-waltz.mp4');

SET IDENTITY_INSERT dbo.MediaContents OFF;

-- 4. Сезони для серіалів 101–103
SET IDENTITY_INSERT dbo.Seasons ON;

INSERT INTO dbo.Seasons ([Id], [SeasonNumber], [Name], [Description], [SeriesId])
VALUES
    (1, 1, N'Сезон 1', N'Перший сезон Chronicles of Sector 7', 101),
    (2, 1, N'Сезон 1', N'Перший сезон Cold Harbor', 102),
    (3, 1, N'Сезон 1', N'Перший сезон Zero Signal', 103);

SET IDENTITY_INSERT dbo.Seasons OFF;

-- 5. Серії для сезонів 1–3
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