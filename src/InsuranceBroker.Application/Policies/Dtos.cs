namespace InsuranceBroker.Application.Policies;

public record PolicyDto(Guid Id, string PolicyNumber, string HolderName, string Product, decimal Premium, DateOnly StartDate, DateOnly EndDate);
public record CreatePolicyRequest(string PolicyNumber, string HolderName, string Product, decimal Premium, DateOnly StartDate, DateOnly EndDate);
public record UpdatePolicyRequest(string HolderName, string Product, decimal Premium, DateOnly StartDate, DateOnly EndDate);
