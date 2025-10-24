namespace Game_Website.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTipToOyunLinks : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.OyunLinks", "Tip", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.OyunLinks", "Tip");
        }
    }
}
