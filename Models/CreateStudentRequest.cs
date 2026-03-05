using System;

namespace blazor_wasm.Models;

public class CreateStudentRequest
{
    public string FullName {get; set;} = "";
    public string Email {get; set;} = "";
    public DateTime BirthDate {get; set;} = DateTime.Today;
}
