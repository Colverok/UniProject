using UnityEngine;
using UniRx;
using UniRx.Triggers;
using System;

public class PlayerInput : MonoBehaviour
{
    private Subject<Vector2> moveStream = new Subject<Vector2>();
    private Subject<Unit> fireStream = new Subject<Unit>();
    private Subject<Unit> reloadStream = new Subject<Unit>();
    private Subject<Unit> dashStream = new Subject<Unit>();

    #region Properties
    public IObservable<Vector2> MoveStream => moveStream;
    public IObservable<Unit> FireStream => fireStream;
    public IObservable<Unit> ReloadStream => reloadStream;
    public IObservable<Unit> DashStream => dashStream;
    #endregion

    // Update is called once per frame
    void Update()
    {
        var move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        moveStream.OnNext(move); // передаем потоку moveStream значения ввода

        // Стрельба лкм
        if (Input.GetMouseButton(0)) 
            fireStream.OnNext(Unit.Default);

        // Перезарядка оружия
        if (Input.GetKeyDown(KeyCode.R))
            reloadStream.OnNext(Unit.Default);

        // Дэш
        if (Input.GetKeyDown(KeyCode.LeftShift))
            dashStream.OnNext(Unit.Default);
    }
}
