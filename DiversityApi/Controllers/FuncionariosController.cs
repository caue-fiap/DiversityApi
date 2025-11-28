using DiversityApi.Data;
using DiversityApi.Domain;
using DiversityApi.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace DiversityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FuncionarioListVm>>> GetFuncionarios(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Funcionarios
                .AsNoTracking()
                .Include(f => f.Departamento)
                .OrderBy(f => f.IdFunc);

            var totalItems = await query.CountAsync();

            var funcionarios = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(f => new FuncionarioListVm
                {
                    IdFunc = f.IdFunc,
                    NomeCompleto = f.NomeCompleto,
                    Cargo = f.Cargo,
                    Genero = f.Genero,
                    Etnia = f.Etnia,
                    Pcd = f.Pcd,
                    IdDepto = f.IdDepto,
                    NomeDepto = f.Departamento != null ? f.Departamento.NomeDepto : null
                })
                .ToListAsync();

            Response.Headers.Add("X-Total-Count", totalItems.ToString());

            return Ok(funcionarios);
        }

        
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<FuncionarioListVm>> CreateFuncionario(
            [FromBody] FuncionarioCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            
            var existing = await _context.Funcionarios
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.IdFunc == model.IdFunc);

            if (existing != null)
            {
                return Conflict($"Já existe um funcionário com ID {model.IdFunc}.");
            }

            var funcionario = new Funcionario
            {
                IdFunc = model.IdFunc,
                NomeCompleto = model.NomeCompleto,
                Cargo = model.Cargo,
                Genero = model.Genero,
                Etnia = model.Etnia,
                Pcd = model.Pcd,
                IdDepto = model.IdDepto
            };

            _context.Funcionarios.Add(funcionario);

            var log = new LogAuditoriaDiversidade
            {
                Evento = "CRIACAO_FUNCIONARIO",
                Descricao = $"Funcionário {model.NomeCompleto} (ID {model.IdFunc}) criado no departamento {model.IdDepto}.",
                DataHora = DateTime.Now,  
                UsuarioDb = "API"          
            };

            _context.LogsAuditoria.Add(log);


            await _context.SaveChangesAsync();

            var resultVm = new FuncionarioListVm
            {
                IdFunc = funcionario.IdFunc,
                NomeCompleto = funcionario.NomeCompleto,
                Cargo = funcionario.Cargo,
                Genero = funcionario.Genero,
                Etnia = funcionario.Etnia,
                Pcd = funcionario.Pcd,
                IdDepto = funcionario.IdDepto,
                NomeDepto = null 
            };

            return CreatedAtAction(
                nameof(GetFuncionarios),
                new { id = funcionario.IdFunc },
                resultVm);
        }
    }
}
