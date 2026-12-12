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
      public void CanGenerateAVeryLongCallsign()
      {
         CallsignGenerator generator = new CallsignGenerator(100, 100);
         generator.GenerateUniqueCallsigns(10);
         foreach (var callsign in generator.UniqueNames)
            Assert.That(callsign.Length, Is.InRange(100, 100));
      }
   }
}
