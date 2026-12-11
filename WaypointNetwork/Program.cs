using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DGL.Utility;

namespace WaypointNetwork
{
   class Program
   {
      static void Main(string[] args)
      {
         CallsignGenerator generator = new CallsignGenerator(1, 1);
         generator.AddRandom(10);
         generator.AddUnique(10);
         Console.WriteLine("Random: " + string.Join(", ", generator.RandomNamesSorted));
         Console.WriteLine("Unique: " + string.Join(", ", generator.UniqueNames));

         Waypoint a = new Waypoint('A');
         Waypoint b = new Waypoint('B');
         Waypoint c = new Waypoint('C');
         Waypoint d = new Waypoint('D');
         Waypoint e = new Waypoint('E');
         Waypoint f = new Waypoint('F');
         Waypoint g = new Waypoint('G');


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

         CallsignGenerator generator2 = new CallsignGenerator(3, 3);

         // 3 letters: 1900
         generator2.AddUnique(2000);
         var collisionCount = 0;
         var counter = 1;
         foreach (var name in generator2.RandomNamesSorted)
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
      }
   }
}
