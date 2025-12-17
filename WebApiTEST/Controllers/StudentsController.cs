using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.Net;
using WebApiTEST.DAL.EFCore;
using WebApiTEST.Entities;
using WebApiTEST.Entities.DTOs.StudentDTOs;

namespace WebApiTEST.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly BackendDbContext _context;

        public StudentsController(BackendDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var result = await _context.Students.ToListAsync();
            return StatusCode((int)HttpStatusCode.OK, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            return StatusCode((int)HttpStatusCode.OK, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(CreateStudentDTO dTO)
        {
            Student student= new Student()
            {
                Name = dTO.Name,
                SurName = dTO.SurName,
                Age = dTO.Age
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDTO dTO)
        {
            Student student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            student.Name = dTO.Name;
            student.SurName = dTO.SurName;
            student.Age = dTO.Age;
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            Student student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();

        }
    }
}
