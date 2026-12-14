-- =========================================================================
-- 1. CREAR Y SELECCIONAR LA BASE DE DATOS DAW
-- =========================================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DAW')
BEGIN
    CREATE DATABASE DAW;
END
GO

USE DAW;
GO

-- =========================================================================
-- 2. ELIMINAR SOLO LAS TABLAS DE PELÍCULAS SI YA EXISTEN
-- (Orden inverso a las llaves foráneas para evitar errores)
-- =========================================================================
DROP TABLE IF EXISTS InfoPeliculas;
DROP TABLE IF EXISTS Peliculas;
DROP TABLE IF EXISTS Generos;
GO

-- =========================================================================
-- 3. CREACIÓN DE TABLAS
-- =========================================================================

-- Tabla: Generos
CREATE TABLE Generos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Genero NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- Tabla: Peliculas
CREATE TABLE Peliculas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    FechaEstreno DATE NOT NULL,
    GeneroId INT NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Peliculas_Generos FOREIGN KEY (GeneroId) REFERENCES Generos(Id)
);
GO

-- Tabla: InfoPeliculas (Relación 1 a 1 con Peliculas)
CREATE TABLE InfoPeliculas (
    PeliculaId INT PRIMARY KEY,
    Director NVARCHAR(150) NOT NULL,
    Sinopsis NVARCHAR(MAX) NULL,
    ActorPrincipal NVARCHAR(150) NULL,
    ActrizPrincipal NVARCHAR(150) NULL,
    Caratula NVARCHAR(500) NULL,
    CONSTRAINT FK_InfoPeliculas_Peliculas FOREIGN KEY (PeliculaId) 
        REFERENCES Peliculas(Id) ON DELETE CASCADE
);
GO

-- =========================================================================
-- 4. INSERCIÓN DE DATOS DE PRUEBA
-- =========================================================================

-- Datos para Generos (Ids 1 al 8)
INSERT INTO Generos (Genero)
VALUES 
    (N'Ciencia Ficción'), -- 1
    (N'Drama'),           -- 2
    (N'Acción'),          -- 3
    (N'Animación'),       -- 4
    (N'Thriller'),        -- 5
    (N'Comedia'),         -- 6
    (N'Terror'),          -- 7
    (N'Fantasía');        -- 8
GO

-- Datos para Peliculas (Ids 1 al 13)
INSERT INTO Peliculas (Titulo, FechaEstreno, GeneroId, Precio)
VALUES 
    (N'Inception', '2010-07-16', 1, 9.99),
    (N'El Padrino', '1972-03-24', 2, 12.50),
    (N'Mad Max: Furia en la carretera', '2015-05-15', 3, 8.95),
    (N'Interstellar', '2014-11-07', 1, 11.99),
    (N'El viaje de Chihiro', '2001-07-20', 4, 9.50),
    (N'Parásitos', '2019-05-30', 5, 10.99),
    (N'Pulp Fiction', '1994-10-14', 5, 8.50),
    (N'El Señor de los Anillos: La Comunidad del Anillo', '2001-12-19', 8, 12.99),
    (N'El Resplandor', '1980-05-23', 7, 7.99),
    (N'Superbad', '2007-08-17', 6, 6.50),
    (N'Dune: Parte Dos', '2024-03-01', 1, 14.99),
    (N'Spider-Man: Un nuevo universo', '2018-12-14', 4, 9.99),
    (N'Gladiator', '2000-05-05', 3, 8.99);
GO

