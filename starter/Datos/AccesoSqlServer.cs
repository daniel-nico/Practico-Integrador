using System;
using Microsoft.Data.SqlClient;
using Practico.Starter.Dominio;

namespace Practico.Starter.Datos
{
    public class AccesoSqlServer : IAccesoDatos
    {
        private readonly string _connectionString;

        public AccesoSqlServer(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ==========================================
        // RF2: CREAR ESTRUCTURA (SQL Server)
        // ==========================================
        public void CrearEstructura()
        {
            string cbSistema = "Server=localhost,1433;User Id=sa;Password=Curso.NET2026;Database=master;TrustServerCertificate=True";

            using (var connSistema = new SqlConnection(cbSistema))
            {
                connSistema.Open();
                string createDbSql = @"
                    IF DB_ID('practico') IS NULL 
                    BEGIN
                        CREATE DATABASE practico;
                    END";

                using (var cmdDb = new SqlCommand(createDbSql, connSistema))
                {
                    cmdDb.ExecuteNonQuery();
                    Console.WriteLine("Base 'practico' creada (o ya existía).");
                }
            }

            string cbPractico = "Server=localhost,1433;User Id=sa;Password=Curso.NET2026;Database=practico;TrustServerCertificate=True";

            using (var conn = new SqlConnection(cbPractico))
            {
                conn.Open();
                string ddlSql = @"
                    IF OBJECT_ID('detalle_pedido', 'U') IS NOT NULL DROP TABLE detalle_pedido;
                    IF OBJECT_ID('pedidos', 'U') IS NOT NULL DROP TABLE pedidos;
                    IF OBJECT_ID('productos', 'U') IS NOT NULL DROP TABLE productos;
                    IF OBJECT_ID('clientes', 'U') IS NOT NULL DROP TABLE clientes;
                    IF OBJECT_ID('categorias', 'U') IS NOT NULL DROP TABLE categorias;

                    CREATE TABLE categorias (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        nombre VARCHAR(100) NOT NULL
                    );

                    CREATE TABLE clientes (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        nombre VARCHAR(100) NOT NULL,
                        email VARCHAR(150) NOT NULL
                    );

                    CREATE TABLE productos (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        nombre VARCHAR(100) NOT NULL,
                        precio DECIMAL(10, 2) NOT NULL,
                        stock INT NOT NULL,
                        categoria_id INT NOT NULL,
                        CONSTRAINT fk_productos_categorias FOREIGN KEY (categoria_id) REFERENCES categorias(id)
                    );

                    CREATE TABLE pedidos (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        cliente_id INT NOT NULL,
                        fecha DATETIME NOT NULL,
                        CONSTRAINT fk_pedidos_clientes FOREIGN KEY (cliente_id) REFERENCES clientes(id)
                    );

                    CREATE TABLE detalle_pedido (
                        pedido_id INT NOT NULL,
                        producto_id INT NOT NULL,
                        cantidad INT NOT NULL,
                        precio_unitario DECIMAL(10, 2) NOT NULL,
                        PRIMARY KEY (pedido_id, producto_id),
                        CONSTRAINT fk_detalle_pedidos FOREIGN KEY (pedido_id) REFERENCES pedidos(id),
                        CONSTRAINT fk_detalle_productos FOREIGN KEY (producto_id) REFERENCES productos(id)
                    );
                ";

                using (var cmdDDL = new SqlCommand(ddlSql, conn))
                {
                    cmdDDL.ExecuteNonQuery();
                    Console.WriteLine("Estructura (5 tablas) creada.");
                }
            }
        }

        // ==========================================
        // RF3: INSERTAR DATOS DE PRUEBA (SQL Server)
        // ==========================================
        public void InsertarDatosPrueba()
        {
            string cbPractico = "Server=localhost,1433;User Id=sa;Password=Curso.NET2026;Database=practico;TrustServerCertificate=True";

            using (var conn = new SqlConnection(cbPractico))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        int catElectronicaId, catLibrosId, catHogarId;
                        string sqlCat = "INSERT INTO categorias (nombre) VALUES (@nombre); SELECT SCOPE_IDENTITY();";

                        using (var cmd = new SqlCommand(sqlCat, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Electrónica");
                            catElectronicaId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlCat, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Libros");
                            catLibrosId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlCat, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Hogar");
                            catHogarId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        int prodNotebookId, prodMouseId, prodTecladoId, prodLibroId, prodLamparaId;
                        string sqlProd = "INSERT INTO productos (nombre, precio, stock, categoria_id) VALUES (@nombre, @precio, @stock, @categoria_id); SELECT SCOPE_IDENTITY();";

                        using (var cmd = new SqlCommand(sqlProd, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Notebook 14\"");
                            cmd.Parameters.AddWithValue("@precio", 850000.00m);
                            cmd.Parameters.AddWithValue("@stock", 10);
                            cmd.Parameters.AddWithValue("@categoria_id", catElectronicaId);
                            prodNotebookId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlProd, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Mouse inalámbrico");
                            cmd.Parameters.AddWithValue("@precio", 12000.00m);
                            cmd.Parameters.AddWithValue("@stock", 50);
                            cmd.Parameters.AddWithValue("@categoria_id", catElectronicaId);
                            prodMouseId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlProd, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Teclado mecánico");
                            cmd.Parameters.AddWithValue("@precio", 35000.00m);
                            cmd.Parameters.AddWithValue("@stock", 30);
                            cmd.Parameters.AddWithValue("@categoria_id", catElectronicaId);
                            prodTecladoId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlProd, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Clean Code");
                            cmd.Parameters.AddWithValue("@precio", 28000.00m);
                            cmd.Parameters.AddWithValue("@stock", 15);
                            cmd.Parameters.AddWithValue("@categoria_id", catLibrosId);
                            prodLibroId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlProd, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Lámpara LED escritorio");
                            cmd.Parameters.AddWithValue("@precio", 15000.00m);
                            cmd.Parameters.AddWithValue("@stock", 20);
                            cmd.Parameters.AddWithValue("@categoria_id", catHogarId);
                            prodLamparaId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        int cliente1Id, cliente2Id;
                        string sqlCli = "INSERT INTO clientes (nombre, email) VALUES (@nombre, @email); SELECT SCOPE_IDENTITY();";

                        using (var cmd = new SqlCommand(sqlCli, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "Juan Pérez");
                            cmd.Parameters.AddWithValue("@email", "juan.perez@email.com");
                            cliente1Id = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(sqlCli, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@nombre", "María Lopez");
                            cmd.Parameters.AddWithValue("@email", "maria.lopez@email.com");
                            cliente2Id = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string sqlPed = "INSERT INTO pedidos (cliente_id, fecha) VALUES (@cliente_id, @fecha); SELECT SCOPE_IDENTITY();";
                        string sqlDet = "INSERT INTO detalle_pedido (pedido_id, producto_id, cantidad, precio_unitario) VALUES (@pedido_id, @producto_id, @cantidad, @precio_unitario);";

                        int pedido1Id;
                        using (var cmd = new SqlCommand(sqlPed, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@cliente_id", cliente1Id);
                            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                            pedido1Id = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (var cmd = new SqlCommand(sqlDet, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pedido_id", pedido1Id); cmd.Parameters.AddWithValue("@producto_id", prodMouseId);
                            cmd.Parameters.AddWithValue("@cantidad", 2); cmd.Parameters.AddWithValue("@precio_unitario", 12000.00m);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(sqlDet, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pedido_id", pedido1Id); cmd.Parameters.AddWithValue("@producto_id", prodNotebookId);
                            cmd.Parameters.AddWithValue("@cantidad", 1); cmd.Parameters.AddWithValue("@precio_unitario", 850000.00m);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(sqlDet, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pedido_id", pedido1Id); cmd.Parameters.AddWithValue("@producto_id", prodTecladoId);
                            cmd.Parameters.AddWithValue("@cantidad", 1); cmd.Parameters.AddWithValue("@precio_unitario", 35000.00m);
                            cmd.ExecuteNonQuery();
                        }

                        int pedido2Id;
                        using (var cmd = new SqlCommand(sqlPed, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@cliente_id", cliente2Id);
                            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                            pedido2Id = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (var cmd = new SqlCommand(sqlDet, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pedido_id", pedido2Id); cmd.Parameters.AddWithValue("@producto_id", prodLibroId);
                            cmd.Parameters.AddWithValue("@cantidad", 1); cmd.Parameters.AddWithValue("@precio_unitario", 28000.00m);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(sqlDet, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pedido_id", pedido2Id); cmd.Parameters.AddWithValue("@producto_id", prodLamparaId);
                            cmd.Parameters.AddWithValue("@cantidad", 3); cmd.Parameters.AddWithValue("@precio_unitario", 15000.00m);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        Console.WriteLine("Datos de prueba insertados (commit).");
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // ==========================================
        // RF4: EJECUTAR OPERACIONES (SQL Server)
        // ==========================================
        public void EjecutarOperaciones()
        {
            string cbPractico = "Server=localhost,1433;User Id=sa;Password=Curso.NET2026;Database=practico;TrustServerCertificate=True";

            using (var conn = new SqlConnection(cbPractico))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        Console.WriteLine("[C1] Productos con su categoría:");
                        string sqlC1 = @"
                            SELECT p.id, p.nombre, p.precio, c.nombre as categoria 
                            FROM productos p 
                            INNER JOIN categorias c ON p.categoria_id = c.id 
                            ORDER BY p.id;";

                        using (var cmd = new SqlCommand(sqlC1, conn, trans))
                        {
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    Console.WriteLine($"#{reader.GetInt32(0)} {reader.GetString(1)} ${reader.GetDecimal(2):F2} [{reader.GetString(3)}]");
                                }
                            }
                        }

                        Console.WriteLine("\n[C2] Detalle y total del pedido #1:");
                        string sqlC2Detalle = @"
                            SELECT pr.nombre, dp.cantidad, dp.precio_unitario, (dp.cantidad * dp.precio_unitario) as subtotal
                            FROM detalle_pedido dp
                            INNER JOIN productos pr ON dp.producto_id = pr.id
                            WHERE dp.pedido_id = 1;";

                        using (var cmd = new SqlCommand(sqlC2Detalle, conn, trans))
                        {
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    Console.WriteLine($"{reader.GetString(0)} x{reader.GetInt32(1)} @ ${reader.GetDecimal(2):F2} = ${reader.GetDecimal(3):F2}");
                                }
                            }
                        }

                        string sqlC2Total = "SELECT SUM(cantidad * precio_unitario) FROM detalle_pedido WHERE pedido_id = 1;";
                        using (var cmd = new SqlCommand(sqlC2Total, conn, trans))
                        {
                            decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                            Console.WriteLine($"TOTAL pedido #1: ${total:F2}");
                        }

                        string sqlU1 = "UPDATE productos SET precio = precio * @porcentaje WHERE categoria_id = @catId;";
                        int filasActualizadas = 0;
                        using (var cmd = new SqlCommand(sqlU1, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@porcentaje", 1.10m);
                            cmd.Parameters.AddWithValue("@catId", 1);
                            filasActualizadas = cmd.ExecuteNonQuery();
                        }
                        Console.WriteLine($"\n[U1] Subí 10% precios de categoría #1 -> {filasActualizadas} filas.");

                        string sqlD1 = "DELETE FROM detalle_pedido WHERE pedido_id = @pedId AND producto_id = @prodId;";
                        int filasBorradas = 0;
                        using (var cmd = new SqlCommand(sqlD1, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pedId", 1);
                            cmd.Parameters.AddWithValue("@prodId", 2);
                            filasBorradas = cmd.ExecuteNonQuery();
                        }
                        Console.WriteLine($"[D1] Borré línea (pedido 1, producto 2) -> {filasBorradas} filas.");

                        trans.Commit();
                        Console.WriteLine("Operaciones confirmadas (commit).");
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // ==========================================
        // RF5: DEMOSTRAR ROLLBACK (SQL Server)
        // ==========================================
        public void DemostrarRollback()
        {
            string cbPractico = "Server=localhost,1433;User Id=sa;Password=Curso.NET2026;Database=practico;TrustServerCertificate=True";

            using (var conn = new SqlConnection(cbPractico))
            {
                conn.Open();

                decimal precioAntes = 0;
                string sqlConsultar = "SELECT precio FROM productos WHERE id = 1;";
                using (var cmd = new SqlCommand(sqlConsultar, conn))
                {
                    precioAntes = Convert.ToDecimal(cmd.ExecuteScalar());
                }
                Console.WriteLine($"Precio del producto #1 ANTES: ${precioAntes:F2}");

                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlUpdate = "UPDATE productos SET precio = 1.00 WHERE id = 1;";
                        using (var cmd = new SqlCommand(sqlUpdate, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        Console.WriteLine("UPDATE aplicado (precio -> 1) dentro de la transacción.");

                        throw new InvalidOperationException("Algo salió mal en el servidor de base de datos.");
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Console.WriteLine($"Excepción capturada -> ROLLBACK. (Error simulado: {ex.Message})");
                    }
                }

                decimal precioDespues = 0;
                using (var cmd = new SqlCommand(sqlConsultar, conn))
                {
                    precioDespues = Convert.ToDecimal(cmd.ExecuteScalar());
                }
                Console.WriteLine($"Precio del producto #1 DESPUÉS: ${precioDespues:F2}");

                if (precioAntes == precioDespues)
                {
                    Console.WriteLine("OK: el rollback funcionó, el dato NO cambió.");
                }
                else
                {
                    Console.WriteLine("ERROR: El rollback falló.");
                }
            }
        }
    }
}