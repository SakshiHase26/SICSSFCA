namespace WebApplication6.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabaseSchema : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Student", "ImagePath", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Student", "ImagePath", c => c.String(nullable: false));
        }
    }
}
