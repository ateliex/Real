using Microsoft.EntityFrameworkCore;
using Real.Data;
using Real.Mappers;
using Real.Models;
using Real.Repositories;
using System;
using System.Collections.Generic;
using System.DomainModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Services;

public class ApuracoesAppService : 
    ApuracaoInterface,
    ExclusaoApuracaoInterface,
    ConsultaApuracoesInterface
{
    private readonly RealDbContext _db;
    private readonly ApuracoesRepositoryInterface _apuracoesRepository;
    private readonly ApuracaoService _apuracaoService;

    public ApuracoesAppService(
        RealDbContext db,
        ApuracoesRepositoryInterface apuracoesRepository,
        ApuracaoService apuracaoService)
    {
        _db = db;
        _apuracoesRepository = apuracoesRepository;
        _apuracaoService = apuracaoService;
    }

    public async Task<ApuracaoCategoriasDataModel> ApurarCategoriasPorCompetencia(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId)
    {
        var apuracaoCategorias = await _apuracaoService.ApurarCategoriasPorCompetencia(competencia, regimeApuracaoId);

        return apuracaoCategorias.ToModel();
    }

    public async Task<ApuracaoCategoriasDataModel> ApurarCategoriasPorCompetenciaAnual(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId)
    {
        var apuracaoCategorias = await _apuracaoService.ApurarCategoriasPorCompetenciaAnual(competencia, regimeApuracaoId);

        return apuracaoCategorias.ToModel();
    }

    public async Task<ApuracaoContasDataModel> ApurarContasPorCompetencia(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId)
    {
        var apuracaoContas = await _apuracaoService.ApurarContasPorCompetencia(competencia, regimeApuracaoId);

        return apuracaoContas.ToModel();
    }

    public async Task<ICollection<ApuracaoDataModel>> ConsultaApuracoes()
    {
        var apuracoes = await _db.Apuracoes
            .AsNoTracking()
            .Select(x => x.ToModel())
            .ToListAsync();

        return apuracoes;
    }

    public async Task<ApuracaoDataModel> ConsultaApuracao(DateOnly competencia)
    {
        var apuracao = await _db.Apuracoes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Competencia == competencia);

        if (apuracao == default)
        {
            throw new EntityNotFoundException<Apuracao>($"Competência '{competencia}'");
        }

        return apuracao.ToModel();
    }

    public async Task ExcluiApuracao(DateOnly competencia)
    {
        var apuracao = await _apuracoesRepository.ObtemApuracao(competencia);

        await _apuracoesRepository.Exclui(apuracao);
    }
}
