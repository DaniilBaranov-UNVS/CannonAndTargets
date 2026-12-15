using UnityEngine;

namespace SimulationCourse
{
    public class TargetHit : MonoBehaviour
    {
        internal void Paint()
        {
            var paint = new MaterialPropertyBlock();
            paint.SetColor("_Color", new Color32(86, 207, 125, 255));
            GetComponent<Renderer>().SetPropertyBlock(paint);
        }
    }
}
