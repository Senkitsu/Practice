using DriverMatcher.Models;
using System.Collections.Generic;

namespace DriverMatcher.Algorithms
{
    public interface IClosestDriversFinder
    {
        List<Driver> FindClosest(List<Driver> drivers, int x, int y, int count = 5);
    }
}