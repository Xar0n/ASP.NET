using Pcf.Administration.Core.Domain.Administration;

namespace Pcf.Administration.DataAccess.Data
{
    public class MongoDbInitializer
        : IDbInitializer
    {
        private readonly MongoDbContext _context;

        public MongoDbInitializer(MongoDbContext context)
        {
            _context = context;
        }

        public void InitializeDb()
        {
            _context.DropCollection<Role>();
            _context.DropCollection<Employee>();

            var roles = FakeDataFactory.Roles;
            var employees = FakeDataFactory.Employees;

            foreach (var employee in employees)
            {
                if (employee.Role != null)
                {
                    employee.RoleId = employee.Role.Id;
                }
            }

            _context.GetCollection<Role>().InsertMany(roles);
            _context.GetCollection<Employee>().InsertMany(employees);
        }
    }
}
