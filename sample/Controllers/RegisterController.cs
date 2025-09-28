using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using sample.Models;

namespace sample.Controllers
{
    public class RegisterController : Controller
    {
        MVCEntities s = new MVCEntities();
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create( Register obj)
        {

            s.Registers.Add(obj);
            s.SaveChanges();
            return View();
        }
        public ActionResult Read()
        {
            var data = s.Registers.ToList();
            return View(data);
        }
        [HttpGet]
         public ActionResult Update(int id)
        {
            var data = s.Registers.Where(x => x.RegisterID == id).SingleOrDefault();
            return View(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int id,Register obj)
        {
            var data = s.Registers.FirstOrDefault(x => x.RegisterID == id);
            if (data != null)
            {
                data.Tilte = obj.Tilte;
                data.Firstname = obj.Firstname;
                data.Lastname = obj.Lastname;
                data.Gender = obj.Gender;
                data.gurdain = obj.gurdain;
                data.DOB = obj.DOB;
                data.MailId = obj.MailId;
                data.Username = obj.Username;
                data.Password = obj.Password;
                s.SaveChanges();
                return RedirectToAction("Read");
            }
            else
                return View();
        }
        public ActionResult Delete(int id)
        {
            var data = s.Registers.FirstOrDefault(x => x.RegisterID == id);
            if (data != null)
            {
                s.Registers.Remove(data);
                s.SaveChanges();
                return RedirectToAction("Read");
            }
            else
                return View();
        }
    }
}