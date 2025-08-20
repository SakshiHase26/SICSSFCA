namespace WebApplication6.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RecreateAccessLogsAndAttendance : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AccessLogs",
                c => new
                {
                    LogID = c.Int(nullable: false, identity: true),
                    CardID = c.String(),
                    ClassName = c.String(),
                    LogTime = c.DateTime(nullable: false),
                    Status = c.String(),
                    StudID = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.LogID)
                .ForeignKey("dbo.Student", t => t.StudID, cascadeDelete: true)
                .Index(t => t.StudID);

            CreateTable(
                "dbo.Attendance",
                c => new
                {
                    AttendanceID = c.Int(nullable: false, identity: true),
                    StudID = c.Int(nullable: false),
                    ClassName = c.String(),
                    EntryTime = c.DateTime(nullable: false),
                    Status = c.String(),
                })
                .PrimaryKey(t => t.AttendanceID)
                .ForeignKey("dbo.Student", t => t.StudID, cascadeDelete: true)
                .Index(t => t.StudID);
        }

        public override void Down()
        {
            DropForeignKey("dbo.AccessLogs", "StudID", "dbo.Student");
            DropForeignKey("dbo.Attendance", "StudID", "dbo.Student");
            DropIndex("dbo.Attendance", new[] { "StudID" });
            DropIndex("dbo.AccessLogs", new[] { "StudID" });
            DropTable("dbo.Attendance");
            DropTable("dbo.AccessLogs");
        }
    }
}
