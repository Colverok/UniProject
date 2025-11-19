using UnityEngine;
using UniRx;                    
using UniRx.Triggers;            

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    #region Properties
    public BoolReactiveProperty IsPaused { get; private set; } = new BoolReactiveProperty(false);
    public IntReactiveProperty Score { get; private set; } = new IntReactiveProperty(0);
    #endregion
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

}
