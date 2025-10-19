using Fusion;
using Helpers.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Character : NetworkBehaviour
{
	[Header("References")]
	[SerializeField] private NavmeshController nmc;
	[SerializeField] private Inventory inventory;
	[SerializeField] private CharacterVisual visual;
    [SerializeField] private Transform shadow;
    [SerializeField] private Transform combatTrigger;
	[SerializeField] private PlayerCircle playerCircle;
    [SerializeField] private Transform uiPoint;
    [SerializeField] public LevelSystem playerLevel;

    [HideInInspector] public bool JumpDisabled = false;
    private LevelBase levelSystem;

    int timesJumped = 0;

    [SerializeField] private float swimVisualOffset = -1.8f; // Tune this value to match head height
    private bool canCheckGround = false;
    [field: SerializeField] public Transform CenterPoint { get; private set; }
	[field: SerializeField] public Transform InteractionPoint { get; private set; }

	[field: Header("Stats")]
	[field: SerializeField] public float InteractionRadius { get; private set; }
	[field: SerializeField] public float MovementSpeed { get; private set; }

	[field: Header("Networked Properties")]
	[Networked, OnChangedRender(nameof(NicknameChanged))] public NetworkString<_16> Nickname { get; set; }
	[Networked, OnChangedRender(nameof(VisualDataChanged))] public VisualData VisualData { get; set; }
	
	[Networked, Capacity(8)] public NetworkLinkedList<Equipment> Equipments { get; }
	[Networked, OnChangedRender(nameof(EquipmentIndexChanged))] public byte EquipmentIndex { get; set; }

    public Equipment ActiveEquipment => Equipments.Get(EquipmentIndex);

	public Transform HoldPoint => visual.holdPoint;
	public CharacterVisual CharacterVisual => visual;
	public Transform CharacterShadow => shadow;
    public Transform CombatTrigger => combatTrigger;
	public PlayerCircle PlayerCircle => playerCircle;
    public Animator Animator => CharacterVisual.animator;

	[Networked] public TickTimer UnlockInputTimer { get; set; }
	[Networked] public Angle BearingTarget { get; set; }
	[Networked] public bool IsInputLocked { get; set; }
	private PlayerInput prevInput;
	private WorldUIText nicknameUI = null;
    private WorldUIText playerLevelText = null;
    private EquipmentWheel equipmentWheel = null;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpCooldown = 1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    private Vector3 jumpDirection;
    [Networked] public bool IsSwimming { get; set; }
    [Header("Swim Settings")]
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private Transform swimCheck;
    
    [SerializeField] private float swimCheckRadius = 0.3f;
	private float swimBobTimer = 0f;
	private float swimBobOffset = 0f;
	[SerializeField] private float swimBobAmplitude = 0.06f;
	[SerializeField] private float swimBobFrequency = 1.5f;
    [Networked] private TickTimer JumpCooldownTimer { get; set; }
    [Networked] private bool IsJumping { get; set; }

    [SerializeField] private LayerMask iceLayer;
    public override void Spawned()
	{
		if (Object.HasInputAuthority && Object.HasStateAuthority)
		{
			Nickname = string.IsNullOrWhiteSpace(LocalData.nickname) ? $"Player{UnityEngine.Random.Range(1000, 10000)}" : LocalData.nickname;
			VisualData = LocalData.visualData;

			equipmentWheel = Instantiate(ResourcesManager.instance.equipmentWheelPrefab, InterfaceManager.instance.worldCanvas.transform);
			equipmentWheel.Initialize(this);

			inventory.OnItemAdded += InventoryChanged;
			inventory.OnItemRemoved += InventoryChanged;
            
			nmc.SetMovementSpeed(MovementSpeed);
            nmc.SetGroundLayer(groundLayer);

            InterfaceManager.instance.questHandler.Init(inventory);

            levelSystem = new LevelBase();
            playerLevel.Initialize(this);

            Level = playerLevel.OverallLevel; // Initial sync

            //levelSystem.Initialize(this); // Pass self-reference
         //   levelSystem.OnLevelUp += HandleLevelUp;
            levelSystem.OnXPChanged += UpdateXPUI;

        }
        else
		{
			nicknameUI = Instantiate(
                original: ResourcesManager.instance.worldUITextPrefab,
                parent: InterfaceManager.instance.worldCanvas.transform);

        }
		
		//this is set here so both players can see their own level + others
			playerLevelText = Instantiate(
				original: ResourcesManager.instance.worldUITextPrefab,
				parent: InterfaceManager.instance.worldCanvas.transform);

        NicknameChanged();
		VisualDataChanged();

        InterfaceManager.instance.timesJumped.text = timesJumped.ToString();
	}
    //private void HandleLevelUp(int newLevel)
    //{
    //    Level += newLevel;
    //    LevelUpPoints += 1;
    //    LevelUp();
    //    Debug.Log($"Character reached level {newLevel}");
    //}

    private void UpdateXPUI()
    {
        // Update your UI or feedback system
    }

    void InventoryChanged(InventoryItem item)
	{
		if (item == ResourcesManager.instance.moneyItem)
		{
			InterfaceManager.instance.PrintCurrency(inventory);
		}
	}
    private bool IsAirborne()
    {
        float groundY = nmc.GetGroundHeight();
        return transform.position.y > groundY + 0.05f; // Small buffer to avoid false positives
    }
    public override void Render()
    {
        if (Object.HasInputAuthority)
        {
            CameraController.SetTarget(transform.position);
        }

        Animator.SetFloat("Movement", nmc.Speed / MovementSpeed);

        Vector3 targetPos = transform.position;

        if (IsSwimming && !IsJumping && !IsAirborne())
        {
            swimBobTimer += Time.deltaTime * swimBobFrequency;
            float targetOffset = Mathf.Sin(swimBobTimer) * swimBobAmplitude;
            swimBobOffset = Mathf.Lerp(swimBobOffset, targetOffset, Time.deltaTime * 5f);

            targetPos.y += swimVisualOffset + -swimBobOffset;
			playerCircle.StopBlinking();
            if (targetPos.y <= targetOffset)
            {
                Animator.SetBool("Swimming", true);
            }
            
        }
        else
        {
            swimBobOffset = 0f;
            swimBobTimer = 0f;
            playerCircle.StartBlinking();
            Animator.SetBool("Swimming", false);
        }

        visual.transform.position = Vector3.Lerp(visual.transform.position, targetPos, 4.5f * Time.deltaTime);
		shadow.transform.position = visual.transform.position;
		combatTrigger.transform.position = visual.transform.position;
		
    }
    public override void FixedUpdateNetwork()
	{
        bool waterBelow = Physics.Raycast(groundCheck.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit waterHit, 5f, waterLayer);
        bool groundBelow = Physics.Raycast(groundCheck.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit groundHit, 2f, groundLayer);

        if (waterBelow && !groundBelow && IsAirborne())
        {
            Vector3 targetPos = transform.position;
            targetPos.y += swimVisualOffset + -swimBobOffset;
            Animator.SetBool("Swimming", true);
        }
        if (GetInput(out PlayerInput input))
		{
            bool isGrounded = IsGrounded();

            bool iceBelow = Physics.Raycast(groundCheck.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit iceHit, 2f, iceLayer);

            LayerMask bridge = LayerMask.GetMask("Bridge"); // Adjust as needed
            bool bridgeAbove = Physics.Raycast(
                groundCheck.position + Vector3.up * 0.1f,
                Vector3.down,
                out RaycastHit bridgeHit,
                2f,
                bridge
            );
            if (jumptimer >= 0)
            {
                canCheckGround = false;
                jumptimer -= Time.deltaTime;
            }
            if (jumptimer <= 0f && IsJumping)
            {
                canCheckGround = true;
            }
            if (iceBelow && IsSwimming)
            {
                IsSwimming = false;
            }
            //Odd as it may seem I need this logic. The character swims on bridges without this code.
            if (IsSwimming && bridgeAbove)
            {
                IsSwimming = true;
            }
            else if (!IsSwimming)
            {
                // Ignore bridgeAbove entirely
                bridgeAbove = false;
            }


            bool standingOnWater = waterBelow && (!groundBelow || groundHit.distance > waterHit.distance + 0.05f);
            bool standingOnIce = iceBelow && (!groundBelow || groundHit.distance > iceHit.distance + 0.05f);
            if(standingOnIce)
            {
                standingOnWater = false;
                IsSwimming = false;
            }
            if (standingOnWater && !IsSwimming)
            {
                IsSwimming = true;
                nmc.IsSwimming = true;
                nmc.EnableMovement(); // Ensure movement is allowed
                Debug.Log("Standing on water — slow walk mode");
            }
            else if (!standingOnWater && IsSwimming && !bridgeAbove)
            {
                IsSwimming = false;
                nmc.IsSwimming = false;
                Debug.Log("Left water surface");
            }

            if (input.JumpPressed(prevInput)
                && IsGrounded()
                && !IsSwimming
                && JumpCooldownTimer.ExpiredOrNotRunning(Runner)
                && !JumpDisabled)
            {
                Jump();
                jumpDirection = input.GetMoveVector().normalized * MovementSpeed;
            }

            if (IsJumping && (IsGrounded() || standingOnWater) && canCheckGround)
            {
                IsJumping = false;
                IsInputLocked = false; // Unlock input
                nmc.EnableMovement();
                SetAnimation("Idle");
                Debug.Log("Landed — jump ended");
            }

           if (!IsInputLocked)
{
    float yaw = nmc.GetLookRotation();
    yaw = (float)MathUtil.DampAngle(yaw, (float)BearingTarget, 20f);
    nmc.SetLookRotation(yaw);
}

			if (UIScreen.activeScreen == InterfaceManager.instance.inventoryHandler.screen)
			{
				bool inventoryButton = input.Inventory;
				input = default;
				input.Inventory = inventoryButton;
			}
			// we still want to tell the controller to move if we're on another screen, but with no input
			else if (UIScreen.activeScreen != InterfaceManager.instance.gameplayHUD)
			{
				nmc.Move();
				return;
			}
			else if (IsInputLocked)
			{
				nmc.Move();
				if (UnlockInputTimer.Expired(Runner)) UnlockInput();
				return;
			}

			if (input.MoveAmount >= 0.01f)
			{
				BearingTarget = Angle.Lerp(BearingTarget, input.MoveDirection, input.MoveAmount * 2f);

			}

            if (input.Equip)
            {
                nmc.Move(); //Still call Move even if no input
            }
            else
            {
                Vector3 moveVector;

                if (IsInputLocked)
                {
                    // Use cached jump direction
                    moveVector = jumpDirection;
                }
                else
                {
                    moveVector = input.GetMoveVector() * MovementSpeed;
                }

                if (IsSwimming)
                {
                    moveVector *= 0.75f;
                    moveVector.y = 0f;
                }

                nmc.Move(moveVector);
            }

            if (input.EquipPressed(prevInput)) 
			{
				// set animation?
				if (equipmentWheel) equipmentWheel.Open();
			}
			else if (input.EquipReleased(prevInput)) 
			{
				// clear animation?
				if (equipmentWheel) equipmentWheel.Close();
			}

			if (input.InventoryPressed(prevInput))
			{
				if (UIScreen.activeScreen == InterfaceManager.instance.inventoryHandler.screen)
				{
					InterfaceManager.instance.inventoryHandler.CloseScreen();
				}
				else if (UIScreen.activeScreen == InterfaceManager.instance.gameplayHUD)
				{
					UIScreen.Focus(InterfaceManager.instance.inventoryHandler.screen);
					InterfaceManager.instance.inventoryHandler.PopulateSlots(InventoryHandler.ContextState.Use, inventory);
				}
			}

			if (input.InteractPressed(prevInput))
			{
				ActiveEquipment.Use(this);
			}

			prevInput = input;
		}
		else
		{
			Debug.LogWarning(Nickname + " missed input " + Runner.Tick, gameObject);
		}


    }
    float jumptimer = 0f;
    private void Jump()
    {
        levelSystem.AddXP(25); // Or whatever amount
        Debug.Log("Jump");
        IsJumping = true;
        JumpCooldownTimer = TickTimer.CreateFromSeconds(Runner, jumpCooldown);

        // Capture movement direction at jump start
        jumpDirection = prevInput.GetMoveVector().normalized * MovementSpeed;

        // Lock input for duration of jump
        //IsInputLocked = true;

        //nmc.DisableMovement();
        nmc.IsJumping = true;
        nmc.VerticalVelocity = jumpForce;
        nmc.swimVelocity = Vector3.zero;

        SetAnimation("Jump");

        timesJumped += 1;
        InterfaceManager.instance.timesJumped.text = timesJumped.ToString();
        //Updates the jumps in the stats screen

        StartJumpTimer();
    }

    void StartJumpTimer()
    {
        jumptimer = 0.75f;
    }
    private bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private bool IsInWater()
    {
        return Physics.CheckSphere(swimCheck.position, swimCheckRadius, waterLayer);
    }

    #region Change Detection

    private void NicknameChanged()
	{
		if (nicknameUI) nicknameUI.Init(Nickname.Value, uiPoint);
	}

    [Networked] public int Level { get; set; }
    [Networked] public float LevelUpPoints { get; set; }
    [Networked] public float HP { get; set; }
    [Networked] public float Damage { get; set; }
    [Networked] public float Defense { get; set; }
    [Networked] public float Speed { get; set; }
    [Networked] public float Accuracy { get; set; }
    [Networked] public float Evasion { get; set; }

    private bool initialized = false;

    public void InitializeFromRace()
    {
        if (initialized) return;

        HP = visual.StartingHP;
        Damage = visual.StartingDamage;
        Defense = visual.StartingDef;
        Speed = visual.StartingSpeed;
        Accuracy = visual.StartingAcc;
        Evasion = visual.StartingEvasion;
        Level = 1;
        LevelUpPoints = 0;

        currentHealth = HP;
        SetInvLevelUI();

        initialized = true;
    }

    public void SetInvLevelUI()
    {
        InterfaceManager i = InterfaceManager.instance;

        if (i != null)
        {
            i.playerNameStat.text = Nickname.ToString();
            i.playerRaceNameStat.text = visual.SelectedRace.ToString();
            i.playerLevelUpPointsStat.text = LevelUpPoints.ToString();
            i.playerHealthStat.text = HP.ToString();
            i.playerLevelStat.text = Level.ToString();
            i.playerDamageStat.text = Damage.ToString();
            i.playerDefenceStat.text = Defense.ToString();
            i.playerSpeedStat.text = Speed.ToString();
            i.playerEvasionStat.text = Evasion.ToString();
            i.playerAccStat.text = Accuracy.ToString();
        }
    }
    public void LevelUpSkills(float HPPercent, float DMGPercent, float DEFPercent, int SpeedFlatNumber, int ACCFlatNumber, int EvasionFlatNumber)
    {
        HP = RoundUpToTwoDecimals(HP * HPPercent);
        Damage = RoundUpToTwoDecimals(Damage * DMGPercent);
        Defense = RoundUpToTwoDecimals(Defense * DEFPercent);

        Speed += SpeedFlatNumber;
        Accuracy += ACCFlatNumber;
        Evasion += EvasionFlatNumber;

        SetInvLevelUI();
    }

    [HideInInspector] public float maxHealth;
    [HideInInspector] public float currentHealth;

    public void FullHealth()
    {
        maxHealth = HP;
        currentHealth = maxHealth;
    }

    public void ApplyDamage(float amount)
    {
        currentHealth -= amount;
    }

    public void RestoreHealth(float amount)
    {
        if (currentHealth + amount > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth += amount;
        }
    }

    public void Revive(float amount)
    {
        //Trigger a Revive Anim or smth

        if (currentHealth + amount > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth += amount;
        }
    }
    private float RoundUpToTwoDecimals(float value)
    {
        return Mathf.Ceil(value * 100f) / 100f;
    }
    private void VisualDataChanged()
	{
		visual.ApplyValues(VisualData);
        InitializeFromRace();
	}


    private void EquipmentIndexChanged(NetworkBehaviourBuffer previous)
	{
		var prevValue = GetPropertyReader<byte>(nameof(EquipmentIndex)).Read(previous);
		Equipments[prevValue].gameObject.SetActive(false);
		Equipments[EquipmentIndex].gameObject.SetActive(true);

        string idleAnimation = Equipments[EquipmentIndex].Data.IdleAnimation;
        if (string.IsNullOrWhiteSpace(idleAnimation))
		{
			Animator.SetFloat("UpperWeightGoal", 0);
		}
		else
		{
			Animator.SetFloat("UpperWeightGoal", 1);
			Animator.Play(idleAnimation, 1, 0);
		}
	}

	#endregion

	public void SetAnimation(string animation)
	{
		Rpc_SetAnimation(animation);
	}

	[Rpc(RpcSources.InputAuthority, RpcTargets.All)]
	void Rpc_SetAnimation(string animation)
	{
		Animator.Play(animation, -1, 0);
	}

    [Rpc(RpcSources.StateAuthority, RpcTargets.InputAuthority)]
    public void RpcOpenCombatUI()
    {
        if (InterfaceManager.instance != null)
        {
            InterfaceManager.instance.combatScreen.gameObject.SetActive(true);
        }
    }


    public void SelectEquipment(EquipmentData data)
	{
		for (byte i = 0; i < Equipments.Count; i++)
		{
			if (Equipments[i].Data == data)
			{
				EquipmentIndex = i;
				break;
			}
		}
	}

	public void LockInput(float lockDuration, Angle? lockedBearing = null)
	{
		UnlockInputTimer = TickTimer.CreateFromSeconds(Runner, lockDuration);
		IsInputLocked = true;
		BearingTarget = lockedBearing ?? nmc.GetLookRotation();
	}

	public void UnlockInput()
	{
		UnlockInputTimer = TickTimer.None;
		IsInputLocked = false;
	}

}