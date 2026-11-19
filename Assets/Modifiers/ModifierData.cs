using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ModifierData", menuName = "Scriptable Objects/ModifierData", order = 1)]
public class ModifierData : ScriptableObject
{
    public string modName;
    public string descriptionString;
    public ModifierType type;
    public int index;
    //Diccionarios para almacenar parámetros específicos de los modificadores
    [SerializeField] public Dictionary<string, float> numParameters = new Dictionary<string, float>();
}
