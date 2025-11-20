using Microsoft.Data.Sqlite;

string connectionString = "Data Source=tempo.db";

// Crear tabla si no existe
using (var con = new SqliteConnection(connectionString))
{
    con.Open();
    var cmd = con.CreateCommand();
    cmd.CommandText =
    @"
    CREATE TABLE IF NOT EXISTS Empleado (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        NombreCompleto TEXT,
        Departamento TEXT,
        Posicion TEXT,
        Activo INTEGER
    );

    CREATE TABLE IF NOT EXISTS Fichaje (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        EmpleadoId INTEGER,
        HoraEntrada TEXT,
        HoraSalida TEXT
    );
    ";
    cmd.ExecuteNonQuery();
}

// MÉTODOS
void CrearEmpleado()
{
    Console.Write("Nombre completo: ");
    string nombre = Console.ReadLine();

    Console.Write("Departamento: ");
    string dep = Console.ReadLine();

    Console.Write("Posición: ");
    string pos = Console.ReadLine();

    using var con = new SqliteConnection(connectionString);
    con.Open();
    var cmd = con.CreateCommand();
    cmd.CommandText =
    @"INSERT INTO Empleado (NombreCompleto, Departamento, Posicion, Activo)
      VALUES ($n, $d, $p, 1)";

    cmd.Parameters.AddWithValue("$n", nombre);
    cmd.Parameters.AddWithValue("$d", dep);
    cmd.Parameters.AddWithValue("$p", pos);

    cmd.ExecuteNonQuery();

    Console.WriteLine("Empleado creado correctamente.");
}

void VerEmpleados()
{
    using var con = new SqliteConnection(connectionString);
    con.Open();
    var cmd = con.CreateCommand();
    cmd.CommandText = "SELECT * FROM Empleado";

    var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        Console.WriteLine($"{reader["Id"]} - {reader["NombreCompleto"]} | {reader["Departamento"]} | {(Convert.ToInt32(reader["Activo"]) == 1 ? "Activo" : "Inactivo")}");
    }
}

void ActualizarEmpleado()
{
    Console.Write("ID del empleado: ");
    int id = int.Parse(Console.ReadLine());

    Console.Write("Nuevo Departamento: ");
    string dep = Console.ReadLine();

    using var con = new SqliteConnection(connectionString);
    con.Open();
    var cmd = con.CreateCommand();
    cmd.CommandText = "UPDATE Empleado SET Departamento = $d WHERE Id = $id";

    cmd.Parameters.AddWithValue("$d", dep);
    cmd.Parameters.AddWithValue("$id", id);

    cmd.ExecuteNonQuery();

    Console.WriteLine("Empleado actualizado.");
}

void DesactivarEmpleado()
{
    Console.Write("ID del empleado: ");
    int id = int.Parse(Console.ReadLine());

    using var con = new SqliteConnection(connectionString);
    con.Open();
    var cmd = con.CreateCommand();
    cmd.CommandText = "UPDATE Empleado SET Activo = 0 WHERE Id = $id";

    cmd.Parameters.AddWithValue("$id", id);

    cmd.ExecuteNonQuery();

    Console.WriteLine("Empleado desactivado.");
}

void RegistrarEntrada()
{
    Console.Write("ID empleado: ");
    int id = int.Parse(Console.ReadLine());

    using var con = new SqliteConnection(connectionString);
    con.Open();
    var cmd = con.CreateCommand();
    cmd.CommandText =
    @"INSERT INTO Fichaje (EmpleadoId, HoraEntrada)
      VALUES ($id, $entrada)";

    cmd.Parameters.AddWithValue("$id", id);
    cmd.Parameters.AddWithValue("$entrada", DateTime.Now.ToString());

    cmd.ExecuteNonQuery();

    Console.WriteLine("Entrada registrada.");
}

