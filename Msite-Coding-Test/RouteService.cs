namespace Msite_Coding_Test
{
    public class RouteService
    {
        public static List<Customer> CustomersData() => new List<Customer>
        {
            new Customer { Name = "Customer 1", X = 10, Y = 20 },
            new Customer { Name = "Customer 2", X = 90, Y = 24 },
            new Customer { Name = "Customer 3", X = 34, Y = 63 },
            new Customer { Name = "Customer 4", X = 67, Y = 1 },
            new Customer { Name = "Customer 5", X = 24, Y = 84 },
            new Customer { Name = "Customer 6", X = 51, Y = 44 },
            new Customer { Name = "Customer 7", X = 97, Y = 92 },
            new Customer { Name = "Customer 8", X = 77, Y = 13 },
            new Customer { Name = "Customer 9", X = 35, Y = 39 },
            new Customer { Name = "Customer 10", X = 85, Y = 29 }
        };

        public List<Customer> FindShortestRoute(int startX, int startY)
        {
            var customers = CustomersData();
            var customerIndices = Enumerable.Range(0, customers.Count).ToList();
            var permutations = GetPermutations(customerIndices);

            int shortestDistance = int.MaxValue;
            List<Customer> shortestRoute = null;

            foreach (var permutation in permutations)
            {
                int totalDistance = CalculateTotalDistance(
                    permutation.Select(i => customers[i]).ToList(),
                    startX, startY
                );

                if (totalDistance < shortestDistance)
                {
                    shortestDistance = totalDistance;
                    shortestRoute = permutation.Select(i => customers[i]).ToList();
                }
            }

            return shortestRoute;
        }

        private List<List<int>> GetPermutations(List<int> items)
        {
            if (!items.Any())
                return new List<List<int>> { new List<int>() };

            var result = new List<List<int>>();
            for (int i = 0; i < items.Count; i++)
            {
                var subItems = new List<int>(items);
                subItems.RemoveAt(i);
                var subPermutations = GetPermutations(subItems);

                foreach (var sub in subPermutations)
                {
                    sub.Insert(0, items[i]);
                    result.Add(sub);
                }
            }
            return result;
        }

        private int CalculateTotalDistance(List<Customer> route, int startX, int startY)
        {
            int totalDistance = 0;
            int currentX = startX, currentY = startY;

            foreach (var c in route)
            {
                totalDistance += Math.Abs(c.X - currentX) + Math.Abs(c.Y - currentY);
                currentX = c.X;
                currentY = c.Y;
            }

            return totalDistance;
        }
    }
}

