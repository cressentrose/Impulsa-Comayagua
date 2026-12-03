using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class OrganizacionCampana : Campana
    {
        [Key]
        public int CampañaOrgId { get; set; }
            public Organizacion Organizacion { get; set; }
        public OrganizacionCampana()
        {

        }

            public OrganizacionCampana(Organizacion organizacion, int id, string titulo, string moneda, double meta, string historia, double montoRecaudado, bool activa, DateTime fechaCreacion, DateTime fechalimite) : base(id, titulo, moneda, meta, historia, montoRecaudado, activa, fechaCreacion, fechalimite)
            {
                Organizacion = organizacion;
            }

          
        }
    }

