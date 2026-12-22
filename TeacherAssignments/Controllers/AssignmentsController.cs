using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TryWeb.Data;
using TryWeb.Models;

namespace TryWeb.Controllers
{
    public class AssignmentsController : Controller
    {

        private readonly ApplicationDbcontext _context;

        public AssignmentsController(ApplicationDbcontext context)
        {
            _context = context;
        }

        // GET: Assignments
        public async Task<IActionResult> Index()
        {
            var applicationDbcontext = _context.assignment.Include(a => a.Subject).Include(a => a.Teacher);
            return View(await applicationDbcontext.ToListAsync());
        }

        // GET: Assignments/Details/5
        public async Task<IActionResult> Details(int id)
        {


            var assignment = await _context.assignment
                .Include(a => a.Subject)
                .Include(a => a.Teacher)
                .FirstOrDefaultAsync(m => m.AssignmentID == id);

            if (assignment == null)
                return NotFound();

return View(assignment);
        }


        public IActionResult Create()
        {
            var teachers = _context.teacher.ToList();
            var subjects = _context.subjects.ToList();

            viewmodelass viewmodelass = new viewmodelass()
            {
                Teacher = teachers,
                Subject = subjects,

            };
            return View(viewmodelass);

        }


        [HttpPost]

        public async Task<IActionResult> Create( Assignment assignment)
        {

            var teacher = await _context.teacher.FindAsync(assignment.TeacherID);
            var subject = await _context.subjects.FindAsync(assignment.SubjectID);

            if (teacher == null || subject == null)
                return RedirectToAction("Create");

            _context.Add(assignment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

            
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            var assignment = await _context.assignment.FindAsync(id);

            if (assignment == null)
                return NotFound();

var teachers = await _context.teacher.ToListAsync();
            var subjects = await _context.subjects.ToListAsync();

            viewmodelass viewmodelass = new viewmodelass()
            {
                Teacher = teachers,
                Subject = subjects,

                TeacherID = assignment.TeacherID,
                SubjectID = assignment.SubjectID,

                AssignedDate = assignment.AssignedDate,
                

            };
            return View(viewmodelass);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AssignmentID,TeacherID,SubjectID,AssignedDate")] Assignment assignment)
        {
            var assignment1 = await _context.assignment.FindAsync(id);

            if (assignment1 == null)
                return NotFound();

assignment1.SubjectID = assignment.SubjectID;
            assignment1.AssignedDate = assignment.AssignedDate;
            assignment1.TeacherID = assignment.TeacherID;

            _context.Update(assignment1);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            

            var assignment = await _context.assignment
                .Include(a => a.Subject)
                .Include(a => a.Teacher)
                .FirstOrDefaultAsync(m => m.AssignmentID == id);

            if (assignment == null)
                return NotFound();

return View(assignment);
        }


        [HttpPost, ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var assignment = await _context.assignment.FindAsync(id);
            if (assignment != null)
            {
                _context.assignment.Remove(assignment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


    }
}
