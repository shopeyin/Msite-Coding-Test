using Xunit;
using Msite_Coding_Test;

namespace Msite.Test.Unit_test
{
    public class MsiteUnitTest
    {
        private readonly DepartmentService _departmentService = new DepartmentService();
        private readonly RouteService _routeService = new RouteService();

        [Fact]
        public void GetSurnamesInDepartmentSuccessfully()
        {
            var surnames = _departmentService.GetSurnamesInDepartment("Sales");
            Assert.Contains("Bradshaw", surnames);
        }

        [Fact]
        public void GetSurnamesInDepartmentThatDoNotExistWithError()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                _departmentService.GetSurnamesInDepartment("Unavailable Department"));

            Assert.Equal("Department does not exist", ex.Message);
        }

        [Fact]
        public void TestGetUserInMultipleDepartmentsSuccessfully()
        {
            var departments = _departmentService.GetDepartmentsForPerson("Bradshaw", "Lisa");

            Assert.Contains("Purchasing", departments);
            Assert.Contains("Sales", departments);
        }

        [Fact]
        public void FindShortestRoute_StartAt0_0()
        {
            var route = _routeService.FindShortestRoute(0, 0);
            Assert.NotEmpty(route);
        }
    }
}
