using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoParts.API.Controllers; 
using AutoParts.Domain.Entities;
using AutoParts.Infrastructure.Data;
using Xunit;

namespace AutoParts.Tests
{
    public class PecaTests
    {
        // Método auxiliar para criar um Banco de Dados fake isolado para cada teste
        private AppDbContext GetDatabaseContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Banco limpo por teste
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task Teste1_ObterPecas_DeveRetornarTodasAsPecas()
        {
            // Arrange
            var context = GetDatabaseContext();

            // 1. Criamos uma categoria fictícia para que o .Include (Inner Join) não descarte os registros
            var categoriaFake = new Categoria { Id = 1, Nome = "Geral" };
            context.Add(categoriaFake);

            // 2. Vinculamos a categoria criada às novas peças
            context.Pecas.Add(new Peca { Id = 1, Nome = "Filtro de Óleo", Preco = 45.00M, QuantidadeEstoque = 10, Categoria = categoriaFake });
            context.Pecas.Add(new Peca { Id = 2, Nome = "Pastilha de Freio", Preco = 120.00M, QuantidadeEstoque = 5, Categoria = categoriaFake });
            await context.SaveChangesAsync();

            var controller = new PecaController(context);

            // Act
            var resultado = await controller.Get();

            // Assert
            Assert.NotNull(resultado.Value); 
            var lista = Assert.IsAssignableFrom<IEnumerable<Peca>>(resultado.Value);
            Assert.Equal(2, lista.Count());
        }

        [Fact]
        public async Task Teste2_CadastrarPeca_DeveAdicionarComSucesso()
        {
            // Arrange
            var context = GetDatabaseContext();
            var controller = new PecaController(context);
            var novaPeca = new Peca { Nome = "Amortecedor", Preco = 350.00M, QuantidadeEstoque = 8 };

            // Act
            var resultado = await controller.Post(novaPeca);

            // Assert
            var actionResult = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            Assert.NotNull(actionResult.Value); // Garante que não é nulo
            var pecaSalva = Assert.IsType<Peca>(actionResult.Value);
            Assert.Equal("Amortecedor", pecaSalva.Nome);
            Assert.Equal(1, context.Pecas.Count());
        }

        [Fact]
        public async Task Teste3_DeletarPeca_DeveRemoverDoBanco()
        {
            // Arrange
            var context = GetDatabaseContext();
            var peca = new Peca { Id = 99, Nome = "Vela de Ignição", Preco = 25.00M, QuantidadeEstoque = 20 };
            context.Pecas.Add(peca);
            await context.SaveChangesAsync();

            var controller = new PecaController(context);

            // Act
            var resultado = await controller.Delete(99);

            // Assert
            Assert.IsType<NoContentResult>(resultado);
            Assert.Equal(0, context.Pecas.Count());
        }

        [Fact]
        public async Task Teste4_FinalizarCompra_DeveDiminuirEstoqueEmUm()
        {
            // Arrange
            var context = GetDatabaseContext();
            var peca = new Peca { Id = 10, Nome = "Correia Dentada", Preco = 180.00M, QuantidadeEstoque = 5 };
            context.Pecas.Add(peca);
            await context.SaveChangesAsync();

            var controller = new PecaController(context);
            var carrinhoComIds = new List<int> { 10 };

            // Act
            var resultado = await controller.FinalizarCompra(carrinhoComIds);

            // Assert
            Assert.IsType<OkObjectResult>(resultado);
            var pecaNoBanco = await context.Pecas.FindAsync(10);
            Assert.NotNull(pecaNoBanco);
            Assert.Equal(4, pecaNoBanco.QuantidadeEstoque); // Caiu de 5 para 4
        }

        [Fact]
        public async Task Teste5_FinalizarCompra_SemEstoque_DeveRetornarErro()
        {
            // Arrange
            var context = GetDatabaseContext();
            var peca = new Peca { Id = 15, Nome = "Bateria 60A", Preco = 420.00M, QuantidadeEstoque = 0 }; // ESTOQUE ZERADO
            context.Pecas.Add(peca);
            await context.SaveChangesAsync();

            var controller = new PecaController(context);
            var carrinhoComIds = new List<int> { 15 };

            // Act
            var resultado = await controller.FinalizarCompra(carrinhoComIds);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.NotNull(badRequestResult.Value);
            Assert.Contains("esgotou nosso estoque", badRequestResult.Value.ToString());
        }
    }
}