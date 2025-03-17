using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Learning.Mlx.Logging;

namespace RegisterPerformanceCounters
{
    class Program
    {
        static void Main(string[] args)
        {
            PerformanceCounters performanceCounters = new PerformanceCounters();
            performanceCounters.RegisterCounters();
        }
    }
}
