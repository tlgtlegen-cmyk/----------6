using StudentApp.Models;

namespace StudentApp.ViewModels;

public class StudentIndexViewModel
{
    public IReadOnlyList<Student> Students { get; set; } = [];
    public string SearchString { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
