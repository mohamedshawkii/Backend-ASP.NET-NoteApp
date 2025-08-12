using Microsoft.AspNetCore.Mvc;
using MyNote.Data;
using MyNote.Models.Implementation;
using MyNote.Models;

namespace MyNote.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoteController : ControllerBase
    {
        private Repository<Note> NotesService;
        public NoteController(ApplicationDbContext context)
        {
            NotesService = new Repository<Note>(context);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Note note)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await NotesService.UpdateAsync(note);
            return Ok(result);
        }

        //[HttpDelete("delete/{id}")]
        [HttpPost("delete")]
        public async Task<IActionResult> Delete(Note note)
        {
            var result = await NotesService.DeleteAsync(note.Id);
            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var Notes = await NotesService.GetAllAsync();
            return Ok(Notes);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add(Note note)
        {
            if (ModelState.IsValid)
            {
                await NotesService.AddAsync(note);
                return Ok();
            }
            return BadRequest();
        }
    }
}
