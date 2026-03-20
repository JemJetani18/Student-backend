using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using N_Tire_Architecture.DTOs;
using N_Tire_Architecture.Models;
using N_Tire_Architecture.Services.Interface;
using System.Threading.Tasks;

namespace N_Tire_Architecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentservices services;

        public StudentsController(IStudentservices services)
        {
            this.services = services;
        }

        [HttpPost]
        public async Task<IActionResult> Insert(StudentDTOs student)
        {
            var data = await services.Add(student);
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        { 
            var data=await services.GetStudentbyId(id);
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> Show()
        {
            var data = await services.GetAll();
            return Ok(data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(StudentDTOs studentDT, int id)
        { 
            var data=await services.Update(studentDT, id);
            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        { 
            var data=await services.Delete(id);
            return Ok(data);
        }
    }
}
