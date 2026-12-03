using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Impulsa_ComayaguaP.Models;

namespace Impulsa_ComayaguaP.Controllers
{
    [RoutePrefix("api/consultas")]
    public class ConsultasPersonalizadasController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // 1. GetCampanasDetalladasPorCategoria
        // Cruza OrganizacionCampaña (hereda Campaña), Organizacion
        [HttpGet]
        [Route("campanas-detalladas-por-categoria")]
        public IHttpActionResult GetCampanasDetalladasPorCategoria()
        {
            var resultado = (from oc in db.OrganizacionCampaña
                             join org in db.Organizacion
                                 on oc.Organizacion.OrgId equals org.OrgId
                             select new
                             {
                                 CampanaId = oc.CampañaOrgId,
                                 Titulo = oc.Titulo,
                                 Organizacion = org.Nombre,
                                 MontoRecaudado = oc.MontoRecaudado
                             })
                             .OrderByDescending(x => x.MontoRecaudado)
                             .ToList();

            return Ok(resultado);
        }

        // 2. GetDonacionesPorUsuarioYCampana
        // Cruza Donacion, Campaña, Usuario, Beneficiario
        // NOTA: Necesitas agregar FKs a Donacion (ver abajo)
        [HttpGet]
        [Route("donaciones-por-usuario-y-campana")]
        public IHttpActionResult GetDonacionesPorUsuarioYCampana()
        {
            var resultado = (from d in db.Donacion
                             join c in db.Campaña on d.CampañaId.Id equals c.Id
                             join u in db.Usuario on d.UsuarioId.Id equals u.Id into usrJoin
                             from u in usrJoin.DefaultIfEmpty()
                             join b in db.Beneficiarios on d.BeneficiarioId.Id equals b.Id into benJoin
                             from b in benJoin.DefaultIfEmpty()
                             select new
                             {
                                 DonacionId = d.Id,
                                 Monto = d.Monto,
                                 Fecha = d.FechaCreacion,
                                 Campana = c.Titulo,
                                 Usuario = u != null ? u.NombreCompleto : null,
                                 Beneficiario = b != null ? b.NombreCompleto : null
                             })
                             .OrderBy(x => x.Fecha)
                             .ToList();

            return Ok(resultado);
        }

        // 3. GetCampanasConMayorRecaudacion
        // Cruza Campaña, OrganizacionCampaña, Organizacion
        [HttpGet]
        [Route("campanas-mayor-recaudacion")]
        public IHttpActionResult GetCampanasConMayorRecaudacion()
        {
            var resultado = (from c in db.Campaña
                             join oc in db.OrganizacionCampaña
                                 on c.Id equals oc.CampañaOrgId into ocJoin
                             from oc in ocJoin.DefaultIfEmpty()
                             join org in db.Organizacion
                                 on oc.Organizacion.OrgId equals org.OrgId into orgJoin
                             from org in orgJoin.DefaultIfEmpty()
                             select new
                             {
                                 CampanaId = c.Id,
                                 Titulo = c.Titulo,
                                 Organizacion = org != null ? org.Nombre : null,
                                 Meta = c.Meta,
                                 MontoRecaudado = c.MontoRecaudado
                             })
                             .OrderByDescending(x => x.Meta)
                             .ToList();

            return Ok(resultado);
        }

        // 4. GetReportesFinancierosCompletos
        // Cruza ReporteCampaña, Campaña, OrganizacionCampaña, Organizacion
        [HttpGet]
        [Route("reportes-financieros-completos")]
        public IHttpActionResult GetReportesFinancierosCompletos()
        {
            var resultado = (from r in db.ReporteCampaña
                             join c in db.Campaña on r.Campaña.Id equals c.Id
                             join oc in db.OrganizacionCampaña
                                 on c.Id equals oc.CampañaOrgId into ocJoin
                             from oc in ocJoin.DefaultIfEmpty()
                             join org in db.Organizacion
                                 on oc.Organizacion.OrgId equals org.OrgId into orgJoin
                             from org in orgJoin.DefaultIfEmpty()
                             select new
                             {
                                 ReporteId = r.Id,
                                 Campana = c.Titulo,
                                 Organizacion = org != null ? org.Nombre : null,
                                 MontoRecaudado = c.MontoRecaudado
                             })
                             .OrderBy(x => x.ReporteId)
                             .ToList();

            return Ok(resultado);
        }

