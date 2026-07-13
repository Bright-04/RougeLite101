using UnityEngine;

/// <summary>A blessing: stat changes that last for the current run.</summary>
[CreateAssetMenu(fileName = "NewBuff", menuName = "Buff/BuffSO")]
public class BuffSO : ScriptableObject
{
    public string buffName;
    public ModifierData[] modifiersData;
}
