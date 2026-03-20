using N_Tire_Architecture.DTOs;
using N_Tire_Architecture.Models;
using N_Tire_Architecture.Repository.Interface;
using N_Tire_Architecture.Services.Interface;

namespace N_Tire_Architecture.Services.Implementation
{
    public class StudentServices:IStudentservices
    {
        private readonly IStudentRepo repo;

        public StudentServices(IStudentRepo repo)
        {
            this.repo = repo;
        }

        public async Task<StudentDTOs> Add(StudentDTOs student)
        {
            // STEP 1 — DTO → Entity
            var studentModel = new Student
            {
                Name = student.Name,
                Salary = student.Salary,
                Email = student.Email,
            };

            //  STEP 2 — Save
            var data = await repo.Add(studentModel);

            // STEP 3 — Entity → DTO
            var newDTO = new StudentDTOs
            {
                Email = data.Email,
                Name = data.Name,
                Salary = data.Salary,
            };

            return newDTO;
        }

        public Task<Student> Delete(int id)
        {
            var data=repo.Delete(id);
            return data;
        }

        public Task<List<Student>> GetAll()
        {
            var data=repo.GetAll();
            return data;
        }

        public async Task<Student> GetStudentbyId(int id)
        {
           var data = await repo.GetStudentbyId(id);
            return data;
        }

        public async Task<StudentDTOs> Update(StudentDTOs student, int id)
        {
            var studentmodel = new Student { 
                Name=student.Name,
                Salary=student.Salary,
                Email=student.Email,
            };

            var data=await repo.Update(studentmodel,id);

            var newdto = new StudentDTOs
            {
                Name = data.Name,
                Salary = data.Salary,
                Email = data.Email,
            };

            return newdto;
        }
    }
}
