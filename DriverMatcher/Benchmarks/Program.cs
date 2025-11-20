using BenchmarkDotNet.Running;
using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using DriverMatcher.Algorithms;
using DriverMatcher.Models;

namespace DriverMatcher.Benchmarks
{
    [MemoryDiagnoser]
    public class ClosestDriversBenchmark
    {
        private List<Driver> _drivers;
        private int _x = 10;
        private int _y = 10;

        [GlobalSetup]
        public void Setup()
        {
            _drivers = new List<Driver>();
            var rand = new Random(42);
            for (int i = 0; i < 10000; i++)
            {
                _drivers.Add(new Driver { Id = i, X = rand.Next(0, 100), Y = rand.Next(0, 100) });
            }
        }

        [Benchmark]
        public List<Driver> BruteForce()
        {
            var finder = new BruteForceFinder();
            return finder.FindClosest(_drivers, _x, _y);
        }

        [Benchmark]
        public List<Driver> TopK()
        {
            var finder = new TopKFinder();
            return finder.FindClosest(_drivers, _x, _y);
        }

        [Benchmark]
        public List<Driver> HeapTopK()
        {
            var finder = new HeapTopKFinder();
            return finder.FindClosest(_drivers, _x, _y);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var summary = BenchmarkRunner.Run<ClosestDriversBenchmark>();
        }
    }
}