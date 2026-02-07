USE [Negocio];
GO

-- ?? Limpiar antes de insertar (opcional)
DELETE FROM Pagos;
DELETE FROM Usuarios;
DELETE FROM TipoGastos;
DELETE FROM Equipos;

DBCC CHECKIDENT ('Equipos', RESEED, 0);
DBCC CHECKIDENT ('TipoGastos', RESEED, 0);
DBCC CHECKIDENT ('Usuarios', RESEED, 0);
DBCC CHECKIDENT ('Pagos', RESEED, 0);
GO

-- =========================
-- 1?? Equipos
-- =========================
INSERT INTO Equipos (Nombre)
VALUES
('Desarrollo'),
('Marketing'),
('Ventas'),
('Recursos Humanos'),
('Finanzas'),
('Logística'),
('Atención al Cliente'),
('Sistemas'),
('Soporte Técnico'),
('Producción');
GO

-- =========================
-- 2?? TipoGastos
-- =========================
INSERT INTO TipoGastos (Nombre, Descripcion)
VALUES
('Viáticos', 'Gastos de transporte y comidas en viajes laborales'),
('Equipamiento', 'Compra de equipos y materiales de oficina'),
('Capacitación', 'Cursos y entrenamientos del personal'),
('Publicidad', 'Campañas publicitarias y de marketing'),
('Mantenimiento', 'Mantenimiento de equipos e infraestructura'),
('Servicios', 'Pago de servicios externos contratados'),
('Suministros', 'Papelería y artículos de oficina'),
('Tecnología', 'Licencias y software de uso interno'),
('Eventos', 'Organización de eventos internos o externos'),
('Consultoría', 'Contratación de consultores externos');
GO

-- =========================
-- 3?? Usuarios
-- =========================
INSERT INTO Usuarios (NombreCompleto_Nombre, NombreCompleto_Apellido, Contrasena, Email_Correo, EquipoId, Rol)
VALUES
('Juan', 'Pérez', 'hash123', 'juan.perez@empresa.com', 1, 0),
('María', 'González', 'hash234', 'maria.gonzalez@empresa.com', 2, 1),
('Carlos', 'Rodríguez', 'hash345', 'carlos.rodriguez@empresa.com', 3, 2),
('Ana', 'Martínez', 'hash456', 'ana.martinez@empresa.com', 4, 1),
('Luis', 'López', 'hash567', 'luis.lopez@empresa.com', 5, 0),
('Carmen', 'Fernández', 'hash678', 'carmen.fernandez@empresa.com', 6, 2),
('Roberto', 'Sánchez', 'hash789', 'roberto.sanchez@empresa.com', 7, 1),
('Laura', 'Torres', 'hash890', 'laura.torres@empresa.com', 8, 0),
('Diego', 'Ramírez', 'hash901', 'diego.ramirez@empresa.com', 9, 2),
('Sofía', 'Morales', 'hash012', 'sofia.morales@empresa.com', 10, 1);
GO

-- =========================
-- 4?? Pagos
-- =========================
-- 5 pagos Unico (tienen Fecha del Pago y NroRecibo)
INSERT INTO Pagos ([Metodo de Pago], [Tipo de Gasto], [UsuarioId], [Descripcion], [MontoPago], [Discriminator],
                   [Fecha del Pago], [NroRecibo])
VALUES
(0, 1, 1, 'Pago de viáticos a Juan', 15000, 'Unico', '2025-01-15', 101),
(1, 2, 2, 'Compra de equipamiento por María', 28000, 'Unico', '2025-02-12', 102),
(0, 3, 3, 'Capacitación a Carlos', 12000, 'Unico', '2025-03-10', 103),
(1, 4, 4, 'Campaña de publicidad por Ana', 34000, 'Unico', '2025-04-18', 104),
(0, 5, 5, 'Mantenimiento preventivo realizado', 9000, 'Unico', '2025-05-06', 105);
GO

-- 5 pagos Recurrente (tienen Fecha Desde y Fecha Hasta)
INSERT INTO Pagos ([Metodo de Pago], [Tipo de Gasto], [UsuarioId], [Descripcion], [MontoPago], [Discriminator],
                   [Fecha Desde], [Fecha Hasta])
VALUES
(1, 6, 6, 'Pago de servicios externos', 23000, 'Recurrente', '2025-06-01', '2025-06-10'),
(0, 7, 7, 'Compra de suministros', 8000, 'Recurrente', '2025-07-01', '2025-07-03'),
(1, 8, 8, 'Licencias de software', 50000, 'Recurrente', '2025-08-01', '2025-08-10'),
(0, 9, 9, 'Organización de evento interno', 41000, 'Recurrente', '2025-09-01', '2025-09-15'),
(1, 10, 10, 'Consultoría externa realizada', 27000, 'Recurrente', '2025-10-01', '2025-10-05');
GO
