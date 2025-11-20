using DriverMatcher.Algorithms;
using DriverMatcher.Models;
using NUnit.Framework;
using System.Collections.Generic;

namespace DriverMatcher.Tests
{
    [TestFixture]
    public class ClosestDriversFinderTests
    {
        private List<Driver> _drivers;

        [SetUp]
        public void Setup()
        {
            _drivers = new List<Driver>
            {
                new Driver { Id = 1, X = 0, Y = 0 },
                new Driver { Id = 2, X = 1, Y = 1 },
                new Driver { Id = 3, X = 2, Y = 2 },
                new Driver { Id = 4, X = 3, Y = 3 },
                new Driver { Id = 5, X = 4, Y = 4 },
                new Driver { Id = 6, X = 5, Y = 5 }
            };
        }

        [Test]
        public void BruteForceFinder_FindClosest_ReturnsCorrectOrder()
        {
            var finder = new BruteForceFinder();
            var result = finder.FindClosest(_drivers, 0, 0, 3);
            Assert.AreEqual(1, result[0].Id);
            Assert.AreEqual(2, result[1].Id);
            Assert.AreEqual(3, result[2].Id);
        }

        [Test]
        public void TopKFinder_FindClosest_ReturnsCorrectOrder()
        {
            var finder = new TopKFinder();
            var result = finder.FindClosest(_drivers, 0, 0, 3);
            Assert.AreEqual(1, result[0].Id);
            Assert.AreEqual(2, result[1].Id);
            Assert.AreEqual(3, result[2].Id);
        }

        [Test]
        public void HeapTopKFinder_FindClosest_ReturnsCorrectOrder()
        {
            var finder = new HeapTopKFinder();
            var result = finder.FindClosest(_drivers, 0, 0, 3);
            Assert.AreEqual(1, result[0].Id);
            Assert.AreEqual(2, result[1].Id);
            Assert.AreEqual(3, result[2].Id);
        }
    }
}