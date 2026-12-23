using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolingSystem : MonoBehaviour
{
    [SerializeField] Transform projectileParent;

    [Header("Splat Prefabs")]
    [SerializeField] GameObject RedSplat_1;
    [SerializeField] GameObject RedSplat_2;
    [SerializeField] GameObject BlueSplat_1;
    [SerializeField] GameObject BlueSplat_2;
    [SerializeField] GameObject YellowSplat_1;
    [SerializeField] GameObject YellowSplat_2;

    [SerializeField] int NumOfPooledObjects = 2500;

    [SerializeField] SprayParticles sprayParticles;
    [SerializeField] InventorySystem inventorySystem;

    private Dictionary<string, Queue<GameObject>> splatPools = new();
    private Dictionary<string, GameObject[]> splatPrefabs = new();

    void Start()
    {
        splatPrefabs["red"] = new GameObject[] { RedSplat_1, RedSplat_2 };
        splatPrefabs["blue"] = new GameObject[] { BlueSplat_1, BlueSplat_2 };
        splatPrefabs["yellow"] = new GameObject[] { YellowSplat_1, YellowSplat_2 };

        foreach (var color in splatPrefabs.Keys)
        {
            foreach (var prefab in splatPrefabs[color])
            {
                string key = color + "_" + prefab.name;
                splatPools[key] = new Queue<GameObject>();

                for (int i = 0; i < NumOfPooledObjects / 6; i++) // Evenly divide
                {
                    GameObject splat = Instantiate(prefab, Vector2.zero, Quaternion.identity, projectileParent);
                    splat.SetActive(false);
                    splatPools[key].Enqueue(splat);
                }
            }
        }
    }

    public void CreatedProjectilePublic(Vector2 hit)
    {
        CreateProjectile(hit);
    }

    GameObject CreateProjectile(Vector2 hit)
    {
        GameObject equippedCan = inventorySystem.GetEquippedSprayCan();
        if (equippedCan == null)
        {
            Debug.LogWarning("No spray can equipped!");
            return null;
        }
        string inkColor = equippedCan.GetComponent<CollectSpraycan>().colorName.ToLower();


        if (!splatPrefabs.ContainsKey(inkColor))
        {
            Debug.LogWarning("Unknown inkColor: " + inkColor);
            inkColor = "red";
        }

        // Randomly choose a variation (0 or 1)
        int index = Random.Range(0, 2);
        GameObject prefab = splatPrefabs[inkColor][index];
        string poolKey = inkColor + "_" + prefab.name;

        GameObject splat;

        if (splatPools[poolKey].Count > 0)
        {
            splat = splatPools[poolKey].Dequeue();
        }
        else
        {
            splat = Instantiate(prefab, Vector2.zero, Quaternion.identity, projectileParent);
        }

        splat.transform.position = hit;
        splat.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        splat.SetActive(true);

        // Optional: Automatically disable after time (if needed)
        // StartCoroutine(ReturnAfterSeconds(splat, poolKey, 5f));

        return splat;
    }

    public void ReturnSplat(GameObject splat, string color, GameObject prefab)
    {
        string key = color + "_" + prefab.name;
        splat.SetActive(false);
        splatPools[key].Enqueue(splat);
    }

    // Optional method if you want to auto-return after X seconds
    IEnumerator ReturnAfterSeconds(GameObject splat, string key, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        splat.SetActive(false);
        splatPools[key].Enqueue(splat);
    }
}


