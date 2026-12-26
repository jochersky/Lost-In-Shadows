using UnityEngine;

public class TransitionArea3 : MonoBehaviour 
{
    [SerializeField] private Portal leftPortal;
    [SerializeField] private Portal rightPortal;
    [SerializeField] private Portal runPortal;
    [SerializeField] private Portal parkourPortal;

    private void Start() 
    {
        if ((int) Random.Range(0, 2) == 0) 
        {
            leftPortal.pair = runPortal;
            rightPortal.pair = parkourPortal;
        }
        else 
        {
            leftPortal.pair = parkourPortal;
            rightPortal.pair = runPortal;
        }
    }
}