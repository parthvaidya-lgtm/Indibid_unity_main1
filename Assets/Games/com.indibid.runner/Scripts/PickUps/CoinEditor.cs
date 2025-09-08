using MoreMountains.Tools;
using UnityEngine;
namespace com.indibid.runner
{
    [ExecuteAlways]
    public class CoinEditor : MonoBehaviour
    {
        public PickUps[] Coins;


        public Vector3 StartPosition = new Vector3(-2.45f, 1f, -36.40f);

        public Vector3 OffsetBetweenCoins;

        [MMInspectorButton("GetCoins")]

        public bool GetCoinsButton;
        void GetCoins()
        {
            Coins = GetComponentsInChildren<PickUps>();
        }


        [MMInspectorButton("SetPosition")]

        public bool SetPositionButton;
        void SetPosition()
        {
            for (int i = 0; i < Coins.Length; i++)
            {
                Transform coin = Coins[i].transform;
                coin.localPosition = new Vector3(StartPosition.x + OffsetBetweenCoins.x * i, StartPosition.y + OffsetBetweenCoins.y * i, StartPosition.z + OffsetBetweenCoins.z * i);
            }
        }
        public float FinalCoinOffset = 10f; // End position of the parabola on the X axis
        public float peakHeight = 5f; // Height of the parabola at its peak
        public float widthFactor = 1f; // Controls the width/steepness of the parabola


        [MMInspectorButton("SetCoinsInParabola")]

        public bool SetCoinsInParabolaButton;

        void SetCoinsInParabola()
        {
            SpawnParabolicCoins();
        }

        void SpawnParabolicCoins()
        {
            float h = (transform.position.y + FinalCoinOffset) / 2f; // Vertex at the middle of startX and endX
            float k = peakHeight;
            float a = -widthFactor / ((FinalCoinOffset - transform.position.y) * (FinalCoinOffset - transform.position.y)); // Inverse proportion to width

            for (int i = 0; i < Coins.Length; i++)
            {
                float t = (float)i / (Coins.Length - 1); // Normalized position [0, 1]
                float x = Mathf.Lerp(transform.position.y, FinalCoinOffset, t); // Linear interpolation between startX and endX
                float y = a * (x - h) * (x - h) + k; // Parabolic equation

                // Set the coin position in the XZ plane
                Vector3 coinPosition = new Vector3(transform.position.x, transform.position.y + y, transform.position.z + x);
                Coins[i].transform.position = coinPosition;
                //Instantiate(coinPrefab, coinPosition, Quaternion.identity);
            }
        }
    }
}
