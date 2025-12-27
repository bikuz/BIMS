using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AMS.Models;

namespace AMS.Controllers
{
    public class ArchiveTypesController : Controller
    {
        private ArchiveEntities db = new ArchiveEntities();

        // GET: ArchiveTypes
        public ActionResult Index()
        {
            return View(db.ArchiveType.ToList());
        }

        // GET: ArchiveTypes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ArchiveType archiveType = db.ArchiveType.Find(id);
            if (archiveType == null)
            {
                return HttpNotFound();
            }
            return View(archiveType);
        }

        // GET: ArchiveTypes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ArchiveTypes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ArchiveTypeID,Type")] ArchiveType archiveType)
        {
            if (ModelState.IsValid)
            {
                db.ArchiveType.Add(archiveType);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(archiveType);
        }

        // GET: ArchiveTypes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ArchiveType archiveType = db.ArchiveType.Find(id);
            if (archiveType == null)
            {
                return HttpNotFound();
            }
            return View(archiveType);
        }

        // POST: ArchiveTypes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ArchiveTypeID,Type")] ArchiveType archiveType)
        {
            if (ModelState.IsValid)
            {
                db.Entry(archiveType).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(archiveType);
        }

        // GET: ArchiveTypes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ArchiveType archiveType = db.ArchiveType.Find(id);
            if (archiveType == null)
            {
                return HttpNotFound();
            }
            return View(archiveType);
        }

        // POST: ArchiveTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ArchiveType archiveType = db.ArchiveType.Find(id);
            db.ArchiveType.Remove(archiveType);
            db.SaveChanges();
            return RedirectToAction("Index");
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
