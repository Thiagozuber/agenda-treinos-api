using AgendaTreinos.Api.Data;
using AgendaTreinos.Api.Domain;
using AgendaTreinos.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaTreinos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly AgendaTreinosDbContext _db;
    public AlunosController(AgendaTreinosDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlunoResponse>>> Listar(CancellationToken ct)
        => Ok(await _db.Alunos.OrderBy(a => a.Nome)
            .Select(a => new AlunoResponse(a.Id, a.Nome, a.Email, a.CriadoEm)).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlunoResponse>> Obter(int id, CancellationToken ct)
    {
        var aluno = await _db.Alunos.FindAsync(new object[] { id }, ct);
        return aluno is null ? NotFound(new ErroResponse("Aluno não encontrado."))
            : Ok(new AlunoResponse(aluno.Id, aluno.Nome, aluno.Email, aluno.CriadoEm));
    }

    [HttpPost]
    public async Task<ActionResult<AlunoResponse>> Criar(AlunoRequest request, CancellationToken ct)
    {
        if (await _db.Alunos.AnyAsync(a => a.Email == request.Email, ct))
            return Conflict(new ErroResponse("Já existe aluno com este e-mail."));
        var aluno = new Aluno { Nome = request.Nome.Trim(), Email = request.Email.Trim().ToLowerInvariant() };
        _db.Alunos.Add(aluno);
        await _db.SaveChangesAsync(ct);
        var response = new AlunoResponse(aluno.Id, aluno.Nome, aluno.Email, aluno.CriadoEm);
        return CreatedAtAction(nameof(Obter), new { id = aluno.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AlunoResponse>> Atualizar(int id, AlunoRequest request, CancellationToken ct)
    {
        var aluno = await _db.Alunos.FindAsync(new object[] { id }, ct);
        if (aluno is null) return NotFound(new ErroResponse("Aluno não encontrado."));
        if (await _db.Alunos.AnyAsync(a => a.Email == request.Email && a.Id != id, ct))
            return Conflict(new ErroResponse("Já existe aluno com este e-mail."));
        aluno.Nome = request.Nome.Trim();
        aluno.Email = request.Email.Trim().ToLowerInvariant();
        await _db.SaveChangesAsync(ct);
        return Ok(new AlunoResponse(aluno.Id, aluno.Nome, aluno.Email, aluno.CriadoEm));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
    {
        var aluno = await _db.Alunos.FindAsync(new object[] { id }, ct);
        if (aluno is null) return NotFound(new ErroResponse("Aluno não encontrado."));
        _db.Alunos.Remove(aluno);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("{id:int}/historico")]
    public async Task<ActionResult<IEnumerable<CheckInResponse>>> Historico(int id, CancellationToken ct)
    {
        if (!await _db.Alunos.AnyAsync(a => a.Id == id, ct))
            return NotFound(new ErroResponse("Aluno não encontrado."));
        return Ok(await _db.CheckIns.Where(c => c.AlunoId == id)
            .OrderByDescending(c => c.RealizadoEm)
            .Select(c => new CheckInResponse(c.Id, c.AlunoId, c.TreinoId, c.RealizadoEm, c.Observacao))
            .ToListAsync(ct));
    }
}