        // 5. GetSolicitudesRetiroPendientes
        // Cruza SolicitudRetiro, Campaña, Beneficiario (Estado es bool)
        [HttpGet]
        [Route("solicitudes-retiro-pendientes")]
        public IHttpActionResult GetSolicitudesRetiroPendientes()
        {
            var resultado = (from s in db.SolicitudRetiro
                             where !s.Estado
                             join c in db.Campaña on s.Campanald equals c.Id
                             join b in db.Beneficiarios
                                 on s.ReceptorUsuariold equals b.Id into benJoin
                             from b in benJoin.DefaultIfEmpty()
                             select new
                             {
                                 SolicitudId = s.Id,
                                 Monto = s.Monto,
                                 Campana = c.Titulo,
                                 Beneficiario = b != null ? b.NombreCompleto : null,
                                 FechaSolicitud = s.FechaSolicitud
                             })
                             .OrderByDescending(x => x.Monto)
                             .ToList();

            return Ok(resultado);
        }

        // 6. GetRolesYUsuariosActivos
        // Cruza RolUsuario, Usuario, Beneficiario
        [HttpGet]
        [Route("roles-y-usuarios-activos")]
        public IHttpActionResult GetRolesYUsuariosActivos()
        {
            var resultado = (from r in db.RolUsuario
                             join u in db.Usuario on r.UsuarioId equals u.Id
                             join b in db.Beneficiarios
                                 on u.Id equals b.Id into benJoin
                             from b in benJoin.DefaultIfEmpty()
                             select new
                             {
                                 UsuarioId = r.UsuarioId,
                                 TipoRol = r.TipoRol,
                                 Usuario = u.NombreCompleto,
                                 Beneficiario = b != null ? b.NombreCompleto : null,
                                 FechaAsignacion = r.FechaAsignacion
                             })
                             .OrderBy(x => x.FechaAsignacion)
                             .ToList();

            return Ok(resultado);
        }

        // 7. GetCampanasFlexibleConAportes
        // Cruza CampañaPersonal, Usuario
        [HttpGet]
        [Route("campanas-flexible-con-aportes")]
        public IHttpActionResult GetCampanasFlexibleConAportes()
        {
            var resultado = (from cp in db.CampañaPersonal
                             join u in db.Usuario on cp.user.Id equals u.Id
                             select new
                             {
                                 CampanaId = cp.CampañaPerId,
                                 Titulo = cp.Titulo,
                                 Usuario = u.NombreCompleto,
                                 Relacion = cp.RelacionConBeneficiario,
                                 FechaCreacion = cp.FechaCreacion
                             })
                             .OrderBy(x => x.FechaCreacion)
                             .ToList();

            return Ok(resultado);
        }

        // 8. GetOrganizacionesConCampanasActivas
        // Cruza OrganizacionCampaña, Organizacion
        [HttpGet]
        [Route("organizaciones-con-campanas-activas")]
        public IHttpActionResult GetOrganizacionesConCampanasActivas()
        {
            var resultado = (from oc in db.OrganizacionCampaña
                             where oc.Activa
                             join org in db.Organizacion
                                 on oc.Organizacion.OrgId equals org.OrgId
                             select new
                             {
                                 OrganizacionId = org.OrgId,
                                 Organizacion = org.Nombre,
                                 CampanaId = oc.CampañaOrgId,
                                 Titulo = oc.Titulo
                             })
                             .OrderBy(x => x.Organizacion)
                             .ToList();

            return Ok(resultado);
        }

        // 9. GetResumenGeneralFinanciacion
        // Suscripcion no tiene FK a Campaña, devolvemos suscripciones
        [HttpGet]
        [Route("resumen-general-financiacion")]
        public IHttpActionResult GetResumenGeneralFinanciacion()
        {
            var resultado = (from s in db.Suscripcion
                             select new
                             {
                                 SuscripcionId = s.Id,
                                 MontoMensual = s.MontoMensualSugerido
                             })
                             .OrderByDescending(x => x.MontoMensual)
                             .ToList();

            return Ok(resultado);
        }

        // 10. GetTopDonantesAnonimos
        // Cruza Donacion (filtrando por Anonima)
        [HttpGet]
        [Route("top-donantes-anonimos")]
        public IHttpActionResult GetTopDonantesAnonimos()
        {
            var resultado = (from d in db.Donacion
                             where d.Anonima
                             select new
                             {
                                 d.Monto,
                                 Fecha = d.FechaCreacion,
                                 d.Mensaje,
                                 Donante = "Anónimo"
                             })
                             .OrderByDescending(x => x.Monto)
                             .ToList();

            return Ok(resultado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
