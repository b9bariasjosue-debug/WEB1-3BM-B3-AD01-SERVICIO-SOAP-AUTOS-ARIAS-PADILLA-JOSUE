using AutosSOAP.Data;
using AutosSOAP.Models;
using Microsoft.EntityFrameworkCore;

namespace AutosSOAP.Services
{
    public class AutoService : IAutoService
    {
        private readonly AutosDBContext _autosDBContext;

        public AutoService(AutosDBContext autosDBContext)
        {
            _autosDBContext = autosDBContext;
        }

        public List<Categoria> ObtenerCategorias()
        {
            return _autosDBContext.Categorias
                .AsNoTracking()
                .ToList();
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            return _autosDBContext.Vehiculos
                .AsNoTracking()
                .ToList();
        }

        public Vehiculo? ObtenerVehiculo(int id)
        {
            return _autosDBContext.Vehiculos
                .AsNoTracking()
                .FirstOrDefault(v => v.IdVehiculo == id);
        }

        public Vehiculo? AgregarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo == null)
            {
                throw new ArgumentNullException(nameof(vehiculo));
            }

            _autosDBContext.Vehiculos.Add(vehiculo);
            _autosDBContext.SaveChanges();

            return vehiculo;
        }

        public Vehiculo? ActualizarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo == null)
            {
                throw new ArgumentNullException(nameof(vehiculo));
            }

            var vehiculoExistente = _autosDBContext.Vehiculos
                .FirstOrDefault(v => v.IdVehiculo == vehiculo.IdVehiculo);

            if (vehiculoExistente == null)
            {
                return null;
            }

            vehiculoExistente.Placa = vehiculo.Placa;
            vehiculoExistente.Marca = vehiculo.Marca;
            vehiculoExistente.Modelo = vehiculo.Modelo;
            vehiculoExistente.Anio = vehiculo.Anio;
            vehiculoExistente.Precio = vehiculo.Precio;
            vehiculoExistente.Estado = vehiculo.Estado;
            vehiculoExistente.IdCategoria = vehiculo.IdCategoria;

            _autosDBContext.SaveChanges();

            return vehiculoExistente;
        }

        public bool EliminarVehiculo(int id)
        {
            var vehiculo = _autosDBContext.Vehiculos
                .FirstOrDefault(v => v.IdVehiculo == id);

            if (vehiculo == null)
            {
                return false;
            }

            _autosDBContext.Vehiculos.Remove(vehiculo);
            _autosDBContext.SaveChanges();

            return true;
        }

        public List<Vehiculo> ObtenerVehiculosPorMarca(string marca)
        {
            return _autosDBContext.Vehiculos
                .AsNoTracking()
                .Where(v => v.Marca.Contains(marca))
                .ToList();
        }

        public List<Vehiculo> ObtenerVehiculosPorCategoria(int idCategoria)
        {
            return _autosDBContext.Vehiculos
                .AsNoTracking()
                .Where(v => v.IdCategoria == idCategoria)
                .ToList();
        }
    }
}