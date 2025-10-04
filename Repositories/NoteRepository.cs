using Dapper;

public class NoteRepository
{
    private readonly DapperContext _context;

    public NoteRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Note>> GetNotesByUser(int userId)
    {
        var query = "SELECT * FROM Notes WHERE UserId = @UserId AND IsDeleted = 0";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Note>(query, new { UserId = userId });
    }

    public async Task<Note?> GetNoteById(int id, int userId)
    {
        var query = "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId AND IsDeleted = 0";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Note>(query, new { Id = id, UserId = userId });
    }

    public async Task<int> CreateNote(Note note)
    {
        var query = @"INSERT INTO Notes (UserId, Title, Content, CreatedAt, UpdatedAt, IsArchived, IsDeleted)
                      VALUES (@UserId, @Title, @Content, GETDATE(), GETDATE(), 0, 0)";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteAsync(query, note);
    }

    public async Task<int> UpdateNote(Note note)
    {
        var query = @"UPDATE Notes SET Title = @Title, Content = @Content, UpdatedAt = GETDATE()
                      WHERE Id = @Id AND UserId = @UserId AND IsDeleted = 0";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteAsync(query, note);
    }

    public async Task<int> DeleteNote(int id, int userId)
    {
        var query = "DELETE FROM Notes WHERE Id = @Id AND UserId = @UserId";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteAsync(query, new { Id = id, UserId = userId });
    }     
}
