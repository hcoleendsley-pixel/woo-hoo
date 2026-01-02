using UnityEngine;

namespace FretAi.Core.Data {

  [CreateAssetMenu(fileName = "New Scale", menuName = "FretAi/Musical Data/Scale")]
  public class Scale : ScriptableObject {
    public string ScaleName;
    public int[] Intervals;
  }
}
