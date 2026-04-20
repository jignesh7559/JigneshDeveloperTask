using EmployeeTask.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EmployeeTask.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            return View(_context.Employees.ToList());
        }

              
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Employee emp, string EducationJson, IFormFile photo)
        {
            try
            {
                if (emp.DOB > DateTime.Now.AddYears(-18))
                {
                    ModelState.AddModelError("DOB", "Age must be 18+");
                }


                bool exists = _context.Employees.Any(x =>
                    x.FirstName == emp.FirstName &&
                    x.DOB == emp.DOB &&
                    x.ContactNo == emp.ContactNo);

                if (exists)
                {
                    ModelState.AddModelError("", "Duplicate employee not allowed");
                }


                if (photo != null)
                {
                    var ext = Path.GetExtension(photo.FileName).ToLower();

                    if (ext != ".jpg" && ext != ".png")
                    {
                        ModelState.AddModelError("PhotoPath", "Only JPG/PNG allowed");
                    }

                    if (photo.Length > 2 * 1024 * 1024) // 2MB
                    {
                        ModelState.AddModelError("PhotoPath", "Max size 2MB");
                    }
                }
                emp.EmployeeCode = "EMP" + new Random().Next(10000, 99999);

                if (!ModelState.IsValid)
                {
                    return View(emp);
                }


                if (photo != null)
                {
                    var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
                    var path = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        photo.CopyTo(stream);
                    }

                    emp.PhotoPath = fileName;
                }

                _context.Employees.Add(emp);
                _context.SaveChanges();

                if (!string.IsNullOrEmpty(EducationJson))
                {
                    var list = JsonSerializer.Deserialize<List<Education>>(EducationJson);

                    foreach (var edu in list)
                    {
                        edu.EmployeeId = emp.Id;
                        _context.Educations.Add(edu);
                    }

                    _context.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);

                TempData["Error"] = "Something went wrong while create record";

                return RedirectToAction("Index");
            }

        }

        public IActionResult Edit(int id, string returnUrl)
        {
            var emp = _context.Employees.Find(id);
            ViewBag.ReturnUrl = returnUrl;
            return View(emp);
        }
        [HttpPost]
        public IActionResult Edit(Employee emp, IFormFile photo, string returnUrl)
        {
            try
            {
                var existing = _context.Employees.FirstOrDefault(x => x.Id == emp.Id);

                if (existing == null)
                    return NotFound();

                existing.FirstName = emp.FirstName;
                existing.EmployeeCode = existing.EmployeeCode;
                existing.MiddleName = emp.MiddleName;
                existing.LastName = emp.LastName;
                existing.DOB = emp.DOB;
                existing.Gender = emp.Gender;
                existing.ContactNo = emp.ContactNo;
                existing.Email = emp.Email;
                existing.DOB = emp.DOB;
                existing.Age = emp.Age;


                if (photo != null)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        photo.CopyTo(stream);
                    }

                    existing.PhotoPath = fileName;
                }

                _context.SaveChanges();

                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                TempData["Error"] = "Something went wrong while edit record";

                return RedirectToAction("Index");
            }
        }       

        public IActionResult Delete(int id)
        {
            try
            {
                var emp = _context.Employees.FirstOrDefault(x => x.Id == id);

                if (emp == null)
                    return NotFound();

                // delete education first
                var eduList = _context.Educations
                                      .Where(e => e.EmployeeId == id)
                                      .ToList();

                _context.Educations.RemoveRange(eduList);
                _context.SaveChanges();

                // delete employee
                _context.Employees.Remove(emp);
                _context.SaveChanges();

                TempData["Success"] = "Employee deleted successfully";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // log error (optional)
                Console.WriteLine(ex.Message);

                TempData["Error"] = "Something went wrong while deleting record";

                return RedirectToAction("Index");
            }
        }
    }
}