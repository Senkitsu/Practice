using DriverMatcher.Models;
using System.Collections.Generic;
using System.Linq;

namespace DriverMatcher.Algorithms
{
    public class BruteForceFinder : IClosestDriversFinder
    {
        public List<Driver> FindClosest(List<Driver> drivers, int x, int y, int count = 5)
        {
            return drivers
                .OrderBy(d => d.DistanceTo(x, y))
                .Take(count)
                .ToList();
        }
    }
}