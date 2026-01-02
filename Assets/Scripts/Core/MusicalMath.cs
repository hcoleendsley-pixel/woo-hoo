using FretAi.Core.Data;
using System.Collections.Generic;

namespace FretAi.Core {

  public static class MusicalMath {
    
    /// <summary>
    /// Calculates the MIDI pitch at a specific fret on a string.
    /// </summary>
    public static int GetNoteAtFret(int openStringPitch, int fret) {
      return openStringPitch + fret;
    }

    /// <summary>
    /// Checks if a MIDI pitch belongs to a scale starting from a specific root.
    /// </summary>
    public static bool IsNoteInScale(int noteMidi, int rootMidi, Scale scale) {
      int interval = (noteMidi - rootMidi) % 12;
      if (interval < 0) interval += 12;

      if (interval == 0) return true;

      int cumulativeInterval = 0;
      if (scale.Intervals != null) {
        foreach (int step in scale.Intervals) {
          cumulativeInterval += step;
          if (cumulativeInterval % 12 == interval) return true;
        }
      }

      return false;
    }

    /// <summary>
    /// Returns the 0-based index of the note within the scale intervals (Root = 0).
    /// Returns -1 if the note is not in the scale.
    /// </summary>
    public static int GetIntervalIndex(int noteMidi, int rootMidi, Scale scale) {
      int interval = (noteMidi - rootMidi) % 12;
      if (interval < 0) interval += 12;

      if (interval == 0) return 0;

      int cumulativeInterval = 0;
      if (scale.Intervals != null) {
        for (int i = 0; i < scale.Intervals.Length; i++) {
          cumulativeInterval += scale.Intervals[i];
          if (cumulativeInterval % 12 == interval) return i + 1;
        }
      }

      return -1;
    }
  }
}
