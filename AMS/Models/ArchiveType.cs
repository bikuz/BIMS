using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AMS.Models
{
    public class ArchiveType
    {
        public int ArchiveTypeID { get; set; }

        [Display(Name = "Archive Type")]
        public string Type { get; set; }
    }
}