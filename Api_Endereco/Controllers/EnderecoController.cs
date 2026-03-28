using Microsoft.AspNetCore.Mvc;
using Api_Endereco.Repositories;
using Api_Endereco.Models;

namespace ProjetoAPIEnd.Controllers
{
    public class EnderecoController : Controller
    {
        private IEnderecoRepository _enderecoRepositorio;

        // METODO CONSTRUTOR PARA INJETAR O REPOSITORIO NA CONTROLLER
        public EnderecoController(IEnderecoRepository enderecoRepositorio)
        {
            _enderecoRepositorio = enderecoRepositorio;
        }

        public IActionResult Index()
        {
            // RETORNA A VIEW COM A LISTA DOS ITENS DO METODO DA REPOSITORIO
            return View(_enderecoRepositorio.ObterTodosEnderecos());
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Endereco endereco)
        {
            // VALIDA ATRAVEZ DAS DATA ANNOTATIONS
            if (ModelState.IsValid)
            {
                // CADASTRA O ENDERECO SE ESTIVER TUDO CERTO
                _enderecoRepositorio.Cadastrar(endereco);
                return RedirectToAction(nameof(Index)); // REDIRECIONA PARA OUTRA VIEW APOS O CADASTRO
            }
            return View(); // EM CASO DE ERRO MANTEM NA MESMA VIEW
        }
    }
}