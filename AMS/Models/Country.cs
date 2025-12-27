using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AMS.Models
{
    public class Country
    {
        public int CountryID { get; set; }

        [Display(Name = "Country")]
        public string Name { get; set; }
    }
}