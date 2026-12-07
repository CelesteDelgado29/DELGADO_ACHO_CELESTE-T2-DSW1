CREATE OR ALTER PROCEDURE usp_DetalleVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM Vehiculos
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE usp_BuscarVehiculo
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM Vehiculos
    WHERE Marca LIKE '%' + @Marca + '%'
      AND Modelo LIKE '%' + @Modelo + '%';
END;
GO

CREATE OR ALTER PROCEDURE usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
      AND Estado = 'Disponible';

    IF @@ROWCOUNT = 0
        THROW 50003, 'Vehiculo no encontrado o no disponible.', 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_FinalizarReserva
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
      AND Estado = 'Reservado';

    IF @@ROWCOUNT = 0
        THROW 50004, 'Vehiculo no encontrado o no tiene una reserva activa.', 1;
END;
GO
