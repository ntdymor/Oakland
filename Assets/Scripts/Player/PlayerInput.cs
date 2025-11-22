using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private Rigidbody cameraTarget;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private new Camera camera;
    [SerializeField] private LayerMask selectableUnitLayers;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] private LayerMask floorLayers;
    [SerializeField] private RectTransform selectionBox;

    [SerializeField][ColorUsage(showAlpha: true, hdr: true)] private Color errorTintColor = Color.red;
    [SerializeField][ColorUsage(showAlpha: true, hdr: true)] private Color errorFresnelColor = new Color(4, 1.7f, 0, 2);

    [SerializeField][ColorUsage(showAlpha: true, hdr: true)] private Color availableToPlaceTintColor = new Color(0.2f, 0.65f, 1, 2);
    [SerializeField][ColorUsage(showAlpha: true, hdr: true)] private Color availableToPlaceFresnelColor = new Color(4, 1.7f, 0, 2);

    


    [SerializeField] private float keyboardPanSpeed = 5;
    [SerializeField] private float zoomSpeed = 1;
    [SerializeField] private float minZoomDistance = 7.5f;
    [SerializeField] private float rotationSpeed = 1;

    [SerializeField] private float mousePanSpeed = 5;
    [SerializeField] private bool enableEdgePan;
    [SerializeField] private float edgePanSize;

    private Vector2 startingMousePosition;

    private BaseCommand activeCommand;
    private GameObject ghostInstance;
    private MeshRenderer ghostRenderer;
    private bool wasMouseDownOnUI;

    private CinemachineFollow cinemachineFollow;
    private float zoomStartTime;
    private float rotationStartTime;
    private Vector3 startingFollowOffset;
    private float maxRotationAmount;

    private HashSet<AbstractUnit> aliveUnits = new HashSet<AbstractUnit>(100);
    private HashSet<AbstractUnit> addedUnits = new HashSet<AbstractUnit>(24);
    private List<ISelectable> selectedUnits = new List<ISelectable>(12);

    private static readonly int TINT = Shader.PropertyToID("_Tint");
    private static readonly int FRESNEL_COLOR = Shader.PropertyToID("_FresnelColor");


    private void Awake()
    {
        if(!cinemachineCamera.TryGetComponent(out cinemachineFollow))
        {
            Debug.Log("Cinemachine Camera did not have the CinemachineFollow. Zoom functionality will not work.");
        }
        startingFollowOffset = cinemachineFollow.FollowOffset;
        maxRotationAmount = Mathf.Abs(cinemachineFollow.FollowOffset.z);

        Bus<UnitSelectedEvent>.OnEvent += HandleUnitSelected;
        Bus<UnitDeselectedEvent>.OnEvent += HandleUnitDeselected;
        Bus<UnitSpawnEvent>.OnEvent += HandleUnitSpawn;
        Bus<CommandSelectionEvent>.OnEvent += HandleActionSelection;
        Bus<UnitDeathEvent>.OnEvent += HandleUnitDeath;
    }

    private void OnDestroy()
    {
        Bus<UnitSelectedEvent>.OnEvent -= HandleUnitSelected;
        Bus<UnitDeselectedEvent>.OnEvent -= HandleUnitDeselected;
        Bus<UnitSpawnEvent>.OnEvent -= HandleUnitSpawn;
        Bus<CommandSelectionEvent>.OnEvent -= HandleActionSelection;
        Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
    }

    private void HandleUnitSelected(UnitSelectedEvent evt)
    {
        if (!selectedUnits.Contains(evt.Unit))
        {
            selectedUnits.Add(evt.Unit);
        }
    }
    private void HandleUnitDeselected(UnitDeselectedEvent evt)
    {
        selectedUnits.Remove(evt.Unit);
    }
    private void HandleUnitSpawn(UnitSpawnEvent evt)
    {
        aliveUnits.Add(evt.Unit);
    }

    private void HandleActionSelection(CommandSelectionEvent evt)
    {
        activeCommand = evt.command;
        if (!activeCommand.requiresClickToActivate)
        {
            ActivateAction(new RaycastHit());
        }
        else if(activeCommand.ghostPrebab != null)
        {
            ghostInstance = Instantiate(activeCommand.ghostPrebab);
            ghostRenderer = ghostInstance.GetComponentInChildren<MeshRenderer>();
        }
    }

    private void HandleUnitDeath(UnitDeathEvent evt)
    {
        selectedUnits.Remove(evt.Unit);
        aliveUnits.Remove(evt.Unit);
    }

    // Update is called once per frame
    private void Update()
    {
        HandlePanning();
        HandleZooming();
        HandleRotation();
        HandleRightClick();
        HandleDragSelect();
        HandleGhost();
    }

    private void HandleDragSelect()
    {
        if(selectionBox == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleMouseDown();
        }
        else if (Mouse.current.leftButton.isPressed && !Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleMouseDrag();
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            HandleMouseUp();
        }
    }

    private void HandleMouseDown()
    {
        selectionBox.sizeDelta = Vector2.zero;
        selectionBox.gameObject.SetActive(true);
        startingMousePosition = Mouse.current.position.ReadValue();
        addedUnits.Clear();
        wasMouseDownOnUI = EventSystem.current.IsPointerOverGameObject();
    }

    private void HandleMouseDrag()
    {
        if(activeCommand != null || wasMouseDownOnUI)
        {
            return;
        }

        Bounds selectionBoxBounds = ResizeSelectionBox();
        foreach (AbstractUnit unit in aliveUnits)
        {
            Vector2 unitPosition = camera.WorldToScreenPoint(unit.transform.position);

            if (selectionBoxBounds.Contains(unitPosition))
            {
                addedUnits.Add(unit);
            }
        }
    }

    private void HandleMouseUp()
    {
        if (!wasMouseDownOnUI && activeCommand == null && !Keyboard.current.shiftKey.isPressed)
        {
            DeselectAllUnits();
        }
        HandleLeftClick();
        selectionBox.gameObject.SetActive(false);
        foreach (AbstractUnit unit in addedUnits)
        {
            unit.Select();
        }
    }

    private void DeselectAllUnits()
    {
        ISelectable[] currentlySelecteUnits = selectedUnits.ToArray();
        foreach (ISelectable selectable in currentlySelecteUnits)
        {
            selectable.Deselect();
        }
    }

    private Bounds ResizeSelectionBox()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        float width = mousePosition.x - startingMousePosition.x;
        float height = mousePosition.y - startingMousePosition.y;

        selectionBox.anchoredPosition = startingMousePosition + new Vector2(width / 2, height / 2);
        selectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));

        return new Bounds(selectionBox.anchoredPosition, selectionBox.sizeDelta);
    }

    private void HandleLeftClick()
    {
        
        if(camera == null)
        {
            return;
        }

        Ray cameraRay = camera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (activeCommand == null
            && Physics.Raycast(cameraRay, out RaycastHit hit, float.MaxValue, selectableUnitLayers)
            && hit.collider.TryGetComponent(out ISelectable selectable))
        {
            selectable.Select();
        }
        else if (activeCommand != null
            && !EventSystem.current.IsPointerOverGameObject()
            && Physics.Raycast(cameraRay, out hit, float.MaxValue, interactableLayers | floorLayers))
        {
            ActivateAction(hit);
        }

    }

    private void ActivateAction(RaycastHit hit)
    {
        if(ghostInstance != null){
            Destroy(ghostInstance);
            ghostInstance = null;
        }

        List<AbstractCommandable> abstractCommandables = selectedUnits
                                            .Where((unit) => unit is AbstractCommandable)
                                            .Cast<AbstractCommandable>()
                                            .ToList();

        for (int i = 0; i < abstractCommandables.Count; i++)
        {
            CommandContext context = new(abstractCommandables[i], hit, i);
            activeCommand.Handle(context);
            
        }
        activeCommand = null;
    }

    private void HandleRightClick()
    {
        if (selectedUnits.Count == 0)
        {
            return;
        }
        Ray cameraRay = camera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Mouse.current.rightButton.wasReleasedThisFrame
            && Physics.Raycast(cameraRay, out RaycastHit hit, float.MaxValue, interactableLayers | floorLayers))
        {
            List<AbstractUnit> abstractUnits = new(selectedUnits.Count);
            foreach (ISelectable selectable in selectedUnits)
            {
                if(selectable is AbstractUnit unit)
                {
                    abstractUnits.Add(unit);
                }
            }
            
            for(int i = 0; i < abstractUnits.Count; i++)
            {
                CommandContext context = new(abstractUnits[i], hit, i);
                foreach (ICommand command in GetAvailableCommands(abstractUnits[i]))
                {                    
                    if(command.CanHandle(context))
                    {
                        command.Handle(context);
                        if (command.isSingleUnitCommand)
                        {
                            return;
                        }
                        break;
                    }
                }
            }
        }
    }

    private List<BaseCommand> GetAvailableCommands(AbstractUnit unit)
    {
        OverrideCommandsCommand[] overrideCommandsCommands = unit.availableCommands.Where(command => command is OverrideCommandsCommand).Cast<OverrideCommandsCommand>().ToArray();

        List<BaseCommand> allAvailableCommands = new();
        foreach (OverrideCommandsCommand overrideCommand in overrideCommandsCommands)
        {
            allAvailableCommands.AddRange(overrideCommand.commands.Where(command => command is not OverrideCommandsCommand));
        }

        allAvailableCommands.AddRange(unit.availableCommands.Where(command => command is not OverrideCommandsCommand));

        return allAvailableCommands;
    }

    private void HandlePanning()
    {
        Vector2 moveAmount = GetKeyboardMoveAmount();
        //moveAmount += GetMouseMoveAmount(); //Annoying during testing... 
        cameraTarget.linearVelocity = new Vector3(moveAmount.x, 0, moveAmount.y);
    }

    private void HandleGhost()
    {
        if(ghostInstance == null)
        {
            return;
        }

        if(Keyboard.current.escapeKey.wasReleasedThisFrame){
            Destroy(ghostInstance);
            ghostInstance = null;
            activeCommand = null;
            return;
        }

        Ray cameraRay = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if(Physics.Raycast(cameraRay, out RaycastHit hit, float.MaxValue, floorLayers))
        {
            ghostInstance.transform.position = hit.point;
            
            bool allRestrictionsPass = activeCommand.AllRestrictionsPass(hit.point);

            Debug.Log(allRestrictionsPass);

            if (allRestrictionsPass)
            {
                ghostRenderer.material.SetColor(TINT, availableToPlaceTintColor);
                ghostRenderer.material.SetColor(FRESNEL_COLOR, availableToPlaceFresnelColor);
            }
            else
            {
                ghostRenderer.material.SetColor(TINT, errorTintColor);
                ghostRenderer.material.SetColor(FRESNEL_COLOR, errorFresnelColor);
            }
            //ghostRenderer.material.SetColor(TINT, allRestrictionsPass ? availableToPlaceTintColor : errorTintColor);
            //ghostRenderer.material.SetColor(FRESNEL_COLOR, allRestrictionsPass ? availableToPlaceFresnelColor : errorFresnelColor);
        }

    }

    private Vector2 GetKeyboardMoveAmount()
    {
        Vector2 moveAmount = Vector2.zero;

        if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
        {
            moveAmount.y += keyboardPanSpeed;
        }
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            moveAmount.x -= keyboardPanSpeed;
        }
        if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
        {
            moveAmount.y -= keyboardPanSpeed;
        }
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            moveAmount.x += keyboardPanSpeed;
        }
        return moveAmount;
    }

    private Vector2 GetMouseMoveAmount()
    {
        Vector2 moveAmount = Vector2.zero;

        if (!enableEdgePan) { return  moveAmount; }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;


        if(mousePosition.x <= edgePanSize) // Left Pan
        {
            moveAmount.x -= mousePanSpeed;
        }

        else if (mousePosition.x >= screenWidth - edgePanSize) // Right Pan
        {
            moveAmount.x += mousePanSpeed;
        }

        if (mousePosition.y >= screenHeight - edgePanSize) // Top Pan
        {
            moveAmount.y += mousePanSpeed;
        }

        else if (mousePosition.y <= edgePanSize) // Bottom Pan
        {
            moveAmount.y -= mousePanSpeed;
        }

        return moveAmount;
    }


    private void HandleZooming()
    {
        if (ShouldSetZoomStartTime())
        {
            zoomStartTime = Time.time;
        }

        Vector3 targetFollowOffset;

        float zoomTime = Mathf.Clamp01((Time.time - zoomStartTime) * zoomSpeed);

        if (Keyboard.current.endKey.isPressed)
        {
            targetFollowOffset = new Vector3(
                    cinemachineFollow.FollowOffset.x,
                    minZoomDistance,
                    cinemachineFollow.FollowOffset.z
                );

        }
        else        {
            targetFollowOffset = new Vector3(
                    cinemachineFollow.FollowOffset.x,
                    startingFollowOffset.y,
                    cinemachineFollow.FollowOffset.z
                );

        }

        cinemachineFollow.FollowOffset = Vector3.Slerp(
            cinemachineFollow.FollowOffset,
            targetFollowOffset,
            zoomTime
        );

    }

    private void HandleRotation()
    {
        if (ShouldSetRotationTime())
        {
            rotationStartTime = Time.time;
        }
        float rotationTime = Mathf.Clamp01((Time.time - rotationStartTime) * rotationSpeed);

        Vector3 targetFollowOffset;

        if (Keyboard.current.pageDownKey.isPressed)
        {
            targetFollowOffset = new Vector3(
                maxRotationAmount,
                cinemachineFollow.FollowOffset.y,
                0
            );
        }
        else if (Keyboard.current.pageUpKey.isPressed)
        {
            targetFollowOffset = new Vector3(
                -maxRotationAmount,
                cinemachineFollow.FollowOffset.y,
                0
            );
        }
        else
        {
            targetFollowOffset = new Vector3(
                startingFollowOffset.x,
                cinemachineFollow.FollowOffset.y,
                startingFollowOffset.z
            );
        }

        cinemachineFollow.FollowOffset = Vector3.Slerp(
            cinemachineFollow.FollowOffset,
            targetFollowOffset,
            rotationTime
        );
    }

    private bool ShouldSetZoomStartTime()
    {
        return Keyboard.current.endKey.wasPressedThisFrame || Keyboard.current.endKey.wasReleasedThisFrame;
    }

    private bool ShouldSetRotationTime()
    {
        return Keyboard.current.pageUpKey.wasPressedThisFrame || Keyboard.current.pageDownKey.wasPressedThisFrame ||
            Keyboard.current.pageUpKey.wasReleasedThisFrame || Keyboard.current.pageDownKey.wasReleasedThisFrame;
    }
}
