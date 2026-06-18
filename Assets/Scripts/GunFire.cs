using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class GunFire : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource gunAudioSource; // Ye hamara speaker hai
    public AudioClip fireSoundClip;
    public float moveSpeed = 10f;
    public float range = 100f;

    [Header("Ammo Settings")]
    public int maxAmmo = 30;
    private int currentAmmo;
    public float reloadTime = 1.5f;
    private bool isReloading = false;

    [Header("UI References")]
    public TextMeshProUGUI ammoDisplay;

    [Header("Flash Settings")]
    public GameObject muzzleLight; // Inspector mein Point Light yahan drag karein
    public float flashDuration = 0.05f;

    [Header("Recoil Settings")]
    public Transform cameraTransform; // Camera ko yahan drag karein
    public float recoilAmount = 0.1f;  // Kitna jhatka lage
    public float recoverSpeed = 5f;   // Kitni jaldi wapas apni jagah aaye
    private Vector3 originalCamPos;

    [Header("Effects")]
    public GameObject bulletHolePrefab;
    public GameObject bloodEffectPrefab;
    public AudioSource source;
    public AudioClip fireSound;

    void Start()
    {
        // Camera ki asli jagah save kar lein
        if (cameraTransform != null)
        originalCamPos = cameraTransform.localPosition;
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    void Update()
    {
        // 1. Movement Logic (Same as before)
        HandleMovement();

        // 2. Firing Logic
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }

        // 3. RECOIL RECOVERY: Camera ko wapas asli jagah par "Lerp" (smooth move) karein
        if (cameraTransform != null)
        {
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, originalCamPos, recoverSpeed * Time.deltaTime);
        }

        if (isReloading) return;

        // Agar goliyan khatam ho jayein ya R dabayein
        if (currentAmmo <= 0 || (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)) {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButtonDown("Fire1")) {
            Shoot();
        }
    }

    void HandleMovement()
    {
        Vector2 inputVector = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) inputVector.y = 1;
        if (Keyboard.current.sKey.isPressed) inputVector.y = -1;
        if (Keyboard.current.aKey.isPressed) inputVector.x = -1;
        if (Keyboard.current.dKey.isPressed) inputVector.x = 1;

        Vector3 move = transform.right * inputVector.x + transform.forward * inputVector.y;
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    void Shoot()
    {
        if (source != null && fireSound != null) source.PlayOneShot(fireSound);

        // --- RECOIL EFFECT ---
        if (cameraTransform != null)
        {
            // Camera ko thoda piche (-Z) aur thoda upar (+Y) jhatka dein
            cameraTransform.localPosition -= new Vector3(0, -recoilAmount * 0.5f, recoilAmount);
        }

        if (muzzleLight != null)
        {
            StartCoroutine(FlashEffect());
        }

        if (gunAudioSource != null && fireSoundClip != null)
        {
            gunAudioSource.PlayOneShot(fireSoundClip);
        }

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, range))
        { 
         // Enemy Health check
          EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
          if (target != null)
          {
            target.TakeDamage(5f);
            Instantiate(bloodEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
           }
          else
           {
            // 3. AGAR ENEMY NAHI HAI (yani deewar ya cube hai), TOH HOLE BANAYEIN
            // Ye line sirf tab chalegi jab target par EnemyHealth script nahi hoga
            GameObject hole = Instantiate(bulletHolePrefab, hit.point, Quaternion.Euler(0f, -80f, 0f));
            hole.transform.position += hit.normal * 0.02f;
           }

            // GameObject hole = Instantiate(bulletHolePrefab, hit.point, Quaternion.Euler(0f, -80f, 0f));
            // hole.transform.position += hit.normal * 0.02f;
            
        }
        Debug.DrawRay(transform.position, transform.forward * range, Color.red, 0.5f);
        IEnumerator FlashEffect()
    {
        muzzleLight.SetActive(true);
        yield return new WaitForSeconds(flashDuration);
        muzzleLight.SetActive(false);
    }
        currentAmmo--;
        UpdateAmmoUI();
    }
    IEnumerator Reload()
{
    isReloading = true;
    Debug.Log("Reloading started...");

    // Gun ki asli position save karein
    Vector3 originalPos = transform.localPosition;
    // Reload ke waqt gun kitni niche jaye
    Vector3 reloadPos = originalPos + new Vector3(0, -0.4f, 0.2f); 

    // 1. Gun ko niche le kar jana
    float elapsed = 0;
    float duration = 0.4f; // Niche jane ka time
    while (elapsed < duration)
    {
        transform.localPosition = Vector3.Lerp(originalPos, reloadPos, elapsed / duration);
        elapsed += Time.deltaTime;
        yield return null;
    }

    // 2. Beech ka intezaar (Magazine badalne ki awaz yahan dal sakte hain)
    yield return new WaitForSeconds(reloadTime - 0.8f);

    // 3. Gun ko wapas upar lana
    elapsed = 0;
    while (elapsed < duration)
    {
        transform.localPosition = Vector3.Lerp(reloadPos, originalPos, elapsed / duration);
        elapsed += Time.deltaTime;
        yield return null;
    }

    currentAmmo = maxAmmo;
    isReloading = false;
    UpdateAmmoUI();
}
    void UpdateAmmoUI() {
        ammoDisplay.text = currentAmmo + " / " + maxAmmo;
    }

}