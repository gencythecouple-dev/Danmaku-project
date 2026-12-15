using System.Collections;
using UnityEngine;

public abstract class BossPhasePattern : MonoBehaviour
{
    public abstract IEnumerator Run(BossBehaviour boss);

    public virtual void Cancel()
    {
    }
}