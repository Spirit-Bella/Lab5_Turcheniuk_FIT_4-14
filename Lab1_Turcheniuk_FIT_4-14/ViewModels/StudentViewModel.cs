using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Lab1_Turcheniuk_FIT_4_14.Models;
using Lab1_Turcheniuk_FIT_4_14.Repositories;
using Lab1_Turcheniuk_FIT_4_14.Services;
using Serilog;

namespace Lab1_Turcheniuk_FIT_4_14.ViewModels
{
    public class StudentViewModel : INotifyPropertyChanged, IQueryAttributable
    {
        private Student _student = new();
        private readonly IStudentRepository _repository;

        private readonly SyncService _syncService;

        private readonly EncryptionService _encryptionService;

        public ObservableCollection<Student> Students { get; } = new();
        public ICommand AddStudentCommand { get; }
        public ICommand OpenDetailsCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand DeleteStudentCommand { get; }

        public StudentViewModel(
            IStudentRepository repository,
            SyncService syncService,
            EncryptionService encryptionService)
        {
            _repository = repository;
            _syncService = syncService;
            _encryptionService = encryptionService;
            AddStudentCommand = new Command(AddStudent, CanAddStudent);

            OpenDetailsCommand = new Command<Student>(async (student) =>
                await OpenDetailsAsync(student));

            LoadCommand = new Command(async () =>
                await LoadAsync());

            DeleteStudentCommand = new Command<Student>(async (student) =>
                await DeleteStudentAsync(student));

            RestoreState();
        }

        public void SaveState()
        {
            Preferences.Set("StudentName", FullName);
            Preferences.Set("StudentGroup", Group);
            Preferences.Set("StudentScore", AverageScore);
        }

        public void RestoreState()
        {
            FullName = Preferences.Get("StudentName", "");
            Group = Preferences.Get("StudentGroup", "");
            AverageScore = Preferences.Get("StudentScore", 0.0);
        }

        public async Task LoadAsync()
        {
            Students.Clear();

            var students = await _repository.GetAllAsync();

            foreach (var student in students)
            {
                student.FullName =
                    _encryptionService.Decrypt(student.FullName);

                Students.Add(student);
            }

            Log.Information(
                "Завантажено {Count} студентів",
                Students.Count);
        }

        private async Task DeleteStudentAsync(Student student)
        {
            if (student == null)
            {
                Log.Warning(
                    "Спроба видалити порожній запис");

                return;
            }

            await _repository.DeleteAsync(student);

            Log.Information(
                "Студента видалено: {Name}",
                student.FullName);

            await _syncService.AddToQueueAsync(
                "Student",
                "Delete",
                student.FullName);

            Students.Remove(student);
        }

        private async Task OpenDetailsAsync(Student student)
        {
            if (student is null) return;

            var parameters = new Dictionary<string, object>
            {
                { "SelectedStudent", student }
            };

            await Shell.Current.GoToAsync("studentdetail", parameters);
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("OriginalStudent", out var original)
                && original is Student originalStudent
                && query.TryGetValue("UpdatedStudent", out var updated)
                && updated is Student updatedStudent)
            {
                int index = Students.IndexOf(originalStudent);

                if (index >= 0)
                {
                    Students[index] = updatedStudent;
                }
            }
        }

        private async void AddStudent()
        {
            var student = new Student
            {
                FullName = _encryptionService.Encrypt(FullName),
                Group = Group,
                AverageScore = AverageScore
            };

            await _repository.SaveAsync(student);

            Log.Information(
                "Студента додано: {Name}",
                FullName);

            await _syncService.AddToQueueAsync(
                "Student",
                "Insert",
                student.FullName);

            Log.Debug(
                "Черга синхронізації поповнена");

            await LoadAsync();

            SaveState();

            FullName = string.Empty;
            Group = string.Empty;
            AverageScore = 0;
        }

        private bool CanAddStudent() => !string.IsNullOrWhiteSpace(FullName);

        public string FullName
        {
            get => _student.FullName;
            set
            {
                if (_student.FullName != value)
                {
                    _student.FullName = value;
                    OnPropertyChanged(nameof(FullName));
                    ((Command)AddStudentCommand).ChangeCanExecute();
                }
            }
        }

        public string Group
        {
            get => _student.Group;
            set
            {
                if (_student.Group != value)
                {
                    _student.Group = value;
                    OnPropertyChanged(nameof(Group));
                }
            }
        }

        public double AverageScore
        {
            get => _student.AverageScore;
            set
            {
                if (_student.AverageScore != value)
                {
                    _student.AverageScore = value;
                    OnPropertyChanged(nameof(AverageScore));
                    OnPropertyChanged(nameof(ScoreColor));
                }
            }
        }

        public string ScoreColor => AverageScore >= 4.0 ? "Green" : "Red";

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}