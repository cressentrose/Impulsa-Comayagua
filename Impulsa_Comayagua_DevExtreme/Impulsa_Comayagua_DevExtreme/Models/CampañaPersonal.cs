using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class CampañaPersonal
    {
        public int Id { get; set; }
        public Usuarios user { get; set; }
        public string RelacionConBeneficiario { get; set; }
    }
}