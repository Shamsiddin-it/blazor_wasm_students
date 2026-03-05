using System;
using System.Net.Http.Json;
using System.Text.Json;
using blazor_wasm.Models;
using blazor_wasm.Response;

namespace blazor_wasm.Services;

public class StudentsApi: IStudentsApi
{
    private readonly HttpClient _http;

    public StudentsApi(HttpClient http) => _http = http;

    public async Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default)
    {
        var resp = await _http.GetFromJsonAsync<ApiResponse<List<StudentDto>>>("api/Students", ct);

        return resp?.Data ?? new List<StudentDto>();
    }

    public async Task<StudentDto> CreateAsync(CreateStudentRequest req, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("api/Students", req, ct);
        var body = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new Exception(string.IsNullOrWhiteSpace(body)
                ? $"Create failed: {(int)res.StatusCode} {res.ReasonPhrase}"
                : body);
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            return new StudentDto();
        }

        var wrapped = JsonSerializer.Deserialize<ApiResponse<StudentDto>>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (wrapped?.Data is not null)
        {
            return wrapped.Data;
        }

        var student = JsonSerializer.Deserialize<StudentDto>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return student ?? new StudentDto();
    }

}
