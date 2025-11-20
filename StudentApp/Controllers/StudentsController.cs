using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;

namespace StudentApp.Controllers
{
    public class StudentsController : Controller
    {
        private static List<Student> _students = new List<Student>
        {
            new Student
            {
                Id = 1,
                FirstName = "Adejuwon",
                LastName = "Olanrewaju",
                Age = 20
            },
            new Student
            {
                Id = 2,
                FirstName = "Precious",
                LastName = "Matthias",
                Age = 20
            },
            new Student
            {
                Id = 3,
                FirstName = "Isreal",
                LastName = "Omoseyin",
                Age = 20
            },
            new Student
            {
                Id = 4,
                FirstName = "Ade",
                LastName = "Adeola",
                Age = 20
            }
        };
        //read(list)
        public IActionResult Index(string searchTerm, int? minAge, int? maxAge)
        {
            var students = _students.AsQueryable();

            // Filter by search term (first or last name)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                students = students.Where(s =>
                    s.FirstName.ToLower().Contains(searchTerm) ||
                    s.LastName.ToLower().Contains(searchTerm));
            }

            // Filter by age range
            if (minAge.HasValue)
            {
                students = students.Where(s => s.Age >= minAge.Value);
            }

            if (maxAge.HasValue)
            {
                students = students.Where(s => s.Age <= maxAge.Value);
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.MinAge = minAge;
            ViewBag.MaxAge = maxAge;

            return View(students.ToList());
        }
        //create(get)
        public IActionResult Create()
        {
            return View();
        }
        //create(Post)
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            student.Id = _students.Max(x => x.Id)+ 1;
            _students.Add(student);
            return RedirectToAction("Index");
        }
        //edit,update(get)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          
        public IActionResult Edit(int id)
            {
            var student = _students.FirstOrDefault(x => x.Id == id);
            if(student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student updatedstudent)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedstudent);
            }
            //Look for student with this id
            var student = _students.FirstOrDefault(x => x.Id == updatedstudent.Id);
            //if the student was not found return not found result
            if(student == null)
            {
                return NotFound();
            }
            student.FirstName = updatedstudent.FirstName;
            student.LastName = updatedstudent.LastName;
            student.Age = updatedstudent.Age;
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var student = _students.FirstOrDefault(x => x.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _students.FirstOrDefault(x => x.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            _students.Remove(student);
            return RedirectToAction("Index");
        }


    }
}
