using ELF.LocalStore.Data;
using ELF.LocalStore.Interfaces;
using ELF.LocalStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ELF.LocalStore.Repositories;

public class LocalDataRepository(LocalStoreContext context, ILogger<LocalDataRepository> logger) : ILocalDataRepository
{
    public async Task<IEnumerable<LocalData>> GetAllAsync()
    {
        logger.LogInformation("Obtendo todos os registros de LocalData...");
        var items = await context.LocalData.AsNoTracking().ToListAsync();
        logger.LogInformation("Total de registros encontrados: {Count}", items.Count);
        return items;
    }

    public async Task<LocalData> GetByIdAsync(int id)
    {
        logger.LogInformation("Buscando LocalData com ID {Id}", id);
        var item = await context.LocalData.FindAsync(id);
        if (item == null)
        {
            logger.LogWarning("Nenhum LocalData encontrado com ID {Id}", id);
        }

        return item;
    }

    public async Task<LocalData> AddAsync(LocalData data)
    {
        try
        {
            logger.LogInformation("Adicionando novo LocalData (Key: {Key})", data.Key);
            context.LocalData.Add(data);
            await context.SaveChangesAsync();
            logger.LogInformation("LocalData adicionado com sucesso (ID: {Id})", data.Id);
            return data;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao adicionar LocalData (Key: {Key})", data.Key);
            throw;
        }
    }

    public async Task UpdateAsync(LocalData data)
    {
        try
        {
            logger.LogInformation("Atualizando LocalData com ID {Id}", data.Id);
            context.Entry(data).State = EntityState.Modified;
            await context.SaveChangesAsync();
            logger.LogInformation("LocalData {Id} atualizado com sucesso", data.Id);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "Conflito de concorrência ao atualizar LocalData {Id}", data.Id);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao atualizar LocalData {Id}", data.Id);
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            logger.LogInformation("Removendo LocalData com ID {Id}", id);
            var item = await context.LocalData.FindAsync(id);
            if (item == null)
            {
                logger.LogWarning("Tentativa de remover LocalData inexistente (ID: {Id})", id);
                return;
            }

            context.LocalData.Remove(item);
            await context.SaveChangesAsync();
            logger.LogInformation("LocalData {Id} removido com sucesso", id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao remover LocalData {Id}", id);
            throw;
        }
    }
}
