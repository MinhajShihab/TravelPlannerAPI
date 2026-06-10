namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateModelActivityandIt : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Activities", "ActivityName", c => c.String());
            AddColumn("dbo.Itineraries", "DayPlan", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Itineraries", "DayPlan");
            DropColumn("dbo.Activities", "ActivityName");
        }
    }
}
