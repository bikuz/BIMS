using jdx.UserActionSecurity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AMS.Models
{
    public class UserProfile
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }

        //[Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        //public string Mobile { get; set; }

        //[Required]
        //[Display(Name = "Country")]
        //public string CountryID { get; set; }
        //public virtual Country Country { get; set; }
        public DateTime PasswordResetTime { get; set; }


        [NotMapped]
        [Display(Name = "Full Name")]
        public string FullName
        {
            get { return FirstName + " " + (MiddleName == "" ? "" : (MiddleName + " ")) + LastName; }
        }

        public int UserID { get; set; }
        public virtual User User { get; set; }

    }
}