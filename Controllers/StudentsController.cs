using lab1api.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab1api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Email = "alice@email.com", Age = 20 },
            new Student { Id = 2, Name = "Bob", Email = "bob@email.com", Age = 22 },
            new Student { Id = 3, Name = "Carol", Email = "carol@email.com", Age = 21 }
        };

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }
        [HttpGet("{id}")]
        public IActionResult GetStudentById([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound($"Student with ID {id} was not found");

            return Ok(student);
        }
        [HttpGet("search")]
        public IActionResult SearchByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Name cannot be empty");

            var result = students.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

            if (result.Count == 0)
                return NotFound($"No students found with name '{name}'");

            return Ok(result);
        }
        [HttpGet("date")]
        public IActionResult GetLocalizedDate([FromHeader(Name = "Accept-Language")] string language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return BadRequest("Accept-Language header is required");
            try
            {
                var culture = new System.Globalization.CultureInfo(language);
                var date = DateTime.Now.ToString("D", culture);
                return Ok($"Current date in '{language}': {date}");
            }
            catch (System.Globalization.CultureNotFoundException)
            {
                return BadRequest($"Language '{language}' is not supported");
            }
            finally
            {
                Console.WriteLine("GetLocalizedDate was called");
            }
        }
        [HttpPost("{id}/update-name")]
        public IActionResult UpdateStudentName([FromRoute] int id, [FromBody] UpdateStudentDto dto)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name cannot be empty");

            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound($"Student with ID {id} was not found");

            student.Name = dto.Name;
            return Ok(student);
        }

        [HttpPost("{id}/upload-image")]
        public async Task<IActionResult> UploadImage([FromRoute] int id, IFormFile image)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            if (image == null || image.Length == 0)
                return BadRequest("Please provide a valid image");

            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound($"Student with ID {id} was not found");

            var fileName = $"student_{id}_{image.FileName}";
            var path = Path.Combine("wwwroot", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            student.ImageUrl = $"http://localhost:5238/{fileName}";

            return Ok(student);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound($"Student with ID {id} was not found");

            students.Remove(student);
            return NoContent();
        }
    }
}