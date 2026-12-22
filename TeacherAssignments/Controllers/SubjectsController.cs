using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TryWeb.Data;
using TryWeb.Models;

namespace TryWeb.Controllers
{
    public class SubjectsController : Controller
    {
        private readonly ApplicationDbcontext _context;

        public SubjectsController(ApplicationDbcontext context)
        {
            _context = context;
        }

        // GET: Subjects
        public async Task<IActionResult> Index()
        {
            var getall= await _context.subjects.ToListAsync();
            return View(getall);
        }

        
        public async Task<IActionResult> Details(int? id)
        {

            var subject = await _context.subjects
                .FirstOrDefaultAsync(m => m.SubjectID == id);
          

            return View(subject);
        }

        // GET: Subjects/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubjectID,Name,Grade,Duration")] Subject subject)
        {
          
                _context.Add(subject);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
           
        }

        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }
            return View(subject);
        }

     
        [HttpPost]
  
        public async Task<IActionResult> Edit(int id, [Bind("SubjectID,Name,Grade,Duration")] Subject subject)
        {
            if (id != subject.SubjectID)
            {
                return NotFound();
            }

          
                    _context.Update(subject);
                    await _context.SaveChangesAsync();
                
              
       
                return RedirectToAction(nameof(Index));
         
            
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.subjects
                .FirstOrDefaultAsync(m => m.SubjectID == id);
            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _context.subjects.FindAsync(id);
            if (subject != null)
            {
                _context.subjects.Remove(subject);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

      
    }
}
