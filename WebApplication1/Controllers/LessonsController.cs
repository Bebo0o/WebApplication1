using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        //static List<lessons> lessons = new List<lessons>
        //{
        //    new lessons { ID = 1, title = "Lesson 1", project = "Project A", department = "Dept 1", segment = "Segment X", vendor = "Vendor 1", client = "Client A", contact = "Contact A" },
        //    new lessons { ID = 2, title = "Lesson 2", project = "Project B", department = "Dept 2", segment = "Segment Y", vendor = "Vendor 2", client = "Client B", contact = "Contact B" }
        //};
        private readonly FIRST_API _context;
        public LessonsController(FIRST_API context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<lessons>>> GetLessons()
        {
            return Ok(await _context.Lessons.ToListAsync());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<lessons>> GetLessonsById(int id)
        {
            var book = await _context.Lessons.FindAsync(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }
        [HttpPost]
       
        public async Task<ActionResult<lessons>> AddLesson(lessons newLesson)
        {
            if (newLesson == null)
                return BadRequest();

            _context.Lessons.Add(newLesson);
            await _context.SaveChangesAsync();

            // Returns 201 Created with location header
            return CreatedAtAction(nameof(GetLessonsById), new { ID = newLesson.ID }, newLesson);
        }


        //[HttpGet("{id}")]
        //public ActionResult<lessons> GetLessonById(int id)
        //{
        //    var lesson = lessons.FirstOrDefault(l => l.ID == id);
        //    if (lesson == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(lesson);
        //}
        //[HttpPost]
        //public ActionResult<lessons> CreateLesson([FromBody] lessons newLesson)
        //{
        //    newLesson.ID = lessons.Max(l => l.ID) + 1;
        //    lessons.Add(newLesson);
        //    return CreatedAtAction(nameof(GetLessonById), new { id = newLesson.ID }, newLesson);
        //}
    }
}
