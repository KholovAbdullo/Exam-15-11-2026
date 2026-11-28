namespace Domain.Filters;

public class PositionFilter
{
    public string? Title { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public int Page {get; set;}=1;
    public int PageSize {get; set;}=10;   
}
