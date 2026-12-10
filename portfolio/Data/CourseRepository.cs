using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class CourseRepository
{
    private readonly string _cs;

    public CourseRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("Supabase")
              ?? throw new InvalidOperationException("Missing connection string 'Supabase'.");
    }

    public async Task<List<Course>> GetAllAsync()
    {
        var list = new List<Course>();
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "select course_id, code, title, units from portfolio.course order by code", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new Course
            {
                CourseId = r.GetInt32(0),
                Code = r.GetString(1),
                Title = r.GetString(2),
                Units = r.GetInt16(3)
            });
        }
        return list;
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "select course_id, code, title, units from portfolio.course where course_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new Course
        {
            CourseId = r.GetInt32(0),
            Code = r.GetString(1),
            Title = r.GetString(2),
            Units = r.GetInt16(3)
        };
    }

    public async Task AddAsync(Course c)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "insert into portfolio.course (code, title, units) values (@code, @title, @units)", conn);
        cmd.Parameters.AddWithValue("code", c.Code);
        cmd.Parameters.AddWithValue("title", c.Title);
        cmd.Parameters.AddWithValue("units", (short)c.Units);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(Course c)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "update portfolio.course set code = @code, title = @title, units = @units where course_id = @id", conn);
        cmd.Parameters.AddWithValue("code", c.Code);
        cmd.Parameters.AddWithValue("title", c.Title);
        cmd.Parameters.AddWithValue("units", (short)c.Units);
        cmd.Parameters.AddWithValue("id", c.CourseId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "delete from portfolio.course where course_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }
}