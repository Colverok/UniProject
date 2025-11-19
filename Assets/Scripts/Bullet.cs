using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using UniRx;
using UniRx.Triggers;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private int damage;
    [SerializeField] private float lifeTime;
    
    private Rigidbody rb;

    private Vector3 _direction = Vector3.zero;

    private CancellationToken destroyToken;

    private CompositeDisposable _cd = new CompositeDisposable();


    private void Awake()
    {
        destroyToken = this.GetCancellationTokenOnDestroy();
        rb = GetComponent<Rigidbody>();
        
    }
    private void OnEnable()
    {
        this.OnTriggerEnterAsObservable()
            .Select(s => s.GetComponent<IDamageable>())
            .Where(gameObject => gameObject != null)
            .Subscribe(v => 
            { 
                v.TakeDamage(damage);
                Destroy(gameObject);
            })
            .AddTo(_cd);
    }

    public void Launch(Vector3 direction)
    {
        _direction = direction.normalized;
        rb.AddForce(speed * direction, ForceMode.Impulse);
        DestroyAsync().Forget();
    }

    private async UniTaskVoid DestroyAsync()
    {
        await UniTask.WaitForSeconds(lifeTime, cancellationToken: destroyToken);
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        _cd.Clear();
    }
}
