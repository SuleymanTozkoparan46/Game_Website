namespace Game_Website.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FavoriOyuns",
                c => new
                    {
                        FavoriID = c.Int(nullable: false, identity: true),
                        KullaniciID = c.Int(nullable: false),
                        OyunID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.FavoriID)
                .ForeignKey("dbo.Kullanicis", t => t.KullaniciID, cascadeDelete: true)
                .ForeignKey("dbo.Oyuns", t => t.OyunID, cascadeDelete: true)
                .Index(t => t.KullaniciID)
                .Index(t => t.OyunID);
            
            CreateTable(
                "dbo.Kullanicis",
                c => new
                    {
                        KullaniciID = c.Int(nullable: false, identity: true),
                        KullaniciAdi = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 100),
                        Sifre = c.String(nullable: false, maxLength: 100),
                        Rol = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.KullaniciID);
            
            CreateTable(
                "dbo.Yorums",
                c => new
                    {
                        YorumID = c.Int(nullable: false, identity: true),
                        Icerik = c.String(nullable: false),
                        Tarih = c.DateTime(nullable: false),
                        KullaniciID = c.Int(nullable: false),
                        OyunID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.YorumID)
                .ForeignKey("dbo.Kullanicis", t => t.KullaniciID, cascadeDelete: true)
                .ForeignKey("dbo.Oyuns", t => t.OyunID, cascadeDelete: true)
                .Index(t => t.KullaniciID)
                .Index(t => t.OyunID);
            
            CreateTable(
                "dbo.Oyuns",
                c => new
                    {
                        OyunID = c.Int(nullable: false, identity: true),
                        OyunAdi = c.String(nullable: false),
                        Kategori = c.String(),
                        Aciklama = c.String(),
                        TrailerLink = c.String(),
                    })
                .PrimaryKey(t => t.OyunID);
            
            CreateTable(
                "dbo.OyunLinks",
                c => new
                    {
                        LinkID = c.Int(nullable: false, identity: true),
                        URL = c.String(nullable: false),
                        OyunID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LinkID)
                .ForeignKey("dbo.Oyuns", t => t.OyunID, cascadeDelete: true)
                .Index(t => t.OyunID);
            
            CreateTable(
                "dbo.OyunResims",
                c => new
                    {
                        ResimID = c.Int(nullable: false, identity: true),
                        Resim = c.Binary(nullable: false),
                        OyunID = c.Int(nullable: false),
                        Tip = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.ResimID)
                .ForeignKey("dbo.Oyuns", t => t.OyunID, cascadeDelete: true)
                .Index(t => t.OyunID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Yorums", "OyunID", "dbo.Oyuns");
            DropForeignKey("dbo.OyunResims", "OyunID", "dbo.Oyuns");
            DropForeignKey("dbo.OyunLinks", "OyunID", "dbo.Oyuns");
            DropForeignKey("dbo.FavoriOyuns", "OyunID", "dbo.Oyuns");
            DropForeignKey("dbo.Yorums", "KullaniciID", "dbo.Kullanicis");
            DropForeignKey("dbo.FavoriOyuns", "KullaniciID", "dbo.Kullanicis");
            DropIndex("dbo.OyunResims", new[] { "OyunID" });
            DropIndex("dbo.OyunLinks", new[] { "OyunID" });
            DropIndex("dbo.Yorums", new[] { "OyunID" });
            DropIndex("dbo.Yorums", new[] { "KullaniciID" });
            DropIndex("dbo.FavoriOyuns", new[] { "OyunID" });
            DropIndex("dbo.FavoriOyuns", new[] { "KullaniciID" });
            DropTable("dbo.OyunResims");
            DropTable("dbo.OyunLinks");
            DropTable("dbo.Oyuns");
            DropTable("dbo.Yorums");
            DropTable("dbo.Kullanicis");
            DropTable("dbo.FavoriOyuns");
        }
    }
}
