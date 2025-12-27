using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using AMS.Models;
using AMS.Helpers;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Net;

namespace AMS.Controllers
{
    
    public class ArchiveImageController : Controller
    {
        private ArchiveEntities db = new ArchiveEntities();
        // GET: ArchiveImage


        [HttpPost]

        public ActionResult Upload(HttpPostedFileBase[] uploadedPhotos)
        {
            int _archiveID = Convert.ToInt32(Request.Form["ArchiveID"]);
            List<ArchiveImage> Photos = new List<ArchiveImage>();

            //OperationResult opr = new OperationResult();
            string fileName = "";
            string result = "";
            int status = 200;
            foreach (var p in uploadedPhotos)
            {
                fileName = Path.GetFileName(p.FileName);
                var photo = new ArchiveImage
                {
                    ArchiveID = _archiveID,
                    Filename = fileName
                };

                var r = SavePhotos_UpdateDB(p, photo);
                if (String.IsNullOrEmpty(r))
                {
                    Photos.Add(photo);
                }
                else
                {
                    result += r + ",";
                }
            }


            if (!String.IsNullOrEmpty(result))
            {

                result = result.Substring(0, result.Length - 1);
                result = "Files: " + result + " cannot be uploaded. ";
                status = 400;
            }

            if (String.IsNullOrEmpty(result))
            {
                result = "All Files Uploaded Successfully.";
            }

            var pho = db.ArchiveImage.Where(p => p.ArchiveID == _archiveID).OrderByDescending(m => m.ArchiveImageID).ToList();
            string HTMLString = ViewHelper.RenderViewToString("_ImageItems", pho, this.ControllerContext);
            return Json(new
            {
                statusCode = status,
                status = result,
                photo = HTMLString
            }, JsonRequestBehavior.AllowGet);
        }

        //public ActionResult Upload(string id)
        //{
        //    //HttpPostedFileBase[] uploadedPhotos
        //    //int _archiveID = Convert.ToInt32(Request.Form["ArchiveID"]);
        //    var uploadedPhotos = Request.Files;
        //    int _archiveID = Convert.ToInt32(id);
        //    List<ArchiveImage> Photos = new List<ArchiveImage>();

        //    //OperationResult opr = new OperationResult();
        //    string fileName = "";
        //    string result = "";
        //    int status = 200;
        //    //foreach (var p in uploadedPhotos)
        //    //{
        //    //    fileName = Path.GetFileName(p.FileName);
        //    //    var photo = new ArchiveImage
        //    //    {
        //    //        ArchiveID = _archiveID,
        //    //        Filename = fileName
        //    //    };

        //    //    var r = SavePhotos_UpdateDB(p, photo);
        //    //    if (String.IsNullOrEmpty(r))
        //    //    {
        //    //        Photos.Add(photo);
        //    //    }
        //    //    else
        //    //    {
        //    //        result += r + ",";
        //    //    }
        //    //}


        //    //if (!String.IsNullOrEmpty(result))
        //    //{

        //    //    result = result.Substring(0, result.Length - 1);
        //    //    result = "Files: " + result + " cannot be uploaded. ";
        //    //    status = 400;
        //    //}

        //    //if (String.IsNullOrEmpty(result))
        //    //{
        //    //    result = "All Files Uploaded Successfully.";
        //    //}

        //    //var pho = db.ArchiveImage.Where(p => p.ArchiveID == _archiveID).OrderByDescending(m => m.ArchiveImageID).ToList();
        //    //string HTMLString = ViewHelper.RenderViewToString("_ImageItems", pho, this.ControllerContext);
        //    //return Json(new
        //    //{
        //    //    statusCode = status,
        //    //    status = result,
        //    //    photo = HTMLString
        //    //}, JsonRequestBehavior.AllowGet);

        //    return Json("");
        //}
        public string SavePhotos_UpdateDB(HttpPostedFileBase p, ArchiveImage photo)
        {
            string result = "";
            try
            {
                string filepath = Server.MapPath("~/Content/Asset/Docs/" + photo.ArchiveID);

                if (!Directory.Exists(filepath))
                    Directory.CreateDirectory(filepath);

                photo.Filename = FileHelper.GetValidFileName(photo.Filename);
                var path = Path.Combine(filepath, photo.Filename);
                
                photo.Filename = FileHelper.getUniqueFileName(0, path, photo.Filename);
                path = Path.Combine(filepath, photo.Filename);

                p.SaveAs(path);

                string ext = Path.GetExtension(photo.Filename);

                if (ext != ".pdf")
                    photo.PreviewScale = FileHelper.ResizePhoto(filepath, photo.Filename);
                else
                    photo.PreviewScale = 100;

                db.ArchiveImage.Add(photo);
                db.SaveChanges();
                return result;
            }
            catch
            {
                return photo.Filename;
            }
        }

        [HttpPost]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            OperationResult OperationResult = DeletePhoto(id ?? default(int));

            if (OperationResult.Success)
            {
                return Json(new { ID = id });
            }
            else
            {
                return Json(new { ID = "", message = OperationResult.Message });
            }

             
        }

        public OperationResult DeletePhoto(int id)
        {
            OperationResult opr = new OperationResult();
            opr.Success = false;
            opr.Message = "File not found.";
            var _photo = db.ArchiveImage.Find(id);

            if (_photo == null)
                return opr;

            var fileName = Path.GetFileName(_photo.Filename);
            string filepath = Server.MapPath("~/Content/Asset/Docs/" + _photo.ArchiveID);

            string thumbnail = Path.Combine(filepath, "Thumbnail/sml_" + fileName);
            filepath = Path.Combine(filepath, fileName);

            if (System.IO.File.Exists(filepath))
            {
                System.IO.File.Delete(filepath);

                if (System.IO.File.Exists(thumbnail))
                    System.IO.File.Delete(thumbnail);

                db.ArchiveImage.Remove(_photo);
                db.SaveChanges();
                opr.Success = true;
                opr.Message = "File Deleted Successfully.";
                return opr;
            }
            else
            {
                return opr;
            }

        }





    }
}