using Microsoft.AspNetCore.Mvc;
using NZWalks.Models;

namespace NZWalks.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegionsController : ControllerBase
    {
        private static readonly List<Region> regions = new List<Region>();

        [HttpGet]
        public IActionResult GetAll() => Ok(regions);

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var region = regions.FirstOrDefault(r => r.Id == id);
            if (region == null) return NotFound();
            return Ok(region);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Region region)
        {
            if (region == null) return BadRequest();
            if (region.Id == Guid.Empty) region.Id = Guid.NewGuid();

            regions.Add(region);
            return CreatedAtAction(nameof(GetById), new { id = region.Id }, region);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Region region)
        {
            var existing = regions.FirstOrDefault(r => r.Id == id);
            if (existing == null) return NotFound();

            existing.Code = region.Code;
            existing.Name = region.Name;
            existing.RegionImageUrl = region.RegionImageUrl;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var existing = regions.FirstOrDefault(r => r.Id == id);
            if (existing == null) return NotFound();

            regions.Remove(existing);
            return NoContent();
        }
    }
}
