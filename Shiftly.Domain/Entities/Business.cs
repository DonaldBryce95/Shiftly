namespace Shiftly.Domain.Entities
{
  public class Business
  {
    public int BusinessId { get; set; }

    public string Cnpj { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
  }
}