-- Datos para InfoPeliculas (PeliculaId del 1 al 13)
INSERT INTO InfoPeliculas (PeliculaId, Director, Sinopsis, ActorPrincipal, ActrizPrincipal, Caratula)
VALUES 
    (1, N'Christopher Nolan', N'Un ladrón que roba secretos corporativos mediante tecnología de sueños recibe la tarea de implantar una idea.', N'Leonardo DiCaprio', N'Elliot Page', N'/images/caratulas/inception.jpg'),
    (2, N'Francis Ford Coppola', N'El patriarca envejecido de una dinastía del crimen organizado transfiere el control de su imperio a su hijo reacio.', N'Marlon Brando', N'Diane Keaton', N'/images/caratulas/el-padrino.jpg'),
    (3, N'George Miller', N'En un páramo postapocalíptico, una mujer se rebela contra un gobernante tiránico con la ayuda de un grupo de prisioneras y Max.', N'Tom Hardy', N'Charlize Theron', N'/images/caratulas/mad-max.jpg'),
    (4, N'Christopher Nolan', N'Un grupo de exploradores viaja a través de un agujero de gusano en el espacio para asegurar la supervivencia de la humanidad.', N'Matthew McConaughey', N'Anne Hathaway', N'/images/caratulas/interstellar.jpg'),
    (5, N'Hayao Miyazaki', N'Una niña de 10 años deambula por un mundo gobernado por dioses, brujas y espíritus.', N'Miyu Irino', N'Rumi Hiiragi', N'/images/caratulas/chihiro.jpg'),
    (6, N'Bong Joon-ho', N'La codicia y la discriminación de clases amenazan la relación entre la adinerada familia Park y el empobrecido clan Kim.', N'Song Kang-ho', N'Cho Yeo-jeong', N'/images/caratulas/parasitos.jpg'),
    (7, N'Quentin Tarantino', N'Las vidas de dos sicarios, un boxeador y un gánster se entrelazan en cuatro historias de violencia y redención.', N'John Travolta', N'Uma Thurman', N'/images/caratulas/pulp-fiction.jpg'),
    (8, N'Peter Jackson', N'Un hobbit de la Comarca y ocho compañeros emprenden un viaje para destruir el poderoso Anillo Único.', N'Elijah Wood', N'Cate Blanchett', N'/images/caratulas/esdla-comunidad.jpg'),
    (9, N'Stanley Kubrick', N'Una familia se dirige a un hotel aislado para pasar el invierno, donde una presencia siniestra influye en el padre.', N'Jack Nicholson', N'Shelley Duvall', N'/images/caratulas/el-resplandor.jpg'),
    (10, N'Greg Mottola', N'Dos estudiantes codependientes lidian con la ansiedad de separación mientras planean una fiesta antes de la universidad.', N'Jonah Hill', N'Emma Stone', N'/images/caratulas/superbad.jpg'),
    (11, N'Denis Villeneuve', N'Paul Atreides se une a Chani y a los Fremen mientras busca venganza contra quienes destruyeron a su familia.', N'Timothée Chalamet', N'Zendaya', N'/images/caratulas/dune-2.jpg'),
    (12, N'Bob Persichetti', N'Miles Morales se convierte en el Spider-Man de su universo y se une a héroes de otras dimensiones.', N'Shameik Moore', N'Hailee Steinfeld', N'/images/caratulas/spiderman-universo.jpg'),
    (13, N'Ridley Scott', N'Un exgeneral romano busca venganza contra el corrupto emperador que asesinó a su familia.', N'Russell Crowe', N'Connie Nielsen', N'/images/caratulas/gladiator.jpg');
GO

-- =========================================================================
-- 5. COMPROBACIÓN FINAL
-- =========================================================================
SELECT 
    p.Id,
    p.Titulo,
    g.Genero,
    p.FechaEstreno,
    p.Precio,
    i.Director,
    i.ActorPrincipal,
    i.ActrizPrincipal,
    i.Caratula
FROM Peliculas p
INNER JOIN Generos g ON p.GeneroId = g.Id
INNER JOIN InfoPeliculas i ON p.Id = i.PeliculaId
ORDER BY p.Id;
GO

-- =========================================================================
-- 1. CREAR Y SELECCIONAR LA BASE DE DATOS DAW
-- =========================================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DAW')
BEGIN
    CREATE DATABASE DAW;
END
GO

USE DAW;
GO

-- =========================================================================
-- 2. ELIMINAR SOLO LAS TABLAS DE PELÍCULAS SI YA EXISTEN
-- (Orden inverso a las llaves foráneas para evitar errores)
-- =========================================================================
DROP TABLE IF EXISTS InfoPeliculas;
DROP TABLE IF EXISTS Peliculas;
DROP TABLE IF EXISTS Generos;
GO

-- =========================================================================
-- 3. CREACIÓN DE TABLAS
-- =========================================================================

-- Tabla: Generos (Catálogo independiente para desplegables y validación)
CREATE TABLE Generos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Genero NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- Tabla: Peliculas (Tabla base de la herencia, guarda el género como texto)
CREATE TABLE Peliculas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    FechaEstreno DATE NOT NULL,
    Genero NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL
);
GO

-- Tabla: InfoPeliculas (Tabla derivada TPT: Id es PK y FK a Peliculas.Id sin IDENTITY)
CREATE TABLE InfoPeliculas (
    Id INT PRIMARY KEY,
    Director NVARCHAR(150) NOT NULL,
    Sinopsis NVARCHAR(MAX) NULL,
    ActorPrincipal NVARCHAR(150) NULL,
    ActrizPrincipal NVARCHAR(150) NULL,
    Caratula NVARCHAR(500) NULL,
    CONSTRAINT FK_InfoPeliculas_Peliculas FOREIGN KEY (Id) 
        REFERENCES Peliculas(Id) ON DELETE CASCADE
);
GO

-- =========================================================================
-- 4. INSERCIÓN DE DATOS DE PRUEBA
-- =========================================================================

-- Datos para Generos
INSERT INTO Generos (Genero)
VALUES 
    (N'Ciencia Ficción'),
    (N'Drama'),
    (N'Acción'),
    (N'Animación'),
    (N'Thriller'),
    (N'Comedia'),
    (N'Terror'),
    (N'Fantasía');
GO

