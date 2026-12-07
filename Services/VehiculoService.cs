using GestionVehiculos.Models;
using GestionVehiculos.Repositories;

namespace GestionVehiculos.Services;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _repository;

    public VehiculoService(IVehiculoRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Vehiculo> Listar()
        => _repository.Listar();

    public Vehiculo? Obtener(int id)
        => _repository.Obtener(id);

    public IEnumerable<Vehiculo> Buscar(string marca, string modelo)
        => _repository.Buscar(marca, modelo);

    public void Registrar(Vehiculo vehiculo)
        => _repository.Registrar(vehiculo);

    public void Actualizar(Vehiculo vehiculo)
        => _repository.Actualizar(vehiculo);

    public void Eliminar(int id)
        => _repository.Eliminar(id);

    public void Reservar(int id)
        => _repository.Reservar(id);

    public void FinalizarReserva(int id)
        => _repository.FinalizarReserva(id);
}
