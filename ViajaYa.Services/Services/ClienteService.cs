using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ViajaYa.Data;
using ViajaYa.Models;

namespace ViajaYa.Services;

public class ClienteService : IServiceResult<Cliente, int>
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public ClienteService(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result<List<Cliente>>> GetList(Expression<Func<Cliente, bool>> filtro)
    {
        using var context = await _factory.CreateDbContextAsync();
        var lista = await context.Clientes.Where(filtro).ToListAsync();
        return Result.Success(lista);
    }

    public async Task<Result<Cliente?>> Buscar(int id)
    {
        using var context = await _factory.CreateDbContextAsync();
        var resultado = await context.Clientes.FirstOrDefaultAsync(x => x.ClienteId == id);
        return Result.Success(resultado);
    }

    // Permite validar un cliente nuevo antes de crear su cuenta de acceso
    public async Task<Result> ValidarNuevo(Cliente entidad)
    {
        using var context = await _factory.CreateDbContextAsync();
        var duplicado = await BuscarDuplicado(context, entidad);
        return duplicado is null
            ? Result.Success()
            : Result.Failure(new Error("Duplicado", duplicado));
    }

    public async Task<Result> Guardar(Cliente entidad)
    {
        try
        {
            using var context = await _factory.CreateDbContextAsync();

            var duplicado = await BuscarDuplicado(context, entidad);
            if (duplicado is not null)
                return Result.Failure(new Error("Duplicado", duplicado));

            if (entidad.ClienteId == 0)
            {
                context.Clientes.Add(entidad);
            }
            else
            {
                var errorCuenta = await SincronizarCuenta(context, entidad);
                if (errorCuenta is not null)
                    return Result.Failure(new Error("Duplicado", errorCuenta));

                context.Clientes.Update(entidad);
            }

            await context.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            // Red de seguridad: otro usuario guardo el mismo dato justo antes
            return Result.Failure(new Error("Duplicado", "Ya existe un cliente con ese correo, cedula o telefono."));
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("ErrorGuardar", ex.Message));
        }
    }

    private static async Task<string?> BuscarDuplicado(ApplicationDbContext context, Cliente c)
    {
        if (await context.Clientes.AnyAsync(x => x.ClienteId != c.ClienteId && x.Email == c.Email))
            return "Ya existe un cliente con ese correo electronico.";

        if (await context.Clientes.AnyAsync(x => x.ClienteId != c.ClienteId && x.Cedula == c.Cedula))
            return "Ya existe un cliente con esa cedula.";

        if (await context.Clientes.AnyAsync(x => x.ClienteId != c.ClienteId && x.Telefono == c.Telefono))
            return "Ya existe un cliente con ese telefono.";

        return null;
    }

    // El correo es tambien el usuario de acceso: si cambia en el cliente, cambia en la cuenta
    private static async Task<string?> SincronizarCuenta(ApplicationDbContext context, Cliente c)
    {
        if (string.IsNullOrEmpty(c.ApplicationUserId))
            return null;

        var cuenta = await context.Users.FirstOrDefaultAsync(u => u.Id == c.ApplicationUserId);
        if (cuenta is null || string.Equals(cuenta.Email, c.Email, StringComparison.OrdinalIgnoreCase))
            return null;

        var normalizado = c.Email.ToUpperInvariant();

        if (await context.Users.AnyAsync(u => u.Id != cuenta.Id && u.NormalizedUserName == normalizado))
            return "Ya existe una cuenta con ese correo electronico.";

        cuenta.Email = c.Email;
        cuenta.NormalizedEmail = normalizado;
        cuenta.UserName = c.Email;
        cuenta.NormalizedUserName = normalizado;

        return null;
    }

    public async Task<Result> Eliminar(int id)
    {
        try
        {
            using var context = await _factory.CreateDbContextAsync();

            var entidad = await context.Clientes.FirstOrDefaultAsync(x => x.ClienteId == id);
            if (entidad == null)
                return Result.Failure(new Error("NoEncontrado", "El cliente no existe"));

            // Se elimina tambien la cuenta de acceso, en la misma operacion
            if (!string.IsNullOrEmpty(entidad.ApplicationUserId))
            {
                var cuenta = await context.Users.FirstOrDefaultAsync(u => u.Id == entidad.ApplicationUserId);
                if (cuenta is not null)
                    context.Users.Remove(cuenta);
            }

            context.Clientes.Remove(entidad);
            await context.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        {
            return Result.Failure(new Error("ConReservas", "No se puede eliminar el cliente porque tiene reservas asociadas."));
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("ErrorEliminar", ex.Message));
        }
    }
}
