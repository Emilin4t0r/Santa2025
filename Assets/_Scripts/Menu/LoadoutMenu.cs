using DG.Tweening;
using UnityEngine;

/// <summary>
/// The hangar: edits a Loadout and shows it on the aircraft on the turntable.
/// Every hardpoint has its own WeaponSelect dropdown.
/// </summary>
public class LoadoutMenu : MonoBehaviour
{
    const float CameraMoveTime = 0.5f;

    [SerializeField] WeaponsRig rig;
    [SerializeField] WeaponInfo weaponInfo;
    [SerializeField] Transform turntable;

    Transform cam;
    Vector3 camPosition, camRotation;

    public WeaponCatalog Catalog => rig.Catalog;
    public Loadout Loadout { get; private set; }
    public bool HasOffensiveWeapon => Loadout.HasOffensiveWeapon(Catalog);

    void Awake()
    {
        cam = Camera.main.transform;
        camPosition = cam.position;
        camRotation = cam.eulerAngles;

        // Keeps the choices when coming back from a match
        Loadout = GameSession.Loadout != null ? GameSession.Loadout.Clone() : new Loadout();
        rig.Equip(Loadout);
    }

    /// <summary>Shows a weapon without choosing it.</summary>
    public void Preview(Hardpoint hardpoint, WeaponDefinition weapon)
    {
        rig.Mount(hardpoint, weapon);
        weaponInfo.Show(weapon);
    }

    /// <summary>Back to what is chosen for the hardpoint.</summary>
    public void EndPreview(Hardpoint hardpoint) =>
        Preview(hardpoint, Catalog.Find(Loadout.Get(hardpoint.Id)));

    public void Choose(Hardpoint hardpoint, WeaponDefinition weapon)
    {
        Loadout.Set(hardpoint.Id, weapon != null ? weapon.id : null);
        // Online the host can start at any moment
        if (OnlineSession.IsActive) GameSession.Loadout = Loadout.Clone();
    }

    public void LookAtHardpoint(Vector3 position, Vector3 rotation)
    {
        MoveCamera(position, rotation);
        turntable.DORotate(Vector3.zero, CameraMoveTime).SetLink(turntable.gameObject);
    }

    public void LookAtAircraft() => MoveCamera(camPosition, camRotation);

    void MoveCamera(Vector3 position, Vector3 rotation)
    {
        if (cam == null) return;
        cam.DOKill();
        cam.DOMove(position, CameraMoveTime).SetLink(cam.gameObject);
        cam.DORotate(rotation, CameraMoveTime).SetLink(cam.gameObject);
    }
}
