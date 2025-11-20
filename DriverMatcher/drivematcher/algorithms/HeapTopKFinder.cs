using DriverMatcher.Models;
using System.Collections.Generic;
using System.Linq;

namespace DriverMatcher.Algorithms
{
    public class HeapTopKFinder : IClosestDriversFinder
    {
        public List<Driver> FindClosest(List<Driver> drivers, int x, int y, int count = 5)
        {
            var pq = new PriorityQueue<Driver, double>();
            foreach (var d in drivers)
            {
                pq.Enqueue(d, d.DistanceTo(x, y));
            }

            var result = new List<Driver>();
            for (int i = 0; i < count && pq.Count > 0; i++)
            {
                result.Add(pq.Dequeue());
            }
            return result;
        }
    }
}