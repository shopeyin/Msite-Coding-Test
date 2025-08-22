namespace Msite_Coding_Test
{
    public class DepartmentService
    {
        public List<Department> GetDepartments()
        {
            return new List<Department>
            {
                new Department
                {
                    Name = "Purchasing",
                    Location = "Top floor",
                    Members = new List<Person>
                    {
                        new Person { Surname = "Smith", Forename = "John", Title = Title.MR },
                        new Person { Surname = "Jones", Forename = "Steve", Title = Title.MR },
                        new Person { Surname = "Bradshaw", Forename = "Lisa", Title = Title.MRS }
                    }
                },
                new Department
                {
                    Name = "Sales",
                    Location = "Bottom floor",
                    Members = new List<Person>
                    {
                        new Person { Surname = "Bradshaw", Forename = "Lisa", Title = Title.MRS },
                        new Person { Surname = "Thompson", Forename = "Joanne", Title = Title.MISS },
                        new Person { Surname = "Johnson", Forename = "David", Title = Title.MR }
                    }
                }
            };
        }

        public IList<string> GetSurnamesInDepartment(string departmentName)
        {
            var department = GetDepartments().FirstOrDefault(d => d.Name == departmentName);

            if (department == null)
                throw new ArgumentException("Department does not exist");

            if (department.Members == null)
                throw new ArgumentException("Department does not have members");

            return department.Members.Select(p => p.Surname).ToList();
        }

        public IList<string> GetDepartmentsForPerson(string surname, string forename)
        {
            var departments = GetDepartments();

            if (string.IsNullOrWhiteSpace(surname))
                throw new ArgumentException("Surname cannot be empty");

            if (string.IsNullOrWhiteSpace(forename))
                throw new ArgumentException("Forename cannot be empty");

            return departments
                .Where(d => d.Members.Any(p => p.Surname == surname && p.Forename == forename))
                .Select(d => d.Name)
                .ToList();
        }
    }
}
