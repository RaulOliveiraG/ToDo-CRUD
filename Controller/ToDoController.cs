using MeuTodo.Data;
using MeuTodo.Models;
using MeuTodo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace MeuTodo.Controller
{

    [ApiController]
    [Route("v1")]
    public class ToDoController : ControllerBase
    {
        [HttpGet]
        [Route("Todos")]
        public async Task<IActionResult> GetAsync([FromServices] AppDbContext context)
        {
            var todos = await context.ToDos
                .AsNoTracking()
                .ToListAsync();

            return Ok(todos);
        }

        [HttpGet]
        [Route("Todos/{Id}")]
        public async Task<IActionResult> GetByIdAsync(
            [FromServices] AppDbContext context,
            [FromRoute] int id)
        {
            var todo = await context.ToDos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            return todo == null
                ? NotFound()
                : Ok(todo);
        }

        [HttpPost("todos")]
        public async Task<IActionResult> PostAsync(
            [FromServices] AppDbContext context,
            [FromBody] CreateToDoViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var todo = new ToDo
            {
                date = DateTime.Now,
                Done = false,
                Title = model.Title
            };

            try
            {
                await context.ToDos.AddAsync(todo);
                await context.SaveChangesAsync();
                return Created($"v1/Todo/{todo.Id}", todo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Não foi possível criar a tarefa" });
            }
        }

        [HttpPut("todos/{id}")]
        public async Task<IActionResult> PutAsync(
            [FromServices] AppDbContext context,
            [FromBody] CreateToDoViewModel model,
            [FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var todo = await context
                .ToDos
                .FirstOrDefaultAsync(x => x.Id == id);

            if (todo == null)
                return NotFound(new { message = "Tarefa não encontrada" });

            try
            {
                todo.Title = model.Title;
                context.ToDos.Update(todo);
                await context.SaveChangesAsync();
                return Ok(todo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Não foi possível atualizar a tarefa" });
            }
        }

        [HttpDelete("todos/{id}")]
        public async Task<IActionResult> DeleteAsync(
            [FromServices] AppDbContext context,
            [FromRoute] int id)
        {
            var todo = await context
                .ToDos
                .FirstOrDefaultAsync(x => x.Id == id);
            if (todo == null)
                return NotFound(new { message = "Tarefa não encontrada" });

            try
            {
                context.ToDos.Remove(todo);
                await context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Não foi possível deletar a tarefa" });
            }
        }
    }
}