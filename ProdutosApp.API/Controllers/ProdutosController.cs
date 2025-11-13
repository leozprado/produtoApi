using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdutosApp.API.Dtos;
using ProdutosApp.Data.Entities;
using ProdutosApp.Data.Repositories;

namespace ProdutosApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] ProdutoRequest request)
        {
            //Criando um novo produto
            var produto = new Produto()
            {
                Nome = request.Nome, //Capturando o nome do produto
                Descricao = request.Descricao, //Capturando a descrição do produto
                Preco = request.Preco, //Capturando o preço do produto
                Quantidade = request.Quantidade, //Capturando a quantidade do produto
            };

            //Instanciando a classe ProdutoRepository (objeto)
            var produtoRepository = new ProdutoRepository();
            produtoRepository.Adicionar(produto); //enviando o produto para o banco de dados

            //Retornando sucesso
            return Ok(new {
                Mensagem = "Produto cadastrado com sucesso"
            });
        }

        //[HttpPut]
        //public IActionResult Put()
        //{
        //    return Ok();
        //}

        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] ProdutoRequest request)
        {
            try
            {
                //Criando o objeto produto com os dados atualizados
                var produto = new Produto()
                {
                    Id = id, //Capturando o ID do produto
                    Nome = request.Nome, //Capturando o nome do produto
                    Descricao = request.Descricao, //Capturando a descrição do produto
                    Preco = request.Preco, //Capturando o preço do produto
                    Quantidade = request.Quantidade //Capturando a quantidade do produto
                };

                //Instanciando a classe ProdutoRepository (objeto)
                var produtoRepository = new ProdutoRepository();

                //Atualizando o produto no banco de dados
                produtoRepository.Atualizar(produto);

                //Retornando sucesso
                return Ok(new
                {
                    Mensagem = "Produto atualizado com sucesso"
                });
            }
            catch (Exception ex)
            {
                //Retornando erro
                return StatusCode(500, new
                {
                    Mensagem = "Erro ao atualizar produto",
                    Detalhes = ex.Message
                });
            }
        }

        //[HttpDelete]
        //public IActionResult Delete()
        //{
        //    return Ok();
        //}

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                //Instanciando a classe ProdutoRepository (objeto)
                var produtoRepository = new ProdutoRepository();

                //Excluindo o produto (soft delete)
                produtoRepository.Excluir(id);

                //Retornando sucesso
                return Ok(new
                {
                    Mensagem = "Produto excluído com sucesso"
                });
            }
            catch (Exception ex)
            {
                //Retornando erro
                return StatusCode(500, new
                {
                    Mensagem = "Erro ao excluir produto",
                    Detalhes = ex.Message
                });
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            //Instanciando a classe ProdutoRepository (objeto)
            var produtoRepository = new ProdutoRepository();

            //Consultando os produtos no banco de dados e guardar
            //o retorno em uma variavel do tipo lista
            var produtos = produtoRepository.ObterTodos();

            //Copiando os produtos da lista obtida do banco de dados
            //Para uma outra lista do tipo ProdutoResponse (DTO)
            var produtosDto = produtos.Select(p => new ProdutoResponse(
                                    p.Id, //Id do produto
                                    p.Nome, //Nome do produto
                                    p.Descricao, //Descrição do produto
                                    p.Preco, //Preço do produto
                                    p.Quantidade, //Quantidade do produto
                                    p.DataCadastro, //Data de cadastro do produto
                                    p.Ativo //Se o produto está excluído ou não
                                )).ToList();

            //Retornar OK (Sucesso)
            return Ok(produtosDto);
        }

        [HttpGet("ativos")]
        public IActionResult GetAllAtivo()
        {
            //Instanciando a classe ProdutoRepository (objeto)
            var produtoRepository = new ProdutoRepository();

            //Consultando os produtos no banco de dados e guardar
            //o retorno em uma variavel do tipo lista
            var produtos = produtoRepository.ObterTodosAtivo();

            //Copiando os produtos da lista obtida do banco de dados
            //Para uma outra lista do tipo ProdutoResponse (DTO)
            var produtosDto = produtos.Select(p => new ProdutoResponse(
                                    p.Id, //Id do produto
                                    p.Nome, //Nome do produto
                                    p.Descricao, //Descrição do produto
                                    p.Preco, //Preço do produto
                                    p.Quantidade, //Quantidade do produto
                                    p.DataCadastro, //Data de cadastro do produto
                                    p.Ativo //Se o produto está excluído ou não
                                )).ToList();

            //Retornar OK (Sucesso)
            return Ok(produtosDto);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                //Instanciando a classe ProdutoRepository (objeto)
                var produtoRepository = new ProdutoRepository();

                //Consultando o produto no banco de dados pelo ID
                var produto = produtoRepository.ObterPorId(id);

                //Verificando se o produto foi encontrado
                if (produto == null)
                {
                    return NotFound(new
                    {
                        Mensagem = "Produto não encontrado"
                    });
                }

                //Criando o DTO de resposta com os dados do produto
                var produtoDto = new ProdutoResponse(
                    produto.Id, //Id do produto
                    produto.Nome, //Nome do produto
                    produto.Descricao, //Descrição do produto
                    produto.Preco, //Preço do produto
                    produto.Quantidade, //Quantidade do produto
                    produto.DataCadastro, //Data de cadastro do produto
                    produto.Ativo //Se o produto está excluído ou não
                );

                //Retornando sucesso com o produto encontrado
                return Ok(produtoDto);
            }
            catch (Exception ex)
            {
                //Retornando erro
                return StatusCode(500, new
                {
                    Mensagem = "Erro ao consultar produto",
                    Detalhes = ex.Message
                });
            }
        }

        [HttpPut("ativar/{id}")]
        public IActionResult Ativar(Guid id)
        {
            try
            {
                //Instanciando a classe ProdutoRepository (objeto)
                var produtoRepository = new ProdutoRepository();

                //Ativando o produto no banco de dados
                produtoRepository.Ativar(id);

                //Retornando sucesso
                return Ok(new
                {
                    Mensagem = "Produto ativado com sucesso"
                });
            }
            catch (Exception ex)
            {
                //Retornando erro
                return StatusCode(500, new
                {
                    Mensagem = "Erro ao ativar produto",
                    Detalhes = ex.Message
                });
            }
        }

        [HttpGet("excluidos")]
        public IActionResult GetAllExcluidos()
        {
            try
            {
                //Instanciando a classe ProdutoRepository (objeto)
                var produtoRepository = new ProdutoRepository();

                //Consultando os produtos excluídos no banco de dados e guardar
                //o retorno em uma variavel do tipo lista
                var produtos = produtoRepository.ObterExcluidos();

                //Copiando os produtos da lista obtida do banco de dados
                //Para uma outra lista do tipo ProdutoResponse (DTO)
                var produtosDto = produtos.Select(p => new ProdutoResponse(
                                        p.Id, //Id do produto
                                        p.Nome, //Nome do produto
                                        p.Descricao, //Descrição do produto
                                        p.Preco, //Preço do produto
                                        p.Quantidade, //Quantidade do produto
                                        p.DataCadastro, //Data de cadastro do produto
                                        p.Ativo //Se o produto está excluído ou não
                                    )).ToList();

                //Retornar OK (Sucesso)
                return Ok(produtosDto);
            }
            catch (Exception ex)
            {
                //Retornando erro
                return StatusCode(500, new
                {
                    Mensagem = "Erro ao consultar produtos excluídos",
                    Detalhes = ex.Message
                });
            }
        }

    }
}
