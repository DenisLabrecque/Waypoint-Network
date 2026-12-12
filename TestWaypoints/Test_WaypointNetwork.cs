using DGL.Utility;
using WaypointNetwork;

namespace Tests
{
   [Parallelizable(ParallelScope.Self)]
   [TestFixture]

   public class WaypointTests
   {
      [Test]
      public void WaypointConnectionsAreCorrect()
      {
         Waypoint a = new Waypoint("A");
         Waypoint b = new Waypoint("B");
         Waypoint c = new Waypoint("C");
         a.Neighbours.Add(b, 10.0f);
         a.Neighbours.Add(c, 20.0f);
         b.Neighbours.Add(c, 5.0f);
         Assert.That(a.Neighbours.Count, Is.EqualTo(2));
         Assert.That(b.Neighbours.Count, Is.EqualTo(1));
         Assert.That(c.Neighbours.Count, Is.EqualTo(0));
         Assert.That(a.Neighbours[b], Is.EqualTo(10.0f));
         Assert.That(a.Neighbours[c], Is.EqualTo(20.0f));
         Assert.That(b.Neighbours[c], Is.EqualTo(5.0f));
      }

      [Test]
      public void WaypointCallsignsAreUnique()
      {
         CallsignGenerator generator = new CallsignGenerator();
         int collisions = 0;
         HashSet<string> waypointNames = new();
         for (int i = 0; i < 1000; i++)
         {
            Waypoint waypoint = new Waypoint(generator);
            if (waypointNames.Contains(waypoint.Callsign))
               collisions++;
            else
               waypointNames.Add(waypoint.Callsign);
         }

         Assert.That(collisions, Is.EqualTo(0));
      }

      /// <summary>
      /// Ensure that the network can make the most basic pathfinding through a simple A-B-C network.
      /// </summary>
      [Test]
      public void NetworkShortestPath_FindsBasicABCPath()
      {
         CallsignGenerator generator = new CallsignGenerator(1111);
         Waypoint a = new Waypoint(generator, 'A');
         Waypoint b = new Waypoint(generator, 'B');
         Waypoint c = new Waypoint(generator, 'C');

         List<(Waypoint, Waypoint, float)> connections = new List<(Waypoint, Waypoint, float)>()
         {
            (a, b, 1),
            (b, c, 1)
         };
         Network network = new Network(connections);
         var shortestWaypoints = network.ShortestWaypoints(a, c);
         var shortestConnections = network.ShortestConnections(a, c);

         Assert.That(shortestWaypoints.Count, Is.EqualTo(3));
         Assert.That(shortestConnections.Count, Is.EqualTo(2));
         Assert.That(shortestWaypoints[0], Is.EqualTo(a));
         Assert.That(shortestWaypoints[1], Is.EqualTo(b));
         Assert.That(shortestWaypoints[2], Is.EqualTo(c));
      }

      /// <summary>
      /// Ensure that the network can make the most basic pathfinding through a simple A-B-C network without going to D-E-F.
      /// </summary>
      [Test]
      public void NetworkShortestPath_FindsBasicABCPathWithoutGoingToDEF()
      {
         // A-B-C-D-E-F
         // *---*
         CallsignGenerator generator = new CallsignGenerator(1111);
         Waypoint a = new Waypoint(generator, 'A');
         Waypoint b = new Waypoint(generator, 'B');
         Waypoint c = new Waypoint(generator, 'C');
         Waypoint d = new Waypoint(generator, 'D');
         Waypoint e = new Waypoint(generator, 'E');
         Waypoint f = new Waypoint(generator, 'F');

         List<(Waypoint, Waypoint, float)> connections = new List<(Waypoint, Waypoint, float)>()
         {
            (a, b, 1),
            (b, c, 1),
            (c, d, 0.1f),
            (d, e, 0.1f),
            (e, f, 0.1f)
         };
         Network network = new Network(connections);
         var shortestWaypoints = network.ShortestWaypoints(a, c);
         var shortestConnections = network.ShortestConnections(a, c);

         Assert.That(shortestWaypoints.Count, Is.EqualTo(3));
         Assert.That(shortestConnections.Count, Is.EqualTo(2));
         Assert.That(shortestWaypoints[0], Is.EqualTo(a));
         Assert.That(shortestWaypoints[1], Is.EqualTo(b));
         Assert.That(shortestWaypoints[2], Is.EqualTo(c));
      }

      /// <summary>
      /// There are dead ends hanging from the main path.
      /// </summary>
      [Test]
      public void NetworkShortestPath_FindsBasicABCPathWithoutBeingDistractedByAABBCC()
      {
         // A'B'C'
         // | | |
         // A-B-C
         // *---*
         CallsignGenerator generator = new CallsignGenerator(1111);
         Waypoint a = new Waypoint(generator, 'A');
         Waypoint aa = new Waypoint(generator, 'A'); // Distraction
         Waypoint b = new Waypoint(generator, 'B');
         Waypoint bb = new Waypoint(generator, 'B'); // Distraction
         Waypoint c = new Waypoint(generator, 'C');
         Waypoint cc = new Waypoint(generator, 'C'); // Distraction

         List<(Waypoint, Waypoint, float)> connections = new List<(Waypoint, Waypoint, float)>()
         {
            (a, b, 1),
            (a, aa, 0.1f),
            (b, c, 1),
            (b, bb, 0.1f),
            (c, cc, 0.1f)
         };
         Network network = new Network(connections);
         var shortestWaypoints = network.ShortestWaypoints(a, c);
         var shortestConnections = network.ShortestConnections(a, c);

         Assert.That(shortestWaypoints.Count, Is.EqualTo(3));
         Assert.That(shortestConnections.Count, Is.EqualTo(2));
         Assert.That(shortestWaypoints[0], Is.EqualTo(a));
         Assert.That(shortestWaypoints[1], Is.EqualTo(b));
         Assert.That(shortestWaypoints[2], Is.EqualTo(c));
      }

      /// <summary>
      /// One path, the B's, is shorter than the others.
      /// </summary>
      [Test]
      public void NetworkShortestPath_ChoosesTheShortestOfTwoPaths()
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
         var shortestWaypoints = network.ShortestWaypoints(start, end);
         var shortestConnections = network.ShortestConnections(start, end);

         Assert.That(shortestWaypoints.Count, Is.EqualTo(5));
         Assert.That(shortestConnections.Count, Is.EqualTo(4));
         Assert.That(shortestWaypoints[0], Is.EqualTo(start));
         Assert.That(shortestWaypoints[1], Is.EqualTo(b1));
         Assert.That(shortestWaypoints[2], Is.EqualTo(b2));
         Assert.That(shortestWaypoints[3], Is.EqualTo(b3));
         Assert.That(shortestWaypoints[4], Is.EqualTo(end));
      }
   }
}
