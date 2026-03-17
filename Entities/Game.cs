namespace UniBet.Entities;

public class Game : EntitiyBase
{
    public string Name { get; private set; }
    public decimal OddATeam { get; private set; }
    public decimal OddBTeam { get; private set; }
    public decimal OddHouse { get; private set; }
    public string ATeam { get; private set; }
    public string BTeam { get; private set; }
    public DateTime SortDate { get; private set; }
    public DateTime FinishDate { get; private set; }

    public Game
    (
        string name, decimal oddATeam, decimal oddBTeam, 
        decimal oddHouse, string aTeam, string bTeam,
        DateTime sortDate, DateTime finishDate
    )
    {
        if(string.IsNullOrEmpty(name)) throw new Exception("Game name cannot be null");
        
        if(string.IsNullOrEmpty(aTeam)) throw new Exception("Team A name cannot be null");
        if(string.IsNullOrEmpty(bTeam)) throw new Exception("Team B name cannot be null");
        
        
        this.Name = name;
        this.OddATeam = oddATeam;
        this.OddBTeam = oddBTeam;
        this.OddHouse = oddHouse;
        this.ATeam = aTeam;
        this.BTeam = bTeam;
        this.SortDate = sortDate;
        this.FinishDate = finishDate;
        this.CreatedAt = DateTime.Now;
        
        
    }

    public void Edit(string name, DateTime sortDate,  DateTime finishDate)
    {
        // validaçoes necessarias
        
        this.Name = name;
        this.SortDate = sortDate;
        this.FinishDate = finishDate;
        
        
    }
}