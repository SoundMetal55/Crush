using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Seed : MonoBehaviour
{

    //good enough.
    public int startingSeed; //8 bit (4 bit + 4 bit)
    public int seed;

    public int p1;
    public int p2;

    public List<int> gen;

    public void Awake()
    {
        // allow seed customization
        seed = startingSeed;
    }

    void Update()
    {
        //GenerateNextSeed();
        if (Input.GetKeyDown("s"))
        {
            GenerateNextSeed();
        }
    }

    public void GenerateNextSeed()
    {
        p1 += (int)(((startingSeed) / (startingSeed % 10000 + 1)) + p2);
        p2 += (int)(p1 % (p2 + (startingSeed % 10000 + 1) + 1) * p1 + 1);

        p1 = p1 % 10000;
        p2 = p2 % 10000;

        seed = (((int)(startingSeed/10000) + p1) * 10000) + ((startingSeed + p2) % 10000);
        

        if (gen.Contains(seed) || gen.Contains(p1) || gen.Contains(p2))
        {
            Debug.Log("INCORRECT SEED FORMULA" + gen.Count.ToString());
            gen.Clear();
            p1 = (int)(( p1 + seed / p2) % 10000);
        }

        gen.Add(seed);
        gen.Add(p1);
        gen.Add(p2);
    }
}
