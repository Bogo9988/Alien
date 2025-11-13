namespace AvaloniaApplication1.Models;


public class Character
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string Actor { get; set; } = "";
    public Race Race { get; set; }
    public int BirthYear { get; set; }
}