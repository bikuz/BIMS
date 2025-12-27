using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AMS.Models
{
    public class Archive
    {
        public Archive()
        {            
            this.ArchiveImage = new HashSet<ArchiveImage>();
        }

        public int ArchiveID { get; set; }

        [Display(Name = "Cabinet No")]
        public string Cabinet_No { get; set; }

        [Display(Name = "File No")]
        public string File_No { get; set; }

        public DateTime Archive_Date { get; set; }

        [Display(Name = "Archive Date")]
        public string ArchiveDate { get; set; }

        [Display(Name ="Calender Type")]
        public string CalenderType { get; set; }

        [Display(Name = "Archive Title")]
        public string Title { get; set; }

        [Display(Name = "Keywords")]
        public string Keywords { get; set; }

        [Display(Name = "Country")]
        public int CountryID { get; set; }
        public virtual Country Country { get; set; }

        [Display(Name = "Archive Type")]
        public int ArchiveTypeID { get; set; }
        public virtual ArchiveType ArchiveType { get; set; }

        [Display(Name = "Archive Image")]
        public ICollection<ArchiveImage> ArchiveImage { get; set; }

    }
}