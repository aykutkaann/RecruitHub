using RecruitHub.Core.Common.Entities;
using RecruitHub.Core.DTOs;
using RecruitHub.Core.Repositories;

namespace RecruitHub.Api.Extensions
{
    public static class JobEndpoints
    {

        public static void MapJobEnpoints(this IEndpointRouteBuilder routes)
        {

            var group = routes.MapGroup("/api/jobs");

            group.MapGet("/", async (IRepository<Job> repo) =>
            {
                
                   return Results.Ok(await repo.GetAllAsync());
                
            });

            group.MapGet("/{id}", async (IRepository<Job> repo, Guid id) =>
            {
                return Results.Ok(await repo.GetByIdAsync(id));
            });

            group.MapPost("/", async (IRepository<Job> repo, CreateJobRequest request) =>
            {
                var job = new Job
                {
                    Title = request.Title,
                    Description = request.Description,
                    Requirements = request.Requirements,
                    CompanyId = request.CompanyId
                    
                };

                await repo.AddAsync(job);
                await repo.SaveChangesAsync();

                return Results.Created($"/api/jobs/{job.Id}", job);

            });

            group.MapPut("/{id}", async (IRepository<Job> repo, Guid id, CreateJobRequest request) =>
            {
                var existingJob = await repo.GetByIdAsync(id);
                if (existingJob is null) return Results.NotFound();

                var job = new Job
                {
                    Title = request.Title,
                    Description = request.Description,
                    Requirements = request.Requirements,
                    CompanyId = request.CompanyId

                };

                repo.Update(existingJob);
                await repo.SaveChangesAsync();
                return Results.NoContent();
            });

            group.MapDelete("/{id}", async (IRepository<Job> repo, Guid id) =>
            {
                var job = await repo.GetByIdAsync(id);

                if (job is null) return Results.NotFound();

                 repo.Delete(job);

                await repo.SaveChangesAsync();
                return Results.NoContent();

            });

        }
    }
}
