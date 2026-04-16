using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VShop.ProductApi.Migrations
{
    public partial class SeedProducts : Migration
    {
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql("Insert into Products(Name, Price, Description, Stock, ImageUrl, CategoryId) Values" +
                "('Notebook', 7.55, 'Black notebook',10, 'notebook1.jpg',1)");
            mb.Sql("Insert into Products(Name, Price, Description, Stock, ImageUrl, CategoryId) Values" +
               "('Pencil', 1.55, 'Black pencil',90, 'pencil1.jpg',1)");
            mb.Sql("Insert into Products(Name, Price, Description, Stock, ImageUrl, CategoryId) Values" +
               "('Clip', 1.55, 'Silver clips',10, 'clip1.jpg',2)");
        }

        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql("Delete from Products");
        }
    }
}
