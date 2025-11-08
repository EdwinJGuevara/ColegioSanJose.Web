INSERT INTO Alumnos (Nombre, Apellido, FechaNacimiento, Grado)
VALUES
('Juan', 'Pérez', '2005-03-12', '8°'),
('María', 'López', '2006-07-25', '7°'),
('Carlos', 'Ramírez', '2005-01-08', '8°'),
('Ana', 'Martínez', '2007-02-14', '6°');

INSERT INTO Materias (NombreMateria, Docente)
VALUES
('Matemáticas', 'Prof. Gómez'),
('Ciencias Naturales', 'Lic. Ramírez'),
('Lenguaje y Literatura', 'Prof. Castillo'),
('Historia', 'Lic. Méndez');

INSERT INTO Expedientes (AlumnoId, MateriaId, NotaFinal, Observaciones)
VALUES
-- Juan Pérez
(1, 1, 8.5, 'Buen desempeño en matemáticas'),
(1, 2, 7.8, 'Participación regular'),
(1, 3, 9.2, 'Excelente en redacción'),

-- María López
(2, 1, 9.1, 'Muy buen rendimiento'),
(2, 3, 8.0, 'Necesita mejorar ortografía'),
(2, 4, 7.5, 'Buen trabajo en proyectos'),

-- Carlos Ramírez
(3, 2, 6.9, 'Puede mejorar'),
(3, 3, 7.3, 'Participación aceptable'),

-- Ana Martínez
(4, 1, 8.8, 'Muy atenta en clase'),
(4, 4, 9.0, 'Excelente desempeño');
