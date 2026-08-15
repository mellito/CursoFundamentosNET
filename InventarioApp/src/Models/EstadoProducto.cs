using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.src.Models
{
    public enum EstadoProducto
    {
        /// <summary>
        ///  Disponible para venta.
        /// </summary>
        Activo,
        /// <summary>
        /// Temporalmente fuera de disponibilidad.
        /// </summary>
        Inactivo,
        /// <summary>
        /// Retirado permanentemente del catalogo.
        /// </summary>
        Descontinuado
    }
}