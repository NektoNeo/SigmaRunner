using UnityEngine;

namespace SigmaRunner.Level
{
    public class LevelGenerator : MonoBehaviour
    {
        [Header("Prefabs (use primitives until art ready)")]
        public GameObject playerHeadPrefab;
        public GameObject likePrefab;
        public GameObject ultraPrefab;
        public GameObject barrierPrefab;
        public GameObject pendulumPrefab;
        public GameObject cringeZonePrefab;

        [Header("Settings")]
        public int segments = 6;
        public float segmentLength = 20f;
        public float trackHalfWidth = 5f;

        public void Generate()
        {
            float z = 5f;
            for (int s = 0; s < segments; s++)
            {
                float startZ = z;
                // простая чередка: бафы → препятствия → бафы
                for (int i = 0; i < 5; i++)
                {
                    float x = Random.Range(-trackHalfWidth, trackHalfWidth);
                    float dz = Random.Range(2f, 6f);
                    z += dz;

                    if (Random.value < 0.6f)
                    {
                        Instantiate(likePrefab, new Vector3(x, 1.2f, z), Quaternion.identity, transform);
                    }
                    if (Random.value < 0.15f)
                    {
                        Instantiate(ultraPrefab, new Vector3(x * 0.6f, 1.2f, z + 1.5f), Quaternion.identity, transform);
                    }
                    if (Random.value < 0.35f)
                    {
                        Instantiate(barrierPrefab, new Vector3(x, 1f, z + 2f), Quaternion.identity, transform);
                    }
                    if (Random.value < 0.20f)
                    {
                        Instantiate(pendulumPrefab, new Vector3(0f, 2f, z + 4f), Quaternion.identity, transform);
                    }
                }

                // Кринж‑зона как полоска
                if (Random.value < 0.4f)
                {
                    var zone = Instantiate(cringeZonePrefab, new Vector3(0f, 1f, startZ + segmentLength * 0.5f), Quaternion.identity, transform);
                    zone.transform.localScale = new Vector3(trackHalfWidth * 2f, 2f, segmentLength * 0.5f);
                }

                z = startZ + segmentLength;
            }
        }
    }
}