using System;
using Practico.Starter.Datos;

namespace Practico.Starter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Motor? motorSeleccionado = null;

            if (args.Length > 0)
            {
                string argumento = args[0].ToLower();
                motorSeleccionado = argumento switch
                {
                    "postgres" => Motor.Postgres,
                    "sqlserver" => Motor.SqlServer,
                    "mysql" => Motor.MySql,
                    _ => null
                };

                if (motorSeleccionado == null)
                {
                    Console.WriteLine("Argumento no válido. Use: postgres, sqlserver o mysql.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("===== SELECCIÓN DE MOTOR DE BASE DE DATOS =====");
                Console.WriteLine("1. PostgreSQL");
                Console.WriteLine("2. SQL Server");
                Console.WriteLine("3. MySQL");
                Console.Write("Elija una opción: ");

                string opcion = Console.ReadLine();
                motorSeleccionado = opcion switch
                {
                    "1" => Motor.Postgres,
                    "2" => Motor.SqlServer,
                    "3" => Motor.MySql,
                    _ => null
                };

                if (motorSeleccionado == null)
                {
                    Console.WriteLine("Opción incorrecta. Saliendo del programa.");
                    return;
                }
            }

            try
            {
                Console.Clear();
                Console.WriteLine($"MOTOR: {motorSeleccionado}\n");

                IAccesoDatos acceso = FabricaDeMotor.Crear(motorSeleccionado.Value);

                Console.WriteLine("RF2\nCrear estructura");
                acceso.CrearEstructura();

                Console.WriteLine("\nRF3 Insertar datos de prueba");
                acceso.InsertarDatosPrueba();

                Console.WriteLine("\nRF4\nEjecutar operaciones (C1, C2, U1, D1)");
                acceso.EjecutarOperaciones();

                Console.WriteLine("\nRF5\nDemostrar rollback");
                acceso.DemostrarRollback();

                Console.WriteLine($"\n=====\nFIN ({motorSeleccionado}) =====");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR OCURRIDO]: {ex.Message}");
            }
        }
    }
}