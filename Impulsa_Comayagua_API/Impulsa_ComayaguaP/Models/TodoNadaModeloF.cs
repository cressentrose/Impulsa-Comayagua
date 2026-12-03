using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class TodoNadaModeloF : ModeloFinanciacion
    {
        public override double MontoADesembolsar(double meta, double montoRecaudado)
        {
            return montoRecaudado >= meta ? montoRecaudado : 0;
        }
    }
}