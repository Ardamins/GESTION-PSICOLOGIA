using System;
using System.Data.SQLite;
using System.IO;

namespace GESTIONES.Clases
{
    public class Conexion
    {
        // Ruta FIJA, independiente de bin\Debug o bin\Release
        public static readonly string RutaDb = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GestionesPsicologia", "PsicologiaDB.db");

        private static readonly string cadena =
            $"Data Source={RutaDb};Version=3;Foreign Keys=True;";

        public static SQLiteConnection Obtener()
        {
            return new SQLiteConnection(cadena);
        }

        public static bool Probar(out string error)
        {
            error = "";
            try { using (var cn = Obtener()) { cn.Open(); return true; } }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        private static void Ejecutar(SQLiteConnection cn, SQLiteTransaction tx, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, cn, tx))
                cmd.ExecuteNonQuery();
        }

        private static long Contar(SQLiteConnection cn, string tabla)
        {
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM " + tabla, cn))
                return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public static string ResumenConteos()
        {
            using (var cn = Obtener())
            {
                cn.Open();
                return
                    "Usuarios: " + Contar(cn, "Usuarios") + "\n" +
                    "Pacientes: " + Contar(cn, "Pacientes") + "\n" +
                    "Citas: " + Contar(cn, "Citas") + "\n" +
                    "Expedientes: " + Contar(cn, "Expedientes") + "\n" +
                    "Pagos: " + Contar(cn, "Pagos");
            }
        }

        public static void InicializarBaseDatos()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RutaDb));

            using (var cn = Obtener())
            {
                cn.Open();

                using (var tx = cn.BeginTransaction())
                {
                    // 1) Tablas (una por una)
                    Ejecutar(cn, tx, @"
CREATE TABLE IF NOT EXISTS Usuarios (
    IdUsuario INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Usuario TEXT NOT NULL UNIQUE,
    Clave TEXT NOT NULL,
    Rol TEXT NOT NULL DEFAULT 'Psicologo',
    Activo INTEGER NOT NULL DEFAULT 1,
    FechaAlta TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);");

                    Ejecutar(cn, tx, @"
CREATE TABLE IF NOT EXISTS Pacientes (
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
);");

                    Ejecutar(cn, tx, @"
CREATE TABLE IF NOT EXISTS Citas (
    IdCita INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    Hora TEXT NOT NULL,
    Duracion INTEGER NOT NULL DEFAULT 60,
    Estado TEXT NOT NULL DEFAULT 'Pendiente',
    Observacion TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente) ON DELETE CASCADE
);");

                    Ejecutar(cn, tx, @"
CREATE TABLE IF NOT EXISTS Expedientes (
    IdExpediente INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    Fecha TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Titulo TEXT NOT NULL,
    Notas TEXT,
    Diagnostico TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente) ON DELETE CASCADE
);");

                    Ejecutar(cn, tx, @"
CREATE TABLE IF NOT EXISTS Pagos (
    IdPago INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    Fecha TEXT NOT NULL DEFAULT CURRENT_DATE,
    Monto REAL NOT NULL,
    Metodo TEXT NOT NULL DEFAULT 'Efectivo',
    Concepto TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente) ON DELETE CASCADE
);");

                    // 2) Usuario admin (independiente de los pacientes)
                    if (Contar(cn, "Usuarios") == 0)
                    {
                        Ejecutar(cn, tx, @"
INSERT INTO Usuarios (Nombre, Usuario, Clave, Rol)
VALUES ('Dr. Cinnamon', 'admin', '1234', 'Psicologo');");
                    }

                    // 3) Datos de ejemplo
                    if (Contar(cn, "Pacientes") == 0)
                    {
                        Ejecutar(cn, tx, @"
INSERT INTO Pacientes (Nombre, Apellido, Dni, Telefono, Email, Direccion, Sexo, MotivoConsulta) VALUES
('Ana', 'García', '45678912', '987111222', 'ana@mail.com', 'Av. Siempre Viva 123', 'Femenino', 'Ansiedad generalizada'),
('Carlos', 'Ramírez', '45123456', '987333444', 'carlos@mail.com', 'Jr. Los Álamos 456', 'Masculino', 'Estrés laboral'),
('Lucía', 'Torres', '45987654', '987555666', 'lucia@mail.com', 'Calle Las Flores 789', 'Femenino', 'Duelo por pérdida'),
('Miguel', 'Sánchez', '45777333', '987777888', 'miguel@mail.com', 'Av. Central 321', 'Masculino', 'Baja autoestima');");

                        Ejecutar(cn, tx, @"
INSERT INTO Citas (IdPaciente, Fecha, Hora, Estado, Observacion)
SELECT IdPaciente, date('now'), '10:00', 'Pendiente', 'Primera sesión' FROM Pacientes WHERE Dni='45678912';
INSERT INTO Citas (IdPaciente, Fecha, Hora, Estado, Observacion)
SELECT IdPaciente, date('now'), '11:00', 'Pendiente', 'Seguimiento' FROM Pacientes WHERE Dni='45123456';
INSERT INTO Citas (IdPaciente, Fecha, Hora, Estado, Observacion)
SELECT IdPaciente, date('now','+1 day'), '09:00', 'Pendiente', 'Evaluación inicial' FROM Pacientes WHERE Dni='45987654';
INSERT INTO Citas (IdPaciente, Fecha, Hora, Estado, Observacion)
SELECT IdPaciente, date('now','+2 day'), '15:00', 'Pendiente', 'Sesión de prueba' FROM Pacientes WHERE Dni='45777333';");

                        Ejecutar(cn, tx, @"
INSERT INTO Expedientes (IdPaciente, Titulo, Notas, Diagnostico)
SELECT IdPaciente, 'Primera consulta', 'Paciente refiere episodios de ansiedad frecuentes.', 'Trastorno de ansiedad generalizada (F41.1)' FROM Pacientes WHERE Dni='45678912';
INSERT INTO Expedientes (IdPaciente, Titulo, Notas, Diagnostico)
SELECT IdPaciente, 'Sesión de control', 'Refiere mejoría con técnicas de respiración.', 'Estrés laboral (Z73.0)' FROM Pacientes WHERE Dni='45123456';");

                        Ejecutar(cn, tx, @"
INSERT INTO Pagos (IdPaciente, Fecha, Monto, Metodo, Concepto)
SELECT IdPaciente, date('now'), 80.00, 'Efectivo', 'Sesión 1 - Terapia individual' FROM Pacientes WHERE Dni='45678912';
INSERT INTO Pagos (IdPaciente, Fecha, Monto, Metodo, Concepto)
SELECT IdPaciente, date('now'), 80.00, 'Yape/Plin', 'Sesión 1 - Terapia individual' FROM Pacientes WHERE Dni='45123456';
INSERT INTO Pagos (IdPaciente, Fecha, Monto, Metodo, Concepto)
SELECT IdPaciente, date('now'), 100.00, 'Transferencia', 'Evaluación inicial' FROM Pacientes WHERE Dni='45987654';
INSERT INTO Pagos (IdPaciente, Fecha, Monto, Metodo, Concepto)
SELECT IdPaciente, date('now'), 120.00, 'Tarjeta', 'Sesión de pareja' FROM Pacientes WHERE Dni='45777333';");
                    }

                    tx.Commit();
                }
            }
        }
    }
}