using DGL.Utility;

namespace Tests
{
   [Parallelizable(ParallelScope.Self)]
   [TestFixture]
   public class CallsignTests
   {
      [Test]
      public void CallsignsRemainInCustom3to5LengthRange()
      {
         CallsignGenerator generator = new CallsignGenerator(3, 5);
         generator.GenerateUniqueCallsigns(100);
         foreach (var callsign in generator.UniqueNames)
            Assert.That(callsign.Length, Is.InRange(3, 5));

         generator.GenerateRandomCallsigns(100);
         foreach (var callsign in generator.RandomNames)
                Assert.That(callsign.Length, Is.InRange(3, 5));
      }

      [Test]
      public void CallsignsRemainInCustom1to1LengthRange()
      {
         CallsignGenerator generator = new CallsignGenerator(1, 1);
         generator.GenerateUniqueCallsigns(10);
         foreach (var callsign in generator.UniqueNames)
            Assert.That(callsign.Length, Is.InRange(1, 1));

         generator.GenerateRandomCallsigns(10);
         foreach (var callsign in generator.RandomNames)
            Assert.That(callsign.Length, Is.InRange(1, 1));
      }

      [Test]
      /// <summary>
      /// This is the maximum theoretical number of unique callsigns that can be generated with a length of 1, which is 25 (A-Z).
      /// X may not start words, and is therefore excluded, and so are.
      /// </summary>
      public void CanGenerate26CallsignsWith1xLength()
      {
         CallsignGenerator generator = new CallsignGenerator(1, 1);
         generator.GenerateUniqueCallsigns(26);
         Assert.That(generator.UniqueNames.Count, Is.EqualTo(26));
      }

      [Test]
      [TestCase('A')]
      [TestCase('B')]
      [TestCase('C')]
      [TestCase('D')]
      [TestCase('E')]
      [TestCase('F')]
      [TestCase('G')]
      [TestCase('H')]
      [TestCase('I')]
      [TestCase('J')]
      [TestCase('K')]
      [TestCase('L')]
      [TestCase('M')]
      [TestCase('N')]
      [TestCase('O')]
      [TestCase('P')]
      [TestCase('Q')]
      [TestCase('R')]
      [TestCase('S')]
      [TestCase('T')]
      [TestCase('U')]
      [TestCase('V')]
      [TestCase('W')]
      [TestCase('X')]
      [TestCase('Y')]
      [TestCase('Z')]
      public void CanGenerateWithStartingLetter(char letter)
      {
         CallsignGenerator generator = new CallsignGenerator(3, 5);
         generator.AddNextRandom(letter);
         generator.RandomNames[0].StartsWith(letter.ToString());
      }

      [Test]
      public void CanGenerateAVeryLongCallsign100X()
      {
         CallsignGenerator generator = new CallsignGenerator(100, 100);
         generator.GenerateUniqueCallsigns(10);
         foreach (var callsign in generator.UniqueNames)
            Assert.That(callsign.Length, Is.InRange(100, 100));
      }

      /// <summary>
      /// Really this is a regression test to ensure that the collection holding the unique callsigns remains unique.
      /// </summary>
      /// <param name="min">Minimum letters</param>
      /// <param name="max">Maximum letters</param>
      [Test]
      [TestCase(1, 1)]
      [TestCase(1, 5)]
      [TestCase(5, 5)]
      public void CanGenerateUniqueCallsignsInDifferentLengths(int min, int max)
      {
         CallsignGenerator generator = new CallsignGenerator(min, max);
         Assert.That(generator.UniqueNames, Is.Unique);
         foreach (var callsign in generator.UniqueNames)
            Assert.That(callsign.Length, Is.InRange(min, max));
      }
      
      [Test]
      public void RandomAndUniquePoolsDontPollute()
      {
         CallsignGenerator generatorUnique = new CallsignGenerator();
         generatorUnique.GenerateUniqueCallsigns(10);
         Assert.That(generatorUnique.UniqueNames.Count, Is.EqualTo(10));
         Assert.That(generatorUnique.RandomNames.Count, Is.EqualTo(0));

         CallsignGenerator generatorRandom = new CallsignGenerator();
         generatorRandom.GenerateRandomCallsigns(10);
         Assert.That(generatorRandom.RandomNames.Count, Is.EqualTo(10));
         Assert.That(generatorRandom.UniqueNames.Count, Is.EqualTo(0));
      }

