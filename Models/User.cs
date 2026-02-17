namespace Remark_API.Models;

public class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}