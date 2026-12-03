using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class Suscripcion
    {
        public int Id { get; set; }
        public Campañas CampañaId { get; set; }
        public double MontoMensualSugerido { get; set; }
    }
}