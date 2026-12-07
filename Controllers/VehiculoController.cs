using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using GestionVehiculos.Models;
using GestionVehiculos.Services;

namespace GestionVehiculos.Controllers;

public class VehiculoController : Controller
{
    private readonly IVehiculoService _service;

    public VehiculoController(IVehiculoService service)
    {
        _service = service;
    }

    private IEnumerable<Vehiculo> ListarVehiculos()
    {
        return _service.Listar();
    }

    private void CargarEstados()
    {
        ViewBag.Estados = new[] { "Disponible", "Reservado", "Mantenimiento" };
    }

    public IActionResult Index()
    {
        return View(ListarVehiculos());
    }

    [HttpGet]
    public IActionResult Crear()
    {
        CargarEstados();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            CargarEstados();
            return View(vehiculo);
        }

        try
        {
            _service.Registrar(vehiculo);
            TempData["Mensaje"] = "Vehículo registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "No se pudo registrar el vehículo.");
            CargarEstados();
            return View(vehiculo);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var vehiculo = _service.Obtener(id);

        if (vehiculo == null)
            return NotFound();

        CargarEstados();
        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            CargarEstados();
            return View(vehiculo);
        }

        try
        {
            _service.Actualizar(vehiculo);
            TempData["Mensaje"] = "Vehículo actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "No se pudo actualizar el vehículo.");
            CargarEstados();
            return View(vehiculo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        try
        {
            _service.Eliminar(id);
            TempData["Mensaje"] = "Vehículo eliminado correctamente.";
        }
        catch (SqlException)
        {
            TempData["Error"] = "No se pudo eliminar el vehículo. Puede tener registros relacionados.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Buscar(string marca = "", string modelo = "")
    {
        ViewBag.Marca = marca;
        ViewBag.Modelo = modelo;

        var resultados = _service.Buscar(marca, modelo);
        return View(resultados);
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        var vehiculo = _service.Obtener(id);

        if (vehiculo == null)
            return NotFound();

        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reservar(int id)
    {
        try
        {
            _service.Reservar(id);
            TempData["Mensaje"] = "Reserva realizada correctamente.";
        }
        catch (SqlException)
        {
            TempData["Error"] = "El vehículo no está disponible para reservar.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult FinalizarReserva(int id)
    {
        try
        {
            _service.FinalizarReserva(id);
            TempData["Mensaje"] = "Reserva finalizada. El vehículo está disponible.";
        }
        catch (SqlException)
        {
            TempData["Error"] = "No se pudo finalizar la reserva.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }
}
