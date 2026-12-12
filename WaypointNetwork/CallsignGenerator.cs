using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace DGL.Utility
{
   /// <summary>
   /// Creates random callsigns similar to those used for aviation navigation charts. Every callsign will be created with a
   /// [consonant][vowel][consonant]+ or [vowel][consonant][vowel]+ pattern, and letters are chosen randomly, with this logic:
   /// 1. Frequent consonants are twice more likely to appear the normal consonants, and three times more than rare consonants.
   /// 2. Words never start with "X".
   /// 3. Words never end with "J" or "Q".
   /// 4. "Q" is always followed by "U".
   /// In this way, the words are more readable while still being completely random. If any word has an English meaning, that's
   /// just happenstance.
   /// </summary>
   public class CallsignGenerator
   {
      private static readonly List<char> Vowels = new List<char>() { 'A', 'E', 'I', 'O', 'U' };
      private static readonly List<char> FrequentConsonants = new List<char>() { 'B', 'C', 'L', 'M', 'N', 'P', 'R', 'S', 'T' };
      private static readonly List<char> NormalConsonants = new List<char>() { 'D', 'F', 'G', 'H', 'J' };
      private static readonly List<char> RareConsonants = new List<char>() { 'K', 'Q', 'V', 'X', 'Y', 'Z' };
      private int _minLetters = 3;
      private int _maxLetters = 6;
      private Random _random;
      private int _frequency;

      #region Properties

      /// <summary>
      /// Get the list of all random callsigns generated so far, in the order generated.
      /// </summary>
      public List<string> RandomNames { get; private set; } = new List<string>();

      /// <summary>
      /// Get the list of all random callsigns generated so far, in sorted order.
      /// </summary>
      public List<string> RandomNamesSorted
      {
         get
         {
            List<string> alphabetic = new List<string>(RandomNames);
            alphabetic.Sort();
            return alphabetic;
         }
      }
     
      /// <summary>
      /// Get the list of unique names generated so far, in the order generated.
      /// </summary>
      public HashSet<string> UniqueNames { get; private set; } = new HashSet<string>();

      /// <summary>
      /// Get the list of all unique callsigns generated so far, in sorted order.
      /// </summary>
      public List<string> UniqueNamesSorted
      {
         get
         {
            List<string> alphabetic = new List<string>(UniqueNames);
            alphabetic.Sort();
            return alphabetic;
         }
      }

      /// <summary>
      /// Returns the next consonant, with a 3/6 chance of being a frequent consonant,
      /// 2/6 chance of being a normal consonant, and a 1/6 chance of being a rare consonant.
      /// </summary>
      private char RandomConsonant {
         get
         {
            _frequency = _random.Next(1, 7);
            if(1 <= _frequency && _frequency <= 3) // 1, 2, 3
               return FrequentConsonants[_random.Next(0, FrequentConsonants.Count)];
            else if(4 <= _frequency && _frequency <= 5) // 4, 5
               return NormalConsonants[_random.Next(0, NormalConsonants.Count)];
            else // 6
               return RareConsonants[_random.Next(0, RareConsonants.Count)];
         }
      }

      /// <summary>
      /// Returns a random vowel.
      /// </summary>
      private char RandomVowel => Vowels[_random.Next(0, Vowels.Count)];

      #endregion

      #region Constructors

      /// <summary>
      /// Constructor.
      /// </summary>
      public CallsignGenerator(int? seed = null)
      {
         if (seed is null)
            _random = new Random();
         else
            _random = new Random((int)seed);
      }

      /// <summary>
      /// Constructor.
      /// </summary>
      /// <param name="minLetters">Minimum letters a callsign should have</param>
      /// <param name="maxLetters">Maximum letters a callsign should have</param>
      public CallsignGenerator(int minLetters, int maxLetters, int? seed = null)
      {
         if (minLetters > maxLetters)
            throw new ArgumentOutOfRangeException("Minimum letters should be less than maximum letters");
         else if (minLetters <= 0 || maxLetters <= 0)
            throw new ArgumentOutOfRangeException("Values should be greater than zero");

         if (seed is null)
            _random = new Random();
         else
            _random = new Random((int)seed);
         _minLetters = minLetters;
         _maxLetters = maxLetters;
      }

      #endregion

      /// <summary>
      /// Create a new callsign unique to this instance. Does not store the callsign.
      /// </summary>
      /// <param name="firstLetter">Optional letter the callsign should start with.</param>
      /// <returns>The generated callsign.</returns>
      public string NextUnique(char? firstLetter = null)
      {
         string callsign = NextRandom(firstLetter);
         while(UniqueNames.Contains(callsign))
         { // TODO add a counter that expires with enough iterations and throws an exception instead of looping
            callsign = NextRandom(firstLetter);
         }
         return callsign;
      }

      /// <summary>
      /// Create and store a new callsign unique to this instance.
      /// </summary>
      /// <param name="firstLetter">Optional letter the callsign should start with</param>
      /// <returns>The generated callsign.</returns>
      public string AddNextUnique(char? firstLetter = null)
      {
         string callsign = NextUnique(firstLetter);
         Debug.Assert(UniqueNames.Contains(callsign) is false);
         UniqueNames.Add(callsign);
         return callsign;
      }

      /// <summary>
      /// Create a new callsign (not guaranteed to be unique). Does not store the callsign.
      /// </summary>
      /// <param name="firstLetter">Optional letter the callsign should start with</param>
      /// <returns>The generated callsign.</returns>
      public string NextRandom(char? firstLetter = null)
      {
         int characters = _random.Next(_minLetters, _maxLetters + 1);

         // Short-circuit logic for length of 1, which is just a random letter.
         if (characters == 1)
         {
            if (firstLetter != null)
               return firstLetter.ToString();

            char letter = (char)('A' + _random.Next(26));
            return letter.ToString();
         }

         // Build a string that alternates between consonants and vowels, starting with either a consonant or vowel.
         StringBuilder builder = new StringBuilder();
         bool nextIsVowel = false;
         char previousConsonant;

         if (firstLetter != null)
         {
            builder.Append(firstLetter);
            characters--;
            if(Vowels.Contains((char)firstLetter))
               nextIsVowel = false;
            else
               nextIsVowel = true;
         }

         for (int i = 1; i <= characters; i++)
         {
            if (nextIsVowel == true)
            {
               builder.Append(RandomVowel);
               nextIsVowel = false;
            }
            else
            {
               previousConsonant = RandomConsonant;

               // Should not start with X
               if (i == 1 && previousConsonant == 'X')
               {
                  while (previousConsonant == 'X')
                     previousConsonant = RandomConsonant;
                  builder.Append(previousConsonant);
                  nextIsVowel = true;
               }
               // Use QU or replace Q
               else if (previousConsonant == 'Q')
               {
                  // No Q at the end of a word
                  if (i == characters)
                  {
                     while (previousConsonant == 'Q')
                        previousConsonant = RandomConsonant;
                     builder.Append(previousConsonant);
                     nextIsVowel = true;
                  }
                  // Otherwise always use QU
                  else
                  {
                     builder.Append("QU");
                     i++;
                     nextIsVowel = false;
                  }
               }
               // Never end with J
               else if (i == characters && previousConsonant == 'J')
               {
                  while (previousConsonant == 'J')
                     previousConsonant = RandomConsonant;
                  builder.Append(previousConsonant);
               }
               else
               {
                  builder.Append(previousConsonant);
                  nextIsVowel = true;
               }
            }
         }

         return builder.ToString();
      }

      /// <summary>
      /// Create and store a new callsign (not guaranteed to be unique).
      /// </summary>
      /// <param name="firstLetter">Optional letter the callsign should start with</param>
      /// <returns>The generated callsign</returns>
      public string AddNextRandom(char? firstLetter = null)
      {
         string callsign = NextRandom(firstLetter);
         RandomNames.Add(callsign);
         return callsign;
      }

      /// <summary>
      /// Generates and stores a set of non-unique callsigns. The names can be duplicated on accident multiple times at random.
      /// </summary>
      /// <param name="number">The number of words to generate.</param>
      /// <returns>The new set of generated callsigns</returns>
      public string[] GenerateRandomCallsigns(int number)
      {
         if (number <= 0)
            throw new ArgumentOutOfRangeException("Number must be greater than zero");

         string[] names = new string[number];
         for (int i = 0; i < names.Length; i++)
            names[i] = AddNextRandom();
         return names;
      }

      /// <summary>
      /// Generates and stores a set of unique random callsigns. The names are guaranteed to be unique in this one list.
      /// </summary>
      /// <param name="number">The number of words to generate.</param>
      /// <returns>The new set of generated callsigns</returns>
      public string[] GenerateUniqueCallsigns(int number)
      {
         if (number <= 0)
            throw new ArgumentOutOfRangeException("Number must be greater than zero");

         string[] names = new string[number];
         for (int i = 0; i < number; i++)
            names[i] = AddNextUnique();
         return names;
      }

      /// <summary>
      /// Lists all the names stored by this generator.
      /// </summary>
      /// <returns>An alphabetically sorted, comma-separated list of random names generated, then unique names
      /// generated so far.</returns>
      public override string ToString()
      {
         StringBuilder builder = new StringBuilder();
         builder.AppendJoin(", ", RandomNamesSorted);
         builder.AppendJoin(", ", UniqueNamesSorted);
         return builder.ToString();
      }
   }
}
