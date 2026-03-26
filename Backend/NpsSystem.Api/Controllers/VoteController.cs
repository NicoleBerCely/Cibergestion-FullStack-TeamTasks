using Microsoft.AspNetCore.Mvc;
using NpsSystem.Application;
using NpsSystem.Domain;
using NpsSystem.Domain.Entities;

namespace NpsSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoteController : ControllerBase
{
    private readonly IVoteRepository _repository;

    public VoteController(IVoteRepository repository) => _repository = repository;

    [HttpPost]
    public async Task<IActionResult> PostVote([FromBody] Vote vote)
    {
        var result = await _repository.SaveVoteAsync(vote);
        return result ? Ok("Voto guardado correctamente") : BadRequest("Error al guardar");
    }

    [HttpGet("nps")]
    public async Task<IActionResult> GetNps()
    {
        var score = await _repository.GetNpsScoreAsync();
        return Ok(new { npsScore = score });
    }
}