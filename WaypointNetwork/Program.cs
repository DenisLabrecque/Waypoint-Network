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
         CallsignGenerator generator = new CallsignGenerator(1, 1);
         generator.GenerateRandomCallsigns(10);
         generator.GenerateUniqueCallsigns(10);
         Console.WriteLine("Random: " + string.Join(", ", generator.RandomNames));
         Console.WriteLine("Unique: " + string.Join(", ", generator.UniqueNames));

         Waypoint a = new Waypoint(generator, 'A');
         Waypoint b = new Waypoint(generator, 'B');
         Waypoint c = new Waypoint(generator, 'C');
         Waypoint d = new Waypoint(generator, 'D');
         Waypoint e = new Waypoint(generator, 'E');
         Waypoint f = new Waypoint(generator, 'F');
         Waypoint g = new Waypoint(generator, 'G');


         List<(Waypoint, Waypoint, float)> list = new List<(Waypoint, Waypoint, float)>()
         {
            (a, b, 30.0f),
            (b, c, 20f),
            (a, c, 25.5f)
         };
         Network network = new Network(list);
         Console.WriteLine(network.ToString());

         Console.WriteLine();
         Console.WriteLine("Find the shortest connections from " + a + " to " + c + ":");
         List<Connection> connections = network.ShortestConnections(a, c);
         foreach (Connection connection in connections)
         {
            Console.WriteLine("  Connection: " + connection.ToString());
         }

         List<Waypoint> names = new List<Waypoint>();
         for (int i = 0; i < names.Count; i++)
            names[i] = new Waypoint();
         names.Sort();
         foreach (var name in names)
            Console.WriteLine(name);

         CallsignGenerator generator2 = new CallsignGenerator(3, 5);

         // Using a seed, always come up with the same random generation in the same order!
         CallsignGenerator g1 = new CallsignGenerator(2323);
         CallsignGenerator g2 = new CallsignGenerator(2323);
         g1.GenerateUniqueCallsigns(100);
         g2.GenerateUniqueCallsigns(100);
         var namesG1 = g1.UniqueNames.ToArray();
         var namesG2 = g2.UniqueNames.ToArray();
         for (int i = 0; i < 100; i++)
         {
            Debug.Assert(namesG1[i] == namesG2[i]);
         }

         // 3 letters: 1900
         generator2.GenerateUniqueCallsigns(700);
         var collisionCount = 0;
         var counter = 1;
         foreach (var name in generator2.UniqueNamesSorted)
         {
            if (generator2.UniqueNames.Count(n => n == name) >= 2)
            {
               Console.WriteLine($"{name}**");
               collisionCount++;
            }
            else
               Console.WriteLine($"{counter} {name}");
            counter++;
         }
         Console.WriteLine($"Collisions: {collisionCount / 2}");

         // Create a network with random nodes that are disconnected and go to nowhere, just a distraction. Ensure that the
         // pathfinder can appropriately connect through the ladder to the actual last connection.
         Waypoint a1 = new Waypoint("A1");
         Waypoint aa = new Waypoint("AA");
         Waypoint b1 = new Waypoint("B1");
         Waypoint bb = new Waypoint("BB");
         Waypoint cc = new Waypoint("CC");
         Waypoint c1 = new Waypoint("C1");
         Waypoint d1 = new Waypoint("D1");
         list = new List<(Waypoint, Waypoint, float)>()
         {
            (a1, aa, 30.0f),
            (a1, b1, 20),
            (b1, bb, 20f),
            (b1, c1, 20f),
            (c1, cc, 2),
            (c1, d1, 20)
         };
         network = new Network(list);
         Console.WriteLine(network.ToString());
         // Expected output: a1 => b1 => c1 => d1

         Console.WriteLine();
         Console.WriteLine("Find the shortest connections from " + a1 + " to " + d1 + ":");
         connections = network.ShortestConnections(a1, d1);
         foreach (Connection connection in connections)
         {
            Console.WriteLine("  Connection: " + connection.ToString());
         }
      }
   }
}
