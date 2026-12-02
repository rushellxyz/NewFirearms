// I swear, i usually code better that this

/*
 RushellXYZ [EXPI],  — 17:12
 Типа фнкция если коллайдер кнопки и коллайдер руки пересекаются и машка нажата

 NEVERLITD — 17:14
 да, типо того

 мышка/курсор, это всего лишь направляющая для руки с коллайдером, которая при нажатии ЛКМ, активирует коллайдер у руки, что бы "рука"/коллайдер умела брать/хватать что либо, а при отжатии ЛКМ, отпусать/бросать, что либо
 NEVERLITD — 17:15
 тупым не техническим языком (моим): мышка которая на руке XD
 следит
 картинка руки с коллайдером ------> мышка/курсор

 ЛКМ               принимает запрос             если                    стыкуется                        да                      подбирает/хватает
 мышка/курсор ------> картинка руки с коллайдером -----> колайдер/хит-бокс предмета  -----> картинка руки с коллайдером
*/

// Sprite was changed for one not readable or with Crunch Compression. Resetting the AlphaHitThreshold to 0.
// Че бля это значит :doom:

using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

namespace GunMinigame
{
    public class MinigameInfo
    {
        public Sprite mainExperimentSprite;
        public Sprite mainMilkyTriggerOnSprite;
        public Sprite mainMilkyTriggerOffSprite;
        public Sprite mainDuneSprite;

        public Sprite GetMainSprite(PlayerSpecies species, bool cursorInWindow)
        {
            switch (species)
            {
                case PlayerSpecies.Milky:
                    return cursorInWindow ? mainMilkyTriggerOffSprite : mainMilkyTriggerOnSprite;
                case PlayerSpecies.Dune:
                    return mainDuneSprite;
                default:
                    return mainExperimentSprite;
            }
        }
        public Sprite sliderFrontSprite;
        public Sprite grabTriggerSprite;
        public Sprite grabHandSprite;
        public GrabType grabType;
        public bool grabOnSlider;
        public float? grabHandXPosition;
        public float? grabHandYPosition;
        public bool pumpOutsideWindow;
        public bool HasSupportGrip => grabHandSprite != null &&
            (grabOnSlider ? sliderFrontSprite != null : grabTriggerSprite != null);
        public Sprite sliderBackSprite;
        public bool independentFrontSlider;
        public Sprite backLayerSprite;
        public Sprite magazineBackLayerSprite;
        public bool backLayerFollowsSlider;
        public Sprite barrelSprite;
        public float barrelXPosition;
        public float barrelYPosition;
        public Sprite rackedOnlySprite;
        public Sprite unrackedOnlySprite;
        public bool rackedOnlyWhenMagazineEmpty;
        public float sliderMinimumPosition;
        public float sliderMaximumPosition;
        public float unrackedIdlePosition;
        public float unrackedToRacked;
        public float rackedToUnracked;
        public float rackedIdlePosition;
        public bool rackByRotation;
        public bool mosynStyleRack;
        public bool frontSliderInvisble;
        public float rackRotationCenterXPosition;
        public float rackRotationCenterYPosition;
        public string[] ammos;
        public Sprite[] ammosInHand;
        public Sprite[] ammosInPtr;
        internal bool HasBandolier => ammos != null && ammos.Length > 0 &&
            ammosInHand != null && ammosInHand.Length >= ammos.Length &&
            ammosInPtr != null && ammosInPtr.Length >= ammos.Length &&
            Array.Exists(ammosInHand, sprite => sprite != null) && Array.Exists(ammosInPtr, sprite => sprite != null);
        public Sprite receiverTrigger;
        public Sprite[] ammosIcons;
        public bool canUseFannyPack;
        public Sprite magReleaseTrigger;
        public Sprite rackTrigger;
        public bool onlyUnrackedToRacked;
        public Dictionary<string, Sprite> magazineSprites;
        public Dictionary<string, Sprite[]> ammosInMagazine;
        public string[] magazines;
        public float magazineXPosition;
        public float magazineYPosition;
        public float magazineRotation;
        public float magazineXSpeed;
        public float magazineYSpeed;
        public float magazineAnimationTime;
        public float magazinesOffset;
        public float magazinesStartXPosition = 85f / 2560f;
        public float magazinesStartYPosition = -60f / 1440f;
        public float? fannyPackMagazinesStartXPosition;
        public float? fannyPackMagazinesStartYPosition;
        public float? traumarigMagazinesStartXPosition;
        public float? traumarigMagazinesStartYPosition;
        public bool traumarigDoublePairSpacing;
        public int maximumMagazines;
        public Sprite magazineDragTrigger;
        public float casingXPosition;
        public float casingYPosition;
        // Height in local UI units; zero hides the chamber preview and keeps legacy sizes for other visuals.
        public float roundHeight;
        public Sprite[] casingsSprite;
        public bool casingsDrop;
        public bool doubleCasingLift;
        public bool fitMainSprite;
        public bool fitLaserImage;
        public bool resizeMagazine;
        public Sprite laserToggleTrigger;
        public Sprite flashlightToggleTrigger;
        public Sprite laserImage;
        public Sprite fireToggleTrigger;
        public Sprite[] fireModeSprites;
        public bool sliderFireToggle;
        public bool sliderRightClickFireToggle;
        public Sprite[] coverAnimation;
        public float coverSpeed;
        public float coverXPosition;
        public float coverYPosition;
        public bool chargingHandle;
        public bool closeOnMagazineInsert;
        public bool ejectMagazineOnFullRack;
        public bool p90reload;
        public float inertiaHandXPosition = -0.3f;
        public float inertiaHandYPosition = -0.05f;
        public float inertiaBarrelXPosition = 0.2f;
        public float inertiaBarrelYPosition = 0.1f;
        public bool blockSlideWithEmptyMagazine;
        // Interlock: fire selector requires a closed action; safety prevents opening it.
        public bool locksSliderOnSafety;
        public bool lockOpen; // block rotation open

        // should never be declared in json
        public ushort dCurrentAmmo;
        public bool initialized;
    }

    public partial class MinigameManager : MonoBehaviour
    {
        private bool automatedRackAction;
        private bool automatedMagazineRemoval;
        private bool magazineReleasedAtRear;
        private Item stagedMagazineItem;
        private Image stagedMagazineImage;
        private Transform stagedMagazinePivot;
        private float stagedMagazineAngle;

        private void ClearStagedMagazine()
        {
            if (null == stagedMagazineItem && null == stagedMagazineImage)
                return;
            stagedMagazineItem = null;
            if (null != stagedMagazineImage)
                UnityEngine.Object.Destroy(stagedMagazinePivot.gameObject);
            stagedMagazineImage = null;
            stagedMagazinePivot = null;
            shouldUpdateMagazineCount = true;
        }

        public void DropMagazine(Item item, Image draggedImage)
        {
            if (!info.p90reload)
            {
                gun.DragOnto(item);
                return;
            }
            if (null != stagedMagazineItem || !string.IsNullOrEmpty(gun.CurrentMag()))
            {
                PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Deny);
                return;
            }
            stagedMagazineItem = item;
            stagedMagazineImage = new GameObject("StagedMagazine").AddComponent<Image>();
            stagedMagazineImage.transform.SetParent(gunBase.transform, false);
            stagedMagazineImage.sprite = draggedImage.sprite;
            if (info.resizeMagazine)
            {
                stagedMagazineImage.rectTransform.sizeDelta = new Vector2(draggedImage.sprite.rect.width, draggedImage.sprite.rect.height);
                stagedMagazineImage.transform.localScale = new Vector3((1.25f / 2560f) * Screen.width, (1.25f / 1440f) * Screen.height);
            }
            else
                stagedMagazineImage.transform.localScale = new Vector3((1f / 2560f) * Screen.width, (1f / 1440f) * Screen.height);
            stagedMagazineImage.transform.localRotation = Quaternion.Euler(0f, 0f, info.magazineRotation);
            Vector3 halfSize = Vector3.Scale(stagedMagazineImage.rectTransform.rect.size, stagedMagazineImage.transform.localScale) * 0.5f;
            Quaternion rotation = stagedMagazineImage.transform.localRotation;
            Vector3 horizontal = rotation * new Vector3(halfSize.x, 0f);
            Vector3 vertical = rotation * new Vector3(0f, halfSize.y);
            Vector3 rightHalf = Mathf.Abs(horizontal.x) >= Mathf.Abs(vertical.x) ? horizontal : vertical;
            if (rightHalf.x < 0f)
                rightHalf = -rightHalf;
            stagedMagazinePivot = new GameObject("StagedMagazinePivot").transform;
            stagedMagazinePivot.SetParent(gunBase.transform, false);
            stagedMagazinePivot.localPosition = new Vector3(info.magazineXPosition, info.magazineYPosition) - rightHalf;
            PlaceMagazineLayer(stagedMagazinePivot);
            stagedMagazineImage.transform.SetParent(stagedMagazinePivot, false);
            stagedMagazineImage.transform.localPosition = rightHalf;
            stagedMagazineAngle = 12.5f;
            stagedMagazinePivot.localRotation = Quaternion.Euler(0f, 0f, stagedMagazineAngle);
            stagedMagazineImage.gameObject.AddComponent<SlidingMagazine>();
            shouldUpdateMagazineCount = true;
        }

