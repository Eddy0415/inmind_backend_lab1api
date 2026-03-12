namespace lab1api.Models
{
    public class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }
        public string? ImageUrl { get; set; }
    }
}