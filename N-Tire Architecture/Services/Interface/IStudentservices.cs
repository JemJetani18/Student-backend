using N_Tire_Architecture.Models;
using N_Tire_Architecture.DTOs;

namespace N_Tire_Architecture.Services.Interface
{
    public interface IStudentservices
    {
        public Task<StudentDTOs> Add(StudentDTOs student);

        Task<Student> GetStudentbyId(int id);
        Task<List<Student>> GetAll();

        public Task<StudentDTOs> Update(StudentDTOs student,int id);

        Task<Student> Delete(int id);
    }
}
