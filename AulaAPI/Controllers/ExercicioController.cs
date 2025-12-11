using Microsoft.AspNetCore.Mvc;
using AulaAPI.Context;
using AulaAPI.Models;

namespace AulaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ExercicioController : ControllerBase
    {
        private readonly AppDbContext _contexto;
       
        public ExercicioController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                List<Exercicio> exercicios = _contexto.Exercicios.ToList();
                return Ok(exercicios);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        public IActionResult Post(Exercicio exercicio)
        {
            _contexto.Exercicios.Add(exercicio);
            _contexto.SaveChanges();
            return Ok("Cadastrado com Sucesso");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            Exercicio exercicioDelete = _contexto.Exercicios.FirstOrDefault(x => x.Id_exercicio == id);
            _contexto.Remove(exercicioDelete);
            _contexto.SaveChanges();
            return Ok("Deletado com sucesso");

        }
        [HttpPut]
        public IActionResult Put(int? id, Exercicio exerc)
        {
            if (id is null || id <= 0)
                return NotFound("ID não permitido");
            _contexto.Update(exerc);
            _contexto.SaveChanges();
            return Ok("Atualizado com sucesso");
        }
    }
}
