using System.Net;
using System.Net.Http.Json;
using DiversityApi.Data;
using DiversityApi.Domain;
using DiversityApi.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DiversityApi.Tests.Controllers
{
    public class DepartamentosControllerTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DepartamentosControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetDepartamentos_DeveRetornarStatus200()
        {
           
            var client = _factory.CreateClient();

            using (var scope = _factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

               
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                context.Departamentos.Add(new Departamento
                {
                    IdDepto = 1,
                    NomeDepto = "Depto Teste"
                });

                context.SaveChanges();
            }

            
            var response = await client.GetAsync("/api/departamentos?page=1&pageSize=10");

            
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
