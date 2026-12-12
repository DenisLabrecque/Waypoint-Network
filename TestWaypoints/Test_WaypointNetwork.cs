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
   }
}
