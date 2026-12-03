namespace Impulsa_ComayaguaP.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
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
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Campaña",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Titulo = c.String(),
                        Moneda = c.String(),
                        Meta = c.Double(nullable: false),
                        Historia = c.String(),
                        MontoRecaudado = c.Double(nullable: false),
                        Activa = c.Boolean(nullable: false),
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
                "dbo.Donacions",
                c => new
                    {
                        Monto = c.Double(nullable: false),
                        Mensaje = c.String(),
                        Anonima = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Monto);
            
            CreateTable(
                "dbo.ModeloFinanciacions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MontoMensualSugerido = c.Double(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ReporteCampaña",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Campaña_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Campaña", t => t.Campaña_Id)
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
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ReporteCampaña", "Campaña_Id", "dbo.Campaña");
            DropForeignKey("dbo.Campaña", "Organizacion_OrgId", "dbo.Organizacions");
            DropForeignKey("dbo.Campaña", "user_Id", "dbo.Usuarios");
            DropIndex("dbo.ReporteCampaña", new[] { "Campaña_Id" });
            DropIndex("dbo.Campaña", new[] { "Organizacion_OrgId" });
            DropIndex("dbo.Campaña", new[] { "user_Id" });
            DropTable("dbo.SolicitudRetiroes");
            DropTable("dbo.RolUsuarios");
            DropTable("dbo.ReporteCampaña");
            DropTable("dbo.ModeloFinanciacions");
            DropTable("dbo.Donacions");
            DropTable("dbo.Categorias");
            DropTable("dbo.Organizacions");
            DropTable("dbo.Campaña");
            DropTable("dbo.Usuarios");
        }
    }
}
