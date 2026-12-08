using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using Unity.VisualScripting;

public class AIController : MonoBehaviour
{
    
    [SerializeField] private GameObject[] population;
    [SerializeField] private GameObject[] bestGenes;
    [SerializeField] private int bestGenesCount = 2;
    [SerializeField] private int loopCount = 5;

    private void Start()
    {
    }
    void LateUpdate()
    {
        Run();
        Move();
    }

    private void Run()
    {
       
        population = new GameObject[60 * loopCount];
        

        for (int i = 0; i < population.Length; i++)
        {
            population[i] = new GameObject();
            population[i].AddComponent<Gene>();
          CalculateAndSetOffsets(i);
        }

        Fitness();
        SelectBestGenes();
        CrossOver();
    }

    private void Fitness()
    {
        for (int i = 0; i < population.Length; i++)
        {
            float min = population[i].GetComponent<Gene>().GetMinOffset();
            float max = population[i].GetComponent<Gene>().GetMaxOffset();


            float explorationScale = Mathf.Clamp01(1.0f - population[i].GetComponent<Gene>().GetScore());
            float offsetX = UnityEngine.Random.Range(min, max) * explorationScale;
            float offsetY = UnityEngine.Random.Range(min, max) * explorationScale;


            Vector3 candidatePos = population[i].transform.position + new Vector3(offsetX, offsetY, 0.0f);
            Vector3 candidatePosRight = population[i].transform.right + new Vector3(offsetX, offsetY, 0.0f);
            population[i].GetComponent<Gene>()?.CalculateFitness(candidatePos, candidatePosRight);
        }

        Array.Sort(population, (a, b) => b.GetComponent<Gene>().GetScore().CompareTo(a.GetComponent<Gene>().GetScore()));
    }

    private void SelectBestGenes()
    {
        int count = Mathf.Clamp(bestGenesCount, 1, population.Length);
        bestGenes = new GameObject[count];
        for (int i = 0;  i < count; i++)
        {
            bestGenes[i] = population[i];
        }
    }

    private void CrossOver()
    {
        if (bestGenes.Length == 0) return;

        for (int i = bestGenes.Length; i < population.Length; i++)
        {
            Gene parentA = bestGenes[i % bestGenes.Length].GetComponent<Gene>();
            Gene parentB = bestGenes[(i + 1) % bestGenes.Length].GetComponent<Gene>();
            population[i].GetComponent<Gene>().ApplyCrossOver(parentA, parentB);
        }
    }

    private void CalculateAndSetOffsets(int count)
    {
            int i = count;
            float min = population[i].GetComponent<Gene>().GetMinOffset();
            float middle = population[i].GetComponent<Gene>().GetMiddleOffset();
            float max = population[i].GetComponent<Gene>().GetMaxOffset();

            min = Mathf.Clamp(min + UnityEngine.Random.Range(-population[i].GetComponent<Gene>().GetScalarMin(), population[i].GetComponent<Gene>().GetScalarMin()), -2f, 0f);
            middle = Mathf.Clamp(middle + UnityEngine.Random.Range(-population[i].GetComponent<Gene>().GetScalarMiddle(), population[i].GetComponent<Gene>().GetScalarMiddle()), -1f, 1f);
            max = Mathf.Clamp(max + UnityEngine.Random.Range(-population[i].GetComponent<Gene>().GetScalarMax(), population[i].GetComponent<Gene>().GetScalarMax()), 0f, 2f);

            population[i].GetComponent<Gene>().SetMinOffset(min);
            population[i].GetComponent<Gene>().SetMiddleOffset(middle);
            population[i].GetComponent<Gene>().SetMaxOffset(max);
    }

    private void Move()
    {
        for (int i = 0; i < population.Count(); i++)
        {
            population[i].GetComponent<Gene>().Move();
        }
    }
}
