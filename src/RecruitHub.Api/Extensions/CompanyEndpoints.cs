using FluentValidation;
using RecruitHub.Api.Validators;
using RecruitHub.Core.Common.Entities;
using RecruitHub.Core.DTOs;
using RecruitHub.Core.Repositories;
using RecruitHub.Infrastructure.Data;
using System.ComponentModel.DataAnnotations;

namespace RecruitHub.Api.Extensions
{
    public static class CompanyEndpoints
    {

        public static void MapCompanyEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/companies");

            group.MapGet("/", async (IRepository<Company> repo) =>
                Results.Ok(await repo.GetAllAsync()));

            group.MapGet("/{id}", async (IRepository<Company> repo, Guid id) =>
                await repo.GetByIdAsync(id) is Company company ? Results.Ok(company) : Results.NotFound());

            group.MapPost("/", async (IRepository<Company> repo, IValidator<CreateCompanyRequest> validator, CreateCompanyRequest request ) =>
            {

                var validations = await validator.ValidateAsync(request);
                if (!validations.IsValid)
                {
                    return Results.ValidationProblem(validations.ToDictionary());
                }

                var company = new Company
                {
                    CompanyName = request.CompanyName,
                    Address = request.Address,
                    Field = request.Field
                };
                await repo.AddAsync(company);
                await repo.SaveChangesAsync();
                return Results.Created($"/api/companies/{company.Id}", company);
            });

            group.MapPut("/{id}", async (IRepository<Company> repo, IValidator<CreateCompanyRequest> validator, Guid id, CreateCompanyRequest request) =>
            {
                var validations = await validator.ValidateAsync(request);
                if (!validations.IsValid)
                {
                    return Results.BadRequest(validations.Errors);
                }

                var existingCompany = await repo.GetByIdAsync(id);
                if (existingCompany is null) return Results.NotFound();

                existingCompany.CompanyName = request.CompanyName;
                existingCompany.Address = request.Address;
                existingCompany.Field = request.Field;
                existingCompany.UpdatedAt = DateTimeOffset.UtcNow;



                repo.Update(existingCompany);
                await repo.SaveChangesAsync();
                return Results.NoContent();
            });

            group.MapDelete("/{id}", async (IRepository<Company> repo, Guid id) =>
            {
                var company = await repo.GetByIdAsync(id);
                if (company is null) return Results.NotFound();

                repo.Delete(company);
                await repo.SaveChangesAsync();
                return Results.NoContent();
            });



        }

    }
}
