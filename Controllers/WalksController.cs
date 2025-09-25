using Microsoft.AspNetCore.Mvc;
using NZWalks.Models;

namespace NZWalks.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalkController : ControllerBase
    {
        private static readonly List<Walk> walks = new List<Walk>();

        [HttpGet]
        public IActionResult GetAll() => Ok(walks);

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var walk = walks.FirstOrDefault(w => w.Id == id);
            if (walk == null) return NotFound();
            return Ok(walk);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Walk walk)
        {
            if (walk == null) return BadRequest();
            if (walk.Id == Guid.Empty) walk.Id = Guid.NewGuid();

            walks.Add(walk);
            return CreatedAtAction(nameof(GetById), new { id = walk.Id }, walk);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Walk walk)
        {
            var existing = walks.FirstOrDefault(w => w.Id == id);
            if (existing == null) return NotFound();

            existing.Name = walk.Name;
            existing.Description = walk.Description;
            existing.LengthinKm = walk.LengthinKm;
            existing.WalkImageUrl = walk.WalkImageUrl;
            existing.DifficultyId = walk.DifficultyId;
            existing.RegionId = walk.RegionId;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var existing = walks.FirstOrDefault(w => w.Id == id);
            if (existing == null) return NotFound();

            walks.Remove(existing);
            return NoContent();
        }
    }
}
