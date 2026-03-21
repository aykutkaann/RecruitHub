using Dapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using RecruitHub.Core.DTOs;
using RecruitHub.Core.Entities;
using RecruitHub.Core.Repositories;

namespace RecruitHub.Api.Extensions
{
    public static class JobEndpoints
    {

        public static void MapJobEnpoints(this IEndpointRouteBuilder routes)
        {

            var group = routes.MapGroup("/api/jobs");

            // Full-text search endpoint - uses Dapper for raw SQL
            group.MapGet("/search", async (string query, [FromServices] NpgsqlDataSource dataSource) =>

            {
                await using var connection = await dataSource.OpenConnectionAsync();

                var sql = @"
                    SELECT j.id, j.title, j.description, j.requirements,
                           j.company_id AS CompanyId,
                           c.company_name AS CompanyName,
                           ts_rank(j.search_vector, plainto_tsquery('english', @Query)) AS Rank
                    FROM jobs j
                    JOIN companies c ON c.id = j.company_id
                    WHERE j.search_vector @@ plainto_tsquery('english', @Query)
                    ORDER BY Rank DESC";

                var results = await connection.QueryAsync(sql, new { Query = query });
                return Results.Ok(results);

            }).AllowAnonymous();

            // Paginated list - cursor is the CreatedAt timestamp of the last item
            group.MapGet("/", async (
                [FromServices] NpgsqlDataSource dataSource,
                DateTimeOffset? cursor,
                int pageSize = 10) =>
            {
                pageSize = Math.Min(pageSize, 50);

                await using var connection = await dataSource.OpenConnectionAsync();

                var sql = @"
                    SELECT j.id, j.title, j.description, j.requirements,
                           j.company_id AS CompanyId,
                           c.company_name AS CompanyName,
                           j.created_at AS CreatedAt
                    FROM jobs j
                    JOIN companies c ON c.id = j.company_id
                    WHERE (@Cursor IS NULL OR j.created_at < @Cursor)
                    ORDER BY j.created_at DESC
                    LIMIT @Take";

                var results = (await connection.QueryAsync(sql, new
                {
                    Cursor = cursor,
                    Take = pageSize + 1
                })).ToList();

                var hasMore = results.Count > pageSize;
                var items = results.Take(pageSize).ToList();

                string? nextCursor = null;
                if (hasMore && items.Count > 0)
                {
                    DateTime lastDate = items.Last().createdat;
                    nextCursor = new DateTimeOffset(lastDate, TimeSpan.Zero).ToString("O");
                }

                return Results.Ok(new
                {
                    items,
                    nextCursor,
                    hasMore
                });

            }).AllowAnonymous();

            group.MapGet("/{id}", async (IRepository<Job> repo, Guid id) =>
            {
                return Results.Ok(await repo.GetByIdAsync(id));
            }).AllowAnonymous();

            group.MapPost("/", async (IRepository<Job> repo, IValidator<CreateJobRequest> validator, CreateJobRequest request) =>
            {

                var validation = await validator.ValidateAsync(request);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var job = new Job
                {
                    Title = request.Title,
                    Description = request.Description,
                    Requirements = request.Requirements,
                    CompanyId = request.CompanyId,
                    Metadata = request.Metadata



                };

                await repo.AddAsync(job);
                await repo.SaveChangesAsync();

                return Results.Created($"/api/jobs/{job.Id}", job);

            }).RequireAuthorization(p => p.RequireRole("Admin", "Employer"));

            group.MapPut("/{id}", async (IRepository<Job> repo, Guid id, IValidator<CreateJobRequest> validator, CreateJobRequest request) =>
            {
                var validation = await validator.ValidateAsync(request);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var existingJob = await repo.GetByIdAsync(id);
                if (existingJob is null) return Results.NotFound();

                existingJob.Title = request.Title;
                existingJob.Description = request.Description;
                existingJob.Requirements = request.Requirements;
                existingJob.CompanyId = request.CompanyId;
                existingJob.UpdatedAt = DateTimeOffset.UtcNow;
                existingJob.Metadata = request.Metadata;

                repo.Update(existingJob);
                await repo.SaveChangesAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            group.MapDelete("/{id}", async (IRepository<Job> repo, Guid id) =>
            {
                var job = await repo.GetByIdAsync(id);

                if (job is null) return Results.NotFound();

                 repo.Delete(job);

                await repo.SaveChangesAsync();
                return Results.NoContent();

            }).RequireAuthorization(p => p.RequireRole("Admin"));

        }
    }
}
