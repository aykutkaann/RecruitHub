using Dapper;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace RecruitHub.Api.Extensions
{
    public static class DashboardEndpoints
    {
        public static void MapDashboardEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/dashboard");

            // Jobs posted per week - uses DATE_TRUNC and CTE
            group.MapGet("/jobs-per-week", async ([FromServices] NpgsqlDataSource dataSource) =>
            {
                await using var connection = await dataSource.OpenConnectionAsync();

                // CTE: first we calculate weekly counts,
                // then we add a running total with a window function
                var sql = @"
                    WITH weekly_jobs AS (
                        SELECT
                            date_trunc('week', created_at) AS week_start,
                            COUNT(*) AS job_count
                        FROM jobs
                        GROUP BY date_trunc('week', created_at)
                    )
                    SELECT
                        week_start AS WeekStart,
                        job_count AS JobCount,
                        SUM(job_count) OVER (ORDER BY week_start) AS RunningTotal
                    FROM weekly_jobs
                    ORDER BY week_start DESC";

                var results = await connection.QueryAsync(sql);
                return Results.Ok(results);

            }).RequireAuthorization(p => p.RequireRole("Admin"));

            // Top skills - extracts skills from JSONB metadata and ranks them
            group.MapGet("/top-skills", async (
                [FromServices] NpgsqlDataSource dataSource,
                int top = 10) =>
            {
                await using var connection = await dataSource.OpenConnectionAsync();

                // jsonb_array_elements_text() unpacks the JSONB array into rows
                // RANK() assigns ranking with ties getting the same rank
                var sql = @"
                    WITH skill_counts AS (
                        SELECT
                            skill,
                            COUNT(*) AS demand_count
                        FROM jobs,
                             jsonb_array_elements_text(metadata->'Skills') AS skill
                        GROUP BY skill
                    )
                    SELECT
                        skill AS Skill,
                        demand_count AS DemandCount,
                        RANK() OVER (ORDER BY demand_count DESC) AS Ranking
                    FROM skill_counts
                    ORDER BY demand_count DESC
                    LIMIT @Top";

                var results = await connection.QueryAsync(sql, new { Top = top });
                return Results.Ok(results);

            }).RequireAuthorization(p => p.RequireRole("Admin"));

            // Companies summary - job count per company with ranking
            group.MapGet("/companies-summary", async ([FromServices] NpgsqlDataSource dataSource) =>
            {
                await using var connection = await dataSource.OpenConnectionAsync();

                // ROW_NUMBER() gives each company a unique rank
                // LAG() shows how many jobs the previous company had (for comparison)
                var sql = @"
                    WITH company_stats AS (
                        SELECT
                            c.id,
                            c.company_name,
                            c.field,
                            COUNT(j.id) AS job_count,
                            MAX(j.created_at) AS latest_job_date
                        FROM companies c
                        LEFT JOIN jobs j ON j.company_id = c.id
                        GROUP BY c.id, c.company_name, c.field
                    )
                    SELECT
                        company_name AS CompanyName,
                        field AS Field,
                        job_count AS JobCount,
                        latest_job_date AS LatestJobDate,
                        ROW_NUMBER() OVER (ORDER BY job_count DESC) AS Rank,
                        LAG(job_count) OVER (ORDER BY job_count DESC) AS PreviousCompanyJobCount
                    FROM company_stats
                    ORDER BY job_count DESC";

                var results = await connection.QueryAsync(sql);
                return Results.Ok(results);

            }).RequireAuthorization(p => p.RequireRole("Admin"));
        }
    }
}
