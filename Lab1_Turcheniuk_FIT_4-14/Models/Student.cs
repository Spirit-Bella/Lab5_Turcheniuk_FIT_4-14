using SQLite;

namespace Lab1_Turcheniuk_FIT_4_14.Models
{
    public class Student
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Group { get; set; }

        public double AverageScore { get; set; }
    }
}
