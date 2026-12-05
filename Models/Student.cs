using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Аты міндетті")]
    [StringLength(50)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті")]
    [StringLength(50)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығы міндетті")]
    [StringLength(100)]
    [Display(Name = "Мамандық")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "Электрондық пошта міндетті")]
    [EmailAddress(ErrorMessage = "Электрондық пошта дұрыс емес")]
    [StringLength(150)]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }
}
