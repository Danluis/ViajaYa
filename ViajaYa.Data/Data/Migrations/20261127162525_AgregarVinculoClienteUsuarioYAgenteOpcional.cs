using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ViajaYa.Migrations;

/// <inheritdoc />
public partial class _20261127162525_AgregarVinculoClienteUsuarioYAgenteOpcional : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ReservaHoteles_Agentes_AgenteId",
            table: "ReservaHoteles");

        migrationBuilder.DropForeignKey(
            name: "FK_ReservaVuelos_Agentes_AgenteId",
            table: "ReservaVuelos");

        migrationBuilder.AlterColumn<int>(
            name: "AgenteId",
            table: "ReservaVuelos",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AlterColumn<int>(
            name: "AgenteId",
            table: "ReservaHoteles",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AddColumn<string>(
            name: "ApplicationUserId",
            table: "Clientes",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_ApplicationUserId",
            table: "Clientes",
            column: "ApplicationUserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Clientes_AspNetUsers_ApplicationUserId",
            table: "Clientes",
            column: "ApplicationUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ReservaHoteles_Agentes_AgenteId",
            table: "ReservaHoteles",
            column: "AgenteId",
            principalTable: "Agentes",
            principalColumn: "AgenteId");

        migrationBuilder.AddForeignKey(
            name: "FK_ReservaVuelos_Agentes_AgenteId",
            table: "ReservaVuelos",
            column: "AgenteId",
            principalTable: "Agentes",
            principalColumn: "AgenteId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Clientes_AspNetUsers_ApplicationUserId",
            table: "Clientes");

        migrationBuilder.DropForeignKey(
            name: "FK_ReservaHoteles_Agentes_AgenteId",
            table: "ReservaHoteles");

        migrationBuilder.DropForeignKey(
            name: "FK_ReservaVuelos_Agentes_AgenteId",
            table: "ReservaVuelos");

        migrationBuilder.DropIndex(
            name: "IX_Clientes_ApplicationUserId",
            table: "Clientes");

        migrationBuilder.DropColumn(
            name: "ApplicationUserId",
            table: "Clientes");

        migrationBuilder.AlterColumn<int>(
            name: "AgenteId",
            table: "ReservaVuelos",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "INTEGER",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "AgenteId",
            table: "ReservaHoteles",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "INTEGER",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_ReservaHoteles_Agentes_AgenteId",
            table: "ReservaHoteles",
            column: "AgenteId",
            principalTable: "Agentes",
            principalColumn: "AgenteId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ReservaVuelos_Agentes_AgenteId",
            table: "ReservaVuelos",
            column: "AgenteId",
            principalTable: "Agentes",
            principalColumn: "AgenteId",
            onDelete: ReferentialAction.Cascade);
    }
}
