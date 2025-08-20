namespace WebApplication6.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddQRScanRecordsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.QRScanRecordsModels",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudID = c.Int(nullable: false),
                        QRData = c.String(nullable: false, maxLength: 255),
                        ScanTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.StudentModels", t => t.StudID, cascadeDelete: true)
                .Index(t => t.StudID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.QRScanRecordsModels", "StudID", "dbo.StudentModels");
            DropIndex("dbo.QRScanRecordsModels", new[] { "StudID" });
            DropTable("dbo.QRScanRecordsModels");
        }
    }
}
