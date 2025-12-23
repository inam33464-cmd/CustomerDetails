using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerDetails.Migrations
{
    /// <inheritdoc />
    public partial class CodeFirstCustomerDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(name: "Customer Name", type: "varchar(100)", nullable: false),
                    CustomerAddress = table.Column<string>(name: "Customer Address", type: "varchar(100)", nullable: false),
                    CustomerPhoneNumber = table.Column<string>(name: "Customer PhoneNumber ", type: "varchar(100)", nullable: false),
                    CustomerEmail = table.Column<string>(name: "Customer Email", type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
