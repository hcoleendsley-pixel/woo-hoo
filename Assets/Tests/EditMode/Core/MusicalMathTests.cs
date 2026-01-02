using NUnit.Framework;
using FretAi.Core;
using FretAi.Core.Data;
using UnityEngine;

namespace FretAi.Tests.EditMode.Core {

  public class MusicalMathTests {

    [Test]
    public void GetNoteAtFret_ReturnsCorrectMidiPitch() {
      // Standard Tuning E2 = 40
      int openStringPitch = 40;
      int fret = 5; // A2 = 45

      int result = MusicalMath.GetNoteAtFret(openStringPitch, fret);

      Assert.AreEqual(45, result);
    }

    [Test]
    public void IsNoteInScale_ReturnsTrueForRoot() {
      // C Major: C, D, E, F, G, A, B
      // C = 0 (mod 12)
      int noteMidi = 60; // C4
      int rootMidi = 48; // C3
      
      // Major scale intervals: 2, 2, 1, 2, 2, 2, 1
      // 0, 2, 4, 5, 7, 9, 11
      var scale = ScriptableObject.CreateInstance<Scale>();
      scale.Intervals = new int[] { 2, 2, 1, 2, 2, 2, 1 };

      bool result = MusicalMath.IsNoteInScale(noteMidi, rootMidi, scale);

      Assert.IsTrue(result);
    }

    [Test]
    public void IsNoteInScale_ReturnsFalseForNonScaleNote() {
      // C Major
      int noteMidi = 61; // C#4
      int rootMidi = 48; // C3
      
      var scale = ScriptableObject.CreateInstance<Scale>();
      scale.Intervals = new int[] { 2, 2, 1, 2, 2, 2, 1 };

      bool result = MusicalMath.IsNoteInScale(noteMidi, rootMidi, scale);

      Assert.IsFalse(result);
    }

    [Test]
    public void GetIntervalIndex_ReturnsCorrectIndex() {
      // C Major
      int noteMidi = 64; // E4 (Major 3rd)
      int rootMidi = 60; // C4
      
      var scale = ScriptableObject.CreateInstance<Scale>();
      scale.Intervals = new int[] { 2, 2, 1, 2, 2, 2, 1 };

      // Expected index 2 (Root is 0, 2nd is 1, 3rd is 2)
      // Intervals cumulative: 0, 2, 4
      
      int result = MusicalMath.GetIntervalIndex(noteMidi, rootMidi, scale);

      Assert.AreEqual(2, result);
    }
    
    [Test]
    public void GetIntervalIndex_ReturnsMinusOneForInvalid() {
       int noteMidi = 61; // C#
       int rootMidi = 60; // C
       var scale = ScriptableObject.CreateInstance<Scale>();
       scale.Intervals = new int[] { 2, 2, 1, 2, 2, 2, 1 };
       
       int result = MusicalMath.GetIntervalIndex(noteMidi, rootMidi, scale);
       
       Assert.AreEqual(-1, result);
    }
  }
}
