using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ViajaYa.Data.Migrations;

/// <inheritdoc />
public partial class _20261204125529_InitialCreateSqlServer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Aerolineas",
            columns: table => new
            {
                AerolineaId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Pais = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Aerolineas", x => x.AerolineaId);
            });

        migrationBuilder.CreateTable(
            name: "Agentes",
            columns: table => new
            {
                AgenteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Agentes", x => x.AgenteId);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Destinos",
            columns: table => new
            {
                DestinoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Ciudad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Pais = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Destinos", x => x.DestinoId);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserPasskeys",
            columns: table => new
            {
                CredentialId = table.Column<byte[]>(type: "varbinary(1024)", maxLength: 1024, nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserPasskeys", x => x.CredentialId);
                table.ForeignKey(
                    name: "FK_AspNetUserPasskeys_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                ClienteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Cedula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.ClienteId);
                table.ForeignKey(
                    name: "FK_Clientes_AspNetUsers_ApplicationUserId",
                    column: x => x.ApplicationUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Hoteles",
            columns: table => new
            {
                HotelId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Direccion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Categoria = table.Column<int>(type: "int", nullable: false),
                DestinoId = table.Column<int>(type: "int", nullable: false),
                HabitacionesDisponibles = table.Column<int>(type: "int", nullable: false),
                PrecioPorNoche = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hoteles", x => x.HotelId);
                table.ForeignKey(
                    name: "FK_Hoteles_Destinos_DestinoId",
                    column: x => x.DestinoId,
                    principalTable: "Destinos",
                    principalColumn: "DestinoId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Vuelos",
            columns: table => new
            {
                VueloId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NumeroVuelo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                AerolineaId = table.Column<int>(type: "int", nullable: false),
                DestinoId = table.Column<int>(type: "int", nullable: false),
                FechaSalida = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaLlegada = table.Column<DateTime>(type: "datetime2", nullable: false),
                AsientosDisponibles = table.Column<int>(type: "int", nullable: false),
                Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vuelos", x => x.VueloId);
                table.ForeignKey(
                    name: "FK_Vuelos_Aerolineas_AerolineaId",
                    column: x => x.AerolineaId,
                    principalTable: "Aerolineas",
                    principalColumn: "AerolineaId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Vuelos_Destinos_DestinoId",
                    column: x => x.DestinoId,
                    principalTable: "Destinos",
                    principalColumn: "DestinoId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReservaHoteles",
            columns: table => new
            {
                ReservaHotelId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClienteId = table.Column<int>(type: "int", nullable: false),
                AgenteId = table.Column<int>(type: "int", nullable: true),
                FechaReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReservaHoteles", x => x.ReservaHotelId);
                table.ForeignKey(
                    name: "FK_ReservaHoteles_Agentes_AgenteId",
                    column: x => x.AgenteId,
                    principalTable: "Agentes",
                    principalColumn: "AgenteId");
                table.ForeignKey(
                    name: "FK_ReservaHoteles_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "ClienteId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReservaVuelos",
            columns: table => new
            {
                ReservaVueloId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClienteId = table.Column<int>(type: "int", nullable: false),
                AgenteId = table.Column<int>(type: "int", nullable: true),
                FechaReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReservaVuelos", x => x.ReservaVueloId);
                table.ForeignKey(
                    name: "FK_ReservaVuelos_Agentes_AgenteId",
                    column: x => x.AgenteId,
                    principalTable: "Agentes",
                    principalColumn: "AgenteId");
                table.ForeignKey(
                    name: "FK_ReservaVuelos_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "ClienteId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DetalleReservaHoteles",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReservaHotelId = table.Column<int>(type: "int", nullable: false),
                HotelId = table.Column<int>(type: "int", nullable: false),
                CantidadHabitaciones = table.Column<int>(type: "int", nullable: false),
                CantidadNoches = table.Column<int>(type: "int", nullable: false),
                PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetalleReservaHoteles", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_DetalleReservaHoteles_Hoteles_HotelId",
                    column: x => x.HotelId,
                    principalTable: "Hoteles",
                    principalColumn: "HotelId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DetalleReservaHoteles_ReservaHoteles_ReservaHotelId",
                    column: x => x.ReservaHotelId,
                    principalTable: "ReservaHoteles",
                    principalColumn: "ReservaHotelId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DetalleReservaVuelos",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReservaVueloId = table.Column<int>(type: "int", nullable: false),
                VueloId = table.Column<int>(type: "int", nullable: false),
                CantidadAsientos = table.Column<int>(type: "int", nullable: false),
                PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetalleReservaVuelos", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_DetalleReservaVuelos_ReservaVuelos_ReservaVueloId",
                    column: x => x.ReservaVueloId,
                    principalTable: "ReservaVuelos",
                    principalColumn: "ReservaVueloId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DetalleReservaVuelos_Vuelos_VueloId",
                    column: x => x.VueloId,
                    principalTable: "Vuelos",
                    principalColumn: "VueloId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserPasskeys_UserId",
            table: "AspNetUserPasskeys",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_ApplicationUserId",
            table: "Clientes",
            column: "ApplicationUserId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleReservaHoteles_HotelId",
            table: "DetalleReservaHoteles",
            column: "HotelId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleReservaHoteles_ReservaHotelId",
            table: "DetalleReservaHoteles",
            column: "ReservaHotelId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleReservaVuelos_ReservaVueloId",
            table: "DetalleReservaVuelos",
            column: "ReservaVueloId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleReservaVuelos_VueloId",
            table: "DetalleReservaVuelos",
            column: "VueloId");

        migrationBuilder.CreateIndex(
            name: "IX_Hoteles_DestinoId",
            table: "Hoteles",
            column: "DestinoId");

        migrationBuilder.CreateIndex(
            name: "IX_ReservaHoteles_AgenteId",
            table: "ReservaHoteles",
            column: "AgenteId");

        migrationBuilder.CreateIndex(
            name: "IX_ReservaHoteles_ClienteId",
            table: "ReservaHoteles",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_ReservaVuelos_AgenteId",
            table: "ReservaVuelos",
            column: "AgenteId");

        migrationBuilder.CreateIndex(
            name: "IX_ReservaVuelos_ClienteId",
            table: "ReservaVuelos",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Vuelos_AerolineaId",
            table: "Vuelos",
            column: "AerolineaId");

        migrationBuilder.CreateIndex(
            name: "IX_Vuelos_DestinoId",
            table: "Vuelos",
            column: "DestinoId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserPasskeys");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "DetalleReservaHoteles");

        migrationBuilder.DropTable(
            name: "DetalleReservaVuelos");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "Hoteles");

        migrationBuilder.DropTable(
            name: "ReservaHoteles");

        migrationBuilder.DropTable(
            name: "ReservaVuelos");

        migrationBuilder.DropTable(
            name: "Vuelos");

        migrationBuilder.DropTable(
            name: "Agentes");

        migrationBuilder.DropTable(
            name: "Clientes");

        migrationBuilder.DropTable(
            name: "Aerolineas");

        migrationBuilder.DropTable(
            name: "Destinos");

        migrationBuilder.DropTable(
            name: "AspNetUsers");
    }
}
