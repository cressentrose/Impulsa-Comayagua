namespace Impulsa_ComayaguaP.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BaseInicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreCompleto = c.String(),
                        CorreoElectronico = c.String(),
                        Telefono = c.String(),
                        Pais = c.String(),
                        Ciudad = c.String(),
                        UsuarioReceptorId = c.Int(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Campanas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Titulo = c.String(),
                        Moneda = c.String(),
                        Meta = c.Double(nullable: false),
                        Historia = c.String(),
                        MontoRecaudado = c.Double(nullable: false),
                        Activa = c.Boolean(nullable: false),
                        CategoriaId = c.Int(),
                        FechaLimite = c.DateTime(nullable: false),
                        CampañaPerId = c.Int(),
                        RelacionConBeneficiario = c.String(),
                        CampañaOrgId = c.Int(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                        user_Id = c.Int(),
                        Organizacion_OrgId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Usuarios", t => t.user_Id)
                .ForeignKey("dbo.Organizacions", t => t.Organizacion_OrgId)
                .Index(t => t.user_Id)
                .Index(t => t.Organizacion_OrgId);
            
            CreateTable(
                "dbo.Organizacions",
                c => new
                    {
                        OrgId = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        SitioWeb = c.String(),
                    })
                .PrimaryKey(t => t.OrgId);
            
            CreateTable(
                "dbo.Categorias",
                c => new
                    {
                        CategoriaId = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.CategoriaId);
            
            CreateTable(
                "dbo.Credenciales",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CorreoElectronico = c.String(nullable: false, maxLength: 150),
                        PasswordHash = c.String(nullable: false),
                        Salt = c.String(nullable: false),
                        Rol = c.String(nullable: false, maxLength: 50),
                        UsuarioId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.CorreoElectronico, unique: true);
            
            CreateTable(
                "dbo.Donacions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Monto = c.Double(nullable: false),
                        Mensaje = c.String(),
                        Anonima = c.Boolean(nullable: false),
                        BeneficiarioId_Id = c.Int(),
                        CampañaId_Id = c.Int(),
                        UsuarioId_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Usuarios", t => t.BeneficiarioId_Id)
                .ForeignKey("dbo.Campanas", t => t.CampañaId_Id)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioId_Id)
                .Index(t => t.BeneficiarioId_Id)
                .Index(t => t.CampañaId_Id)
                .Index(t => t.UsuarioId_Id);
            
            CreateTable(
                "dbo.ModeloFinanciacions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Descripcion = c.String(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ReporteCampanas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Campaña_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Campanas", t => t.Campaña_Id)
                .Index(t => t.Campaña_Id);
            
            CreateTable(
                "dbo.RolUsuarios",
                c => new
                    {
                        UsuarioId = c.Int(nullable: false, identity: true),
                        TipoRol = c.String(),
                    })
                .PrimaryKey(t => t.UsuarioId);
            
            CreateTable(
                "dbo.SolicitudRetiroes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Campanald = c.Int(nullable: false),
                        ReceptorUsuariold = c.Int(nullable: false),
                        Monto = c.Double(nullable: false),
                        ReferenciaCuentaDestino = c.String(),
                        Estado = c.Boolean(nullable: false),
                        FechaSolicitud = c.DateTime(nullable: false),
                        FechaProcesamiento = c.DateTime(nullable: false),
                        ReferenciaTransferencia = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Suscripcions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MontoMensualSugerido = c.Double(nullable: false),
                        CampañaId_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Campanas", t => t.CampañaId_Id)
                .Index(t => t.CampañaId_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Suscripcions", "CampañaId_Id", "dbo.Campanas");
            DropForeignKey("dbo.ReporteCampanas", "Campaña_Id", "dbo.Campanas");
            DropForeignKey("dbo.Donacions", "UsuarioId_Id", "dbo.Usuarios");
            DropForeignKey("dbo.Donacions", "CampañaId_Id", "dbo.Campanas");
            DropForeignKey("dbo.Donacions", "BeneficiarioId_Id", "dbo.Usuarios");
            DropForeignKey("dbo.Campanas", "Organizacion_OrgId", "dbo.Organizacions");
            DropForeignKey("dbo.Campanas", "user_Id", "dbo.Usuarios");
            DropIndex("dbo.Suscripcions", new[] { "CampañaId_Id" });
            DropIndex("dbo.ReporteCampanas", new[] { "Campaña_Id" });
            DropIndex("dbo.Donacions", new[] { "UsuarioId_Id" });
            DropIndex("dbo.Donacions", new[] { "CampañaId_Id" });
            DropIndex("dbo.Donacions", new[] { "BeneficiarioId_Id" });
            DropIndex("dbo.Credenciales", new[] { "CorreoElectronico" });
            DropIndex("dbo.Campanas", new[] { "Organizacion_OrgId" });
            DropIndex("dbo.Campanas", new[] { "user_Id" });
            DropTable("dbo.Suscripcions");
            DropTable("dbo.SolicitudRetiroes");
            DropTable("dbo.RolUsuarios");
            DropTable("dbo.ReporteCampanas");
            DropTable("dbo.ModeloFinanciacions");
            DropTable("dbo.Donacions");
            DropTable("dbo.Credenciales");
            DropTable("dbo.Categorias");
            DropTable("dbo.Organizacions");
            DropTable("dbo.Campanas");
            DropTable("dbo.Usuarios");
        }
    }
}
