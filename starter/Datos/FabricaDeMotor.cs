using System;

namespace Practico.Starter.Datos
{
    public static class FabricaDeMotor
    {
        public static IAccesoDatos Crear(Motor motor)
        {
            string connectionString;

            switch (motor)
            {
                case Motor.Postgres:
                    connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=postgres";
                    return new AccesoPostgres(connectionString);

                case Motor.SqlServer:
                    connectionString = "Server=localhost,1433;User Id=sa;Password=Curso.NET2026;Database=master;TrustServerCertificate=True";
                    return new AccesoSqlServer(connectionString);

                case Motor.MySql:
                    connectionString = "Server=localhost;Port=3306;User=root;Password=Curso.NET2026;";
                    return new AccesoMySql(connectionString);

                default:
                    throw new ArgumentException("Motor no soportado.");
            }
        }
    }
}