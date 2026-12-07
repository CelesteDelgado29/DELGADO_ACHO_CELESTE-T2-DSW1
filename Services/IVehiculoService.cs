using GestionVehiculos.Models;

namespace GestionVehiculos.Services;

public interface IVehiculoService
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
