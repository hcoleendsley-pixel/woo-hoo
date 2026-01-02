using UnityEngine;

namespace FretAi.Core.Data {

  [CreateAssetMenu(fileName = "New Tuning", menuName = "FretAi/Musical Data/Tuning")]
  public class Tuning : ScriptableObject {
    public string TuningName;
    public int[] StringMidiPitches;
  }
}
