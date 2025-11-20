using DriverMatcher.Models;
using System.Collections.Generic;
using System.Linq;

namespace DriverMatcher.Algorithms
{
    public class TopKFinder : IClosestDriversFinder
    {
        public List<Driver> FindClosest(List<Driver> drivers, int x, int y, int count = 5)
        {
            var distances = drivers.Select(d => new { Driver = d, Dist = d.DistanceTo(x, y) }).ToList();
            distances.Sort((a, b) => a.Dist.CompareTo(b.Dist));
            return distances.Take(count).Select(x => x.Driver).ToList();
        }
    }
}