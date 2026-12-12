using ATM.Domain.Models.Enums;

namespace ATM.Domain.Models.DTOs;

public class AdminUserDetailsDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Balance { get; set; }
    public decimal TotalDeposits { get; set; }
    public decimal TotalWithdrawals { get; set; }
    public int TransactionCount { get; set; }
    public List<TransactionDto> RecentTransactions { get; set; } = new List<TransactionDto>();
}