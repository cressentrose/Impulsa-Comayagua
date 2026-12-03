using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class Impulsa_Comayagua_DevExtremeContext : DbContext
    {
        public Impulsa_Comayagua_DevExtremeContext() : base("name=Impulsa_Comayagua_DevExtremeContext")
        {
        }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Beneficiarios> Beneficiarios { get; set; }
        public DbSet<Campañas> Campañas { get; set; }
        public DbSet<RolUsuario> Roles { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Organizacion> Organizaciones { get; set; }
        public DbSet<ReporteCampaña> Reportes { get; set; }
}
}

