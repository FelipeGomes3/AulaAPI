using Microsoft.AspNetCore.Mvc;
using AulaAPI.Context;
using AulaAPI.Models;
namespace AulaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlanoController:ControllerBase
    {
        
        private readonly AppDbContext _contexto;
        public PlanoController(AppDbContext contexto)
        {
            _contexto = contexto;
        }


       [HttpGet]
       public IActionResult GetAll()
        {
            return Ok(_contexto.Planos.ToList());

        }

        [HttpPost]
        public IActionResult Post(Plano plano)
        {
            _contexto.Planos.Add(plano);
            _contexto.SaveChanges();
            return Ok("Cadastrado com Sucesso");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            Plano planoDelete = _contexto.Planos.FirstOrDefault(x => x.Id_Plano == id);
            _contexto.Remove(planoDelete);
            _contexto.SaveChanges();
            return Ok("Deletado com sucesso");

        }
        [HttpPut]
        public IActionResult Put(int? id, Plano plano)
        {
            if (id is null || id <= 0) 
                return NotFound("ID não permitido"); 
            _contexto.Update(plano);
            _contexto.SaveChanges();
            return Ok("Atualizado com sucesso");
        }
    }
}
