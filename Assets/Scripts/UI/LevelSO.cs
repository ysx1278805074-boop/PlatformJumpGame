using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class LevelSO : ScriptableObject
{

    public bool[] isLock = { true };
    public int selectedLevelID = 1;

}
