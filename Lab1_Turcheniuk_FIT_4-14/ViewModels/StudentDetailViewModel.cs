using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Threading.Tasks;
using System.ComponentModel;
using Microsoft.Maui.Controls;
using Lab1_Turcheniuk_FIT_4_14.Models;
using Lab1_Turcheniuk_FIT_4_14.Repositories;

namespace Lab1_Turcheniuk_FIT_4_14.ViewModels
{
    public class StudentDetailViewModel : IQueryAttributable, INotifyPropertyChanged
    {
        private Student? _selectedStudent;
        private readonly IStudentRepository _repository;
        public string FullName { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        
        private double _averageScore;

        public double AverageScore
        {
            get => _averageScore;
            set
            {
                if (_averageScore != value)
                {
                    _averageScore = value;
                    OnPropertyChanged(nameof(AverageScore));
                }
            }
        }
        public ICommand GoBackCommand { get; }
        public ICommand SaveCommand { get; }
        public StudentDetailViewModel(IStudentRepository repository)
        {
            _repository = repository;

            GoBackCommand = new Command(async () =>
                await Shell.Current.GoToAsync(".."));

            SaveCommand = new Command(async () =>
                await SaveAsync());
        }

        private async Task SaveAsync()
        {
            if (_selectedStudent is null)
                return;

            _selectedStudent.FullName = FullName;
            _selectedStudent.Group = Group;
            _selectedStudent.AverageScore = AverageScore;

            await _repository.SaveAsync(_selectedStudent);

            await Shell.Current.GoToAsync("..");
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("SelectedStudent", out var value)
                && value is Student student)
            {
                _selectedStudent = student;
                FullName = student.FullName;
                Group = student.Group;
                AverageScore = student.AverageScore;

                OnPropertyChanged(nameof(FullName));
                OnPropertyChanged(nameof(Group));
                OnPropertyChanged(nameof(AverageScore));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(propertyName));
    }
}
