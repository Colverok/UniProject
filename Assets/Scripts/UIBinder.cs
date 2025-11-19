using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class UIBinder : MonoBehaviour
{
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image reloadProgress;
    [SerializeField] private Image dashProgress;

    private CompositeDisposable _cd = new CompositeDisposable();


    private void OnEnable()
    {
        playerCombat.Ammo.Subscribe(v => ammoText.text = $"Ammo: {v}").AddTo(_cd);
        playerCombat.ReloadingProgress.Subscribe(v => reloadProgress.fillAmount = v).AddTo(_cd);
        playerCombat.DashCooldownProgress.Subscribe(v => dashProgress.fillAmount = v).AddTo(_cd);
        playerCombat.IsDashOnCooldown.Subscribe(v => dashProgress.color = v ? Color.gray : Color.white).AddTo(_cd);
        playerCombat.Health.Subscribe(v => healthText.text = $"Health: {v}").AddTo(_cd);
    }
    private void OnDisable()
    {
        _cd.Clear();
    }
}
