namespace InsuranceBroker.Domain.Entities;

public class Policy
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string PolicyNumber { get; set; } = string.Empty;
    public string HolderName { get; set; } = string.Empty;
    public string Product { get; set; } = string.Empty;
    public decimal Premium { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
