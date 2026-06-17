using System;

namespace Practico.Starter.Datos
{
    public interface IAccesoDatos
    {
        void CrearEstructura();
        void InsertarDatosPrueba();
        void EjecutarOperaciones();
        void DemostrarRollback();
    }
}