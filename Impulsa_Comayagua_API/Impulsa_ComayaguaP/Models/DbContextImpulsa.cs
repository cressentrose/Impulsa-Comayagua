using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class DbContextImpulsa_ComayaguaP : DbContext
    {
        public DbContextImpulsa_ComayaguaP() : base("MyDbConnectionString")
        { }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Beneficiario> Beneficiarios { get; set; }
        public DbSet<Campana> Campaña { get; set; }
        public DbSet<CampanaPersonal> CampañaPersonal { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Donacion> Donacion { get; set; }
        public DbSet<FlexibleModelo> FlexibleModelo { get; set; }
        public DbSet<ModeloFinanciacion> ModeloFinanciacion { get; set; }
        public DbSet<Organizacion> Organizacion { get; set; }
        public DbSet<OrganizacionCampana> OrganizacionCampaña { get; set; }
        public DbSet<ReporteCampana> ReporteCampaña { get; set; }
        public DbSet<RolUsuario> RolUsuario { get; set; }
        public DbSet<SolicitudRetiro> SolicitudRetiro { get; set; }
        public DbSet<Suscripcion> Suscripcion { get; set; }
        public DbSet<TodoNadaModeloF> TodoNadaModeloF { get; set; }
        public DbSet<Credencial> Credenciales { get; set; }
    }

    }