-- Datos para Peliculas (Ids 1 al 13)
INSERT INTO Peliculas (Titulo, FechaEstreno, Genero, Precio)
VALUES 
    (N'Inception', '2010-07-16', N'Ciencia Ficción', 9.99),
    (N'El Padrino', '1972-03-24', N'Drama', 12.50),
    (N'Mad Max: Furia en la carretera', '2015-05-15', N'Acción', 8.95),
    (N'Interstellar', '2014-11-07', N'Ciencia Ficción', 11.99),
    (N'El viaje de Chihiro', '2001-07-20', N'Animación', 9.50),
    (N'Parásitos', '2019-05-30', N'Thriller', 10.99),
    (N'Pulp Fiction', '1994-10-14', N'Thriller', 8.50),
    (N'El Señor de los Anillos: La Comunidad del Anillo', '2001-12-19', N'Fantasía', 12.99),
    (N'El Resplandor', '1980-05-23', N'Terror', 7.99),
    (N'Superbad', '2007-08-17', N'Comedia', 6.50),
    (N'Dune: Parte Dos', '2024-03-01', N'Ciencia Ficción', 14.99),
    (N'Spider-Man: Un nuevo universo', '2018-12-14', N'Animación', 9.99),
    (N'Gladiator', '2000-05-05', N'Acción', 8.99);
GO

-- Datos para InfoPeliculas (Id del 1 al 13 coincidiendo con Peliculas.Id)
INSERT INTO InfoPeliculas (Id, Director, Sinopsis, ActorPrincipal, ActrizPrincipal, Caratula)
VALUES 
    (1, N'Christopher Nolan', N'Un ladrón que roba secretos corporativos mediante tecnología de sueños recibe la tarea de implantar una idea.', N'Leonardo DiCaprio', N'Elliot Page', N'/images/caratulas/inception.jpg'),
    (2, N'Francis Ford Coppola', N'El patriarca envejecido de una dinastía del crimen organizado transfiere el control de su imperio a su hijo reacio.', N'Marlon Brando', N'Diane Keaton', N'/images/caratulas/el-padrino.jpg'),
    (3, N'George Miller', N'En un páramo postapocalíptico, una mujer se rebela contra un gobernante tiránico con la ayuda de un grupo de prisioneras y Max.', N'Tom Hardy', N'Charlize Theron', N'/images/caratulas/mad-max.jpg'),
    (4, N'Christopher Nolan', N'Un grupo de exploradores viaja a través de un agujero de gusano en el espacio para asegurar la supervivencia de la humanidad.', N'Matthew McConaughey', N'Anne Hathaway', N'/images/caratulas/interstellar.jpg'),
    (5, N'Hayao Miyazaki', N'Una niña de 10 años deambula por un mundo gobernado por dioses, brujas y espíritus.', N'Miyu Irino', N'Rumi Hiiragi', N'/images/caratulas/chihiro.jpg'),
    (6, N'Bong Joon-ho', N'La codicia y la discriminación de clases amenazan la relación entre la adinerada familia Park y el empobrecido clan Kim.', N'Song Kang-ho', N'Cho Yeo-jeong', N'/images/caratulas/parasitos.jpg'),
    (7, N'Quentin Tarantino', N'Las vidas de dos sicarios, un boxeador y un gánster se entrelazan en cuatro historias de violencia y redención.', N'John Travolta', N'Uma Thurman', N'/images/caratulas/pulp-fiction.jpg'),
    (8, N'Peter Jackson', N'Un hobbit de la Comarca y ocho compañeros emprenden un viaje para destruir el poderoso Anillo Único.', N'Elijah Wood', N'Cate Blanchett', N'/images/caratulas/esdla-comunidad.jpg'),
    (9, N'Stanley Kubrick', N'Una familia se dirige a un hotel aislado para pasar el invierno, donde una presencia siniestra influye en el padre.', N'Jack Nicholson', N'Shelley Duvall', N'/images/caratulas/el-resplandor.jpg'),
    (10, N'Greg Mottola', N'Dos estudiantes codependientes lidian con la ansiedad de separación mientras planean una fiesta antes de la universidad.', N'Jonah Hill', N'Emma Stone', N'/images/caratulas/superbad.jpg'),
    (11, N'Denis Villeneuve', N'Paul Atreides se une a Chani y a los Fremen mientras busca venganza contra quienes destruyeron a su familia.', N'Timothée Chalamet', N'Zendaya', N'/images/caratulas/dune-2.jpg'),
    (12, N'Bob Persichetti', N'Miles Morales se convierte en el Spider-Man de su universo y se une a héroes de otras dimensiones.', N'Shameik Moore', N'Hailee Steinfeld', N'/images/caratulas/spiderman-universo.jpg'),
    (13, N'Ridley Scott', N'Un exgeneral romano busca venganza contra el corrupto emperador que asesinó a su familia.', N'Russell Crowe', N'Connie Nielsen', N'/images/caratulas/gladiator.jpg');
GO

-- =========================================================================
-- 5. COMPROBACIÓN FINAL
-- =========================================================================
SELECT * FROM Generos;

SELECT 
    p.Id,
    p.Titulo,
    p.Genero,
    p.FechaEstreno,
    p.Precio,
    i.Director,
    i.ActorPrincipal,
    i.ActrizPrincipal,
    i.Caratula
FROM Peliculas p
INNER JOIN InfoPeliculas i ON p.Id = i.Id
ORDER BY p.Id;
GO