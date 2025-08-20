namespace WebApplication6.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabaseSchema1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Attendance", "ExitTime", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Attendance", "ExitTime");
        }
    }
}
