using UnityEngine;
using UdonSharp;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelReaderKey : UdonSharpBehaviour {
    public KeelReader reader;
    public int index;
    public override void Interact(){reader.Choose(index);}
 }
}
