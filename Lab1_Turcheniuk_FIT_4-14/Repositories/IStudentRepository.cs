using Lab1_Turcheniuk_FIT_4_14.Models;

namespace Lab1_Turcheniuk_FIT_4_14.Repositories
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(int id);

        Task<int> SaveAsync(Student student);

        Task<int> DeleteAsync(Student student);
    }
}
