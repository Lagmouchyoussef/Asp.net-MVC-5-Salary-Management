using System.Data.Entity;



using System.Linq;



using System.Net;



using System.Web.Mvc;



using SalaryManagement.Models;







namespace SalaryManagement.Controllers



{



    public class DepartmentController : Controller



    {



        private EmployeeContext db = new EmployeeContext();







        public ActionResult Index()



        {



            return View(db.Departments.ToList());



        }







        public ActionResult Details(int? id)



        {



            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);



            Department department = db.Departments.Find(id);



            if (department == null) return HttpNotFound();



            return View(department);



        }







        public ActionResult Create()



        {



            return View();



        }







        [HttpPost]



        [ValidateAntiForgeryToken]



        public ActionResult Create([Bind(Include = "Id,Description")] Department department)



        {



            if (ModelState.IsValid)



            {



                db.Departments.Add(department);



                db.SaveChanges();



                return RedirectToAction("Index");



            }



            return View(department);



        }







        public ActionResult Edit(int? id)



        {



            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);



            Department department = db.Departments.Find(id);



            if (department == null) return HttpNotFound();



            return View(department);



        }







        [HttpPost]



        [ValidateAntiForgeryToken]



        public ActionResult Edit([Bind(Include = "Id,Description")] Department department)



        {



            if (ModelState.IsValid)



            {



                db.Entry(department).State = EntityState.Modified;



                db.SaveChanges();



                return RedirectToAction("Index");



            }



            return View(department);



        }







        public ActionResult Delete(int? id)



        {



            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);



            Department department = db.Departments.Find(id);



            if (department == null) return HttpNotFound();



            return View(department);



        }







        [HttpPost, ActionName("Delete")]



        [ValidateAntiForgeryToken]



        public ActionResult DeleteConfirmed(int id)



        {



            if (id <= 0) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);







            Department department = db.Departments.Find(id);



            if (department == null) return HttpNotFound();



            if (db.Employees.Any(s => s.DepartmentId == id))



                return new HttpStatusCodeResult(HttpStatusCode.Conflict, "A department used by employees cannot be deleted.");



            db.Departments.Remove(department);



            db.SaveChanges();



            return RedirectToAction("Index");



        }







        protected override void Dispose(bool disposing)



        {



            if (disposing) db.Dispose();



            base.Dispose(disposing);



        }



    }



}