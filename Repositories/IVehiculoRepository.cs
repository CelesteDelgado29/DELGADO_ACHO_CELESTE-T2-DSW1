using GestionVehiculos.Models;

namespace GestionVehiculos.Repositories;

public interface IVehiculoRepository
{
    IEnumerable<Vehiculo> Listar();
    Vehiculo? Obtener(int id);
    IEnumerable<Vehiculo> Buscar(string marca, string modelo);
    void Registrar(Vehiculo vehiculo);
    void Actualizar(Vehiculo vehiculo);
    void Eliminar(int id);
    void Reservar(int id);
    void FinalizarReserva(int id);
}
