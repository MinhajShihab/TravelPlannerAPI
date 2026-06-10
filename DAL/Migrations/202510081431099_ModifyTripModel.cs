namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ModifyTripModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Trips", "TotalCost", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Trips", "TotalCost");
        }
    }
}
