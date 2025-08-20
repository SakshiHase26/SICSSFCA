namespace WebApplication6.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateQRScanRecordsModel : DbMigration
    {
        public override void Up()
        {
            //RenameTable(name: "dbo.QRScanRecordsModels", newName: "QRScanRecords");
            AlterColumn("dbo.QRScanRecords", "QRData", c => c.String());
        }
        
        public override void Down()
        {
            //AlterColumn("dbo.QRScanRecords", "QRData", c => c.String(nullable: false, maxLength: 255));
            RenameTable(name: "dbo.QRScanRecords", newName: "QRScanRecordsModels");
        }
    }
}
