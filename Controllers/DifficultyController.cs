using Microsoft.AspNetCore.Mvc;
using NZWalks.Models;

namespace NZWalks.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DifficultyController : ControllerBase
    {
        // In-memory list
        private static readonly List<Difficulty> difficulties = new List<Difficulty>();

        [HttpGet]
        public IActionResult GetAll() => Ok(difficulties);

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var difficulty = difficulties.FirstOrDefault(d => d.Id == id);
            if (difficulty == null) return NotFound();
            return Ok(difficulty);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Difficulty difficulty)
        {
            if (difficulty == null) return BadRequest();
            if (difficulty.Id == Guid.Empty) difficulty.Id = Guid.NewGuid();

            difficulties.Add(difficulty);
            return CreatedAtAction(nameof(GetById), new { id = difficulty.Id }, difficulty);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Difficulty difficulty)
        {
            var existing = difficulties.FirstOrDefault(d => d.Id == id);
            if (existing == null) return NotFound();

            existing.Name = difficulty.Name;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var existing = difficulties.FirstOrDefault(d => d.Id == id);
            if (existing == null) return NotFound();

            difficulties.Remove(existing);
            return NoContent();
        }
    }
}