void RegistrarSalida()
{
    Console.Write("ID empleado: ");
    int id = int.Parse(Console.ReadLine());

    using var con = new SqliteConnection(connectionString);
    con.Open();

    // Obtener el último fichaje sin salida
    var cmdGet = con.CreateCommand();
    cmdGet.CommandText =
    @"SELECT Id FROM Fichaje
      WHERE EmpleadoId = $id AND HoraSalida IS NULL
      ORDER BY Id DESC LIMIT 1";

    cmdGet.Parameters.AddWithValue("$id", id);

    object result = cmdGet.ExecuteScalar();

    if (result != null)
    {
        int fichajeId = Convert.ToInt32(result);

        var cmdUpdate = con.CreateCommand();
        cmdUpdate.CommandText =
        @"UPDATE Fichaje SET HoraSalida = $salida WHERE Id = $fid";

        cmdUpdate.Parameters.AddWithValue("$salida", DateTime.Now.ToString());
        cmdUpdate.Parameters.AddWithValue("$fid", fichajeId);

        cmdUpdate.ExecuteNonQuery();

        Console.WriteLine("Salida registrada.");
    }
    else
    {
        Console.WriteLine("No hay entrada previa registrada.");
    }
}

void GenerarReporte()
{
    Console.Write("Mes (1-12): ");
    int mes = int.Parse(Console.ReadLine());

    Console.Write("Año: ");
    int año = int.Parse(Console.ReadLine());

    using var con = new SqliteConnection(connectionString);
    con.Open();

    Console.WriteLine("\n=== REPORTE MENSUAL ===");

    var cmdEmp = con.CreateCommand();
    cmdEmp.CommandText = "SELECT Id, NombreCompleto FROM Empleado WHERE Activo = 1";

    var readerEmp = cmdEmp.ExecuteReader();
    while (readerEmp.Read())
    {
        int empId = Convert.ToInt32(readerEmp["Id"]);
        string nombre = readerEmp["NombreCompleto"].ToString();

        var cmdF = con.CreateCommand();
        cmdF.CommandText =
        @"SELECT HoraEntrada, HoraSalida FROM Fichaje
          WHERE EmpleadoId = $id";

        cmdF.Parameters.AddWithValue("$id", empId);

        var rF = cmdF.ExecuteReader();

        int dias = 0;
        double horas = 0;

        while (rF.Read())
        {
            DateTime entrada = DateTime.Parse(rF["HoraEntrada"].ToString());
            if (entrada.Month == mes && entrada.Year == año)
            {
                dias++;
                if (rF["HoraSalida"] != DBNull.Value)
                {
                    DateTime salida = DateTime.Parse(rF["HoraSalida"].ToString());
                    horas += (salida - entrada).TotalHours;
                }
            }
        }

        Console.WriteLine($"\nEmpleado: {nombre}");
        Console.WriteLine($"Días trabajados: {dias}");
        Console.WriteLine($"Horas trabajadas: {horas:F2}");
    }
}

// MENÚ
while (true)
{
    Console.WriteLine("\n=== TEMPOCONTROL ===");
    Console.WriteLine("1. Crear empleado");
    Console.WriteLine("2. Ver empleados");
    Console.WriteLine("3. Actualizar empleado");
    Console.WriteLine("4. Desactivar empleado");
    Console.WriteLine("5. Registrar entrada");
    Console.WriteLine("6. Registrar salida");
    Console.WriteLine("7. Generar reporte mensual");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione: ");

    string op = Console.ReadLine();

    switch (op)
    {
        case "1": CrearEmpleado(); break;
        case "2": VerEmpleados(); break;
        case "3": ActualizarEmpleado(); break;
        case "4": DesactivarEmpleado(); break;
        case "5": RegistrarEntrada(); break;
        case "6": RegistrarSalida(); break;
        case "7": GenerarReporte(); break;
        case "0": return;
        default: Console.WriteLine("Opción inválida"); break;
    }
}
