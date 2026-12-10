namespace decanet.DataClass;

public class UserToken
{
    public int UserId { get; set; }
    public string Email { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
}