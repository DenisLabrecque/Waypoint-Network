using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DGL.Utility;

namespace WaypointNetwork
{
   class Program
   {
      static void Main(string[] args)
      {
         #region How to Create a Basic Network
         Console.WriteLine("CREATING A BASIC NETWORK");
         {
            // Create the individual waypoints
            Waypoint a = new Waypoint("A");
            Waypoint b = new Waypoint("B");
            Waypoint c = new Waypoint("C");

            // Assign the connection distances between waypoints
            List<(Waypoint, Waypoint, float)> connections = new List<(Waypoint, Waypoint, float)>()
            {
               (a, b, 1),
               (b, c, 1)
            };

            // Create the network that can calculate the paths between connections
            Network network = new Network(connections);
            Console.WriteLine(network.ToString());

            // Find the shortest path from A to C
            var path = network.ShortestConnections(a, c);
            Console.WriteLine($"Shortest path from A to C distance: {path.Sum(c => c.Distance)}");
            foreach (var connection in path)
               Console.WriteLine($"Connection: {connection}");

            var waypoints = network.ShortestWaypoints(a, c);
            Console.WriteLine("Waypoints:");
            foreach (var waypoint in waypoints)
               Console.WriteLine($"Waypoint: {waypoint}");
         }
         #endregion

         #region Adding in Callsigns
         Console.WriteLine("\nUSING THE CALLSIGN GENERATOR ALONE\n");
         {
            CallsignGenerator callsignsList = new CallsignGenerator(1111); // Seeded for repeatable results
            callsignsList.GenerateUniqueCallsigns(50);
            int number = 1;
            foreach (var callsign in callsignsList.UniqueNamesSorted)
            {
               Console.WriteLine($"{number:D2} {callsign}");
               number++;
            }
         }
         #endregion

         #region Creating a Network with Callsigns and Multiple Paths
         Console.WriteLine("\nCREATING A NETWORK WITH CALLSIGNS AND MULTIPLE PATHS");
         {
            CallsignGenerator generator = new CallsignGenerator(1111);
            Waypoint start = new Waypoint("START");
            Waypoint a1 = new Waypoint(generator, 'A');
            Waypoint a2 = new Waypoint(generator, 'A');
            Waypoint a3 = new Waypoint(generator, 'A');
            Waypoint b1 = new Waypoint(generator, 'B');
            Waypoint b2 = new Waypoint(generator, 'B');
            Waypoint b3 = new Waypoint(generator, 'B');
            Waypoint c1 = new Waypoint(generator, 'C');
            Waypoint c2 = new Waypoint(generator, 'C');
            Waypoint d1 = new Waypoint(generator, 'D');
            Waypoint end = new Waypoint("END");

            List<(Waypoint, Waypoint, float)> connections = new List<(Waypoint, Waypoint, float)>()
            {
               // START => A1 => A2 => A3 => END
               (start, a1, 1.1f),
               (a1, a2, 1.1f),
               (a2, a3, 1.1f),
               (a3, end, 1.1f),
               // START => B1 => B2 => B3 => END
               (start, b1, 1),
               (b1, b2, 1),
               (b2, b3, 1),
               (b3, end, 1),
               // START => C1 => C2 => END
               (start, c1, 3),
               (c1, c2, 3),
               (c2, end, 3),
               // START => D1 => END
               (start, d1, 4.1f),
               (d1, end, 4.1f)
            };
            Network network = new Network(connections);
            Console.WriteLine(network.ToString());

            // The shortest path should be through the B's
            Console.WriteLine("\nShortest path waypoints from START to END:");
            var shortestWaypoints = network.ShortestWaypoints(start, end);
            foreach (var waypoint in shortestWaypoints)
               Console.WriteLine($"Waypoint: {waypoint}");

            Console.WriteLine("\nShortest path connections from START to END:");
            var shortestConnections = network.ShortestConnections(start, end);
            foreach (var connection in shortestConnections)
               Console.WriteLine($"Connection: {connection}");
         }
         #endregion
      }
   }
}
