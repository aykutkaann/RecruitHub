using FluentValidation;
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

            group.MapGet("/", async (IRepository<Job> repo) =>
            {
                
                   return Results.Ok(await repo.GetAllAsync());
                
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
