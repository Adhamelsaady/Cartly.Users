namespace Cartly.Users.Core.DTO;

public record RegisterRequest(string? Email, string? Password, string? PersonName, GenderOption Gender)
{
    public RegisterRequest() : this(default , default , default , default){} 
}