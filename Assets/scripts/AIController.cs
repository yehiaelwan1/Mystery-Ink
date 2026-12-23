using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using Unity.VisualScripting;



public class AIController : MonoBehaviour
{

    [SerializeField] private Gene[] population;
    [SerializeField] private Gene[] bestGenes;
    [SerializeField] private int bestGenesCount = 2;
    [SerializeField] private int loopCount = 5;
    [SerializeField] private float mutationRate;
    [SerializeField] private float runTick;

    private void Start()
    {
        InvokeRepeating("Run", 0.0f, runTick);

    }
    

    private void Run()
    {
        for (int j = 0; j < loopCount; j++)
        {
            for (int i = 0; i < population.Length; i++)
            {
                population[i].CalculatePos();
                population[i].CalculateMovement();
            }
        }

        Fitness();
        SelectBestGenes();
        CrossOver();
        Mutate();
    }

    private void Fitness()
    {
        for (int i = 0; i < population.Length; i++)
        {
            population[i].CalculateFitness();
        }

        Array.Sort(population, (a, b) => b.GetScore().CompareTo(a.GetScore()));
    }

    private void SelectBestGenes()
    {
        int count = Mathf.Clamp(bestGenesCount, 1, population.Length);
        bestGenes = new Gene[count];
        for (int i = 0; i < count; i++)
        {
            bestGenes[i] = population[i];
        }
    }

    private void CrossOver()
    {
        if (bestGenes.Length == 0) return;

        for (int i = bestGenes.Length; i < bestGenes.Length; i++)
        {
            Gene parentA = bestGenes[i % bestGenes.Length].gameObject.GetComponent<Gene>();
            Gene parentB = bestGenes[(i + 1) % bestGenes.Length].gameObject.GetComponent<Gene>();
            bestGenes[i].ApplyCrossOver(parentA, parentB);
        }
    }

    private void Mutate()
    {
       for (int i = 0; i < bestGenes.Length; i++)
        {

            if (UnityEngine.Random.Range(0, 1) < mutationRate)
            {
                float strength = bestGenes[i].GetMutataionStrength();
                float index = Mathf.Abs(1 - strength);
                bestGenes[i].ApplyMutation(bestGenes[(int)strength]);
            }
        }
    }




}