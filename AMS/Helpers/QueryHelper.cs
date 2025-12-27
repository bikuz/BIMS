using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AMS.Models;

namespace AMS.Helpers
{
    public class QueryHelper
    {
        public List<ArchiveType> getArchiveType()
        {
            using (var db = new ArchiveEntities())
            {
                return db.ArchiveType.ToList();
            }
        }

        public List<Country> getCountry()
        {
            using (var db = new ArchiveEntities())
            {
                return db.Country.ToList();
            }
        }
    }
}