using System.Data;
using Microsoft.Data.SqlClient;
using GestionVehiculos.Models;

namespace GestionVehiculos.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly string _conexion;

    public VehiculoRepository(IConfiguration configuration)
    {
        _conexion = configuration.GetConnectionString("ConexionSQL")!;
    }

    public IEnumerable<Vehiculo> Listar()
    {
        var lista = new List<Vehiculo>();

        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_ListarVehiculos", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        cn.Open();
        using var dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            lista.Add(Mapear(dr));
        }

        return lista;
    }

    public Vehiculo? Obtener(int id)
    {
        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_DetalleVehiculo", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        cn.Open();
        using var dr = cmd.ExecuteReader();

        return dr.Read() ? Mapear(dr) : null;
    }

    public IEnumerable<Vehiculo> Buscar(string marca, string modelo)
    {
        var lista = new List<Vehiculo>();

        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_BuscarVehiculo", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = marca;
        cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = modelo;

        cn.Open();
        using var dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            lista.Add(Mapear(dr));
        }

        return lista;
    }

    public void Registrar(Vehiculo v)
    {
        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_RegistrarVehiculo", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        AgregarParametros(cmd, v);

        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Actualizar(Vehiculo v)
    {
        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_ActualizarVehiculo", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = v.Id;
        AgregarParametros(cmd, v);

        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_EliminarVehiculo", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Reservar(int id)
    {
        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_ReservarVehiculo", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public void FinalizarReserva(int id)
    {
        using var cn = new SqlConnection(_conexion);
        using var cmd = new SqlCommand("usp_FinalizarReserva", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        cn.Open();
        cmd.ExecuteNonQuery();
    }

    private static void AgregarParametros(SqlCommand cmd, Vehiculo v)
    {
        cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = v.Placa;
        cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = v.Marca;
        cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = v.Modelo;
        cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = v.Anio;

        var precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
        precio.Precision = 10;
        precio.Scale = 2;
        precio.Value = v.Precio;

        cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = v.Estado;
    }

    private static Vehiculo Mapear(SqlDataReader dr)
    {
        return new Vehiculo
        {
            Id = Convert.ToInt32(dr["Id"]),
            Placa = dr["Placa"].ToString()!,
            Marca = dr["Marca"].ToString()!,
            Modelo = dr["Modelo"].ToString()!,
            Anio = Convert.ToInt32(dr["Anio"]),
            Precio = Convert.ToDecimal(dr["Precio"]),
            Estado = dr["Estado"].ToString()!
        };
    }
}
