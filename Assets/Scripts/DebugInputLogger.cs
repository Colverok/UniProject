using UniRx;
using UnityEngine;

public class DebugInputLogger : MonoBehaviour
{
    [SerializeField] private PlayerInput input;

    private CompositeDisposable _cd = new CompositeDisposable();

    private void OnEnable()
    {
        input.MoveStream
            .Subscribe(v => Debug.Log($"Move: {v}"))
            .AddTo(_cd);

        input.FireStream
            .ThrottleFirst(System.TimeSpan.FromMilliseconds(150)) // чтобы не спамило
            .Subscribe(_ => Debug.Log("Fire"))
            .AddTo(_cd);

        input.ReloadStream
            .Subscribe(_ => Debug.Log("Reload"))
            .AddTo(_cd);

        input.DashStream
            .Subscribe(_ => Debug.Log("Dash"))
            .AddTo(_cd);
    }

    private void OnDisable() => _cd.Clear();
}