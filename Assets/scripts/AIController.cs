using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class AIController : MonoBehaviour
{
    [SerializeField] private List<Gene> population;
    [SerializeField] private List<Gene> bestGenes = new List<Gene>();
    [SerializeField] private int bestGenesCount = 2;
    [SerializeField] private int loopCount = 5;

    void FixedUpdate()
    {
        Run();
        Move();
    }

    private void Run()
    {
        if (population == null || population.Count < 2) return;

        for (int i = 0; i < loopCount; i++)
        {
            CalculateAndSetOffsets();
            Fitness();
            SelectBestGenes();
            CrossOver();
        }
    }

    private void Fitness()
    {
        for (int i = 0; i < population.Count; i++)
        {
            float min = population[i].GetMinOffset();
            float max = population[i].GetMaxOffset();


            float explorationScale = Mathf.Clamp01(1.0f - population[i].GetScore());
            float offsetX = UnityEngine.Random.Range(min, max) * explorationScale;
            float offsetY = UnityEngine.Random.Range(min, max) * explorationScale;


            Vector3 candidatePos = population[i].transform.position + new Vector3(offsetX, offsetY, 0.0f);
            population[i].CalculateFitness(candidatePos);
        }

        population = population.OrderByDescending(g => g.GetScore()).ToList();
    }

    private void SelectBestGenes()
    {
        int count = Mathf.Clamp(bestGenesCount, 1, population.Count);
        bestGenes.Clear();

        for (int i = 0; i < count; i++)
        {
            bestGenes.Add(population[i]);
        }
    }

    private void CrossOver()
    {
        if (bestGenes.Count == 0) return;

        for (int i = bestGenes.Count; i < population.Count; i++)
        {
            Gene parentA = bestGenes[i % bestGenes.Count];
            Gene parentB = bestGenes[(i + 1) % bestGenes.Count];
            population[i].ApplyCrossOver(parentA, parentB);
        }
    }

    private void CalculateAndSetOffsets()
    {
        for (int i = 0; i < population.Count; i++)
        {
            float min = population[i].GetMinOffset();
            float middle = population[i].GetMiddleOffset();
            float max = population[i].GetMaxOffset();

            min = Mathf.Clamp(min + UnityEngine.Random.Range(-population[i].GetScalarMin(), population[i].GetScalarMin()), -2f, 0f);
            middle = Mathf.Clamp(middle + UnityEngine.Random.Range(-population[i].GetScalarMiddle(), population[i].GetScalarMiddle()), -1f, 1f);
            max = Mathf.Clamp(max + UnityEngine.Random.Range(-population[i].GetScalarMax(), population[i].GetScalarMax()), 0f, 2f);

            population[i].SetMinOffset(min);
            population[i].SetMiddleOffset(middle);
            population[i].SetMaxOffset(max);
        }
    }

    private void Move()
    {
        for (int i = 0; i < bestGenes.Count; i++)
        {
            population[i].Move();
        }
    }
}
