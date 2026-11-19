using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModifierManager
{
    private List<ModifierData> modifierSOList;

    private readonly Dictionary<Type, int> IndexDict = new()
    {
        {typeof(M_Strength), 0},
        {typeof(M_Dexterity), 1},
        {typeof(M_Plague), 2},
        {typeof(M_Fortune), 3},
        {typeof(M_Coinflip), 4},
        {typeof(M_Solitude), 5},

        {typeof(M_Hunter), 6},
        {typeof(M_Bastion), 7},
        {typeof(M_Polivalence), 8},
        {typeof(M_Recycling), 9},
        {typeof(M_Clone), 10},
        {typeof(M_Summon), 11},

        {typeof(M_Alchemy), 12},
        {typeof(M_Counter), 13},
        {typeof(M_Mirror), 14},
        {typeof(M_Switch), 15},
        {typeof(M_Relief), 16},
        {typeof(M_Encore), 17},
    };

    public ModifierManager()
    {
        modifierSOList = Resources.LoadAll<ModifierData>("Modifiers/").ToList();
    }

    public T CreateModifier<T>() where T : ModifierBase
    {
        bool modExists = IndexDict.TryGetValue(typeof(T), out int index);
        if (!modExists) { return null; }

        ModifierData data = modifierSOList.FirstOrDefault(x => x.index == index);
        if (data == null) { return null; }

        object[] constructorParameters = { data };
        return (T)Activator.CreateInstance(typeof(T), constructorParameters);
    }
}
