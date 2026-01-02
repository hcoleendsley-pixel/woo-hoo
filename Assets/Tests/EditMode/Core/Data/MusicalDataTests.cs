using NUnit.Framework;
using UnityEngine;
using FretAi.Core.Data;

namespace FretAi.Tests.EditMode.Core.Data {

  public class MusicalDataTests {

    [Test]
    public void Tuning_StoresStringPitches() {
      var tuning = ScriptableObject.CreateInstance<Tuning>();
      tuning.TuningName = "Standard";
      // Standard tuning: E2, A2, D3, G3, B3, E4
      // MIDI numbers: 40, 45, 50, 55, 59, 64
      tuning.StringMidiPitches = new int[] { 40, 45, 50, 55, 59, 64 };

      Assert.AreEqual("Standard", tuning.TuningName);
      Assert.AreEqual(6, tuning.StringMidiPitches.Length);
      Assert.AreEqual(40, tuning.StringMidiPitches[0]);
      Assert.AreEqual(64, tuning.StringMidiPitches[5]);
    }

    [Test]
    public void Scale_StoresIntervals() {
      var scale = ScriptableObject.CreateInstance<Scale>();
      scale.ScaleName = "Major";
      // Major scale intervals: 2, 2, 1, 2, 2, 2, 1 (in semitones)
      scale.Intervals = new int[] { 2, 2, 1, 2, 2, 2, 1 };

      Assert.AreEqual("Major", scale.ScaleName);
      Assert.AreEqual(7, scale.Intervals.Length);
      Assert.AreEqual(2, scale.Intervals[0]);
      Assert.AreEqual(1, scale.Intervals[2]);
    }
  }
}
