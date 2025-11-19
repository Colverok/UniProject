using UnityEngine;
using UniRx;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class PlayerCombat : MonoBehaviour
{

    [SerializeField] private PlayerInput input;
    [SerializeField] private int fireDelay = 150;
    [SerializeField] private int reloadDuration = 150;
    [SerializeField] private int dashCooldown = 150;
    [SerializeField] private int maxAmmo = 15;

    [SerializeField] private Transform muzzle;
    [SerializeField] private Bullet bulletPrefab;

    private CompositeDisposable _cd = new CompositeDisposable();
    private CancellationToken destroyToken;

    #region Properties
    public IntReactiveProperty Ammo { get; private set; } = new IntReactiveProperty(15);
    public IntReactiveProperty Health { get; private set; } = new IntReactiveProperty(100);
    public BoolReactiveProperty IsReloading { get; private set; } = new BoolReactiveProperty(false);
    public FloatReactiveProperty ReloadingProgress { get; private set; } = new FloatReactiveProperty(0);
    public BoolReactiveProperty IsDashOnCooldown { get; private set; } = new BoolReactiveProperty(false);
    public FloatReactiveProperty DashCooldownProgress { get; private set; } = new FloatReactiveProperty(1);
    #endregion

    private void Awake()
    {
        destroyToken = this.GetCancellationTokenOnDestroy();
    }

    private void OnEnable()
    {
        input.FireStream
            .ThrottleFirst(System.TimeSpan.FromMilliseconds(fireDelay))
            .Where(_ => Ammo.Value > 0 && !IsReloading.Value)
            .Subscribe(_ => Fire())
            .AddTo(_cd);

        input.ReloadStream
            .Where(_ => !IsReloading.Value && Ammo.Value < maxAmmo)
            .Subscribe(_ => Reload())
            .AddTo(_cd);

        input.DashStream
            .Where(_ => !IsDashOnCooldown.Value)
            .Subscribe(_ => Dash())
            .AddTo(_cd);
    }


    private void Fire()
    {
        Ammo.Value--;
        Debug.Log($"Fire! Ammo: {Ammo.Value}");

        Bullet bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        bullet.Launch(muzzle.forward);
    }
    private void Reload()
    {
        ReloadAsync().Forget();
    }

    private async UniTaskVoid ReloadAsync()
    {
        IsReloading.Value = true;
        try
        {            
            float t = 0f;
            ReloadingProgress.Value = 0;
            while (t < reloadDuration)
            {
                t += Mathf.RoundToInt(Time.deltaTime * 1000f);
                ReloadingProgress.Value = Mathf.Clamp01(t / reloadDuration);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: destroyToken);
            }
            ReloadingProgress.Value = 1f;
            Ammo.Value = maxAmmo;
        }
        catch (OperationCanceledException)
        {

        }
        finally
        {
            ReloadingProgress.Value = 0f;
            IsReloading.Value = false;
        }
    }
    private void Dash()
    {
        DashAsync().Forget();
    }

    private async UniTaskVoid DashAsync()
    {
        IsDashOnCooldown.Value = true;
        
        try
        {
            float t = 0f;
            DashCooldownProgress.Value = 0;
            while (t < dashCooldown)
            {
                t += Mathf.RoundToInt(Time.deltaTime * 1000f);
                DashCooldownProgress.Value = Mathf.Clamp01(t / dashCooldown);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: destroyToken);
            }

            DashCooldownProgress.Value = 1f;
        }
        catch (OperationCanceledException)
        {
            DashCooldownProgress.Value = 0;
        }
        finally
        {
            IsDashOnCooldown.Value = false;
        }
    }
    private void OnDisable()
    {
        _cd.Clear();
    }
}
