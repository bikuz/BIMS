using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AMS.Models
{
    public class ArchiveImage
    {
        public int ArchiveImageID { get; set; }
               
        public string Filename { get; set; }

        public float PreviewScale { get; set; }

        [Display(Name = "Archive")]
        public int ArchiveID { get; set; }
        public virtual Archive Archive { get; set; }

        [NotMapped]
        public string URL { get; set; }
    }
}