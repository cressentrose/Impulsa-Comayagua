using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class TodoNadaModeloF : MetodoFinanciacion
    {
        public override double MontoADesembolsar(double meta, double montoRecaudado)
        {
            return montoRecaudado >= meta ? montoRecaudado : 0;
        }
    }
}