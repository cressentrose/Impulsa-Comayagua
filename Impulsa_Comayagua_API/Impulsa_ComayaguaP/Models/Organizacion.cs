using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{

    public class Organizacion
       
    {
        [Key]
        public int OrgId { get; set; }
        public string Nombre { get; set; }
        public string SitioWeb { get; set; }

    public Organizacion()
        {

        }
    public Organizacion(int orgId, string nombre, string sitioWeb)
    {
        OrgId = orgId;
        Nombre = nombre;
        SitioWeb = sitioWeb;
    }
    public override string ToString()
    {
        return $"ID de la Organización: {OrgId}| Nombre de la Organización: {Nombre}| Sitio web: {SitioWeb}.";
    }
}
}
