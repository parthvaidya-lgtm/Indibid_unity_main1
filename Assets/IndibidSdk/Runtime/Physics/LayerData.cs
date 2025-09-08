using System.Collections.Generic;

namespace IndibidSdk.Runtime.Physics
{
    [System.Serializable]
    public class LayerList
    {
        public List<LayerID> layerIDs;
    }

    [System.Serializable]
    public class LayerID
    {
        public int layer1;
        public int layer2;
        public bool doCollide;
    }
}