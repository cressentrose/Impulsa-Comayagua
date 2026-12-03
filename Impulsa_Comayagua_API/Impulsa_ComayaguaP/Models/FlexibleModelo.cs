using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{

    public class FlexibleModelo : ModeloFinanciacion
    {
        public override double MontoADesembolsar(double meta, double montoRecaudado)
        {
            return montoRecaudado; 
        }
    }
}