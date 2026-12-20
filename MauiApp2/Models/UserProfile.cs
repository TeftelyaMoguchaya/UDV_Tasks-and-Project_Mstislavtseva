namespace MauiApp2.Models;

public class UserProfile
{
    public string Username { get; set; } = "";
    public string Status { get; set; } = "";
    public string Email { get; set; } = "";
    public string Avatar { get; set; } = "avatar_dog";
    public PetProfile Pet { get; set; } = new();
}
