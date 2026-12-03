using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class ReporteCampana
    {
        [Key]
        public int Id { get; set; }  
        public Campana Campaña { get; set; }

    }
}