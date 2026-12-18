using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Projektijuhtimine.Application.Data;
namespace Projektijuhtimine.Application.Migrations;
[DbContext(typeof(ApplicationDbContext))]
[Migration("20261218090000_AddUserIsAdmin")]
public partial class AddUserIsAdmin : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
        => migrationBuilder.AddColumn<bool>(name: "IsAdmin", table: "Users", type: "bit", nullable: false, defaultValue: false);
    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropColumn(name: "IsAdmin", table: "Users");
}
