using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{

    public abstract class ModeloFinanciacion
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public abstract double MontoADesembolsar(double meta, double montoRecaudado);
    }
}