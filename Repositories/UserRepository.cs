using Dapper;

public class UserRepository
{
    private readonly DapperContext _context;

    public UserRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsername(string username)
    {
        var query = "SELECT * FROM Users WHERE Username = @Username";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(query, new { Username = username });
    }

    public async Task<int> Register(User user)
    {
        var query = @"INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt, UpdatedAt)
                      VALUES (@Username, @Email, @PasswordHash, @Role, GETDATE(), GETDATE())";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteAsync(query, user);
    }
}
