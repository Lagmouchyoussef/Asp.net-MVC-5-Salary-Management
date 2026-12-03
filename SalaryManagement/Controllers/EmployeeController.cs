using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using SalaryManagement.Models;

namespace SalaryManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private EmployeeContext db = new EmployeeContext();

        public ActionResult Index(string employeeLastName, int? departmentId)
        {
            var employees = db.Employees.Include(s => s.Department);

            if (!string.IsNullOrWhiteSpace(employeeLastName))
                employees = employees.Where(s => s.LastName.Contains(employeeLastName));

            if (departmentId.HasValue && departmentId.Value > 0)
                employees = employees.Where(s => s.DepartmentId == departmentId.Value);

            ViewBag.DepartmentFilterList = new SelectList(db.Departments, "Id", "Description", departmentId);
            return View(employees.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var employee = db.Employees.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
            if (employee == null) return HttpNotFound();
            return View(employee);
        }

        public ActionResult Create()
        {
            ViewBag.DepartmentList = new SelectList(db.Departments, "Id", "Description");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,LastName,FirstName,JobTitle,Salary,DateOfBirth,Email,Phone,DepartmentId")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DepartmentList = new SelectList(db.Departments, "Id", "Description", employee.DepartmentId);
            return View(employee);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Employee employee = db.Employees.Find(id);
            if (employee == null) return HttpNotFound();

            ViewBag.DepartmentList = new SelectList(db.Departments, "Id", "Description", employee.DepartmentId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,LastName,FirstName,JobTitle,Salary,DateOfBirth,Email,Phone,DepartmentId")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Entry(employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DepartmentList = new SelectList(db.Departments, "Id", "Description", employee.DepartmentId);
            return View(employee);
        }

        public ActionResult Delete(int? id)
        {
            if (!id.HasValue) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var employee = db.Employees.Include(s => s.Department).FirstOrDefault(s => s.Id == id.Value);
            if (employee == null) return HttpNotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (id <= 0) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Employee employee = db.Employees.Find(id);
            if (employee == null) return HttpNotFound();
            db.Employees.Remove(employee);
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
