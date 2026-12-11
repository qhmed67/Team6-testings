using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using StudyPlanner.Models;

namespace StudyPlanner.Services;

public class CourseStorage
{
    private readonly string _filePath;

    public CourseStorage(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(List<Course> courses)
    {
        string? folder = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        string json = JsonSerializer.Serialize(courses);
        File.WriteAllText(_filePath, json);
    }

    public List<Course> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Course>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            List<Course>? courses = JsonSerializer.Deserialize<List<Course>>(json);
            if (courses == null)
            {
                return new List<Course>();
            }

            return courses;
        }
        catch
        {
            return new List<Course>();
        }
    }
}
