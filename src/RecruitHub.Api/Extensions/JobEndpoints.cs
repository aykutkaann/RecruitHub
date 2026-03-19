using FluentValidation;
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
                    CompanyId = request.CompanyId
                    
                };

                await repo.AddAsync(job);
                await repo.SaveChangesAsync();

                return Results.Created($"/api/jobs/{job.Id}", job);

            });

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
                existingJob.CreatedAt = DateTimeOffset.UtcNow;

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
