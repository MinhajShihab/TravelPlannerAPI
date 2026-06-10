namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class act : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Activities", "Cost", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Activities", "Cost", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
