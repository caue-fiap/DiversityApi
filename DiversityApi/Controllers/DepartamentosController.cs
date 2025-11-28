using DiversityApi.Data;
using DiversityApi.Domain;
using DiversityApi.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiversityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartamentosController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentListVm>>> GetDepartamentos(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Departamentos
                .AsNoTracking()
                .OrderBy(d => d.IdDepto);

            var totalItems = await query.CountAsync();

            var departamentos = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DepartmentListVm
                {
                    IdDepto = d.IdDepto,
                    NomeDepto = d.NomeDepto
                })
                .ToListAsync();

           
            Response.Headers.Add("X-Total-Count", totalItems.ToString());

            return Ok(departamentos);
        }

        
        [HttpPost]
        public async Task<ActionResult<DepartmentListVm>> CreateDepartamento(
            [FromBody] DepartmentCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingDept = await _context.Departamentos
    .AsNoTracking()
    .FirstOrDefaultAsync(d => d.IdDepto == model.IdDepto);

            if (existingDept != null)
            {
                return Conflict($"Já existe um departamento com ID {model.IdDepto}.");
            }

            var departamento = new Departamento
            {
                IdDepto = model.IdDepto,
                NomeDepto = model.NomeDepto
            };

            _context.Departamentos.Add(departamento);
            await _context.SaveChangesAsync();

            var resultVm = new DepartmentListVm
            {
                IdDepto = departamento.IdDepto,
                NomeDepto = departamento.NomeDepto
            };

           
            return CreatedAtAction(
                nameof(GetDepartamentos),
                new { id = departamento.IdDepto },
                resultVm);
        }


        
        [HttpGet("{id}/diversidade-resumo")]
        public async Task<ActionResult<DepartamentoDiversidadeResumoVm>> GetDiversidadeResumo(int id)
        {
            var departamento = await _context.Departamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDepto == id);

            if (departamento == null)
            {
                return NotFound($"Departamento {id} não encontrado.");
            }

            var funcionariosQuery = _context.Funcionarios
                .AsNoTracking()
                .Where(f => f.IdDepto == id);

            var totalFuncionarios = await funcionariosQuery.CountAsync();
            var totalPcd = await funcionariosQuery.CountAsync(f => f.Pcd);

            double percentualPcd = 0;
            if (totalFuncionarios > 0)
            {
                percentualPcd = (double)totalPcd / totalFuncionarios * 100.0;
            }

            var vm = new DepartamentoDiversidadeResumoVm
            {
                IdDepto = departamento.IdDepto,
                NomeDepto = departamento.NomeDepto,
                TotalFuncionarios = totalFuncionarios,
                TotalPcd = totalPcd,
                PercentualPcd = Math.Round(percentualPcd, 2)
            };

            return Ok(vm);
        }

    }
}
