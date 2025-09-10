using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly AppDBContext _dbContext;

        public PeopleController(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddPerson(Person person)
        {
            try
            {
                _dbContext.People.Add(person);
                await _dbContext.SaveChangesAsync();
                return CreatedAtRoute("GetPerson", new {id=person.Id},person);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPerson()
        {
            try
            {
                var people = await _dbContext.People.ToListAsync();
                return Ok(people);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id:int}",Name ="GetPerson")]
        public async Task<IActionResult> GetPerson(int id)
        {
            try
            {
                var people = await _dbContext.People.FindAsync(id);
                if (people == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(people);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePerson(int id, [FromBody] Person person)
        {
            try
            {
                if (id != person.Id)
                {
                    return BadRequest("Id in url and body mismatched");
                }
                if (!await _dbContext.People.AnyAsync(p => p.Id == id))
                {
                    return NotFound();
                }

                _dbContext.People.Update(person);
                await _dbContext.SaveChangesAsync();
                return Ok("Data is Updated");  // 204 Status Code 
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(int id, [FromBody] Person person)
        {
            try
            {
                if (id != person.Id)
                {
                    return BadRequest("Id in url and body mismatched");
                }
                if (!await _dbContext.People.AnyAsync(p => p.Id == id))
                {
                    return NotFound();
                }

                _dbContext.People.Remove(person);
                await _dbContext.SaveChangesAsync();
                return Ok("Value is Deleted");  // 204 Status Code 
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