      [Test]
      public void ConsultingTheNextCallsignDoesNotPolluteTheUniquePool()
      {
         CallsignGenerator generator = new CallsignGenerator();
         string nextCallsign = generator.NextUnique();
         Assert.That(generator.UniqueNames.Count, Is.EqualTo(0));
      }

      [Test]
      public void ConsultingTheNextCallsignDoesNotPolluteTheRandomPool()
      {
         CallsignGenerator generator = new CallsignGenerator();
         string nextCallsign = generator.NextRandom();
         Assert.That(generator.RandomNames.Count, Is.EqualTo(0));
      }

      [Test]
      [TestCase(1)]
      [TestCase(100)]
      [TestCase(12345)]
      public void CanGenerateUniqueCallsignsWithSeed(int seed)
      {
         CallsignGenerator generator1 = new CallsignGenerator(seed);
         generator1.GenerateUniqueCallsigns(10);
         var uniqueNames1 = generator1.UniqueNames.ToArray();
         
         CallsignGenerator generator2 = new CallsignGenerator(seed);
         generator2.GenerateUniqueCallsigns(10);
         var uniqueNames2 = generator2.UniqueNames.ToArray();

         CallsignGenerator generator3 = new CallsignGenerator(seed + 1);
         generator3.GenerateUniqueCallsigns(10);
         var uniqueNames3 = generator3.UniqueNames.ToArray();

         // Results of the same seed are always the same
         Assert.That(uniqueNames1, Is.EqualTo(uniqueNames2));
         // Results of different seeds are always different
         Assert.That(uniqueNames1, Is.Not.EqualTo(uniqueNames3));
         Assert.That(uniqueNames2, Is.Not.EqualTo(uniqueNames3));
      }

      [Test]
      [TestCase(1)]
      [TestCase(100)]
      [TestCase(12345)]
      public void CanGenerateRandomCallsignsWithSeed(int seed)
      {
         CallsignGenerator generator1 = new CallsignGenerator(seed);
         generator1.GenerateRandomCallsigns(10);
         var randomNames1 = generator1.RandomNames.ToArray();
         
         CallsignGenerator generator2 = new CallsignGenerator(seed);
         generator2.GenerateRandomCallsigns(10);
         var randomNames2 = generator2.RandomNames.ToArray();

         CallsignGenerator generator3 = new CallsignGenerator(seed + 1);
         generator3.GenerateRandomCallsigns(10);
         var randomNames3 = generator3.RandomNames.ToArray();

         // Results of the same seed are always the same
         Assert.That(randomNames1, Is.EqualTo(randomNames2));
         // Results of different seeds are always different
         Assert.That(randomNames1, Is.Not.EqualTo(randomNames3));
         Assert.That(randomNames2, Is.Not.EqualTo(randomNames3));
      }

      [Test]
      public void ToStringShowsUniqueAndRandomGenerations()
      {
         CallsignGenerator generator = new CallsignGenerator();
         generator.GenerateUniqueCallsigns(10);
         generator.GenerateRandomCallsigns(10);
         string output = generator.ToString();
         Assert.That(output, Does.Contain(string.Join(", ", generator.UniqueNamesSorted)));
         Assert.That(output, Does.Contain(string.Join(", ", generator.RandomNamesSorted)));

         CallsignGenerator unique = new CallsignGenerator();
         generator.GenerateUniqueCallsigns(10);
         string outputUnique = generator.ToString();
         Assert.That(outputUnique, Does.Contain(string.Join(", ", generator.UniqueNamesSorted)));

         CallsignGenerator random = new CallsignGenerator();
         generator.GenerateRandomCallsigns(10);
         string outputRandom = generator.ToString();
         Assert.That(outputRandom, Does.Contain(string.Join(", ", generator.RandomNamesSorted)));
      }
   }
}
