using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ProductosReportApp
{
    public class DatabaseInitializer
    {
        private const string ConnectionStringEngine = @"Server=(localdb)\mssqllocaldb;Integrated Security=true;Encrypt=Optional;";
        private const string ConnectionStringDb = @"Server=(localdb)\mssqllocaldb;Database=ProductosReportDB;Integrated Security=true;Encrypt=Optional;";

        public static void Initialize()
        {
            // 1. Nos aseguramos de crear la base de datos si no existe
            using (var connection = new SqlConnection(ConnectionStringEngine))
            {
                connection.Open();
                var createDbQuery = @"
                    IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ProductosReportDB')
                    BEGIN
                        CREATE DATABASE ProductosReportDB;
                    END;";
                using (var command = new SqlCommand(createDbQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            // 2. Nos conectamos a la base de datos recién creada/existente para crear la tabla
            using (var connection = new SqlConnection(ConnectionStringDb))
            {
                connection.Open();

                var createTableQuery = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Productos' and xtype='U')
                    BEGIN
                        CREATE TABLE Productos (
                            Id INT PRIMARY KEY IDENTITY(1,1),
                            Nombre NVARCHAR(100) NOT NULL,
                            Precio FLOAT NOT NULL,
                            Categoria NVARCHAR(50) NOT NULL,
                            Stock INT NOT NULL
                        )
                    END;";

                using (var command = new SqlCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Insert seed data if empty
                var checkQuery = "SELECT COUNT(*) FROM Productos;";
                using (var command = new SqlCommand(checkQuery, connection))
                {
                    var result = command.ExecuteScalar();
                    int count = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    if (count == 0)
                    {
                        var insertQuery = @"
                            INSERT INTO Productos (Nombre, Precio, Categoria, Stock) VALUES 
                            ('Laptop Dell', 1200.50, 'Electrónica', 10),
                            ('Monitor LG', 300.75, 'Electrónica', 25),
                            ('Teclado Mecánico', 85.00, 'Periféricos', 50),
                            ('Mouse Gamer', 45.30, 'Periféricos', 100),
                            ('Silla Ergonómica', 250.00, 'Oficina', 15),
                            ('Escritorio Pro', 450.00, 'Oficina', 5);";

                        using (var insertCommand = new SqlCommand(insertQuery, connection))
                        {
                            insertCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public static List<Producto> GetProductos(string? categoria = null)
        {
            var productos = new List<Producto>();
            using (var connection = new SqlConnection(ConnectionStringDb))
            {
                connection.Open();
                var query = "SELECT Nombre, Precio, Categoria, Stock FROM Productos";
                if (!string.IsNullOrEmpty(categoria) && categoria != "Todas")
                {
                    query += " WHERE Categoria = @categoria";
                }

                using (var command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(categoria) && categoria != "Todas")
                    {
                        command.Parameters.AddWithValue("@categoria", categoria);
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                Nombre = reader.GetString(0),
                                Precio = reader.GetDouble(1),
                                Categoria = reader.GetString(2),
                                Stock = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }
            return productos;
        }

        public static List<string> GetCategorias()
        {
            var categorias = new List<string> { "Todas" };
            using (var connection = new SqlConnection(ConnectionStringDb))
            {
                connection.Open();
                var query = "SELECT DISTINCT Categoria FROM Productos";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categorias.Add(reader.GetString(0));
                    }
                }
            }
            return categorias;
        }
    }

    public class Producto
    {
        public string Nombre { get; set; } = string.Empty;
        public double Precio { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Stock { get; set; }
    }
}
