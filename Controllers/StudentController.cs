using Faller_ELNET1_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class StudentController : Controller
    {
        // Temporary storage (in-memory list)
        static List<Student> students = new List<Student>();

        // GET
        public IActionResult Index()
        {
            return View(students);
        }

        // POST
        [HttpPost]
        public IActionResult Index(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            // Check for duplicate ID
            var duplicateId = students.Any(s => s.Id == student.Id);
            if (duplicateId)
            {
                TempData["ToastMessage"] = "Error: A student with this ID already exists!";
                TempData["ToastType"] = "danger";
                return RedirectToAction("Index");
            }

            // Check for duplicate Name (case-insensitive)
            var duplicateName = students.Any(s => string.Equals(s.Name.Trim(), student.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (duplicateName)
            {
                TempData["ToastMessage"] = "Error: A student with this name already exists!";
                TempData["ToastType"] = "danger";
                return RedirectToAction("Index");
            }

            // No duplicates, safe to add
            students.Add(student);

            TempData["ToastMessage"] = "Student added successfully!";
            TempData["ToastType"] = "success";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
                TempData["ToastMessage"] = "Student deleted successfully!";
                TempData["ToastType"] = "danger"; // can be info, success, warning
            }
            return RedirectToAction("Index");
        }

        // GET: Load student into form
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Save updated student
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            // Find the student to update
            var existingStudent = students.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent == null)
            {
                TempData["ToastMessage"] = "Error: Student not found!";
                TempData["ToastType"] = "danger";
                return RedirectToAction("Index");
            }

            // Check for duplicate ID in other students
            var duplicateId = students.Any(s => s.Id == student.Id && s != existingStudent);
            if (duplicateId)
            {
                TempData["ToastMessage"] = "Error: Another student with this ID already exists!";
                TempData["ToastType"] = "danger";
                return RedirectToAction("Index");
            }

            // Check for duplicate Name in other students (case-insensitive)
            var duplicateName = students.Any(s =>
                string.Equals(s.Name.Trim(), student.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                && s != existingStudent);
            if (duplicateName)
            {
                TempData["ToastMessage"] = "Error: Another student with this name already exists!";
                TempData["ToastType"] = "danger";
                return RedirectToAction("Index");
            }

            // No duplicates, safe to update
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Course = student.Course; // copy other fields as needed

            TempData["ToastMessage"] = "Student updated successfully!";
            TempData["ToastType"] = "info"; // blue toast for info

            return RedirectToAction("Index");
        }
    }
}