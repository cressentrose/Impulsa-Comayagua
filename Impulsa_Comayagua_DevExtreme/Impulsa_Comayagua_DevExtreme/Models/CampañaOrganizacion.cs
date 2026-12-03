using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class CampañaOrganizacion
    {
        public int Id { get; set; }
        public Organizacion Organizacion { get; set; }
    }
}