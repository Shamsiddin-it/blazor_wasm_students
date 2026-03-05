using System;

namespace blazor_wasm.Models;

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email {get; set;} = "";
    public DateTime BirthDate {get; set;}
}