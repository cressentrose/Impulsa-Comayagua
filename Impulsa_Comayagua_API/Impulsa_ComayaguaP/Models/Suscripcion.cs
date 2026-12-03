using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class Suscripcion
    {
        [Key]
        public int Id { get; set; }
        public Campana CampañaId { get; set; }
        public double MontoMensualSugerido { get; set; }

    }
}