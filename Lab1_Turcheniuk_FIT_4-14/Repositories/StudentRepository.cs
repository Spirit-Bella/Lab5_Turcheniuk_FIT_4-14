using SQLite;
using Lab1_Turcheniuk_FIT_4_14.Models;

namespace Lab1_Turcheniuk_FIT_4_14.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SQLiteAsyncConnection _db;

        public StudentRepository(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);

            _db.CreateTableAsync<Student>().Wait();
        }

        public Task<List<Student>> GetAllAsync()
        {
            return _db.Table<Student>().ToListAsync();
        }

        public Task<Student?> GetByIdAsync(int id)
        {
            return _db.FindAsync<Student>(id);
        }

        public Task<int> SaveAsync(Student student)
        {
            if (student.Id == 0)
                return _db.InsertAsync(student);

            return _db.UpdateAsync(student);
        }

        public Task<int> DeleteAsync(Student student)
        {
            return _db.DeleteAsync(student);
        }
    }
}
