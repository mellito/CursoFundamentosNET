using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventarioApp.src.Models;

namespace InventarioApp.src.Repositories
{
    public interface IProductoRepository
    {
        void Agregar(Producto producto);
        Producto? ObtenerProId(int id);
        IEnumerable<Producto> ObtenerTodos();
        bool Actualizar(Producto producto);
        bool Eliminar(int id);
        int Cantidad { get; }
    }
}