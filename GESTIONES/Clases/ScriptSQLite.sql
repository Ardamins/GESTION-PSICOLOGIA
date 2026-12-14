CREATE TABLE Usuarios (
    IdUsuario INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Usuario TEXT NOT NULL UNIQUE,
    Clave TEXT NOT NULL,
    Rol TEXT NOT NULL DEFAULT 'Psicologo',
    Activo INTEGER NOT NULL DEFAULT 1,
    FechaAlta TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Pacientes (
    IdPaciente INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Apellido TEXT NOT NULL,
    Dni TEXT,
    Telefono TEXT,
    Email TEXT,
    Direccion TEXT,
    FechaNacimiento TEXT,
    Sexo TEXT,
    MotivoConsulta TEXT,
    FechaRegistro TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Citas (
    IdCita INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    Hora TEXT NOT NULL,
    Duracion INTEGER NOT NULL DEFAULT 60,
    Estado TEXT NOT NULL DEFAULT 'Pendiente',
    Observacion TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente) ON DELETE CASCADE
);

CREATE TABLE Expedientes (
    IdExpediente INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    Fecha TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Titulo TEXT NOT NULL,
    Notas TEXT,
    Diagnostico TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente) ON DELETE CASCADE
);

CREATE TABLE Pagos (
    IdPago INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    Fecha TEXT NOT NULL DEFAULT CURRENT_DATE,
    Monto REAL NOT NULL,
    Metodo TEXT NOT NULL DEFAULT 'Efectivo',
    Concepto TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente) ON DELETE CASCADE
);

INSERT INTO Usuarios (Nombre, Usuario, Clave, Rol) VALUES ('Dr. Cinnamon', 'admin', '1234', 'Psicologo');

INSERT INTO Pacientes (Nombre, Apellido, Dni, Telefono, Email, Direccion, Sexo, MotivoConsulta) VALUES
('Ana', 'García', '45678912', '987111222', 'ana@mail.com', 'Av. Siempre Viva 123', 'Femenino', 'Ansiedad generalizada'),
('Carlos', 'Ramírez', '45123456', '987333444', 'carlos@mail.com', 'Jr. Los Álamos 456', 'Masculino', 'Estrés laboral'),
('Lucía', 'Torres', '45987654', '987555666', 'lucia@mail.com', 'Calle Las Flores 789', 'Femenino', 'Duelo por pérdida'),
('Miguel', 'Sánchez', '45777333', '987777888', 'miguel@mail.com', 'Av. Central 321', 'Masculino', 'Baja autoestima');

INSERT INTO Citas (IdPaciente, Fecha, Hora, Estado, Observacion) VALUES
(1, date('now'), '10:00', 'Pendiente', 'Primera sesión'),
(2, date('now'), '11:00', 'Pendiente', 'Seguimiento'),
(3, date('now', '+1 day'), '09:00', 'Pendiente', 'Evaluación inicial'),
(4, date('now', '+2 day'), '15:00', 'Pendiente', 'Sesión de prueba');

INSERT INTO Expedientes (IdPaciente, Titulo, Notas, Diagnostico) VALUES
(1, 'Primera consulta', 'Paciente refiere episodios de ansiedad frecuentes.', 'Trastorno de ansiedad generalizada (F41.1)'),
(2, 'Sesión de control', 'Refiere mejoría con técnicas de respiración.', 'Estrés laboral (Z73.0)');

INSERT INTO Pagos (IdPaciente, Fecha, Monto, Metodo, Concepto) VALUES
(1, date('now'), 80.00, 'Efectivo', 'Sesión 1 - Terapia individual'),
(2, date('now'), 80.00, 'Yape/Plin', 'Sesión 1 - Terapia individual'),
(3, date('now'), 100.00, 'Transferencia', 'Evaluación inicial'),
(4, date('now'), 120.00, 'Tarjeta', 'Sesión de pareja');