        public void SlideStagedMagazine(float delta)
        {
            if (null == stagedMagazineItem || null == stagedMagazineImage)
            {
                ClearStagedMagazine();
                return;
            }
            stagedMagazineAngle = Mathf.Clamp(stagedMagazineAngle + delta * 25f / (Screen.height * 0.06f), 0f, 25f);
            stagedMagazinePivot.localRotation = Quaternion.Euler(0f, 0f, stagedMagazineAngle);
            if (stagedMagazineAngle > 0f)
                return;
            if (!gun.DragOnto(stagedMagazineItem))
                PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Deny);
            ClearStagedMagazine();
        }

        public bool active;

        public bool holdsSlide;
        public Vector2 onBeginHoldSlide;

        public Image handImage;
        public bool handIsHovered;
        public bool handFaded;
        public Image uiImage;

        public Image sliderFrontImage;
        private Image chamberedRoundImage;
        public Image sliderBackImage;
        private Image backLayerImage;
        private Image magazineBackLayerImage;

        public Vector2 sliderHoldOffset;
        public GameObject canvas;
        public GameObject uiBase;
        private RectTransform windowClip;
        public GameObject gunBase;
        public GameObject maskBase;
        public Image mainImage;
        public RectTransform mainImageRect;

        public static Sprite backgroundSprite;

        public RectTransform handTransform;

        public static Body body => PlayerCamera.main.body;
        public Vector2 handVelocity;
        public Vector2 handPos;

        public static MinigameManager instance;

        public MinigameInfo info;
        public IMinigameGun gun;

        public bool shouldResetHandSprite;

        private float sliderLastXPos;
        private bool automatedHandAction;
        public bool IsManipulatingGun => holdsSlide || automatedHandAction;

        public Image rackedSpecific;

        public Image receiverTrigger;

        public static Sprite bandolierBackground;
        public static Sprite bandolierForeground;
        public static Sprite ptrBlank;
        public Image bandolierBase;
        public Image bandolierFront;
        public Transform ptrBase;
        public Image[] ptrs;

        public Container bandolier;
        public Item holding;
        public GameObject holdingInMinigame;
        public bool ignoreNextMouseKey;

        public static Sprite hideSprite;
        public static Sprite showSprite;
        public Image hideShowButton;
        public bool hiding;
        public bool hiden;
        public float windowAlpha;

        public bool shouldntRefreshBandolierCount;

        public static Sprite ammoSelectorSprite;
        public Image ammoSelector;
        public Image ammoIcon;

        public bool lastWindowAlphaWasLimit;

        public static Sprite ammoSelectWindowSprite;
        public static Sprite ammoSelectCursorSprite;
        public Image ammoSelectWindow;

        public List<Image> ammoSelectAmmo;
        public Image ammoSelectCursor;
        private bool pointerOverAmmoSelectionArea;


        public static Sprite fannyPackSprite;
        public static Sprite traumarigForegroundSprite;
        public static Sprite traumarigBackgroundSprite;
        public GameObject fannyPack;
        public Image fannyPackImage;
        public Image traumarigBackground;

        public static Sprite fannyPackZipSprite;
        public Image fannyPackZip;
        public float fannyPackZipInertia;

        public Image magReleaseTrigger;
        public Image rackTrigger;

        public bool handIsInBandolier;

        public float magSyncIgnoreTime;
        public Image insertedMagazine;
        public string insertedMagazineType;

        public bool shouldUpdateMagazineCount;
        public Item pendingJump;

        private List<Image> placedMagazines;
        private readonly List<Item> visiblePouchMagazines = new List<Item>();

        public Image magazineDragTrigger;
        public static Vector3 size;

        public bool bandolierIsSpinning;

        public static Func<Item, string> bulletToShow;

        public static Vector3 fitSize;


        public ILaser laser;
        public Image laserToggleTrigger;
        public Image flashlightToggleTrigger;
        public Image laserImage;
        public Image fireToggleTrigger;
        public Image fireModeImage;

        public Image coverImage;
        public float coverTimer;
        public int coverIndex;
        public int coverChange;

        public static MinigameManager GetOrAddInstance()
        {
            if (null == instance)
                instance = PlayerCamera.main.gameObject.AddComponent<MinigameManager>();
            return instance;
        }

        public void AddRecoil(float knockback, float muzzleRise)
        {
            if (!active)
                return;

            if (null == uiBase)
            {
                UnityEngine.Debug.LogError("[NewFirearms] Attempt to draw recoil before minigame initialization!");
                return;
            }

            muzzleRise = Mathf.Abs(muzzleRise);
            BeginOutsidePumpAfterShot();
            inertia.ImpulseAtMuzzle(new Vector2(-knockback * 0.12f, muzzleRise * 0.055f));
            AddFannyPackZipImpulse(muzzleRise * 10f);
        }

        public void Hide()
        {
            EndSupportGrip();
            EndMagazineDrag();
            if (active) ResetInertia();
            mosynInitialized = false;
            ClearStagedMagazine();
            PlayerCamera.main.gunMenu.SetActive(value: false);
            PlayerCamera.main.gunCrosshair.gameObject.SetActive(value: false);
            active = false;
            if (null != uiBase)
                uiBase.SetActive(false);
        }

        public void Show(MinigameInfo newInfo, IMinigameGun newGun, ILaser newLaser=null)
        {
            bool resetInertia = !active || !ReferenceEquals(gun, newGun) || !ReferenceEquals(info, newInfo);
            if (!ReferenceEquals(gun, newGun) || !ReferenceEquals(info, newInfo))
            {
                EndSupportGrip();
                EndMagazineDrag();
                if (info != null && info.mosynStyleRack && !newInfo.mosynStyleRack && sliderFrontImage != null)
                {
                    Vector3 position = sliderFrontImage.transform.localPosition;
                    position.y = 0f;
                    sliderFrontImage.transform.localPosition = position;
                    sliderBackImage.transform.localPosition = position;
                }
                mosynInitialized = false;
                ClearStagedMagazine();
                // Weapons can share a magazine type but use different artwork and placement.
                magSyncIgnoreTime = 0f;
                insertedMagazineType = null;
                if (insertedMagazine != null)
                    UnityEngine.Object.Destroy(insertedMagazine.gameObject);
                insertedMagazine = null;
                shouldUpdateMagazineCount = true;
                shouldntRefreshBandolierCount = false;
            }
            if (null == uiBase)
                PrepareGunUi();
            UpdateWindowHandedness();
            PlayerCamera.main.gunMenu.SetActive(false);

            info = newInfo;
            if (!info.HasBandolier) HideBandolier();
            if (!info.initialized)
            {
                if (!info.rackByRotation || info.mosynStyleRack)
                {
                    info.sliderMaximumPosition *= Screen.width;
                    info.sliderMinimumPosition *= Screen.width;
                    info.unrackedIdlePosition *= Screen.width;
                    info.rackedIdlePosition *= Screen.width;
                    info.unrackedToRacked *= Screen.width;
                    info.rackedToUnracked *= Screen.width;
                }
           else {
                    info.rackRotationCenterXPosition *= Screen.width;
                    info.rackRotationCenterYPosition *= Screen.height;
                }
                info.magazineXPosition *= Screen.width;
                info.magazineYPosition *= Screen.height;
                info.magazineXSpeed *= Screen.width;
                info.magazineYSpeed *= Screen.height;
                info.casingXPosition *= Screen.width;
                info.casingYPosition *= Screen.height;
                info.initialized = true;
                info.coverXPosition *= Screen.width;
                info.coverYPosition *= Screen.height;
                info.barrelXPosition *= Screen.width;
                info.barrelYPosition *= Screen.height;
            }
            if (info.fitMainSprite)
                mainImageRect.sizeDelta = fitSize;
       else     mainImageRect.sizeDelta = size;
            laserImage.GetComponent<RectTransform>().sizeDelta = info.fitLaserImage ? fitSize : size;
            UpdateMainSprite();
            if (!info.sliderRightClickFireToggle || null == info.fireModeSprites)
                sliderFrontImage.sprite = info.sliderFrontSprite;
            sliderFrontImage.enabled = sliderFrontImage.sprite != null;
            chamberedRoundImage.enabled = false;
            sliderFrontImage.color = new Color(1f, 1f, 1f, info.frontSliderInvisble ? 0f : windowAlpha);
            sliderBackImage.sprite = info.sliderBackSprite;
            sliderBackImage.enabled = info.sliderBackSprite != null;
            backLayerImage.sprite = info.backLayerSprite;
            backLayerImage.enabled = info.backLayerSprite != null;
            magazineBackLayerImage.sprite = info.magazineBackLayerSprite;
            magazineBackLayerImage.enabled = info.magazineBackLayerSprite != null;
            if (insertedMagazine != null) PlaceMagazineLayer(insertedMagazine.transform);
            if (stagedMagazinePivot != null) PlaceMagazineLayer(stagedMagazinePivot);
            barrelImage.sprite = info.barrelSprite;
            barrelImage.enabled = info.barrelSprite != null && (!info.rackByRotation || info.mosynStyleRack);
            receiverTrigger.sprite = info.receiverTrigger;
            grabTriggerImage.sprite = info.grabTriggerSprite;
            grabTriggerImage.gameObject.SetActive(!info.grabOnSlider && info.HasSupportGrip);
            magReleaseTrigger.sprite = info.magReleaseTrigger;
            magReleaseTrigger.gameObject.SetActive(info.magReleaseTrigger != null);
            rackTrigger.sprite = info.rackTrigger;
            rackTrigger.gameObject.SetActive(info.rackTrigger != null);
            magazineDragTrigger.sprite = info.magazineDragTrigger;
            laserToggleTrigger.sprite = info.laserToggleTrigger;
            flashlightToggleTrigger.sprite = info.flashlightToggleTrigger;
            flashlightToggleTrigger.gameObject.SetActive(info.flashlightToggleTrigger != null &&
                newGun is IMinigameFlashlight flashlight && flashlight.HasFlashlight());
            laserImage.sprite = info.laserImage;
            fireToggleTrigger.sprite = info.fireToggleTrigger;
            fireToggleTrigger.gameObject.SetActive(null != info.fireToggleTrigger);
            if (null == info.coverAnimation)
                coverImage.enabled = false;
       else if (newGun != gun)
            {
                coverImage.enabled = true;
                coverImage.sprite = info.coverAnimation[0];
                coverIndex = 0;
                coverTimer = 0f;
                coverChange = 0;
                coverImage.transform.localPosition = new Vector3(info.coverXPosition, info.coverYPosition);
            }
            if (info.rackByRotation && !info.mosynStyleRack)
            {
                sliderFrontImage.transform.localPosition = new Vector3(info.rackRotationCenterXPosition, info.rackRotationCenterYPosition);
                sliderBackImage.transform.localPosition = sliderFrontImage.transform.localPosition;
            }
            else
                sliderBackImage.transform.localRotation = Quaternion.identity;
            sliderFrontImage.gameObject.GetComponent<RotatingSlider>().enabled = info.rackByRotation && !info.mosynStyleRack;
            /*            if (it.Stats.rec.recognizable)
             *             {                     * *
             *
        }*/
            ammoIcon.sprite = info.ammosIcons[info.dCurrentAmmo];
            EnsureAmmoIcons(info.ammos.Length);
            // Он сломал анимацию, хотя пофиг
            ammoSelectCursor.transform.localPosition = ammoSelectAmmo[info.dCurrentAmmo].transform.localPosition;
            for (int i = 0; i < ammoSelectAmmo.Count; i++)
            {
                if (i < info.ammosIcons.Length)
                {
                    ammoSelectAmmo[i].sprite = info.ammosIcons[i];
                    ammoSelectAmmo[i].enabled = true;
                }
                else    ammoSelectAmmo[i].enabled = false;
            }
            active = true;
            gun = newGun;
            if (resetInertia) ResetInertia();
            if (info.mosynStyleRack) EnsureMosynRack();
            else if (resetInertia)
            {
                if (info.rackByRotation)
                    sliderFrontImage.transform.localRotation = Quaternion.Euler(0f, 0f,
                        gun.IsRacked() ? info.rackedIdlePosition : info.unrackedIdlePosition);
                else
                {
                    sliderLastXPos = gun.IsRacked() ? info.rackedIdlePosition : info.unrackedIdlePosition;
                    sliderFrontImage.transform.localPosition = new Vector3(sliderLastXPos, 0f, 0f);
                    sliderBackImage.transform.localPosition = sliderFrontImage.transform.localPosition;
                    sliderFrontImage.transform.localRotation = Quaternion.identity;
                }
            }
            if (resetInertia) ResetIndependentSlider();
            laser = newLaser;
            UpdateSliderFireToggle(gun.IsRacked());
            UpdateBackLayerTransform();
            UpdateBarrelTransform();

            laserToggleTrigger.enabled = null != laser;
            laserToggleTrigger.GetComponent<Button>().interactable = null != laser;
            if (resetInertia) UpdateLiveRoundCounter();
            uiBase.SetActive(!IsCutsceneOrEnding());
        }

        void PrepareGunUi()
        {
            if (null == backgroundSprite)
                PrepareResources();
            if (null == canvas)
                canvas = PlayerCamera.main.gunMenu.GetComponentInParent<Canvas>(true).rootCanvas.gameObject;
            uiBase = new GameObject("GunMinigame");
            uiBase.AddComponent<MinigameMenuInputFilter>();
            uiBase.transform.SetParent(canvas.transform);
            uiBase.transform.localPosition = new Vector3(0f, -415f, 0f);

            hideShowButton = new GameObject("MinigameHideShowButton").AddComponent<Image>();
            hideShowButton.transform.SetParent(uiBase.transform);
            hideShowButton.transform.localPosition = new Vector3(0f, (187f/1440f)*Screen.height, 0f);
            hideShowButton.sprite = hideSprite;
            hideShowButton.GetComponent<RectTransform>().sizeDelta = new Vector3((150f/2560f)*Screen.width, (42.5f/1440f)*Screen.height);
            hideShowButton.gameObject.AddComponent<Button>().onClick.AddListener(()=>HideShow());
            hideShowButton.gameObject.AddComponent<ImageHoverror>();

            size = new Vector3((670f/2560f)*Screen.width, (335f/1440f)*Screen.height);
            fitSize = new Vector3(Screen.width, size.y);
            PrepareLiveRoundCounter();

            // RectMask2D requires a positive canvas-space rectangle, even when
            // the window contents are mirrored for the other leading hand.
            windowClip = new GameObject("MinigameWindowClip", typeof(RectTransform)).GetComponent<RectTransform>();
            windowClip.SetParent(uiBase.transform, false);
            windowClip.sizeDelta = size;
            windowClip.gameObject.AddComponent<RectMask2D>();

            maskBase = new GameObject("MaskBase");
            maskBase.transform.SetParent(windowClip, false);
            maskBase.transform.localPosition = Vector3.zero;
            maskBase.transform.localScale = Vector3.one;
            uiImage = maskBase.AddComponent<Image>();
            uiImage.sprite = backgroundSprite;
            uiImage.GetComponent<RectTransform>().sizeDelta = size;
            maskBase.AddComponent<ImageHoverror>();
            maskBase.AddComponent<MinigameVisualization>().Initialize(this);
            maskBase.AddComponent<MinigameCoordinates>().Initialize(this);
            maskBase.AddComponent<MinigameJamVisual>().Initialize(this);

            gunBase = new GameObject("GunBase");
            gunBase.transform.SetParent(maskBase.transform);
            gunBase.transform.localPosition = Vector3.zero;
            gunBase.transform.localScale = Vector3.one;

            backLayerImage = new GameObject("MinigameBackLayer").AddComponent<Image>();
            backLayerImage.raycastTarget = false;
            backLayerImage.transform.SetParent(gunBase.transform, false);
            backLayerImage.rectTransform.sizeDelta = size;

            sliderBackImage = new GameObject("MinigameSliderBack").AddComponent<Image>();
            sliderBackImage.raycastTarget = false;
            sliderBackImage.transform.SetParent(gunBase.transform);
            sliderBackImage.transform.localPosition = Vector3.zero;
            sliderBackImage.transform.localScale = Vector3.one;
            sliderBackImage.GetComponent<RectTransform>().sizeDelta = size;
            sliderBackImage.enabled = false;
            sliderBackImage.gameObject.AddComponent<AlphaRaycastFilter>();
            EventTrigger boltTrigger = sliderBackImage.gameObject.AddComponent<EventTrigger>();
            EventTrigger.Entry boltDownEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            boltDownEntry.callback.AddListener((data) =>
            {
                var pointer = (PointerEventData)data;
                if (pointer.button == PointerEventData.InputButton.Left && IsOpenBoltSliderLocked)
                    SliderClickDown(pointer.position, sliderBackImage.transform);
            });
            boltTrigger.triggers.Add(boltDownEntry);

            magazineBackLayerImage = new GameObject("MinigameMagazineBackLayer").AddComponent<Image>();
            magazineBackLayerImage.transform.SetParent(gunBase.transform, false);
            magazineBackLayerImage.rectTransform.sizeDelta = size;
            magazineBackLayerImage.raycastTarget = false;
            magazineBackLayerImage.enabled = false;

            chamberedRoundImage = new GameObject("MinigameChamberedRound").AddComponent<Image>();
            chamberedRoundImage.transform.SetParent(gunBase.transform, false);
            chamberedRoundImage.transform.localScale = new Vector3((9f / 2560f) * Screen.width, (9f / 1440f) * Screen.height);
            chamberedRoundImage.preserveAspect = true;
            chamberedRoundImage.raycastTarget = false;
            chamberedRoundImage.enabled = false;

            rackedSpecific = new GameObject("MinigameRackedSpecific").AddComponent<Image>();
            rackedSpecific.transform.SetParent(gunBase.transform);
            rackedSpecific.transform.localPosition = Vector3.zero;
            rackedSpecific.transform.localScale = Vector3.one;
            rackedSpecific.GetComponent<RectTransform>().sizeDelta = size;
            rackedSpecific.raycastTarget = false;
            rackedSpecific.enabled = false;

            mainImage = new GameObject("MinigameMainSprite").AddComponent<Image>();
            mainImage.raycastTarget = false;
            mainImage.transform.SetParent(gunBase.transform);
            mainImage.transform.localPosition = Vector3.zero;
            mainImage.transform.localScale = Vector3.one;
            mainImageRect = mainImage.GetComponent<RectTransform>();

            barrelImage = new GameObject("MinigameBarrel").AddComponent<Image>();
            barrelImage.transform.SetParent(gunBase.transform, false);
            barrelImage.rectTransform.sizeDelta = size;
            barrelImage.raycastTarget = false;
            barrelImage.enabled = false;

            laserImage = new GameObject("MinigameLaserImage").AddComponent<Image>();
            laserImage.raycastTarget = false;
            laserImage.transform.SetParent(gunBase.transform);
            laserImage.transform.localPosition = Vector3.zero;
            laserImage.transform.localScale = Vector3.one;
            laserImage.GetComponent<RectTransform>().sizeDelta = fitSize;
            laserImage.gameObject.SetActive(false);

            coverImage = new GameObject("CoverImage").AddComponent<Image>();
            coverImage.raycastTarget = false;
            coverImage.transform.SetParent(gunBase.transform);
            coverImage.transform.localPosition = Vector3.zero;
            coverImage.transform.localScale = new Vector3(0.15f, 0.15f);
            coverImage.GetComponent<RectTransform>().sizeDelta = size;

            sliderFrontImage = new GameObject("MinigameSliderFront").AddComponent<Image>();
            sliderFrontImage.transform.SetParent(gunBase.transform);
            sliderFrontImage.transform.localPosition = Vector3.zero;
            sliderFrontImage.transform.localScale = Vector3.one;
            sliderFrontImage.alphaHitTestMinimumThreshold = 0.1f;
            sliderFrontImage.GetComponent<RectTransform>().sizeDelta = size;
            sliderFrontImage.gameObject.AddComponent<AlphaRaycastFilter>();
            sliderFrontImage.gameObject.AddComponent<RotatingSlider>().enabled = false;
            EventTrigger sliderTrigger = sliderFrontImage.gameObject.AddComponent<EventTrigger>();
            EventTrigger.Entry sliderDownEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            sliderDownEntry.callback.AddListener((data) =>
            {
                var pointer = (PointerEventData)data;
                if (pointer.button == PointerEventData.InputButton.Left) SliderClickDown(pointer.position);
                else if (pointer.button == PointerEventData.InputButton.Right)
                    SliderRightClick(pointer.position);
            });
            sliderTrigger.triggers.Add(sliderDownEntry);

            // Hope that wont break anything
            fireModeImage = new GameObject("MinigameFireModeImage").AddComponent<Image>();
            fireModeImage.transform.SetParent(gunBase.transform);
            fireModeImage.transform.localPosition = Vector3.zero;
            fireModeImage.transform.localScale = Vector3.one;
            fireModeImage.GetComponent<RectTransform>().sizeDelta = size;
            fireModeImage.raycastTarget = false;
            fireModeImage.enabled = false;

            magReleaseTrigger = new GameObject("MinigameMagRelease").AddComponent<Image>();
            magReleaseTrigger.transform.SetParent(gunBase.transform);
            magReleaseTrigger.transform.localPosition = Vector3.zero;
            magReleaseTrigger.transform.localScale = Vector3.one;
            magReleaseTrigger.alphaHitTestMinimumThreshold = 0.1f;
            magReleaseTrigger.GetComponent<RectTransform>().sizeDelta = size;
            magReleaseTrigger.gameObject.AddComponent<AlphaRaycastFilter>();
            magReleaseTrigger.gameObject.AddComponent<Button>().onClick.AddListener(() => MagRemoveButton());
            magReleaseTrigger.color = new Color(1f, 1f, 1f, 0f);

            rackTrigger = new GameObject("MinigameRackTrigger").AddComponent<Image>();
            rackTrigger.transform.SetParent(gunBase.transform);
            rackTrigger.transform.localPosition = Vector3.zero;
            rackTrigger.transform.localScale = Vector3.one;
            rackTrigger.alphaHitTestMinimumThreshold = 0.1f;
            rackTrigger.GetComponent<RectTransform>().sizeDelta = size;
            rackTrigger.gameObject.AddComponent<AlphaRaycastFilter>();
            rackTrigger.gameObject.AddComponent<Button>().onClick.AddListener(() =>
            {
                if (!active || hiden || automatedHandAction || IsAnyGameUIOpen() || !PlayerCamera.main.body.conscious) return;
                if ((info.onlyUnrackedToRacked || UsesOpenBolt) && gun.IsRacked()) return;
                if (IsSliderOpeningBlocked) return;
                gun.Rack();
                EventSystem.current.SetSelectedGameObject(null);
            });
            rackTrigger.color = new Color(1f, 1f, 1f, 0f);
            rackTrigger.gameObject.SetActive(false);

            laserToggleTrigger = new GameObject("LaserToggleTrigger").AddComponent<Image>();
            laserToggleTrigger.transform.SetParent(gunBase.transform);
            laserToggleTrigger.transform.localPosition = Vector3.zero;
            laserToggleTrigger.transform.localScale = Vector3.one;
            laserToggleTrigger.alphaHitTestMinimumThreshold = 0.1f;
            laserToggleTrigger.GetComponent<RectTransform>().sizeDelta = size;
            laserToggleTrigger.gameObject.AddComponent<AlphaRaycastFilter>();
            laserToggleTrigger.color = new Color(1f, 1f, 1f, 0f);
            laserToggleTrigger.gameObject.AddComponent<Button>().onClick.AddListener(() => {
                if (laser == null) return;
                laser.Toggle();
                PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Click);
                EventSystem.current.SetSelectedGameObject(null);
            });

            flashlightToggleTrigger = new GameObject("FlashlightToggleTrigger").AddComponent<Image>();
            flashlightToggleTrigger.transform.SetParent(gunBase.transform);
            flashlightToggleTrigger.transform.localPosition = Vector3.zero;
            flashlightToggleTrigger.transform.localScale = Vector3.one;
            flashlightToggleTrigger.alphaHitTestMinimumThreshold = 0.1f;
            flashlightToggleTrigger.GetComponent<RectTransform>().sizeDelta = size;
            flashlightToggleTrigger.gameObject.AddComponent<AlphaRaycastFilter>();
            flashlightToggleTrigger.color = new Color(1f, 1f, 1f, 0f);
            flashlightToggleTrigger.gameObject.AddComponent<Button>().onClick.AddListener(() =>
            {
                if (!active || hiden || automatedHandAction || IsAnyGameUIOpen() || !PlayerCamera.main.body.conscious) return;
                (gun as IMinigameFlashlight)?.ToggleFlashlight();
                EventSystem.current.SetSelectedGameObject(null);
            });
            flashlightToggleTrigger.gameObject.SetActive(false);

            fireToggleTrigger = new GameObject("FireToggleTrigger").AddComponent<Image>();
            fireToggleTrigger.transform.SetParent(gunBase.transform);
            fireToggleTrigger.transform.localPosition = Vector3.zero;
            fireToggleTrigger.transform.localScale = Vector3.one;
            fireToggleTrigger.alphaHitTestMinimumThreshold = 0.1f;
            fireToggleTrigger.GetComponent<RectTransform>().sizeDelta = size;
            fireToggleTrigger.gameObject.AddComponent<AlphaRaycastFilter>(); // :hmm:
            fireToggleTrigger.color = new Color(1f, 1f, 1f, 0f);
            fireToggleTrigger.gameObject.AddComponent<Button>().onClick.AddListener(() => {
                TryToggleFireMode();
            });

            receiverTrigger = new GameObject("MinigameReceiverTrigger").AddComponent<Image>();
            receiverTrigger.transform.SetParent(gunBase.transform);
            receiverTrigger.transform.localPosition = Vector3.zero;
            receiverTrigger.transform.localScale = Vector3.one;
            receiverTrigger.alphaHitTestMinimumThreshold = 0.1f;
            receiverTrigger.GetComponent<RectTransform>().sizeDelta = size;
            receiverTrigger.gameObject.AddComponent<AlphaRaycastFilter>();
            EventTrigger receiverTriggerTrigger = receiverTrigger.gameObject.AddComponent<EventTrigger>();
            EventTrigger.Entry receiverTriggerEntry = new EventTrigger.Entry { eventID = EventTriggerType.Drop };
            receiverTriggerEntry.callback.AddListener((data) => { ReceiverDrop(); });
            receiverTriggerTrigger.triggers.Add(receiverTriggerEntry);
            receiverTrigger.color = new Color(1f, 1f, 1f, 0f);
            receiverTrigger.gameObject.SetActive(false);

            magazineDragTrigger = new GameObject("MinigameMagazineDragTrigger").AddComponent<Image>();
            magazineDragTrigger.transform.SetParent(gunBase.transform);
            magazineDragTrigger.transform.localPosition = Vector3.zero;
            magazineDragTrigger.transform.localScale = Vector3.one;
            magazineDragTrigger.alphaHitTestMinimumThreshold = 0.1f;
            magazineDragTrigger.GetComponent<RectTransform>().sizeDelta = size;
            magazineDragTrigger.gameObject.AddComponent<AlphaRaycastFilter>();
            magazineDragTrigger.color = new Color(1f, 1f, 1f, 0f);
            magazineDragTrigger.gameObject.AddComponent<MagazineDragTrigger>();
            magazineDragTrigger.gameObject.SetActive(false);

            fannyPack = new GameObject("MinigameFannyPackBase");
            fannyPack.transform.SetParent(maskBase.transform);
            fannyPack.transform.localPosition = Vector3.zero;
            fannyPack.transform.localScale = Vector3.one;

            traumarigBackground = new GameObject("MinigameTraumarigBackground").AddComponent<Image>();
            traumarigBackground.transform.SetParent(fannyPack.transform);
            traumarigBackground.transform.localScale = Vector3.one;
            traumarigBackground.transform.localPosition = Vector3.one;
            traumarigBackground.GetComponent<RectTransform>().sizeDelta = size;
            traumarigBackground.sprite = traumarigBackgroundSprite;
            traumarigBackground.raycastTarget = false;
            traumarigBackground.gameObject.SetActive(false);

            fannyPackImage = new GameObject("MinigameFannyPackImage").AddComponent<Image>();
            fannyPackImage.transform.SetParent(fannyPack.transform);
            fannyPackImage.transform.localScale = Vector3.one;
            fannyPackImage.transform.localPosition = Vector3.zero;
            fannyPackImage.GetComponent<RectTransform>().sizeDelta = size;
            fannyPackImage.sprite = fannyPackSprite;
            fannyPackImage.raycastTarget = true;
            fannyPackImage.alphaHitTestMinimumThreshold = 0.1F;
            fannyPackImage.gameObject.AddComponent<FannyPackScript>();

            fannyPackZip = new GameObject("MinigameFannyPackZip").AddComponent<Image>();
            fannyPackZip.transform.SetParent(fannyPack.transform);
            fannyPackZip.transform.localPosition = new Vector3((60f/2560f)*Screen.width, (-45f/1440f)*Screen.height);
            fannyPackZip.transform.localScale = Vector3.one;
            fannyPackZip.sprite = fannyPackZipSprite;
            fannyPackZip.raycastTarget = false;
            fannyPackZip.GetComponent<RectTransform>().sizeDelta = new Vector3((20f/2560f)*Screen.width, (86f/1440f)*Screen.height);

            bandolierBase = new GameObject("MingameBandolierBase").AddComponent<Image>();
            bandolierBase.transform.SetParent(maskBase.transform);
            bandolierBase.transform.localPosition = Vector3.zero;
            bandolierBase.transform.localScale = Vector3.one;//new Vector3((1f/2560f)*Screen.width, (1f/1440f)*Screen.height);
            bandolierBase.sprite = bandolierBackground;
            bandolierBase.GetComponent<RectTransform>().sizeDelta = size;
            bandolierBase.gameObject.AddComponent<AlphaRaycastFilter>();
            bandolierBase.alphaHitTestMinimumThreshold = 0.1f;
            EventTrigger bandolierTrigger = bandolierBase.gameObject.AddComponent<EventTrigger>();
            EventTrigger.Entry bandolierDownEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            EventTrigger.Entry bandolierExitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            EventTrigger.Entry bandolierEnterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            bandolierDownEntry.callback.AddListener((data) => { BandolierClickDown(); });
            bandolierExitEntry.callback.AddListener((data) => { BandolierExitPtr(); });
            bandolierEnterEntry.callback.AddListener((data) => { BandolierEnterPtr(); });
            bandolierTrigger.triggers.Add(bandolierDownEntry);
            bandolierTrigger.triggers.Add(bandolierExitEntry);
            bandolierTrigger.triggers.Add(bandolierEnterEntry);

            ptrBase = new GameObject("MinigamePtrBase").transform;
            ptrBase.SetParent(bandolierBase.transform);
            ptrBase.localPosition = Vector3.zero;
            ptrBase.localScale = Vector3.one;

            ptrs = new Image[24];
            for (int i = 0; i < 24; i++)
            {
                Image ptr = new GameObject("MinigamePtr").AddComponent<Image>();
                ptr.transform.SetParent(ptrBase);
                ptr.transform.localPosition = new Vector3(((-330f/2560f)*Screen.width) + (i * ((30f/2560f)*Screen.width)), (-125f/1440f)*Screen.height);
                ptr.transform.localScale = new Vector3((1.25f/2560f)*Screen.width, (1.25f/1440f)*Screen.height, 0f);
                ptr.sprite = ptrBlank;
                ptr.GetComponent<RectTransform>().sizeDelta = new Vector2(26f, 63f);
                ptr.raycastTarget = false;
                ptrs[i] = ptr;
            }

            bandolierFront = new GameObject("MinigameBandolierForeground").AddComponent<Image>();
            bandolierFront.transform.SetParent(bandolierBase.transform);
            bandolierFront.transform.localPosition = Vector3.zero;
            bandolierFront.transform.localScale = Vector3.one;
            bandolierFront.sprite = bandolierForeground;
            bandolierFront.GetComponent<RectTransform>().sizeDelta = size;
            bandolierFront.raycastTarget = false;

            ammoSelector = new GameObject("MinigameAmmoSelector").AddComponent<Image>();
            ammoSelector.transform.SetParent(uiBase.transform);
            ammoSelector.transform.localScale = new Vector3((1f/2560f)*Screen.width, (1f/1440f)*Screen.height);
            ammoSelector.transform.localPosition = new Vector3((385f/2560f)*Screen.width, (-115f/1440f)*Screen.height);
            ammoSelector.sprite = ammoSelectorSprite;
            ammoSelector.gameObject.AddComponent<ImageHoverror>();
            AddAmmoSelectionPointerTracking(ammoSelector);
            ammoSelector.gameObject.SetActive(!Plugin.standalone);

            ammoIcon = new GameObject("MinigameAmmoIcon").AddComponent<Image>();
            ammoIcon.transform.SetParent(ammoSelector.transform);
            ammoIcon.transform.localScale = new Vector3((1f/3f), 0.5f);
            ammoIcon.transform.localPosition = Vector3.zero;
            ammoIcon.sprite = null;
            ammoIcon.raycastTarget = false;

            ammoSelectWindow = new GameObject("MinigameAmmoSelectWindow").AddComponent<Image>();
            ammoSelectWindow.transform.SetParent(uiBase.transform);
            ammoSelectWindow.transform.localScale = new Vector3((3f/2560f)*Screen.width, (1f/1440f)*Screen.height, 1f);
            ammoSelectWindow.transform.localPosition = new Vector3((590f/2560f)*Screen.width, (-115f/1440f)*Screen.height, 0);;
            ammoSelectWindow.sprite = ammoSelectWindowSprite;
            ammoSelectWindow.gameObject.SetActive(false);
            AddAmmoSelectionPointerTracking(ammoSelectWindow);

            ammoSelectCursor = new GameObject("MinigameAmmoSelectCursor").AddComponent<Image>();
            ammoSelectCursor.transform.SetParent(ammoSelectWindow.transform);
            ammoSelectCursor.transform.localScale = new Vector3(0.8f*(1f/3f), 0.8f);
            ammoSelectCursor.transform.localPosition = new Vector3(-32.5f, 1f, 0f);
            ammoSelectCursor.sprite = ammoSelectCursorSprite;

            ammoSelectAmmo = new List<Image>();
            ammoSelectAmmo.Add(new GameObject("MinigameAmmoSelectAmmo-1").AddComponent<Image>());
            ammoSelectAmmo[0].transform.SetParent(ammoSelectWindow.transform);
            ammoSelectAmmo[0].transform.localPosition = new Vector3(-32.5f, 1f);
            ammoSelectAmmo[0].transform.localScale = new Vector3(0.5f*(1f/5f), 0.5f);
            ammoSelectAmmo[0].enabled = false;

            handTransform = UnityEngine.Object.Instantiate(MinigameBase.main.handTransform.gameObject, Vector2.zero, Quaternion.identity).GetComponent<RectTransform>();
            handTransform.SetParent(maskBase.transform);
            handTransform.localScale = new Vector3((0.4f/2560f)*Screen.width, (0.4f/1440f)*Screen.height);
            handImage = handTransform.GetComponent<Image>();
            PrepareSupportGrip();

            placedMagazines = new List<Image>();

            // Vanilla UIUtil filters raycast hits by layer; otherwise clicks also act on the world.
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0)
                foreach (Transform child in uiBase.GetComponentsInChildren<Transform>(true))
                    child.gameObject.layer = uiLayer;
        }

        void EnsureAmmoIcons(int count)
        {
            for (int i = count - ammoSelectAmmo.Count; i > 0; i--)
                AddAmmoIcon();
        }

        void AddAmmoIcon()
        {
            ushort curCount = (ushort)ammoSelectAmmo.Count;
            ammoSelectAmmo.Add(new GameObject($"MinigameAmmoSelectAmmo{curCount}").AddComponent<Image>());
            ammoSelectAmmo[curCount].transform.SetParent(ammoSelectWindow.transform);
            ammoSelectAmmo[curCount].transform.localScale = new Vector3(0.5f*(1f/5f), 0.5f);
            ammoSelectAmmo[curCount].transform.localPosition = new Vector3(ammoSelectAmmo[ammoSelectAmmo.Count - 2].transform.localPosition.x + 20 , 1f);
            ammoSelectAmmo[curCount].enabled = false;
        }

        static void PrepareResources()
        {
            backgroundSprite = Plugin.LoadResource("minigameBackground");
            bandolierBackground = Plugin.LoadResource("minigameBandolierBackground");
            bandolierForeground = Plugin.LoadResource("minigameBandolierForeground");
            ptrBlank = Plugin.LoadResource("minigamePtr");
            if (null == hideSprite)
            {
                hideSprite = Plugin.LoadResource("minigameHide");
                showSprite = Plugin.LoadResource("minigameShow");
            }
            ammoSelectorSprite = Plugin.standalone ? null : Plugin.LoadResource("minigameAmmoSelector");
            ammoSelectWindowSprite = Plugin.LoadResource("minigameAmmoSelectWindow");
            ammoSelectCursorSprite = Plugin.standalone ? null : Plugin.LoadResource("minigameAmmoSelectCursor");
            fannyPackSprite = Plugin.LoadResource("minigameFannyPack");
            fannyPackZipSprite = Plugin.LoadResource("minigameFannyPackZip");
            traumarigBackgroundSprite = Plugin.LoadResource("minigameTraumarigBackground");
            traumarigForegroundSprite = Plugin.LoadResource("minigameTraumarigForeground");
        }

        public Vector2 GetMousePos()
        {
            painTremor = new Vector2(Mathf.PerlinNoise(Time.time * 2.9f, Time.time * 2.7f) - 0.5f, Mathf.PerlinNoise(Time.time * 2.86f, Time.time * 2.2f) - 0.5f)
            * body.averagePain * Mathf.Clamp01(1f - body.skills.RESFrom10 * 0.06f) * WorldGeneration.GetRunSettingFloat("minigamehandshake");
            return (Vector2)Input.mousePosition + painTremor;
        }

        private void UpdateMainSprite()
        {
            mainImage.sprite = info.GetMainSprite(Plugin.GetPlayerSpecies(), handIsHovered);
        }

        private void UpdateWindowHandedness()
        {
            if (uiBase == null || PlayerCamera.main == null || body == null) return;
            float direction = body.handSlot == 1 ? -1f : 1f;
            Vector3 scale = uiBase.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            uiBase.transform.localScale = scale;
            // Cancel the reflection for clipping, then restore it for the contents.
            windowClip.localScale = new Vector3(direction, 1f, 1f);
            maskBase.transform.localScale = new Vector3(direction, 1f, 1f);
            bandolierBase.transform.localScale = new Vector3(direction, 1f, 1f);
            hideShowButton.transform.localScale = new Vector3(direction, 1f, 1f);
        }

        public void Update()
        {
            UpdateWindowHandedness();
            UpdateSupportGrip();
            if (!active)
            {
                shouldntRefreshBandolierCount = false;
                shouldUpdateMagazineCount = true;
                handIsHovered = false;
                holdsSlide = false;
                shouldResetHandSprite = true;
                return;
            }
            bool showWindow = !IsCutsceneOrEnding();
            if (uiBase.activeSelf != showWindow) uiBase.SetActive(showWindow);
            if (!showWindow)
            {
                EndSupportGrip();
                EndMagazineDrag();
                holdsSlide = false;
                handIsHovered = false;
                ReleaseSliderPull();
                return;
            }
            if (!IsAnyGameUIOpen() && Input.GetKeyDown(KeyBinds.GetBind(Plugin.WindowToggleBind)))
                HideShow();

            Item it = PlayerCamera.main.body.GetItem(PlayerCamera.main.body.handSlot);
            HandleLaser();
            HandleFireModeImage();

            Vector2 mousePos = GetMousePos();

            if (IsAnyGameUIOpen())
            {
                handFaded = true;
                shouldResetHandSprite = true;
                windowAlpha = Mathf.Clamp01(windowAlpha - Time.deltaTime * 4f);
            }
            else {
                if (handFaded && handIsHovered)
                {
                    shouldResetHandSprite = true;
                    shouldUpdateMagazineCount = true;
                    handPos = mousePos;
                }
                handFaded = !handIsHovered && !holdsSlide;
                windowAlpha = Mathf.Clamp01(windowAlpha + Time.deltaTime * 4f);
            }

            UpdateMainSprite();
            HandleMag();
            HandleBandolier();
            HandleAmmoSelection();
            HandleWindowAlpha();
            UpdateLiveRoundCounter();
            HandleFannyPack();
            HandleCover();

            if (automatedHandAction || supportGripHeld)
            {
                handImage.color = new Color(1f, 1f - body.averagePain * 0.01f, 1f - body.averagePain * 0.01f, Mathf.Max(handImage.color.a, 0.8f));
            }
            else if (handFaded)
            { // idk why that weird looking number for alpha, i stole it from decompiled code
                handImage.color = new Color(1f, 1f - body.averagePain * 0.01f, 1f - body.averagePain * 0.01f, Mathf.Clamp(handImage.color.a - Time.deltaTime * 4f, 0f, 0.8235294f));
                if (0f >= handImage.color.a)
                {
                    shouldntRefreshBandolierCount = false;
                    shouldResetHandSprite=true;
                    holdsSlide = false;
                    goto SliderHandle;
                }
            }
       else {
                handImage.color = new Color(1f, 1f - body.averagePain * 0.01f, 1f - body.averagePain * 0.01f, Mathf.Clamp(handImage.color.a + Time.deltaTime * 4f, 0f, 0.8235294f));
                var precachingcahce = KeyBinds.GetBind("attack");
                if (Input.GetKeyDown(precachingcahce) && !ignoreNextMouseKey)
                {
                    handImage.sprite = MinigameBase.main.handSprites[2];
                }
           else if (Input.GetKeyUp(precachingcahce) || shouldResetHandSprite)
                {
                    receiverTrigger.gameObject.SetActive(false);
                    shouldResetHandSprite = false;
                    holdsSlide = false;
                    if (null != holding)
                    {
                        if (handIsInBandolier)
                            shouldntRefreshBandolierCount = false;
                   else if (null != MagazineScript.currentlyHovering && null != MagazineScript.currentlyHovering.it)
                        {
                            IMinigameMag mag = (MagazineScript.currentlyHovering.it.GetComponent(typeof(IMinigameMag)) as IMinigameMag);
                            if (mag == null && Plugin.standalone)
                                mag = StandaloneMagazine.For(MagazineScript.currentlyHovering.it);
                            if (null != mag)
                            {
                                if (mag.DragOnto(holding))
                                {
                                    SpinBandolied();
                                    shouldUpdateMagazineCount = true;
                                    pendingJump = MagazineScript.currentlyHovering.it;
                                }
                                else
                                {
                                    PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Deny);
                                    shouldntRefreshBandolierCount = false;
                                }
                            }
                            else
                            {
                                shouldntRefreshBandolierCount = false;
                                UnityEngine.Debug.LogWarning("[GunMinigame] Target magazine doesnt implement IMinigameMag!");
                            }
                        }
                   else if (!Plugin.IsMarksman(PlayerCamera.main.body))
                        {
                            SpinBandolied();
                            holding.transform.parent.GetComponent<Container>().UnloadItem(holding);
                        }
                   else     shouldntRefreshBandolierCount = false;
                        holding = null;
                        UnityEngine.Object.Destroy(holdingInMinigame);
                    }
                    else if (null != holdingInMinigame)
                    {
                        ptrs[1].sprite = info.HasBandolier ? info.ammosInPtr[info.dCurrentAmmo] : ptrBlank;
                        UnityEngine.Object.Destroy(holdingInMinigame);
                    };
                    handImage.sprite = MinigameBase.main.handSprites[UnityEngine.Random.Range(0, 2)];
                }
                ignoreNextMouseKey = false;
            }

            if (!holdsSlide && sliderGripActive) ReleaseSliderPull();
            if (!automatedHandAction)
            {
                Vector2 pointer = SliderPointer;
                float num2 = 0.25f;
                float num3 = 4f + body.skills.STRFrom10 * 0.3f;
                float num4 = 1.5f;
                num3 *= body.consciousness * 0.01f;
                num2 *= body.consciousness * 0.01f;
                Vector2 b = Vector2.ClampMagnitude((mousePos - pointer) * num2, 75f);
                handVelocity = Vector2.Lerp(handVelocity, b, num3 * Time.deltaTime);
                handVelocity = Vector2.Lerp(handVelocity, Vector2.zero, Time.deltaTime * num4);
                handVelocity *= Mathf.Pow(0.9f, Time.deltaTime * 60f);
                pointer += handVelocity * Time.deltaTime * 120f;
                if (holdsSlide && sliderGripActive) sliderPullTarget = pointer;
                else handPos = pointer;
            }

            // handPos = Vector2.Lerp(Minigame.game.handPos, mousePos, Time.deltaTime * 10f);



            handTransform.position = handPos;
            SliderHandle:
            bool racked = gun.IsRacked();
            bool openBolt = UsesOpenBolt;
            sliderBackImage.raycastTarget = info.independentFrontSlider && IsOpenBoltSliderLocked;
            bool closingBlocked = !openBolt && info.chargingHandle && racked && gun.HasEmptyMagazine();
            if (!racked || closingBlocked || holdsSlide) chargingHandleCloseRequested = false;
            if (closingBlocked || string.IsNullOrEmpty(gun.CurrentMag()) || !racked && !holdsSlide)
                chargingHandleReturnPending = false;
            // Removing an empty magazine does not release an already open action.
            bool holdOpen = racked && openBolt || closingBlocked || info.chargingHandle && racked &&
                (string.IsNullOrEmpty(gun.CurrentMag()) ||
                    !chargingHandleReturnPending);
            if (racked && (!info.rackedOnlyWhenMagazineEmpty || gun.HasEmptyMagazine() || holdOpen))
                rackedSpecific.sprite = info.rackedOnlySprite;
       else     rackedSpecific.sprite = info.unrackedOnlySprite;
            rackedSpecific.enabled = rackedSpecific.sprite != null;

            if (info.blockSlideWithEmptyMagazine && gun.HasEmptyMagazine() && gun.IsRacked())
            {
                if (!info.rackByRotation && !info.mosynStyleRack)
                {
                    float target = SliderRange.Clamp(info.rackedIdlePosition,
                        info.sliderMinimumPosition, info.rackedToUnracked);
                    float position = SliderAnimation.Move(sliderLastXPos, target, Time.deltaTime);
                    SetSliderPosition(new Vector2(position, 0f), driven: false);
                }
                UpdateSliderFireToggle(racked);
                return;
            }

            if (HandleOutsidePump())
            {
                UpdateSliderFireToggle(gun.IsRacked());
                return;
            }
            if (automatedHandAction)
            {
                UpdateSliderFireToggle(racked);
                return;
            }
            if (info.mosynStyleRack)
            {
                HandleMosynRack();
                UpdateSliderFireToggle(gun.IsRacked());
                return;
            }
            if (info.rackByRotation)
            {
                UpdateSliderFireToggle(racked);
                return;
            }
            float xPos;
            bool sliderDriven = holdsSlide && !SliderDragBlocked;
            if (sliderDriven)
            {
                chargingHandleReturnPending = !closingBlocked;
                Vector2 pointer = gunBase.transform.InverseTransformPoint(SliderPointer);
                xPos = (pointer.x - onBeginHoldSlide.x) + sliderHoldOffset.x;
                xPos = SliderRange.Clamp(xPos, info.sliderMinimumPosition, info.sliderMaximumPosition);
                xPos = ClampSliderForSafety(xPos);
                if (!closingBlocked && !(openBolt && racked) && !IsSliderOpeningBlocked && SliderRange.ShouldToggle(xPos, racked, info.sliderMinimumPosition, info.sliderMaximumPosition, info.unrackedToRacked, info.rackedToUnracked))
                {
                    gun.Rack();
                }
            }
       else if (openBolt || !info.chargingHandle || holdOpen)
            {
                float target = racked ? info.rackedIdlePosition : info.unrackedIdlePosition;
                if (closingBlocked)
                    target = SliderRange.Clamp(target, info.sliderMinimumPosition, info.rackedToUnracked);
                xPos = SliderAnimation.Move(sliderLastXPos, target, Time.deltaTime);
            }
       else {
                xPos = SliderAnimation.Move(sliderLastXPos, info.unrackedIdlePosition, Time.deltaTime);
                // A single frame can reach the closed endpoint; it must still close the real action.
                if (racked && chargingHandleReturnPending && !chargingHandleCloseRequested && SliderRange.ShouldToggle(xPos, true, info.sliderMinimumPosition, info.sliderMaximumPosition, info.unrackedToRacked, info.rackedToUnracked))
                {
                    // Rack is a toggle: send once while waiting for the host's closed state.
                    chargingHandleCloseRequested = true;
                    chargingHandleReturnPending = false;
                    gun.Rack();
                }
            }
            if (closingBlocked && sliderDriven)
                xPos = SliderRange.Clamp(xPos, info.sliderMinimumPosition, info.rackedToUnracked);
            float previousX = info.independentFrontSlider ? sliderFrontImage.transform.localPosition.x : sliderLastXPos;
            SetSliderPosition(new Vector2(xPos, 0f), driven: sliderDriven);
            if (holdsSlide && !sliderDriven)
            {
                onBeginHoldSlide = gunBase.transform.InverseTransformPoint(SliderPointer);
                sliderHoldOffset = sliderFrontImage.transform.localPosition;
            }
            if (sliderDriven || info.chargingHandle && !info.independentFrontSlider)
                AddSliderImpulse(new Vector2(xPos - previousX, 0f));
            UpdateSliderFireToggle(gun.IsRacked());
        }

        private void LateUpdate()
        {
            if (!active || IsCutsceneOrEnding()) return;
            UpdateChamberVisual();
            HandleInertia();
            AttachHandToSlider();
            UpdateHeldAmmoTransform();
            UpdateBackLayerTransform();
            UpdateBarrelTransform();
            UpdateRearMagazineRelease();
            if (!active || info == null || info.independentFrontSlider || !info.rackByRotation || info.mosynStyleRack) return;
            // Run after both RotatingSlider.Update and the automated rack coroutine.
            // Keep the sprites as siblings to preserve their separate render layers.
            sliderBackImage.transform.localPosition = sliderFrontImage.transform.localPosition;
            sliderBackImage.transform.localRotation = sliderFrontImage.transform.localRotation;
        }

        private void UpdateBackLayerTransform()
        {
            backLayerImage.transform.localPosition = info.backLayerFollowsSlider
                ? BoltSlider.localPosition : Vector3.zero;
            backLayerImage.transform.localRotation = info.backLayerFollowsSlider
                ? BoltSlider.localRotation : Quaternion.identity;
        }

        private void UpdateChamberVisual()
        {
            if (info.rackByRotation || info.roundHeight == 0f)
            {
                chamberedRoundImage.enabled = false;
                return;
            }
            chamberedRoundImage.enabled = gun.TryGetChamberVisual(out Sprite chamberSprite, out bool liveRound);
            chamberedRoundImage.sprite = chamberSprite;
            chamberedRoundImage.rectTransform.sizeDelta = RoundVisual.GetSize(chamberSprite, info.roundHeight, liveRound);
            chamberedRoundImage.color = new Color(1f, 1f, 1f, windowAlpha);
            Vector3 casingPosition = new Vector3(info.casingXPosition, info.casingYPosition);
            Transform slider = BoltSlider;
            Vector3 referencePosition = new Vector3(info.unrackedToRacked, info.mosynStyleRack && !info.independentFrontSlider ? MosynLift : 0f);
            chamberedRoundImage.transform.localPosition = casingPosition + slider.localPosition - referencePosition;
            chamberedRoundImage.transform.localRotation = Quaternion.identity;
        }

        private void UpdateSliderFireToggle(bool racked)
        {
            if (!info.sliderFireToggle)
                return;

            fireToggleTrigger.transform.localPosition = sliderFrontImage.transform.localPosition;
            fireToggleTrigger.transform.localRotation = sliderFrontImage.transform.localRotation;
            fireModeImage.transform.localPosition = sliderFrontImage.transform.localPosition;
            fireModeImage.transform.localRotation = sliderFrontImage.transform.localRotation;
            fireToggleTrigger.gameObject.SetActive(null != info.fireToggleTrigger && !racked);
        }

        public void HandleMarksmanHotkey(bool rack)
        {
            if (!active || hiden || automatedHandAction || holdsSlide || handIsHovered || IsAnyGameUIOpen())
                return;

            if (IsSliderOpeningBlocked && (rack || info.ejectMagazineOnFullRack)) return;
            if (rack && !(UsesOpenBolt && gun.IsRacked()))
                StartCoroutine(AnimateMarksmanRack());
            else if (!rack && !string.IsNullOrEmpty(gun.CurrentMag()))
                StartCoroutine(info.ejectMagazineOnFullRack
                    ? AnimateMarksmanRack(ejectMagazine: true)
                    : AnimateMarksmanMagazineRemoval());
        }

        private void UpdateRearMagazineRelease()
        {
            if (info == null || !info.ejectMagazineOnFullRack ||
                automatedRackAction && !automatedMagazineRemoval ||
                !(holdsSlide || automatedRackAction ||
                  info.pumpOutsideWindow && supportGripHeld && outsidePumpRequired))
            {
                magazineReleasedAtRear = false;
                return;
            }
            float rear = info.sliderMinimumPosition;
            float position = info.rackByRotation && !info.mosynStyleRack
                ? rear + Mathf.DeltaAngle(rear, sliderFrontImage.transform.localEulerAngles.z)
                : sliderFrontImage.transform.localPosition.x;
            float tolerance = Mathf.Max(0.001f, Mathf.Abs(rear - info.sliderMaximumPosition) * 0.001f);
            bool atRear = Mathf.Abs(position - rear) <= tolerance;
            if (atRear && !magazineReleasedAtRear)
            {
                // Latch before requesting the action: a multiplayer host may reply later.
                magazineReleasedAtRear = true;
                if (!string.IsNullOrEmpty(gun.CurrentMag())) MagRemoveButton();
            }
            else if (!atRear)
                magazineReleasedAtRear = false;
        }

        private float MarksmanRearPosition(bool ejectMagazine)
        {
            if (!info.ejectMagazineOnFullRack || ejectMagazine)
                return info.sliderMinimumPosition;
            // Cycle past the opening threshold while keeping clear of the magazine release.
            float threshold = SliderRange.Clamp(info.unrackedToRacked,
                info.sliderMinimumPosition, info.sliderMaximumPosition);
            float target = Mathf.Lerp(threshold, info.sliderMinimumPosition, 0.5f);
            float margin = Mathf.Abs(info.sliderMaximumPosition - info.sliderMinimumPosition) * 0.01f;
            if (Mathf.Abs(target - info.sliderMinimumPosition) < margin)
                target = Mathf.MoveTowards(info.sliderMinimumPosition, info.sliderMaximumPosition, margin);
            return target;
        }

        private IEnumerator AnimateMarksmanRack(bool ejectMagazine = false)
        {
            if (IsSliderOpeningBlocked) yield break;
            automatedRackAction = true;
            automatedMagazineRemoval = ejectMagazine;
            try
            {
                yield return AnimateMarksmanRackMotion(ejectMagazine);
            }
            finally
            {
                automatedRackAction = false;
                automatedMagazineRemoval = false;
            }
        }

        private IEnumerator AnimateMarksmanRackMotion(bool ejectMagazine)
        {
            if (info.mosynStyleRack)
            {
                yield return AnimateMosynRack(ejectMagazine);
                yield break;
            }
            automatedHandAction = true;
            bool wasRacked = gun.IsRacked();
            bool targetRacked = ejectMagazine || !wasRacked;
            Vector3 gripPoint = GetMarksmanRackGripPoint();
            Vector3 sliderPosition = sliderFrontImage.transform.TransformPoint(gripPoint);
            Vector2 belowSlider = new Vector2(sliderPosition.x, sliderPosition.y - Screen.height * 0.08f);
            handPos = belowSlider;
            handTransform.position = handPos;
            handImage.sprite = MinigameBase.main.handSprites[UnityEngine.Random.Range(0, 2)];
            yield return MoveAutomatedHand(new Vector2(sliderPosition.x, sliderPosition.y), 0.09f);

            float startPosition = sliderFrontImage.transform.localPosition.x;
            float targetPosition = targetRacked ? MarksmanRearPosition(ejectMagazine) : info.sliderMaximumPosition;
            float startAngle = sliderFrontImage.transform.localEulerAngles.z;
            float targetAngle = !targetRacked ? info.unrackedIdlePosition
                : info.ejectMagazineOnFullRack ? MarksmanRearPosition(ejectMagazine) : info.rackedIdlePosition;
            handImage.sprite = MinigameBase.main.handSprites[2];
            RotatingSlider rotatingSlider = sliderFrontImage.GetComponent<RotatingSlider>();
            if (info.rackByRotation)
                rotatingSlider.automated = true;

            const float duration = 0.12f;
            float elapsed = 0f;
            bool rackRequested = wasRacked == targetRacked;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = SliderAnimation.Ease(elapsed / duration);
                Vector2 previousGrip = info.independentFrontSlider ? SliderPointOnGun(gripPoint) : Vector2.zero;
                if (info.rackByRotation)
                {
                    float angle = Mathf.LerpAngle(startAngle, targetAngle, progress);
                    SetSliderAngle(angle, driven: true);
                }
                else
                {
                    float x = Mathf.Lerp(startPosition, targetPosition, progress);
                    SetSliderPosition(new Vector2(x, sliderFrontImage.transform.localPosition.y), driven: true);
                }
                if (info.independentFrontSlider)
                {
                    Vector2 grip = SliderPointOnGun(gripPoint);
                    AddSliderImpulse(grip - previousGrip, grip);
                }
                handPos = sliderFrontImage.transform.TransformPoint(gripPoint);
                handTransform.position = handPos;

                if (!rackRequested && progress >= 0.5f)
                {
                    gun.Rack();
                    rackRequested = true;
                }
                yield return null;
            }

            if (info.rackByRotation)
            {
                rotatingSlider.automated = false;
                SetSliderAngle(targetAngle, driven: true);
            }
            else
            {
                SetSliderPosition(new Vector2(targetPosition, sliderFrontImage.transform.localPosition.y), driven: true);
            }

            if (ejectMagazine) UpdateRearMagazineRelease();
            handImage.sprite = MinigameBase.main.handSprites[UnityEngine.Random.Range(0, 2)];
            Vector2 belowEnd = handPos + Vector2.down * (Screen.height * 0.08f);
            yield return MoveAutomatedHand(belowEnd, 0.09f);
            automatedHandAction = false;
        }

        private Sprite marksmanGripSprite;
        private Vector2 marksmanGripCenter;
        private bool marksmanGripHasPixels;

        private Vector3 GetMarksmanRackGripPoint()
        {
            Sprite sprite = sliderFrontImage.sprite;
            if (sprite != marksmanGripSprite)
            {
                marksmanGripSprite = sprite;
                marksmanGripHasPixels = false;
                if (sprite != null && sprite.texture.isReadable)
                {
                    Rect spriteRect = sprite.rect;
                    Color32[] pixels = sprite.texture.GetPixels32();
                    int width = Mathf.RoundToInt(spriteRect.width);
                    int height = Mathf.RoundToInt(spriteRect.height);
                    int originX = Mathf.RoundToInt(spriteRect.x);
                    int originY = Mathf.RoundToInt(spriteRect.y);
                    int minX = width, minY = height, maxX = -1, maxY = -1;
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            // Match the slider's alpha hit-test threshold; ignore transparent padding.
                            if (pixels[(originY + y) * sprite.texture.width + originX + x].a < 26) continue;
                            minX = Mathf.Min(minX, x);
                            minY = Mathf.Min(minY, y);
                            maxX = Mathf.Max(maxX, x);
                            maxY = Mathf.Max(maxY, y);
                        }
                    }
                    if (maxX >= minX && maxY >= minY)
                    {
                        Vector2 center = new Vector2((minX + maxX + 1f) * 0.5f, (minY + maxY + 1f) * 0.5f);
                        if (pixels[(originY + Mathf.FloorToInt(center.y)) * sprite.texture.width
                            + originX + Mathf.FloorToInt(center.x)].a < 26)
                        {
                            // A hollow or irregular slider may have a transparent center.
                            Vector2 nearest = center;
                            float nearestDistance = float.PositiveInfinity;
                            for (int y = minY; y <= maxY; y++)
                            {
                                for (int x = minX; x <= maxX; x++)
                                {
                                    if (pixels[(originY + y) * sprite.texture.width + originX + x].a < 26) continue;
                                    Vector2 point = new Vector2(x + 0.5f, y + 0.5f);
                                    float distance = (point - center).sqrMagnitude;
                                    if (distance >= nearestDistance) continue;
                                    nearest = point;
                                    nearestDistance = distance;
                                }
                            }
                            center = nearest;
                        }
                        marksmanGripCenter = new Vector2(center.x / width, center.y / height);
                        marksmanGripHasPixels = true;
                    }
                }
            }

            if (sprite != null && marksmanGripHasPixels)
            {
                Rect rect = sliderFrontImage.GetPixelAdjustedRect();
                if (sliderFrontImage.preserveAspect)
                {
                    Vector2 fitted = sprite.rect.size * Mathf.Min(
                        rect.width / sprite.rect.width, rect.height / sprite.rect.height);
                    rect.position += Vector2.Scale(rect.size - fitted, sliderFrontImage.rectTransform.pivot);
                    rect.size = fitted;
                }
                return new Vector3(rect.x + marksmanGripCenter.x * rect.width,
                    rect.y + marksmanGripCenter.y * rect.height);
            }

            Vector3 barrelPosition = gunBase.transform.TransformPoint(new Vector2(
                info.inertiaBarrelXPosition * size.x, info.inertiaBarrelYPosition * size.y));
            return sliderFrontImage.transform.InverseTransformPoint(barrelPosition);
        }

        private IEnumerator AnimateMarksmanMagazineRemoval()
        {
            automatedHandAction = true;
            Vector3 magazinePosition = null != insertedMagazine
                ? insertedMagazine.transform.position
                : gunBase.transform.TransformPoint(new Vector3(info.magazineXPosition, info.magazineYPosition));
            Vector2 belowMagazine = new Vector2(magazinePosition.x, magazinePosition.y - Screen.height * 0.08f);
            handPos = belowMagazine;
            handTransform.position = handPos;
            handImage.sprite = MinigameBase.main.handSprites[2];
            yield return MoveAutomatedHand(new Vector2(magazinePosition.x, magazinePosition.y), 0.09f);
            gun.RemoveMag();
            handImage.sprite = MinigameBase.main.handSprites[3];
            yield return MoveAutomatedHand(new Vector2(magazinePosition.x, magazinePosition.y - Screen.height * 0.08f), 0.11f);
            handImage.sprite = MinigameBase.main.handSprites[UnityEngine.Random.Range(0, 2)];
            automatedHandAction = false;
        }

        private IEnumerator MoveAutomatedHand(Vector2 target, float duration)
        {
            Vector2 start = handPos;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                handPos = Vector2.Lerp(start, target, SliderAnimation.Ease(elapsed / duration));
                handTransform.position = handPos;
                yield return null;
            }
            handPos = target;
            handTransform.position = handPos;
        }

        private void HandleLaser()
        {
            laserImage.gameObject.SetActive(null != laser && laser.IsEnabled());
        }

        private void HandleFireModeImage()
        {
            if (null == info.fireModeSprites || gun.CurrentFireMode() >= info.fireModeSprites.Length)
            {
                fireModeImage.enabled = false;
                return;
            }

            Sprite sprite = info.fireModeSprites[gun.CurrentFireMode()];
            if (info.sliderRightClickFireToggle)
            {
                sliderFrontImage.sprite = sprite;
                sliderFrontImage.enabled = sprite != null;
            }
       else {
                fireModeImage.sprite = sprite;
                fireModeImage.enabled = null != sprite;
            }
        }

        private void HandleMag()
        {
            if (null != stagedMagazineImage &&
                (null == stagedMagazineItem || !string.IsNullOrEmpty(gun.CurrentMag())))
                ClearStagedMagazine();
            if (0f < magSyncIgnoreTime)
            {
                magSyncIgnoreTime -= Time.deltaTime;
                if (null == insertedMagazine)
                    return;
                insertedMagazine.transform.localPosition += new Vector3(info.magazineXSpeed * Time.deltaTime, info.magazineYSpeed * Time.deltaTime);
                insertedMagazine.color = new Color(1f, 1f, 1f, insertedMagazine.color.a - (Time.deltaTime / info.magazineAnimationTime)); // evil division
                return;
            }
            string currentMag = gun.CurrentMag();
            if (currentMag == insertedMagazineType)
                return;
            insertedMagazineType = currentMag;
            if (insertedMagazine != null)
                UnityEngine.Object.Destroy(insertedMagazine.gameObject);
            insertedMagazine = null;
            if (string.IsNullOrEmpty(currentMag) || info.magazineSprites == null ||
                !info.magazineSprites.TryGetValue(currentMag, out var sprite) || sprite == null)
                return;
            insertedMagazine = new GameObject("InsertedMagazine").AddComponent<Image>();
            insertedMagazine.raycastTarget = false;
            insertedMagazine.transform.SetParent(gunBase.transform);
            insertedMagazine.sprite = sprite;
            if (info.resizeMagazine)
            {
                insertedMagazine.transform.localScale = new Vector3((1.25f/2560f)*Screen.width, (1.25f/1440f)*Screen.height);
                insertedMagazine.GetComponent<RectTransform>().sizeDelta = new Vector2(insertedMagazine.sprite.rect.width, insertedMagazine.sprite.rect.height);
            }
        else    insertedMagazine.transform.localScale = new Vector3((1f/2560f)*Screen.width, (1f/1440f)*Screen.height);
            insertedMagazine.transform.localPosition = new Vector3(info.magazineXPosition, info.magazineYPosition);
            insertedMagazine.transform.localRotation = Quaternion.Euler(0f, 0f, info.magazineRotation);
            PlaceMagazineLayer(insertedMagazine.transform);
            insertedMagazine.color = new Color(1f, 1f, 1f, windowAlpha);
        }

        private void PlaceMagazineLayer(Transform magazine)
        {
            Transform behind = info.magazineBackLayerSprite != null
                ? magazineBackLayerImage.transform : backLayerImage.transform;
            // Move from the end so inserting after the anchor works from either side.
            magazine.SetAsLastSibling();
            magazine.SetSiblingIndex(behind.GetSiblingIndex() + 1);
        }

        void MagRemoveButton()
        {
            magSyncIgnoreTime = info.magazineAnimationTime;
            shouldUpdateMagazineCount = true;
            gun.RemoveMag();
        }

        private void HandleBandolier()
        {
            if (!info.HasBandolier)
            {
                HideBandolier();
                return;
            }
            Item tmp = body.GetWearableBySlotID("bandolier");
            if (null == tmp || !tmp.TryGetComponent<Container>(out bandolier))
            {
                HideBandolier();
                return;
            }
            ammoSelector.gameObject.SetActive(!Plugin.standalone);
            bandolierBase.gameObject.SetActive(true);
            if (!shouldntRefreshBandolierCount)
            {
                int ammoInBand = CountAllSpecificIdInContainerWithOffsetOfOne(bandolier.transform, info.ammos[info.dCurrentAmmo]);
                if (holding != null && holding.id == info.ammos[info.dCurrentAmmo] &&
                    holding.transform.parent == bandolier.transform)
                    ammoInBand--;
                shouldntRefreshBandolierCount = true;
                for (int i = 1; i < 23; i ++)
                {
                    if (i >= ammoInBand)
                        ptrs[i].sprite = ptrBlank;
               else     ptrs[i].sprite = info.ammosInPtr[info.dCurrentAmmo];
                }
            }
        }

        private void HideBandolier()
        {
            ammoSelector.gameObject.SetActive(false);
            bandolierBase.gameObject.SetActive(false);
            ammoSelectWindow.gameObject.SetActive(false);
            receiverTrigger.gameObject.SetActive(false);
            bandolier = null;
            handIsInBandolier = false;
            pointerOverAmmoSelectionArea = false;
            shouldntRefreshBandolierCount = false;
            holding = null;
            if (holdingInMinigame != null)
                UnityEngine.Object.Destroy(holdingInMinigame);
        }

        void HandleFannyPack()
        {
            var pouch = info.canUseFannyPack ? body.GetWearableBySlotID("torsofront") : null;
            bool traumaRig = pouch != null && pouch.id == "traumarig";
            bool hasPouch = traumaRig || pouch != null && pouch.id == "fannypack";
            fannyPack.SetActive(hasPouch);
            if (!hasPouch)
            {
                EndMagazineDrag();
                ClearStagedMagazine();
                visiblePouchMagazines.Clear();
                ClearPouchMagazines();
                UpdateFannyPackZip();
                return;
            }
            if (traumarigBackground.gameObject.activeSelf != traumaRig)
                shouldUpdateMagazineCount = true;
            fannyPackImage.sprite = traumaRig ? traumarigForegroundSprite : fannyPackSprite;
            fannyPackZip.gameObject.SetActive(!traumaRig);
            traumarigBackground.gameObject.SetActive(traumaRig);
            UpdateFannyPackZip();

            if (windowAlpha <= 0f || magazineDragTrigger.gameObject.activeSelf)
                return;
            if (stagedMagazineItem != null && stagedMagazineItem.transform.parent != pouch.transform)
                ClearStagedMagazine();
            int firstIndex = traumaRig ? info.maximumMagazines / -2 : 0;
            // A host response can change the pouch after the drag has already ended.
            if (!CollectPouchMagazines(pouch.transform, Mathf.Max(1, info.maximumMagazines - firstIndex)) && !shouldUpdateMagazineCount)
                return;
            RefreshPouchMagazines(traumaRig);
        }

        private void RefreshPouchMagazines(bool traumaRig)
        {
            shouldUpdateMagazineCount = false;
            float startX = traumaRig
                ? info.traumarigMagazinesStartXPosition ?? info.magazinesStartXPosition - info.magazinesOffset
                : info.fannyPackMagazinesStartXPosition ?? info.magazinesStartXPosition;
            float startY = traumaRig
                ? info.traumarigMagazinesStartYPosition ?? info.magazinesStartYPosition
                : info.fannyPackMagazinesStartYPosition ?? info.magazinesStartYPosition;

            ClearPouchMagazines();

            for (int rowIndex = 0; rowIndex < visiblePouchMagazines.Count; rowIndex++)
            {
                Item it = visiblePouchMagazines[rowIndex];
                Sprite sprite = info.magazineSprites[it.id];
                Image transistor = new GameObject("FannyPackMagazine").AddComponent<Image>();
                transistor.transform.SetParent(fannyPack.transform);
                if (info.resizeMagazine)
                {
                    transistor.GetComponent<RectTransform>().sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height);
                    transistor.transform.localScale = new Vector3((1.25f/2560f)*Screen.width, (1.25f/1440f)*Screen.height);
                }
           else     transistor.transform.localScale = new Vector3((1f/2560f)*Screen.width, (1f/1440f)*Screen.height);
                float rowOffset = rowIndex * info.magazinesOffset;
                if (traumaRig && info.traumarigDoublePairSpacing)
                    rowOffset += (rowIndex / 2) * info.magazinesOffset;
                transistor.transform.localPosition = new Vector3(
                    (startX + rowOffset) * Screen.width,
                    startY * Screen.height);
                transistor.sprite = sprite;
                transistor.alphaHitTestMinimumThreshold = 0.1f;
                MagazineScript magazine = transistor.gameObject.AddComponent<MagazineScript>();
                magazine.it = it;
                if (it == pendingJump)
                {
                    magazine.Jump();
                    pendingJump = null;
                }
                placedMagazines.Add(transistor);

                if (null != info.ammosInMagazine)
                {
                    string ammo = bulletToShow(it);
                    if (!string.IsNullOrEmpty(ammo))
                    {
                        int index = Array.IndexOf(info.ammos, ammo);
                        if (-1 != index)
                        {
                            Image ammoFillup = new GameObject("FannyPackMagazineFillup").AddComponent<Image>();
                            ammoFillup.transform.SetParent(transistor.transform);
                            ammoFillup.transform.localScale = Vector3.one;
                            ammoFillup.transform.localPosition = Vector3.zero;
                            if (info.resizeMagazine)
                                ammoFillup.GetComponent<RectTransform>().sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height);
                            ammoFillup.sprite = info.ammosInMagazine[it.id][index];
                            ammoFillup.raycastTarget = false;
                        }
                   else     UnityEngine.Debug.LogWarning($"[NewFirearms] Magazine {it.id} doesnt have a ammo fillup for {ammo}");
                    }
                }
            }

            fannyPackImage.transform.SetAsLastSibling();
            fannyPackZip.transform.SetAsLastSibling();
        }

        private bool CollectPouchMagazines(Transform pouch, int limit)
        {
            visiblePouchMagazines.Clear();
            if (info.magazineSprites != null)
            {
                for (int i = 0; i < pouch.childCount && visiblePouchMagazines.Count < limit; i++)
                {
                    if (pouch.GetChild(i).TryGetComponent<Item>(out var item) && item != stagedMagazineItem &&
                        info.magazineSprites.ContainsKey(item.id))
                        visiblePouchMagazines.Add(item);
                }
            }

            if (placedMagazines.Count != visiblePouchMagazines.Count) return true;
            for (int i = 0; i < visiblePouchMagazines.Count; i++)
                if (placedMagazines[i] == null || placedMagazines[i].GetComponent<MagazineScript>().it != visiblePouchMagazines[i])
                    return true;
            return false;
        }

        private void ClearPouchMagazines()
        {
            if (placedMagazines.Count == 0) return;
            foreach (Image icon in placedMagazines)
                if (icon != null)
                    UnityEngine.Object.Destroy(icon.gameObject);
            placedMagazines.Clear();
            MagazineScript.currentlyHovering = null;
        }

        public void SpinBandolied()
        {
            if (bandolierIsSpinning)
                return;
            StartCoroutine(_SpinBandolied());
            bandolierIsSpinning = true;
        }

        private IEnumerator _SpinBandolied()
        {
            float timer = 0f;
            ptrBase.transform.localPosition = Vector3.zero;
            while (0.2f > timer)
            {
                ptrBase.transform.localPosition += new Vector3((-150f/2560f)*Screen.width * Time.deltaTime, 0f, 0f);
                timer += Time.deltaTime;
                yield return null;
            }
            shouldntRefreshBandolierCount = false;
            ptrBase.transform.localPosition = Vector3.zero;
            bandolierIsSpinning = false;
            Update();
        }

        public void CreateCasing(int index, Sprite spriteOverride = null)
        {
            coverChange = 1;
            if (info == null) return;
            Sprite sprite = spriteOverride;
            if (sprite == null)
            {
                if (info.casingsSprite == null || index + 1 < 0 || index + 1 >= info.casingsSprite.Length)
                    return;
                sprite = info.casingsSprite[index + 1];
            }
            Vector3 gunPosition = new Vector3(info.casingXPosition, info.casingYPosition);
            Vector3 spawnPosition = maskBase.transform.InverseTransformPoint(gunBase.transform.TransformPoint(gunPosition));
            Casing.Create(sprite, spawnPosition);
        }

        public void SliderClickDown()
            => SliderClickDown(handPos);

        internal bool IsSliderOpeningBlocked => info != null && info.locksSliderOnSafety &&
            gun != null && !gun.IsRacked() && gun.CurrentFireMode() == 0;

        internal bool UsesOpenBolt => gun?.UsesOpenBolt == true;

        internal float ClampSliderForSafety(float position)
        {
            if (!IsSliderOpeningBlocked) return position;
            float stop = SliderRange.Clamp(info.unrackedToRacked,
                info.sliderMinimumPosition, info.sliderMaximumPosition);
            return SliderRange.Clamp(position, stop, info.sliderMaximumPosition);
        }

        private void TryToggleFireMode()
        {
            if (!active || hiden || hiding || automatedHandAction || IsAnyGameUIOpen() ||
                !PlayerCamera.main.body.conscious) return;
            if (info.locksSliderOnSafety && (gun.IsRacked() || holdsSlide || !IsSliderClosed())) return;
            gun.ToggleFireMode();
            PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Click);
            EventSystem.current.SetSelectedGameObject(null);
        }

        private bool IsSliderClosed()
        {
            float tolerance = Mathf.Max(0.001f,
                Mathf.Abs(info.sliderMaximumPosition - info.sliderMinimumPosition) * 0.001f);
            if (info.rackByRotation && !info.mosynStyleRack)
                return Mathf.Abs(Mathf.DeltaAngle(BoltSlider.localEulerAngles.z,
                    info.unrackedIdlePosition)) <= tolerance;
            Vector3 position = BoltSlider.localPosition;
            return Mathf.Abs(position.x - info.unrackedIdlePosition) <= tolerance &&
                (!info.mosynStyleRack || Mathf.Abs(sliderFrontImage.transform.localPosition.y) <= tolerance);
        }

        private void SliderRightClick(Vector2 pointer)
        {
            if (!active || hiden || hiding || automatedHandAction || holdsSlide || supportGripHeld ||
                IsAnyGameUIOpen()) return;
            if (info.sliderRightClickFireToggle)
            {
                TryToggleFireMode();
            }
            else if (info.grabOnSlider)
                BeginSupportGrip(pointer);
        }

        internal void SliderClickDown(Vector2 grabPosition, Transform grip = null)
        {
            if (supportGripHeld) return;
            handPos = grabPosition;
            handTransform.position = grabPosition;
            handVelocity = Vector2.zero;
            holdsSlide = true;
            sliderHoldOffset = sliderFrontImage.transform.localPosition;
            onBeginHoldSlide = gunBase.transform.InverseTransformPoint(handPos);
            BeginSliderPull(grip);
            if (info.mosynStyleRack) BeginMosynDrag();
        }

        public void BandolierClickDown()
        {
            if (!info.HasBandolier || bandolier == null || !bandolierBase.gameObject.activeSelf) return;
            if (Input.GetKeyDown(KeyCode.Mouse1))
                return;
            holding = TryGetItemFromContianerById(bandolier.transform, info.ammos[info.dCurrentAmmo]);
            if (null == holding)
                return;
            ptrs[1].sprite = ptrBlank;
            PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.MiniClick);
            ignoreNextMouseKey = true;
            handImage.sprite = MinigameBase.main.handSprites[3];
            holdingInMinigame = new GameObject("HoldingAmmo");
            // A child Image always draws over its parent's hand Image.
            holdingInMinigame.transform.SetParent(handTransform.parent, false);
            holdingInMinigame.transform.SetSiblingIndex(handTransform.GetSiblingIndex());
            Image holdingInMinigameImage = holdingInMinigame.AddComponent<Image>();
            holdingInMinigameImage.sprite = info.ammosInHand[info.dCurrentAmmo];
            holdingInMinigameImage.raycastTarget = false;
            holdingInMinigameImage.preserveAspect = true;
            holdingInMinigameImage.rectTransform.sizeDelta = new Vector2(80f, 160f);
            UpdateHeldAmmoTransform();
            receiverTrigger.gameObject.SetActive(true);
            handIsInBandolier = true;
        }

        private void UpdateHeldAmmoTransform()
        {
            if (holdingInMinigame == null) return;
            Transform held = holdingInMinigame.transform;
            // The ammo offset is relative to the hand rect's center, not its fingertip pivot.
            Vector2 gripOffset = handTransform.rect.center + new Vector2(-195f, 600f);
            held.position = handTransform.TransformPoint(gripOffset);
            held.localRotation = handTransform.localRotation;
            // Keep the round's proportions even on a non-16:9 screen.
            float scale = Mathf.Abs(handTransform.localScale.y);
            held.localScale = new Vector3(scale, scale, 1f);
        }

        public void BandolierExitPtr()
        {
            handIsInBandolier = false;
        }

        public void BandolierEnterPtr()
        {
            handIsInBandolier = info.HasBandolier && bandolier != null && bandolierBase.gameObject.activeSelf;
        }

        public static Item TryGetItemFromContianerById(Transform cont, string target)
        {
            foreach (Transform trans in cont)
            {
                if (!trans.TryGetComponent<Item>(out Item it))
                    continue;
                if (it.id != target)
                    continue;
                return it;
            }
            return null;
        }

        public static int CountAllSpecificIdInContainerWithOffsetOfOne(Transform cont, string target)
        {
            int count = 1;
            foreach (Transform trans in cont)
            {
                if (!trans.TryGetComponent<Item>(out Item it))
                    continue;
                if (it.id != target)
                    continue;
                count += 1;
            }
            return count;
        }

        public static int[] CountAllSpecificIdsInContainerFromListToList(Transform cont, string[] arr)
        {
            if (0 == arr.Length)
                return new int[0] { };
            int[] result = new int[arr.Length];
            foreach (Transform trans in cont)
            {
                if (!trans.TryGetComponent<Item>(out Item it))
                    continue;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] == it.id)
                    {
                        result[i] += 1;
                        break;
                    }
                }
            }
            return result;
        }


        public static Dictionary<string, int> CountAllItemsInContainer(Transform cont)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (Transform transgender in cont)
            {
                if (!transgender.TryGetComponent<Item>(out Item it))
                    continue;
                if (result.ContainsKey(it.id))
                    result[it.id] += 1;
           else     result[it.id]  = 1;
            }
            return result;
        }

        public void ReceiverDrop()
        {
            if (null == holding)
                return;
            if (gun.DragOnto(holding))
                SpinBandolied();
       else { // TODO Test MP
                PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Deny);
                holding = null;
            }
        }

        public void HideShow()
        {
            if (supportGripHeld) return;
            if (!hiding)
                StartCoroutine(_HideShow());
            EventSystem.current.SetSelectedGameObject(null);
        }

        public void HandleWindowAlpha()
        {
            if (0f == windowAlpha || 1f == windowAlpha)
            {
                if (lastWindowAlphaWasLimit)
                    return;
                lastWindowAlphaWasLimit = true;
            }
       else     lastWindowAlphaWasLimit = false;
            Color colo = new Color(1f, 1f, 1f, windowAlpha);
            uiImage.color = colo;
            mainImage.color = colo;
            fireModeImage.color = colo;
            sliderFrontImage.color = new Color(1f, 1f, 1f, info.frontSliderInvisble ? 0f : windowAlpha);
            sliderBackImage.color = colo;
            backLayerImage.color = colo;
            magazineBackLayerImage.color = colo;
            barrelImage.color = colo;
            rackedSpecific.color = colo;
            hideShowButton.color = colo;
            liveRoundCounter.alpha = windowAlpha;
            ammoSelector.color = colo;
            ammoSelectWindow.color = colo;
            ammoIcon.color = colo;
            bandolierBase.color = colo;
            bandolierFront.color = colo;
            ammoSelectCursor.color = colo;
            fannyPackImage.color = colo;
            fannyPackZip.color = colo;
            traumarigBackground.color = colo;
            laserImage.color = colo;
            coverImage.color = colo;
            foreach (Image i in ptrs)
                i.color = colo;
            foreach (Image i in placedMagazines)
            {
                if (i == null) continue;
                i.color = colo;
                if (0 < i.transform.childCount)
                {
                    i.transform.GetChild(0).GetComponent<Image>().color = colo;
                }
            }
            if (null != insertedMagazine)
                insertedMagazine.color = colo;
            if (null != stagedMagazineImage)
                stagedMagazineImage.color = colo;
        }

        private IEnumerator _HideShow()
        {
            hiding = true;
            try
            {
                Vector3 target;
                if (hiden)
                    target = new Vector3(0f, +(1255f/1440f)*Screen.height, 0f);
                else     target = new Vector3(0f, -(1255f/1440f)*Screen.height, 0f);
                float timer = 0f;
                while (0.2f > timer)
                {
                    uiBase.transform.localPosition += target * Time.deltaTime;
                    timer += Time.deltaTime;
                    yield return null;
                }
                if (hiden)
                {
                    uiBase.transform.localPosition = new Vector3(0f, -415f, 0f);
                    hideShowButton.sprite = hideSprite;
                }
                else {
                    uiBase.transform.localPosition = new Vector3(0f, -666f, 0f);
                    hideShowButton.sprite = showSprite;
                }
                hiden = !hiden;
            }
            finally
            {
                shouldntRefreshBandolierCount = false;
                hiding = false;
            }
        }

        private static bool IsCutsceneOrEnding()
            => NativeGameFeatures.IsCutsceneActive() ||
                PlayerCamera.main != null && PlayerCamera.main.endScreen != null &&
                PlayerCamera.main.endScreen.gameObject.activeInHierarchy;

        public static bool IsAnyGameUIOpen()
        {
            if (IsCutsceneOrEnding()) return true;
            if (ConsoleScript.instance != null && ConsoleScript.instance.active)
            {
                return true;
            }
            PlayerCamera main = PlayerCamera.main;
            if (main != null)
            {
                if (main.woundView != null && main.woundView.activeSelf)
                {
                    return true;
                }
                if (main.craftingPanel != null && main.craftingPanel.activeSelf)
                {
                    return true;
                }
                if (main.tradeMenu != null && main.tradeMenu.activeSelf)
                {
                    return true;
                }
                if (main.radialOpen)
                {
                    return true;
                }
            }
            if (MinigameBase.main != null && MinigameBase.main.currentMinigame != null)
            {
                return true;
            }
            return PauseHandler.main != null && PauseHandler.main.isPaused;
        }

        private void HandleAmmoSelection()
        {
            bool canSelectAmmo = ammoSelector.gameObject.activeSelf;
            bool selectionWindowOpen = canSelectAmmo &&
                Input.GetKey(KeyCode.Mouse1) &&
                pointerOverAmmoSelectionArea;
            ammoSelectWindow.gameObject.SetActive(selectionWindowOpen);
            if (!canSelectAmmo || 0f == Input.mouseScrollDelta.y || info.ammos.Length < 2)
                return;

            int direction = Input.mouseScrollDelta.y > 0f ? 1 : -1;
            int nextAmmo = (info.dCurrentAmmo + direction + info.ammos.Length) % info.ammos.Length;
            SetAmmoType((ushort)nextAmmo);
        }

        private void AddAmmoSelectionPointerTracking(Image image)
        {
            EventTrigger trigger = image.gameObject.AddComponent<EventTrigger>();
            EventTrigger.Entry pointerEnterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            pointerEnterEntry.callback.AddListener(_ => pointerOverAmmoSelectionArea = true);
            trigger.triggers.Add(pointerEnterEntry);

            EventTrigger.Entry pointerExitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            pointerExitEntry.callback.AddListener(data => UpdateAmmoSelectionPointerState(data as PointerEventData));
            trigger.triggers.Add(pointerExitEntry);
        }

        private void UpdateAmmoSelectionPointerState(PointerEventData eventData)
        {
            if (null == eventData)
            {
                pointerOverAmmoSelectionArea = false;
                return;
            }

            GameObject pointerTarget = eventData.pointerCurrentRaycast.gameObject;
            pointerOverAmmoSelectionArea = null != pointerTarget &&
                (pointerTarget.transform == ammoSelector.transform ||
                pointerTarget.transform.IsChildOf(ammoSelector.transform) ||
                pointerTarget.transform == ammoSelectWindow.transform ||
                pointerTarget.transform.IsChildOf(ammoSelectWindow.transform));
        }

        public void SetAmmoType(ushort index)
        {
            if (index >= info.ammos.Length)
                throw new Exception("[GunMinigame] Requested ammo index is out of bountry! :tourniqet:");
            info.dCurrentAmmo = index;
            ammoIcon.sprite = info.ammosIcons[info.dCurrentAmmo];
            ammoSelectCursor.transform.localPosition = ammoSelectAmmo[index].transform.localPosition;
            shouldntRefreshBandolierCount = false;
            HandleBandolier();
            PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.MiniClick);
            EventSystem.current.SetSelectedGameObject(null);
        }

        internal void EndMagazineDrag()
        {
            if (magazineDragTrigger == null || !magazineDragTrigger.gameObject.activeSelf)
                return;
            magazineDragTrigger.gameObject.SetActive(false);
            MagazineDragTrigger.isHovering = false;
            shouldUpdateMagazineCount = true;
        }

        private void HandleCover()
        {
            if (null == info.coverAnimation || 0 == coverChange)
                return;

            if (coverTimer < info.coverSpeed)
            {
                coverTimer += Time.deltaTime;
                return;
            }

            coverTimer = 0f;
            coverIndex += coverChange;

            if ((1 == coverChange && info.coverAnimation.Length <= coverIndex) || (-1 == coverChange && 0 >= coverIndex))
                coverChange = 0;
       else     coverImage.sprite = info.coverAnimation[coverIndex];
        }
    }

    internal sealed class MinigameMenuInputFilter : MonoBehaviour, ICanvasRaycastFilter
    {
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
            => PlayerCamera.main != null && PlayerCamera.main.body != null && !MinigameManager.IsAnyGameUIOpen();
    }

    public class ImageHoverror : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public void OnPointerEnter(PointerEventData eventData)
        {
            MinigameManager.GetOrAddInstance().handIsHovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            MinigameManager.GetOrAddInstance().handIsHovered = false;
        }
    }

    public class AlphaRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
    {
        private Image myImage;
        private const float minimumAlpha = 0.1f;

        void Awake()
        {
            myImage = GetComponent<Image>();
        }

        public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
        {
            // Missing optional masks must not intercept the entire gun window.
            if (myImage == null || myImage.sprite == null) return false;

            // Convert screen point to local position on the RectTransform
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                myImage.rectTransform, sp, eventCamera, out localPoint);

            // Convert local position to texture coordinate space (0 to 1)
            Rect rect = myImage.rectTransform.rect;
            float x = (localPoint.x - rect.x) / rect.width;
            float y = (localPoint.y - rect.y) / rect.height;

            try
            {
                // Read the pixel alpha directly from the sprite texture
                Texture2D tex = myImage.sprite.texture;

                // Convert normalized coordinates to pixel coordinates
                int pixelX = Mathf.FloorToInt(x * tex.width);
                int pixelY = Mathf.FloorToInt(y * tex.height);

                Color pixelColor = tex.GetPixel(pixelX, pixelY);

                // If alpha is below your threshold, return false so the ray passes through
                return pixelColor.a >= minimumAlpha;
            }
            catch
            {
                // Fallback if the texture is not readable
                return true;
            }
        }
    }

    public class RotatingSlider : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        MinigameManager minigame;

        private RectTransform rectTransform;
        private float currentTrackedAngle = 0f;
        private float lastPointerAngle = 0f;

        bool dragged;
        public bool automated;

        void Awake()
        {
            minigame = MinigameManager.GetOrAddInstance();
            rectTransform = GetComponent<RectTransform>();

            // Start the tracked angle at whatever the object is set to in the editor
            currentTrackedAngle = rectTransform.localEulerAngles.z;

            // Fix Unity's 0-360 angle system to handle negative numbers nicely
            if (currentTrackedAngle > 180f) currentTrackedAngle -= 360f;
        }

        void Update()
        {
            if (automated)
                return;
            if (dragged)
            {
                if (!minigame.holdsSlide || MinigameManager.IsAnyGameUIOpen())
                {
                    dragged = false;
                    minigame.ReleaseSliderPull();
                    return;
                }
                if (!(minigame.info.lockOpen && !minigame.gun.IsRacked()))
                    UpdateDrag();
                if (!minigame.SliderDragBlocked) return;
            }

            bool racked = minigame.gun.IsRacked();
            float target = racked ? minigame.info.rackedIdlePosition : minigame.info.unrackedIdlePosition;
            float angle = SliderAnimation.MoveAngle(minigame.BoltSlider.localEulerAngles.z, target, Time.deltaTime);
            minigame.SetSliderAngle(angle, driven: false);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (!minigame.holdsSlide) minigame.SliderClickDown(eventData.position);
            if (!minigame.holdsSlide) return;
            // Find where the pointer is relative to the center when the drag first starts
            lastPointerAngle = GetPointerAngle();
            float idle = !minigame.info.independentFrontSlider && minigame.gun.IsRacked()
                ? minigame.info.rackedIdlePosition : minigame.info.unrackedIdlePosition;
            currentTrackedAngle = idle + Mathf.DeltaAngle(idle, rectTransform.localEulerAngles.z);
            dragged = true;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (null != eventData && eventData.button != PointerEventData.InputButton.Left) return;
            dragged = false;
            minigame.holdsSlide = false;
            minigame.ReleaseSliderPull();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (dragged && minigame.holdsSlide && !MinigameManager.IsAnyGameUIOpen())
                if (!(minigame.info.lockOpen && !minigame.gun.IsRacked()))
                    UpdateDrag();
        }

        // TODO Today i couldnt sleep properply, i kept thinking why UpdateDrag() is called twice per frame :tourniqet:
        private void UpdateDrag()
        {
            if (minigame.SliderDragBlocked)
            {
                lastPointerAngle = GetPointerAngle();
                currentTrackedAngle = minigame.info.unrackedIdlePosition +
                    Mathf.DeltaAngle(minigame.info.unrackedIdlePosition, rectTransform.localEulerAngles.z);
                return;
            }
            Vector2 previousGrip = minigame.SliderGripPoint;
            // 1. Get the new angle of the pointer
            float currentPointerAngle = GetPointerAngle();

            // 2. Find out how much the pointer moved since the last frame
            float angleDelta = Mathf.DeltaAngle(lastPointerAngle, currentPointerAngle);

            // 3. Add that movement to our total tracked angle and clamp it
            currentTrackedAngle += angleDelta;
            currentTrackedAngle = SliderRange.Clamp(currentTrackedAngle, minigame.info.sliderMinimumPosition, minigame.info.sliderMaximumPosition);
            currentTrackedAngle = minigame.ClampSliderForSafety(currentTrackedAngle);

            bool racked = minigame.gun.IsRacked();
            if (!(minigame.UsesOpenBolt && racked) && !minigame.IsSliderOpeningBlocked && SliderRange.ShouldToggle(currentTrackedAngle, racked, minigame.info.sliderMinimumPosition, minigame.info.sliderMaximumPosition, minigame.info.unrackedToRacked, minigame.info.rackedToUnracked))
            {
                minigame.gun.Rack();
                if (minigame.info.lockOpen)
                    OnEndDrag(null);
            }

            // 4. Apply the safe, limited angle to the UI element
            minigame.SetSliderAngle(currentTrackedAngle, driven: true);
            minigame.AddSliderImpulse(minigame.SliderGripPoint - previousGrip);

            // 5. Save the current pointer angle for the next frame
            lastPointerAngle = currentPointerAngle;
        }

        // Helper method to find the angle between the UI center and the mouse/finger
        private float GetPointerAngle()
        {
            Vector2 pointer = minigame.gunBase.transform.InverseTransformPoint(minigame.SliderPointer);
            Vector2 direction = pointer - (Vector2)rectTransform.localPosition;
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }

        private void OnDisable()
        {
            dragged = false;
            automated = false;
            if (minigame != null)
            {
                minigame.holdsSlide = false;
                minigame.ReleaseSliderPull();
            }
            currentTrackedAngle = 0f;
            lastPointerAngle = 0f;
            rectTransform.localRotation = Quaternion.identity;
        }
    }

}
