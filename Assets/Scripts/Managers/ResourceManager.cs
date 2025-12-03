using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    private List<Material> torusMaterials = new List<Material>();
    
    public Material GetTorusMaterial(Drum.Type type)
    {
        if(torusMaterials.Count == 0 )
        {
            LoadTorusMaterial();
        }

        return torusMaterials[(int) type];
    }

    private void Start()
    {
        initialize();
    }

    private void initialize()
    {
        LoadTorusMaterial();
    }

    private void LoadTorusMaterial()
    {
        // Enum의 모든 값을 가져오기
        Drum.Type[] allDrumTypes = (Drum.Type[])Enum.GetValues(typeof(Drum.Type));

        for (int i = 0; i < allDrumTypes.Count() - 1; i++)
        {
            Material temp = Resources.Load<Material>("_Materials/DrumSpecific/" + allDrumTypes[i].ToString());
            torusMaterials.Add(temp);
        }
    }
}
