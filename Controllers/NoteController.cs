using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly NoteRepository _repo;

    public NotesController(NoteRepository repo)
    {
        _repo = repo;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdClaim, out var userId) ? userId : 0;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notes = await _repo.GetNotesByUser(GetUserId());
        return Ok(notes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var note = await _repo.GetNoteById(id, GetUserId());
        if (note == null)
            return NotFound(new { message = "Note not found" });

        return Ok(note);
    }

    [HttpPost]
    public async Task<IActionResult> Create(NoteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required" });

        var note = new Note
        {
            UserId = GetUserId(),
            Title = dto.Title,
            Content = dto.Content
        };

        await _repo.CreateNote(note);
        return Ok(new { message = "Note created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, NoteDto dto)
    {
        var existing = await _repo.GetNoteById(id, GetUserId());
        if (existing == null)
            return NotFound(new { message = "Note not found" });

        existing.Title = dto.Title;
        existing.Content = dto.Content;

        var updated = await _repo.UpdateNote(existing);
        return updated == 0
            ? StatusCode(500, new { message = "Update failed" })
            : Ok(new { message = "Note updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _repo.GetNoteById(id, GetUserId());
        if (note == null)
            return NotFound(new { message = "Note not found" });

        await _repo.DeleteNote(id, GetUserId());
        return Ok(new { message = "Note deleted" });
    }
}
