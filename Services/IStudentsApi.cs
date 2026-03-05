using System;
using blazor_wasm.Models;

namespace blazor_wasm.Services;

public interface IStudentsApi
{
    Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default);
    // Task<StudentDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<StudentDto> CreateAsync(CreateStudentRequest req, CancellationToken ct = default);
    // Task UpdateAsync(int id, UpdateStudentRequest req, CancellationToken ct = default);
    // Task DeleteAsync(int id, CancellationToken ct = default);
}