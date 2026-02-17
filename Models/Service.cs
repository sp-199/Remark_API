namespace Remark_API.Models;

public class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public int DurationMinutes { get; set; }
}