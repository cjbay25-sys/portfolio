using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectImageRepository
{
    private readonly string _cs;

    public ProjectImageRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("Supabase")
              ?? throw new InvalidOperationException("Missing connection string 'Supabase'.");
    }

    public async Task<List<ProjectImage>> GetByProjectAsync(int projectId)
    {
        var list = new List<ProjectImage>();
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "select image_id, project_id, image_url from portfolio.project_image where project_id = @pid order by image_id", conn);
        cmd.Parameters.AddWithValue("pid", projectId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new ProjectImage
            {
                ImageId = r.GetInt32(0),
                ProjectId = r.GetInt32(1),
                ImageUrl = r.GetString(2)
            });
        }
        return list;
    }

    public async Task<ProjectImage?> GetByIdAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "select image_id, project_id, image_url from portfolio.project_image where image_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new ProjectImage
        {
            ImageId = r.GetInt32(0),
            ProjectId = r.GetInt32(1),
            ImageUrl = r.GetString(2)
        };
    }

    public async Task AddAsync(ProjectImage img)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "insert into portfolio.project_image (project_id, image_url) values (@pid, @url)", conn);
        cmd.Parameters.AddWithValue("pid", img.ProjectId);
        cmd.Parameters.AddWithValue("url", img.ImageUrl);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "delete from portfolio.project_image where image_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    // The two methods below run inside a transaction started by ProjectRepository.
    public async Task InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, int projectId, string url)
    {
        await using var cmd = new NpgsqlCommand(
            "insert into portfolio.project_image (project_id, image_url) values (@pid, @url)", conn, tx);
        cmd.Parameters.AddWithValue("pid", projectId);
        cmd.Parameters.AddWithValue("url", url);
        await cmd.ExecuteNonQueryAsync();
    }
     
    public async Task DeleteByProjectAsync(NpgsqlConnection conn, NpgsqlTransaction tx, int projectId)
    {
        await using var cmd = new NpgsqlCommand(
            "delete from portfolio.project_image where project_id = @pid", conn, tx);
        cmd.Parameters.AddWithValue("pid", projectId);
        await cmd.ExecuteNonQueryAsync();
    }
}