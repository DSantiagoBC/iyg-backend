namespace iyg_backend.Models.input;

public class User
{
    public string? name { get; set; }
    public required string username { get; set; }
    public required string password { get; set; }
}
