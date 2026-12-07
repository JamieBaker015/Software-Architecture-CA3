// done to be able to use the GameGiveaway model in  
namespace CA3Project.Models;

public class GameGiveaway
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Platforms { get; set; }
    public string? Type { get; set; }
    public string? Image { get; set; }
    public string? End_Date { get; set; }
    public string? Open_Giveaway { get; set; }
}