using N_Tire_Architecture.Models;

namespace N_Tire_Architecture.Repository.Interface
{
    public interface IStudentRepo
    {
        // Abstract Methods
        Task<Student> Add(Student student);
        Task<Student> GetStudentbyId(int id);
        Task<List<Student>> GetAll();

        Task<Student> Update(Student student,int id);
        Task<Student> Delete(int  id);  
    }
}
