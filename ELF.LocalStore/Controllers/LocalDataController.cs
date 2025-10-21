using ELF.LocalStore.Interfaces;
using ELF.LocalStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace ELF.LocalStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LocalDataController(ILocalDataRepository repository, ILogger<LocalDataController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocalData>>> GetAll()
    {
        logger.LogInformation("Iniciando GET /api/localdata para listar todos os registros");

        var data = await repository.GetAllAsync();

        logger.LogInformation("GET /api/localdata retornou {Count} registros", data.Count());
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LocalData>> Get(int id)
    {
        logger.LogInformation("Iniciando GET /api/localdata/{Id}", id);

        var item = await repository.GetByIdAsync(id);

        if (item is null)
        {
            logger.LogWarning("LocalData com Id={Id} não encontrado", id);
            return NotFound();
        }

        logger.LogInformation("LocalData com Id={Id} retornado com sucesso", id);
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<LocalData>> Post(LocalData data)
    {
        logger.LogInformation("Recebido POST /api/localdata com chave {Key}", data.Key);

        var created = await repository.AddAsync(data);

        logger.LogInformation("LocalData criado com Id={Id} e chave {Key}", created.Id, created.Key);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, LocalData data)
    {
        logger.LogInformation("Recebido PUT /api/localdata/{Id}", id);

        if (id != data.Id)
        {
            logger.LogWarning("PUT /api/localdata falhou: Id do corpo ({BodyId}) difere do parâmetro ({ParamId})", data.Id, id);
            return BadRequest(new { message = "O ID informado não corresponde ao recurso." });
        }

        await repository.UpdateAsync(data);

        logger.LogInformation("LocalData com Id={Id} atualizado com sucesso", id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("Recebido DELETE /api/localdata/{Id}", id);

        await repository.DeleteAsync(id);

        logger.LogInformation("LocalData com Id={Id} removido com sucesso (se existia)", id);
        return NoContent();
    }

    [HttpGet("/health")]
    public IActionResult Health()
    {
        logger.LogDebug("Verificação de saúde (/health) executada");
        return Ok(new { status = "ok", timestamp = DateTime.UtcNow });
    }
}
