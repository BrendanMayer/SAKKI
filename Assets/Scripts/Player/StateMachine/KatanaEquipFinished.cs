using UnityEngine;

public class KatanaEquipFinished : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponentInParent<Player>();
    }


    public void AnimationFinished()
    {
        player.AnimationTrigger();

    }

    public void ParryFinished()
    {
        player.FinishParry();
    }

}
