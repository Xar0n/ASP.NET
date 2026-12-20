using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pcf.Administration.DataAccess;
using Pcf.Administration.WebHost.Models;

namespace Pcf.Administration.WebHost.GraphQL;

public class Query
{
    public async Task<List<EmployeeShortResponse>> GetEmployeesAsync(
        DataContext dbContext,
        CancellationToken cancellationToken)
    {
        return await dbContext.Employees
            .AsNoTracking()
            .Select(employee => new EmployeeShortResponse
            {
                Id = employee.Id,
                FullName = employee.FirstName + " " + employee.LastName,
                Email = employee.Email
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<EmployeeResponse> GetEmployeeAsync(
        Guid id,
        DataContext dbContext,
        CancellationToken cancellationToken)
    {
        return await dbContext.Employees
            .AsNoTracking()
            .Where(employee => employee.Id == id)
            .Select(employee => new EmployeeResponse
            {
                Id = employee.Id,
                FullName = employee.FirstName + " " + employee.LastName,
                Email = employee.Email,
                AppliedPromocodesCount = employee.AppliedPromocodesCount,
                Role = new RoleItemResponse
                {
                    Id = employee.Role.Id,
                    Name = employee.Role.Name,
                    Description = employee.Role.Description
                }
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<RoleItemResponse>> GetRolesAsync(
        DataContext dbContext,
        CancellationToken cancellationToken)
    {
        return await dbContext.Roles
            .AsNoTracking()
            .Select(role => new RoleItemResponse
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            })
            .ToListAsync(cancellationToken);
    }
}
