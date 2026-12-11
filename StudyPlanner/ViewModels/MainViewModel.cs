using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using StudyPlanner.Models;
using StudyPlanner.Services;

namespace StudyPlanner.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly CourseStorage _storage;
    private string _code = string.Empty;
    private string _title = string.Empty;
    private int _creditHours;

    public MainViewModel()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "courses.json");
        _storage = new CourseStorage(path);
        Courses = new ObservableCollection<Course>(_storage.Load());
        AddCommand = new RelayCommand(AddCourse);
    }

    public ObservableCollection<Course> Courses { get; }

    public string Code
    {
        get { return _code; }
        set
        {
            _code = value;
            OnPropertyChanged(nameof(Code));
        }
    }

    public string Title
    {
        get { return _title; }
        set
        {
            _title = value;
            OnPropertyChanged(nameof(Title));
        }
    }

    public int CreditHours
    {
        get { return _creditHours; }
        set
        {
            _creditHours = value;
            OnPropertyChanged(nameof(CreditHours));
        }
    }

    public int TotalHours
    {
        get { return Courses.Sum(c => c.CreditHours); }
    }

    public ICommand AddCommand { get; }

    private void AddCourse()
    {
        if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(Title))
        {
            return;
        }

        Course course = new Course();
        course.Code = Code;
        course.Title = Title;
        course.CreditHours = CreditHours;

        Courses.Add(course);
        _storage.Save(new List<Course>(Courses));

        Code = string.Empty;
        Title = string.Empty;
        CreditHours = 0;
        OnPropertyChanged(nameof(TotalHours));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
