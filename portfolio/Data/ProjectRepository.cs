using Npgsql;
using NpgsqlTypes;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectRepository
{
    private readonly string _cs;
    private readonly ProjectImageRepository _images;

    public ProjectRepository(IConfiguration config, ProjectImageRepository images)
    {
        _cs = config.GetConnectionString("Supabase")
              ?? throw new InvalidOperationException("Missing connection string 'Supabase'.");
        _images = images;
    }

    private const string SelectSql = @"
        select p.project_id, p.course_id, p.title, p.description,
               p.video_url, p.date_completed, c.code
        from portfolio.project p
        join portfolio.course c on c.course_id = p.course_id";

    private static Project Map(NpgsqlDataReader r) => new Project
    {
        ProjectId = r.GetInt32(0),
        CourseId = r.GetInt32(1),
        Title = r.GetString(2),
        Description = r.IsDBNull(3) ? null : r.GetString(3),
        VideoUrl = r.IsDBNull(4) ? null : r.GetString(4),
        DateCompleted = r.IsDBNull(5) ? null : r.GetDateTime(5),
        CourseCode = r.GetString(6)
    };

    public async Task<List<Project>> GetAllAsync()
    {
        var list = new List<Project>();
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(SelectSql + " order by c.code, p.title", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<List<Project>> GetByCourseAsync(int courseId)
    {
        var list = new List<Project>();
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            SelectSql + " where p.course_id = @cid order by p.title", conn);
        cmd.Parameters.AddWithValue("cid", courseId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        Project? p = null;
        await using (var conn = new NpgsqlConnection(_cs))
        {
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(SelectSql + " where p.project_id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            await using var r = await cmd.ExecuteReaderAsync();
            if (await r.ReadAsync()) p = Map(r);
        }
        if (p != null) p.Images = await _images.GetByProjectAsync(p.ProjectId);
        return p;
    }

    private static void AddProjectParams(NpgsqlCommand cmd, Project p)
    {
        cmd.Parameters.AddWithValue("cid", p.CourseId);
        cmd.Parameters.AddWithValue("title", p.Title);
        cmd.Parameters.AddWithValue("descr", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("video", (object?)p.VideoUrl ?? DBNull.Value);
        cmd.Parameters.Add(new NpgsqlParameter("done", NpgsqlDbType.Date)
        {
            Value = (object?)p.DateCompleted ?? DBNull.Value
        });
    }

    // ONE TRANSACTION: the project and all its images are saved together,
    // or nothing is saved at all.
    public async Task<int> AddWithImagesAsync(Project p, List<string> urls)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            int newId;
            await using (var cmd = new NpgsqlCommand(
                @"insert into portfolio.project (course_id, title, description, video_url, date_completed)
                  values (@cid, @title, @descr, @video, @done)
                  returning project_id", conn, tx))
            {
                AddProjectParams(cmd, p);
                newId = (int)(await cmd.ExecuteScalarAsync())!;
            }
            foreach (var url in urls)
                await _images.InsertAsync(conn, tx, newId, url);

            await tx.CommitAsync();
            return newId;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // ONE TRANSACTION: update the project, replace its images.
    public async Task UpdateWithImagesAsync(Project p, List<string> urls)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await using (var cmd = new NpgsqlCommand(
                @"update portfolio.project
                  set course_id = @cid, title = @title, description = @descr,
                      video_url = @video, date_completed = @done
                  where project_id = @id", conn, tx))
            {
                AddProjectParams(cmd, p);
                cmd.Parameters.AddWithValue("id", p.ProjectId);
                await cmd.ExecuteNonQueryAsync();
            }
            await _images.DeleteByProjectAsync(conn, tx, p.ProjectId);
            foreach (var url in urls)
                await _images.InsertAsync(conn, tx, p.ProjectId, url);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "delete from portfolio.project where project_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }
}