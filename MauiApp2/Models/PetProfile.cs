namespace MauiApp2.Models;

public class PetProfile
{
    public string Name { get; set; } = "";
    public string Age { get; set; } = "";
    public string Character { get; set; } = "";
    public List<PetPhoto> Photos { get; set; } = [];
}
