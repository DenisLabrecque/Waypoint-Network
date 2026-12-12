# Waypoint Network
 
The idea of this is to create a waypoint chart as used in aeronautical charts.

Waypoints have randomly generated names, and the shortest path from one waypoint to the next can be found easily.

Eventually, I want implement this in Unity for navigation of aircraft. In the meantime, it's a console application for testing reasons.

## How to Create a Basic Network
Say we want to create a network with nodes A-B-C, with a distance of 1 between them; here is how to create the Waypoint objects and assign their distances:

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

Printing the network with `network.ToString()` shows our configured connections: 

    A:
      (1) B
    B:
      (1) A
      (1) C
    C:
      (1) B

Now we can find the shortest path of this example, showing both the waypoints followed and the distance found:

    // Find the shortest path from A to C
    var path = network.ShortestConnections(a, c);
    Console.WriteLine($"Distance: {path.Sum(c => c.Distance)}");
    foreach (var connection in path)
       Console.WriteLine($"Connection: {connection}");
 
    var waypoints = network.ShortestWaypoints(a, c);
    Console.WriteLine("Waypoints:");
    foreach (var waypoint in waypoints)
       Console.WriteLine($"Waypoint: {waypoint}");

This results in: 

    Distance: 2
    Connection: A (1) B
    Connection: B (1) C
    Waypoints:
    Waypoint: A
    Waypoint: B
    Waypoint: C

## Adding in Callsigns
The `CallsignGenerator` is a separate class has a preset constructor that accepts the minimum number of letters, maximum number of letters, and seed for random word generation. These callsigns are meant to help identify waypoints, and can be either completely random, or forced to start with a specific letter.

Every callsign will be created with a [consonant][vowel][consonant]+ or [vowel][consonant][vowel]+ pattern, and letters are chosen randomly, with this logic:

1. Frequent consonants are twice more likely to appear the normal consonants, and three times more than rare consonants.

2. Words never start with "X".

3. Words never end with "J" or "Q".

4. "Q" is always followed by "U".

In this way, the words are more readable while still being completely random. If any word has an English meaning, that's just happenstance.

### Generating Bare Callsigns without Waypoints

    CallsignGenerator callsignsList = new CallsignGenerator(1111); // Seeded for repeatable results
    callsignsList.GenerateUniqueCallsigns(50);
    int number = 1;
    foreach (var callsign in callsignsList.UniqueNamesSorted)
    {
       Console.WriteLine($"{number:D2} {callsign}");
       number++;
    }

Output:
`BADOLU, BAFU, BAKUT, BEXEM, BIHU, BINUL, BIV, BOGEFE, BON, CAFOP, CIMOR, DIM, FOG, GADO, GAR, GECE, GEQUP, GIJAJO, GIJIY, GUJEP, HEJOD, HEN, HIYIC, HODUG, HOX, JARIGU, JEJUTO, JUDE, KELOG, KUVAGI, MOME, MOXARE, MOXASO, MUSUMU, NAH, PAFUHI, PUNASU, QUBO, QUJI, RUC, RUZ, SIH, SIQU, TACU, TED, TINEP, VIPA, VUBA, YILIHO, YOMIDI`

### Using CallsignGenerator with Waypoints
The `Waypoint` constructor accepts a `CallsignGenerator` argument, allowing the generator to produce a unique callsign for this and other waypoints using the same generator. The callsigns can be totally random; or they can be required to start with a specific letter -- which in this case we do, for demonstration purposes.

The network below has three alternate paths, the shortest bath being the "B" route. We assign the callsign generator to create unique names starting with "A", "B", or "C" for debugging purposes.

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
    };
    Network network = new Network(connections);

Printing the network shows our network nodes: 

    START:
      (1.1) AFO
      (1) BIRA
      (3) CEHOMO
      (4.1) DAHO
    AFO:
      (1.1) START
      (1.1) ARUTOV
    ARUTOV:
      (1.1) AFO
      (1.1) AJUH
    AJUH:
      (1.1) ARUTOV
      (1.1) END
    END:
      (1.1) AJUH
      (1) BAX
      (3) COLUDI
    BIRA:
      (1) START
      (1) BABIV
    BABIV:
      (1) BIRA
      (1) BAX
    BAX:
      (1) BABIV
      (1) END
    CEHOMO:
      (3) START
      (3) COLUDI
    COLUDI:
      (3) CEHOMO
      (3) END
    DAHO:
      (4.1) START

Finding the shortest connections, as expected, leads us through all the "B" waypoints:

    Connection: START (1) BIRA
    Connection: BIRA (1) BABIV
    Connection: BABIV (1) BAX
    Connection: BAX (1) END
