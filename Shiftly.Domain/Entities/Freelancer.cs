namespace Shiftly.Domain.Entities
{
  public class Freelancer
  {
    public int FreelancerId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
  }
}