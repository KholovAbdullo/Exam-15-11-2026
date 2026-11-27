namespace Domain.Filters;

public class PositionFilter
{
    public string? Title { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
}
