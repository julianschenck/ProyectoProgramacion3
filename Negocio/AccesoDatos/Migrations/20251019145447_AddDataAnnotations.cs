using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class AddDataAnnotations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_TipoGastos_TipoGastoId",
                table: "Pagos");

            migrationBuilder.RenameColumn(
                name: "TipoGastoId",
                table: "Pagos",
                newName: "Tipo de Gasto");

            migrationBuilder.RenameColumn(
                name: "MetodoPago",
                table: "Pagos",
                newName: "Metodo de Pago");

            migrationBuilder.RenameColumn(
                name: "FechaPago",
                table: "Pagos",
                newName: "Fecha del Pago");

            migrationBuilder.RenameColumn(
                name: "FechaHasta",
                table: "Pagos",
                newName: "Fecha Hasta");

            migrationBuilder.RenameColumn(
                name: "FechaDesde",
                table: "Pagos",
                newName: "Fecha Desde");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_TipoGastoId",
                table: "Pagos",
                newName: "IX_Pagos_Tipo de Gasto");

            migrationBuilder.AlterColumn<string>(
                name: "Contrasena",
                table: "Usuarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_TipoGastos_Tipo de Gasto",
                table: "Pagos",
                column: "Tipo de Gasto",
                principalTable: "TipoGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_TipoGastos_Tipo de Gasto",
                table: "Pagos");

            migrationBuilder.RenameColumn(
                name: "Tipo de Gasto",
                table: "Pagos",
                newName: "TipoGastoId");

            migrationBuilder.RenameColumn(
                name: "Metodo de Pago",
                table: "Pagos",
                newName: "MetodoPago");

            migrationBuilder.RenameColumn(
                name: "Fecha del Pago",
                table: "Pagos",
                newName: "FechaPago");

            migrationBuilder.RenameColumn(
                name: "Fecha Hasta",
                table: "Pagos",
                newName: "FechaHasta");

            migrationBuilder.RenameColumn(
                name: "Fecha Desde",
                table: "Pagos",
                newName: "FechaDesde");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_Tipo de Gasto",
                table: "Pagos",
                newName: "IX_Pagos_TipoGastoId");

            migrationBuilder.AlterColumn<string>(
                name: "Contrasena",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_TipoGastos_TipoGastoId",
                table: "Pagos",
                column: "TipoGastoId",
                principalTable: "TipoGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
