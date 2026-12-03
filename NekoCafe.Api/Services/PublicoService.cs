using System.Globalization;
using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class PublicoService
{
    private readonly DbConnectionFactory _db;

    public PublicoService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<GatoResponseDto>> ListarGatosDisponiblesAsync(int? idRaza)
    {
        var lista = new List<GatoResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT g.IdGato, g.Nombre, g.IdRaza, r.Nombre AS RazaNombre, r.ImagenRuta,
                   g.FechaNacimiento, g.Sexo, g.Estado, g.FechaIngreso
            FROM Gatos g
            INNER JOIN Razas r ON r.IdRaza = g.IdRaza
            WHERE g.Estado = 'Disponible'
              AND (@IdRaza IS NULL OR g.IdRaza = @IdRaza)
            ORDER BY g.Nombre ASC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdRaza", (object?)idRaza ?? DBNull.Value);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new GatoResponseDto
            {
                IdGato = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                IdRaza = reader.GetInt32(2),
                RazaNombre = reader.GetString(3),
                ImagenRuta = reader.IsDBNull(4) ? null : reader.GetString(4),
                FechaNacimiento = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                Sexo = reader.GetString(6),
                Estado = reader.GetString(7),
                FechaIngreso = reader.GetDateTime(8)
            });
        }

        return lista;
    }

    public async Task<List<ProductoResponseDto>> ListarMenuAsync()
    {
        var lista = new List<ProductoResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdProducto, Nombre, Categoria, Precio, Stock FROM Productos ORDER BY Categoria, Nombre",
            conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new ProductoResponseDto
            {
                IdProducto = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Categoria = reader.GetString(2),
                Precio = reader.GetDecimal(3),
                Stock = reader.GetInt32(4)
            });
        }

        return lista;
    }

    public async Task<(bool Ok, int StatusCode, string Error, ReservaPublicaResponseDto? Creada)> CrearReservaPublicaAsync(ReservaPublicaCreateDto dto)
    {
        if (!TimeSpan.TryParse(dto.Hora, CultureInfo.InvariantCulture, out var horaSpan))
        {
            return (false, StatusCodes.Status400BadRequest, "La hora debe tener un formato válido (ej. 15:00 o 15:00:00).", null);
        }

        if (dto.Fecha.Date < DateTime.Today)
        {
            return (false, StatusCodes.Status400BadRequest, "La fecha de reserva no puede ser anterior a hoy.", null);
        }

        var nombre = dto.Nombre.Trim();
        var cedula = dto.Cedula.Trim();
        var telefono = string.IsNullOrWhiteSpace(dto.Telefono) ? null : dto.Telefono.Trim();
        var correo = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            int idCliente;
            using (var selCli = new SqlCommand("SELECT IdCliente FROM Clientes WHERE Cedula = @Cedula", conn, tx))
            {
                selCli.Parameters.AddWithValue("@Cedula", cedula);
                var existing = await selCli.ExecuteScalarAsync();
                if (existing != null && existing != DBNull.Value)
                {
                    idCliente = Convert.ToInt32(existing);

                    using var updCli = new SqlCommand(
                        @"UPDATE Clientes
                          SET Nombre = @Nombre,
                              Telefono = COALESCE(@Telefono, Telefono),
                              Correo = COALESCE(@Correo, Correo)
                          WHERE IdCliente = @IdCliente",
                        conn, tx);
                    updCli.Parameters.AddWithValue("@IdCliente", idCliente);
                    updCli.Parameters.AddWithValue("@Nombre", nombre);
                    updCli.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);
                    updCli.Parameters.AddWithValue("@Correo", (object?)correo ?? DBNull.Value);
                    await updCli.ExecuteNonQueryAsync();
                }
                else
                {
                    using var insCli = new SqlCommand(
                        @"INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo)
                          OUTPUT INSERTED.IdCliente
                          VALUES (@Nombre, @Cedula, @Telefono, @Correo)",
                        conn, tx);
                    insCli.Parameters.AddWithValue("@Nombre", nombre);
                    insCli.Parameters.AddWithValue("@Cedula", cedula);
                    insCli.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);
                    insCli.Parameters.AddWithValue("@Correo", (object?)correo ?? DBNull.Value);
                    idCliente = Convert.ToInt32(await insCli.ExecuteScalarAsync());
                }
            }

            int idReserva;
            using (var insRes = new SqlCommand(
                @"INSERT INTO Reservas (IdCliente, Fecha, Hora, CantidadPersonas, Estado)
                  OUTPUT INSERTED.IdReserva
                  VALUES (@IdCliente, @Fecha, @Hora, @CantidadPersonas, 'Pendiente')",
                conn, tx))
            {
                insRes.Parameters.AddWithValue("@IdCliente", idCliente);
                insRes.Parameters.AddWithValue("@Fecha", dto.Fecha.Date);
                insRes.Parameters.AddWithValue("@Hora", horaSpan);
                insRes.Parameters.AddWithValue("@CantidadPersonas", dto.CantidadPersonas);
                idReserva = Convert.ToInt32(await insRes.ExecuteScalarAsync());
            }

            await tx.CommitAsync();

            return (true, StatusCodes.Status201Created, string.Empty, new ReservaPublicaResponseDto
            {
                IdReserva = idReserva,
                IdCliente = idCliente,
                Nombre = nombre,
                Fecha = dto.Fecha.Date,
                Hora = horaSpan.ToString(@"hh\:mm\:ss"),
                CantidadPersonas = dto.CantidadPersonas,
                Estado = "Pendiente"
            });
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<List<GatoMatchResponseDto>> CalcularMatchAsync(MatchRequestDto request)
    {
        var disponibles = await ListarGatosDisponiblesAsync(null);
        var resultados = new List<GatoMatchResponseDto>();

        foreach (var gato in disponibles)
        {
            int puntaje = 50;
            var razones = new List<string>();

            if (request.IdRazaPreferida.HasValue)
            {
                if (gato.IdRaza == request.IdRazaPreferida.Value)
                {
                    puntaje += 25;
                    razones.Add($"Raza {gato.RazaNombre} coincide con tu preferencia");
                }
            }
            else
            {
                puntaje += 10;
            }

            if (!string.IsNullOrWhiteSpace(request.SexoPreferido))
            {
                if (string.Equals(gato.Sexo, request.SexoPreferido.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    puntaje += 15;
                    razones.Add("Sexo compatible");
                }
            }
            else
            {
                puntaje += 8;
            }

            var etapaGato = DeterminarEtapa(gato.FechaNacimiento);
            if (!string.IsNullOrWhiteSpace(request.EtapaEdad) &&
                !string.Equals(request.EtapaEdad, "Cualquiera", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(etapaGato, request.EtapaEdad, StringComparison.OrdinalIgnoreCase))
                {
                    puntaje += 10;
                    razones.Add($"Etapa {etapaGato.ToLowerInvariant()} acorde");
                }
            }
            else
            {
                puntaje += 5;
            }

            if (request.TieneOtrosGatos && gato.IdRaza == 6)
            {
                puntaje += 5;
                razones.Add("Perfil adaptable para convivencia");
            }

            if (request.HayNinosEnCasa && string.Equals(etapaGato, "Joven", StringComparison.OrdinalIgnoreCase))
            {
                puntaje += 5;
                razones.Add("Buena energía para hogar familiar");
            }

            if (request.BuscaCalma && string.Equals(etapaGato, "Adulto", StringComparison.OrdinalIgnoreCase))
            {
                puntaje += 5;
                razones.Add("Temperamento más tranquilo");
            }

            puntaje = Math.Clamp(puntaje, 0, 100);
            var motivo = razones.Count > 0 ? string.Join("; ", razones) : "Disponible para adopción en NekoCafe";

            resultados.Add(new GatoMatchResponseDto
            {
                IdGato = gato.IdGato,
                Nombre = gato.Nombre,
                IdRaza = gato.IdRaza,
                RazaNombre = gato.RazaNombre,
                ImagenRuta = gato.ImagenRuta,
                FechaNacimiento = gato.FechaNacimiento,
                Sexo = gato.Sexo,
                Estado = gato.Estado,
                Compatibilidad = puntaje,
                Motivo = motivo
            });
        }

        return resultados
            .OrderByDescending(x => x.Compatibilidad)
            .ThenBy(x => x.Nombre)
            .ToList();
    }

    private static string DeterminarEtapa(DateTime? fechaNacimiento)
    {
        if (!fechaNacimiento.HasValue)
        {
            return "Joven";
        }

        var meses = ((DateTime.Today.Year - fechaNacimiento.Value.Year) * 12) + (DateTime.Today.Month - fechaNacimiento.Value.Month);
        if (meses < 12) return "Cachorro";
        if (meses < 36) return "Joven";
        return "Adulto";
    }
}