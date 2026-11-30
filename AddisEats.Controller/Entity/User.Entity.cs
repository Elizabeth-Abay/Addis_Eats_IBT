namespace AddisEats.Entity;


public class UserEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString("D");
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
    public string PasswordHash { get; set; } = string.Empty;
    public List<RefreshTokenEntity> RefreshTokens { get; set; } = new();


    public UserEntity() { }

    public UserEntity(string id , string UserName , string Role , string PasswordHash)
    {
        this.Id = id;
        this.Username = UserName;
        this.Role = Role;
        this.PasswordHash = PasswordHash;
    }

}