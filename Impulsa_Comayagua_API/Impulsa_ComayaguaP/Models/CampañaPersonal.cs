using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class CampanaPersonal:Campana
    
    {
        public int CampañaPerId { get; set; }
        public Usuario user { get; set; }
        public string RelacionConBeneficiario { get; set; }
        public CampanaPersonal()
        {

        }
        
        public CampanaPersonal(string relacionBeneficiario, int id, string titulo, string moneda, double meta, string historia, double montoRecaudado, bool activa, DateTime fechaCreacion, DateTime fechalimite) : base(id, titulo, moneda, meta, historia, montoRecaudado, activa, fechaCreacion, fechalimite)
        {
            RelacionConBeneficiario = relacionBeneficiario;
        }


    }
}