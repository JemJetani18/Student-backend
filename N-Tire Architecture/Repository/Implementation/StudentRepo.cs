using Microsoft.EntityFrameworkCore;
using N_Tire_Architecture.Data;
using N_Tire_Architecture.Models;
using N_Tire_Architecture.Repository.Interface;

namespace N_Tire_Architecture.Repository.Implementation
{
    public class StudentRepo:IStudentRepo
    {
        private readonly StudentDBContext db;

        public StudentRepo(StudentDBContext db)
        {
            this.db = db;
        }

        public async Task<Student> Add(Student student)
        {
            await   db.students.AddAsync(student);
            await db.SaveChangesAsync();
            return student;
        }

        public async Task<Student> Delete(int id)
        {
           var data=await db.students.Where(o=>o.Id==id).FirstOrDefaultAsync();
            if (data == null)
                return null;

            db.Remove(data);
            await db.SaveChangesAsync();
            return data;
        }

        public async Task<List<Student>> GetAll()
        {
            var data=await db.students.ToListAsync();
            await db.SaveChangesAsync();
            return data;
        }

        public async Task<Student> GetStudentbyId(int id)
        {
           var data = await db.students.FirstOrDefaultAsync(e=>e.Id==id);
            return data;
        }

        public async Task<Student> Update(Student student, int id)
        {
            var data=await db.students.FindAsync(id);
            if(data==null)
                return null;

            data.Name = student.Name;
            data.Salary = student.Salary;
            data.Email = student.Email;

            db.Update(data);
            await db.SaveChangesAsync();
            return data;
        }
    }
}
