using UdonSharp;
using UnityEngine;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelKey:UdonSharpBehaviour {
    public KeelChorus bank;
    public int number;
    public bool console;
    // Serialized pilot and desk references remain on the installed key housings.
    // The bank drives the key transforms from pressure alone.
 }
}
