namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Activities",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Category = c.String(),
                        Time = c.String(),
                        Cost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BookingInfo = c.String(),
                        ItineraryId = c.Int(nullable: false),
                        Trip_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Trips", t => t.Trip_Id)
                .ForeignKey("dbo.Itineraries", t => t.ItineraryId, cascadeDelete: true)
                .Index(t => t.ItineraryId)
                .Index(t => t.Trip_Id);
            
            CreateTable(
                "dbo.Itineraries",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DayNo = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false),
                        Location = c.String(),
                        Notes = c.String(),
                        TripId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Trips", t => t.TripId, cascadeDelete: true)
                .Index(t => t.TripId);
            
            CreateTable(
                "dbo.Trips",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Destination = c.String(),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        Description = c.String(),
                        UserId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Uname = c.String(),
                        Pass = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tokens",
                c => new
                    {
                        Key = c.String(nullable: false, maxLength: 128),
                        CreatedAt = c.DateTime(nullable: false),
                        ExpiredAt = c.DateTime(),
                        UId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Key)
                .ForeignKey("dbo.Users", t => t.UId, cascadeDelete: true)
                .Index(t => t.UId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Activities", "ItineraryId", "dbo.Itineraries");
            DropForeignKey("dbo.Itineraries", "TripId", "dbo.Trips");
            DropForeignKey("dbo.Trips", "UserId", "dbo.Users");
            DropForeignKey("dbo.Tokens", "UId", "dbo.Users");
            DropForeignKey("dbo.Activities", "Trip_Id", "dbo.Trips");
            DropIndex("dbo.Tokens", new[] { "UId" });
            DropIndex("dbo.Trips", new[] { "UserId" });
            DropIndex("dbo.Itineraries", new[] { "TripId" });
            DropIndex("dbo.Activities", new[] { "Trip_Id" });
            DropIndex("dbo.Activities", new[] { "ItineraryId" });
            DropTable("dbo.Tokens");
            DropTable("dbo.Users");
            DropTable("dbo.Trips");
            DropTable("dbo.Itineraries");
            DropTable("dbo.Activities");
        }
    }
}
