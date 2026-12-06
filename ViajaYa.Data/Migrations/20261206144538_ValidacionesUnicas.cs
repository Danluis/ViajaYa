using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ViajaYa.Data.Migrations;

/// <inheritdoc />
public partial class _20261206144538_ValidacionesUnicas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Telefono",
            table: "Clientes",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<string>(
            name: "Cedula",
            table: "Clientes",
            type: "nvarchar(11)",
            maxLength: 11,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.CreateIndex(
            name: "IX_Hoteles_Nombre_DestinoId",
            table: "Hoteles",
            columns: new[] { "Nombre", "DestinoId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Cedula",
            table: "Clientes",
            column: "Cedula",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Email",
            table: "Clientes",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Telefono",
            table: "Clientes",
            column: "Telefono",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Agentes_Codigo",
            table: "Agentes",
            column: "Codigo",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Hoteles_Nombre_DestinoId",
            table: "Hoteles");

        migrationBuilder.DropIndex(
            name: "IX_Clientes_Cedula",
            table: "Clientes");

        migrationBuilder.DropIndex(
            name: "IX_Clientes_Email",
            table: "Clientes");

        migrationBuilder.DropIndex(
            name: "IX_Clientes_Telefono",
            table: "Clientes");

        migrationBuilder.DropIndex(
            name: "IX_Agentes_Codigo",
            table: "Agentes");

        migrationBuilder.AlterColumn<string>(
            name: "Telefono",
            table: "Clientes",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(10)",
            oldMaxLength: 10);

        migrationBuilder.AlterColumn<string>(
            name: "Cedula",
            table: "Clientes",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(11)",
            oldMaxLength: 11);
    }
}
