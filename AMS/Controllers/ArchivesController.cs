using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

using PagedList;

using AMS.Models;
using AMS.Helpers;
using jdx.UserActionSecurity;

namespace AMS.Controllers
{
    
    public class ArchivesController : Controller
    {

        private ArchiveEntities db = new ArchiveEntities();

        // GET: Archives
        [CustomAuthorize(HookAction = true)]
        //[Authorize]
        public ActionResult Index(string fromDate, string toDate,int archiveType, int country,string calender, 
            string sortColumn, bool? sortAsc, string searchString, string currentFilter, int? page, string pageSize)
        {
            ViewBag.currentColSort = sortColumn;
            ViewBag.currentSortOrder = sortAsc;
            ViewBag.archiveType = archiveType;
            ViewBag.country = country;
            ViewBag.calender = calender;
            ViewBag.fromDate = fromDate;
            ViewBag.toDate = toDate;

            DateTime _fromDate;
            DateTime _toDate;

            if (currentFilter == null) currentFilter = "";

            if (searchString != null)
                page = 1;
            else
                searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;
            var lsearchString = searchString.ToLower();
            //var s_searchString = searchString.ToSentenceCase();

            IEnumerable<Archive> _archive = db.Archive.Include(a => a.ArchiveType).Include(a => a.Country);

            if (archiveType > 0)
                _archive = _archive.Where(m => m.ArchiveTypeID == archiveType);
            
            if (country>0)
                _archive = _archive.Where(p => p.CountryID == country);

            if (!string.IsNullOrEmpty(calender))
                _archive = _archive.Where(p => p.CalenderType == calender);


            if (!string.IsNullOrEmpty(fromDate))
            {
                _fromDate= Convert.ToDateTime(fromDate);

                if (!string.IsNullOrEmpty(toDate))
                {
                    _toDate = Convert.ToDateTime(toDate).AddDays(1);
                }
                else
                {
                    toDate = fromDate;
                    _toDate = Convert.ToDateTime(toDate).AddDays(1);
                }

                _archive = _archive.Where(p => p.Archive_Date >= _fromDate && p.Archive_Date < _toDate);
            }
            

            //if (!string.IsNullOrEmpty(fromDate))
            //    _fromDate = DateTime.ParseExact(fromDate.Trim(), "yyyy-MM-dd", null);
            //else
            //    _fromDate = db.Event.Select(ev => ev.StartDate).Min();

            //if (!string.IsNullOrEmpty(toDate))
            //    _toDate = DateTime.ParseExact(toDate.Trim(), "yyyy-MM-dd", null).AddDays(1);
            //else
            //    _toDate = DateTime.Today;

            if (!String.IsNullOrEmpty(searchString))
            {
                var per = (from p in _archive
                           where
                           p.Title.ToLower().Contains(lsearchString) ||
                           p.Keywords.ToLower().Contains(lsearchString)||
                           p.File_No.ToString().ToLower().Contains(lsearchString)||
                           p.ArchiveDate.Contains(lsearchString)||
                           p.Cabinet_No.ToLower().Contains(lsearchString)||
                           p.Country.Name.ToLower().Contains(lsearchString)
                           select p).Distinct();

                _archive = per.ToList();
            }

            //SORT ORDER
            //if (sortAsc == null) sortAsc = true;
            //sort feature need to be applied
            _archive = _archive.OrderByDescending(m => m.ArchiveID);

            var _tcount= _archive.Count();
            ViewBag.TotalCount = _tcount;
            int PageSize = 10;
            if(_tcount > 0)
                PageSize=!String.IsNullOrEmpty(pageSize) ? (pageSize == "All" ? _tcount : Convert.ToInt32(pageSize)) : 10;
            ViewBag.PageSize = PageSize;

            int pageNumber = (page ?? 1);

            var model = _archive.ToPagedList(pageNumber, PageSize);
            
            return View(model);
        }

        // GET: Archives/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Archive archive = db.Archive.Find(id);
            archive.ArchiveImage = db.ArchiveImage.Where(m => m.ArchiveID == archive.ArchiveID).OrderByDescending(m => m.ArchiveImageID).ToList();
            if (archive == null)
            {
                return HttpNotFound();
            }
            return View(archive);
        }

        // GET: Archives/Create
        public ActionResult Create()
        {
            ViewBag.ArchiveTypeID = new SelectList(db.ArchiveType, "ArchiveTypeID", "Type");
            ViewBag.CountryID = new SelectList(db.Country, "CountryID", "Name");
            return View();
        }

        // POST: Archives/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ArchiveID,Cabinet_No,File_No,ArchiveDate,CalenderType,Title,Keywords,CountryID,ArchiveTypeID")] Archive archive)
        {
            if (ModelState.IsValid)
            {
                archive.Archive_Date = Convert.ToDateTime(archive.ArchiveDate);
                db.Archive.Add(archive);
                db.SaveChanges();
                //return RedirectToAction("Index", new { archiveType = 0, country = 0 });
                return RedirectToAction("Details", new { id = archive.ArchiveID });
            }

            ViewBag.ArchiveTypeID = new SelectList(db.ArchiveType, "ArchiveTypeID", "Type", archive.ArchiveTypeID);
            ViewBag.CountryID = new SelectList(db.Country, "CountryID", "Name", archive.CountryID);
            return View(archive);
        }

        // GET: Archives/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Archive archive = db.Archive.Find(id);
            if (archive == null)
            {
                return HttpNotFound();
            }
            ViewBag.ArchiveTypeID = new SelectList(db.ArchiveType, "ArchiveTypeID", "Type", archive.ArchiveTypeID);
            ViewBag.CountryID = new SelectList(db.Country, "CountryID", "Name", archive.CountryID);
            return View(archive);
        }

        // POST: Archives/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ArchiveID,File_No,ArchiveDate,Title,Keywords,CountryID,ArchiveTypeID")] Archive archive)
        {
            if (ModelState.IsValid)
            {
                db.Entry(archive).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", new { archiveType = 0, country = 0 });
            }
            ViewBag.ArchiveTypeID = new SelectList(db.ArchiveType, "ArchiveTypeID", "Type", archive.ArchiveTypeID);
            ViewBag.CountryID = new SelectList(db.Country, "CountryID", "Name", archive.CountryID);
            return View(archive);
        }

        // GET: Archives/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Archive archive = db.Archive.Find(id);
            if (archive == null)
            {
                return HttpNotFound();
            }
            return View(archive);
        }

        // POST: Archives/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Archive archive = db.Archive.Find(id);
            db.Archive.Remove(archive);
            db.SaveChanges();
            return RedirectToAction("Index", new { archiveType = 0, country = 0 });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
