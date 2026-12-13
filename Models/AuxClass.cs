namespace decanet.Models;

public class LoginRequest{
    public string Email { get; set; } = "";
    public string Locate { get; set; } = "";
}


public class JWTRequest{
    public string Token { get; set; } = "";
    public string Email { get; set; } = "";
    public string User_id { get; set; } = "";
}