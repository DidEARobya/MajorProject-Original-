using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

using TMPro;
using System.Linq.Expressions;
using Unity.VisualScripting;

public enum MouseMode
{
    AREA,
    ROW,
    SINGLE
}
public enum BuildMode
{
    SELECT,
    FLOOR,
    OBJECT,
    CLEAR_FLOOR,
    DESTROY,
    MINE,
    HARVEST,
    SPAWNCHARACTER,
    CANCEL,
    ZONE
}
public class MouseController : MonoBehaviour
{
    public Camera camera;
    public Unity.Cinemachine.CinemachineCamera vCamera;
    Unity.Cinemachine.CinemachineConfiner2D confiner;

    WorldController worldController;
    [System.NonSerialized]
    public WorldGrid grid;
    BuildModeController buildModeController;

    public UIManager uiManager;

    public TileDetails tileDetails;

    public MouseMode mouseMode;
    public BuildMode buildMode;

   public string toBuild;
    public ItemData toBuildMaterial;
    public FloorType floorType;

    protected Tile tileUnderMouse;

    private static readonly UnityEngine.Color _SelectionColour = new UnityEngine.Color(0f, 0f, 1f, 0.3f);

    private TileOverlayLayer _SelectionLayer;
    private RectInt _ShownSelection;
    private bool _IsSelectionShown = false;

    private RegionDebugView _RegionDebugView;

    protected Tile selectedTile;

    HashSet<Tile> selected = new HashSet<Tile>();

    public GameObject selectedTileDisplay;
    public GameObject tileOutline;

    public TextMeshProUGUI modeText;

    protected Vector2 selectionDragStart;
    protected Vector2 selectionDragEnd;

    private Vector3 currentMousePos;
    private Vector3 _LastMouseScreenPos;

    private int startX;
    private int startY;
    private int endX;
    private int endY;

    private bool isReady = false;
    private bool displayRegions = false;

    bool toAdd;
    ZoneType zoneType;

    Direction buildRotation;
    // Start is called before the first frame update
    void Start()
    {
        camera = Camera.main;

        worldController = GameManager.GetWorldController();
        grid = worldController.worldGrid;
        buildModeController = BuildModeController.instance;

        SetToSelect();

        buildRotation = Direction.N;

        if (vCamera == null)
        {
            vCamera = FindAnyObjectByType<Unity.Cinemachine.CinemachineCamera>();
        }

        if (vCamera == null)
        {
            Debug.LogError("MouseController: no CinemachineCamera found in the scene.");
            return;
        }

        confiner = vCamera.GetComponent<Unity.Cinemachine.CinemachineConfiner2D>();
    }

    public void Init(WorldGrid _grid)
    {
        grid = _grid;

        TileOverlayRenderer overlays = GameManager.GetTileOverlays();
        _SelectionLayer = overlays.GetLayer("Selection");

        _RegionDebugView = new RegionDebugView();
        _RegionDebugView.Init(overlays);

        isReady = true;
    }
    public void SetToSelect()
    {
        ResetSelected();

        mouseMode = MouseMode.SINGLE;
        buildMode = BuildMode.SELECT;

        UpdateText();
    }
    void ResetSelected()
    {
        if (buildMode != BuildMode.SELECT)
        {
            return;
        }

        selectedTile = null;
        selectedTileDisplay.SetActive(false);
    }
    public void SetObject(string building, BuildingType type)
    {
        ResetSelected();

        if(type == BuildingType.WALL)
        {
            mouseMode = MouseMode.ROW;
        }
        else
        {
            mouseMode = MouseMode.SINGLE;
        }

        buildMode = BuildMode.OBJECT;
        toBuild = building;

        UpdateText();
    }
    public void SetToDestroy()
    {
        ResetSelected();

        mouseMode = MouseMode.AREA;
        buildMode = BuildMode.DESTROY;

        UpdateText();
    }
    public void SetToMine()
    {
        ResetSelected();

        mouseMode = MouseMode.AREA;
        buildMode = BuildMode.MINE;

        UpdateText();
    }
    public void SetToHarvest()
    {
        ResetSelected();

        mouseMode = MouseMode.AREA;
        buildMode = BuildMode.HARVEST;

        UpdateText();
    }
    public void SetFloor(FloorType floor)
    {
        ResetSelected();

        buildMode = BuildMode.FLOOR;
        mouseMode = MouseMode.AREA;
        floorType = floor;

        UpdateText();
    }
    public void SetToGrowZoneMode(bool _toAdd)
    {
        ResetSelected();

        buildMode = BuildMode.ZONE;
        mouseMode = MouseMode.AREA;
        zoneType = ZoneType.GROW;
        toAdd = _toAdd;

        UpdateText();
    }
    public void SetToStorageZoneMode(bool _toAdd)
    {
        ResetSelected();

        buildMode = BuildMode.ZONE;
        mouseMode = MouseMode.AREA;
        zoneType = ZoneType.STORAGE;
        toAdd = _toAdd;

        UpdateText();
    }
    public void SetToClearFloor()
    {
        ResetSelected();

        mouseMode = MouseMode.AREA;
        buildMode = BuildMode.CLEAR_FLOOR;

        UpdateText();
    }
    public void SetToCancel()
    {
        ResetSelected();

        mouseMode = MouseMode.AREA;
        buildMode = BuildMode.CANCEL;

        UpdateText();
    }
    public void SetToSpawnCharacter()
    {
        ResetSelected();

        mouseMode = MouseMode.SINGLE;
        buildMode = BuildMode.SPAWNCHARACTER;

        UpdateText();
    }
    public void ToggleDisplayRegions()
    {
        displayRegions = !displayRegions;

        _RegionDebugView.SetEnabled(displayRegions);
    }
    void UpdateText()
    {
        modeText.text = "Mode: " + buildMode.ToString();
    }
    // Update is called once per frame
    void Update()
    {
        if(isReady == false) 
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.Tab))
        {
            SetToSelect();
        }

        if (Input.GetKeyUp(KeyCode.R))
        {
            switch(buildRotation)
            {
                case Direction.N:
                    buildRotation = Direction.E;
                    break;
                case Direction.E:
                    buildRotation = Direction.S;
                    break;
                case Direction.S:
                    buildRotation = Direction.W;
                    break;
                case Direction.W:
                    buildRotation = Direction.N;
                    break;
            }
        }

        UpdateMousePos();
        
        if(IsMouseOverGameWindow == true)
        {
            if (tileUnderMouse != null)
            {
                tileOutline.transform.position = new Vector3(tileUnderMouse.x, tileUnderMouse.y, 0);

                if (selectedTile == null)
                {
                    tileDetails.SetDisplayedTile(tileUnderMouse);
                }
            }
        }

        if(Input.GetMouseButtonDown(0) || EventSystem.current.IsPointerOverGameObject() == false)
        {
            MouseInputs();
        }
    }
    private void UpdateMousePos()
    {
        currentMousePos = camera.ScreenToWorldPoint(Input.mousePosition);
        currentMousePos.z = 0;

        tileUnderMouse = grid.GetTile(currentMousePos.x, currentMousePos.y);

        if (Input.GetMouseButton(2))
        {
            // Both points use this frame's camera; Cinemachine only moves it after Update
            Vector3 difference = camera.ScreenToWorldPoint(_LastMouseScreenPos) - camera.ScreenToWorldPoint(Input.mousePosition);

            // Start from the confined camera position so dragging past the bounds doesn't build up
            Vector3 confinedPos = camera.transform.position;
            vCamera.transform.position = new Vector3(confinedPos.x + difference.x, confinedPos.y + difference.y, vCamera.transform.position.z);
        }

        _RegionDebugView.Update(tileUnderMouse);

        _LastMouseScreenPos = Input.mousePosition;

        float val = Input.GetAxis("Mouse ScrollWheel");

        if (val != 0)
        {
            vCamera.Lens.OrthographicSize -= vCamera.Lens.OrthographicSize * val;
            vCamera.Lens.OrthographicSize = Mathf.Clamp(vCamera.Lens.OrthographicSize, 4, 15);

            confiner.InvalidateLensCache();
        }
    }
    private void MouseInputs()
    {
        if (Input.GetMouseButtonDown(0))
        {
            selectionDragStart = worldController.GetWorldToCell(currentMousePos);
        }

        selectionDragEnd = worldController.GetWorldToCell(currentMousePos);

        switch(mouseMode)
        {
            case MouseMode.AREA:
                AreaBuildMode();
                break;
            case MouseMode.ROW:
                RowBuildMode();
                break;
            case MouseMode.SINGLE:
                SingleBuildMode();
                break;
        }
    }
    private void AreaBuildMode()
    {
        startX = Mathf.FloorToInt(selectionDragStart.x);
        endX = Mathf.FloorToInt(selectionDragEnd.x);

        if (endX < startX)
        {
            int temp = endX;
            endX = startX;
            startX = temp;
        }

        startY = Mathf.FloorToInt(selectionDragStart.y);
        endY = Mathf.FloorToInt(selectionDragEnd.y);

        if (endY < startY)
        {
            int temp = endY;
            endY = startY;
            startY = temp;
        }

        ClearSelection();

        if (Input.GetMouseButton(0))
        {
            ShowSelection(startX, startY, endX, endY);
        }
        if (Input.GetMouseButtonUp(0))
        {
            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Tile temp = grid.GetTile(x, y);

                    if (temp != null)
                    {
                        selected.Add(temp);
                    }
                }
            }

            SelectedFunctions(selected);
        }
    }
    private void RowBuildMode()
    {
        bool xRow = false;
        bool yRow = false;

        startX = Mathf.FloorToInt(selectionDragStart.x);
        endX = Mathf.FloorToInt(selectionDragEnd.x);

        startY = Mathf.FloorToInt(selectionDragStart.y);
        endY = Mathf.FloorToInt(selectionDragEnd.y);

        if (endX != startX && yRow == false)
        {
            xRow = true;
        }
        else
        {
            xRow = false;
        }

        if (endY != startY && xRow == false)
        {
            yRow = true;
        }
        else
        {
            yRow = false;
        }

        ClearSelection();

        if (xRow == true && yRow == false)
        {
            if (endX < startX)
            {
                int temp = endX;
                endX = startX;
                startX = temp;
            }

            if (Input.GetMouseButton(0))
            {
                ShowSelection(startX, startY, endX, startY);
            }
            if (Input.GetMouseButtonUp(0))
            {
                for (int x = startX; x <= endX; x++)
                {
                    Tile temp = grid.GetTile(x, startY);

                    if (temp != null)
                    {
                        selected.Add(temp);
                    }
                }

                SelectedFunctions(selected);
            }
        }
        else if (xRow == false && yRow == true)
        {
            if (endY < startY)
            {
                int temp = endY;
                endY = startY;
                startY = temp;
            }

            if (Input.GetMouseButton(0))
            {
                ShowSelection(startX, startY, startX, endY);
            }
            if (Input.GetMouseButtonUp(0))
            {
                for (int y = startY; y <= endY; y++)
                {
                    Tile temp = grid.GetTile(startX, y);

                    if (temp != null)
                    {
                        selected.Add(temp);
                    }
                }

                SelectedFunctions(selected);
            }
        }
        else
        {
            if (Input.GetMouseButton(0))
            {
                ShowSelection(startX, startY, endX, startY);
            }

            if (Input.GetMouseButtonUp(0))
            {
                Tile temp = grid.GetTile(currentMousePos.x, currentMousePos.y);

                if (temp != null)
                {
                    selected.Add(temp);
                    SelectedFunctions(selected);
                }
            }
        }
    }
    private void SingleBuildMode()      
    {
        selected.Clear();
        HideSelection();

        if (Input.GetMouseButtonUp(0))
        {
            Tile temp = grid.GetTile(currentMousePos.x, currentMousePos.y);

            if (temp != null)
            {
                if(buildMode == BuildMode.SELECT)
                {
                    selectedTile = temp;

                    selectedTileDisplay.transform.position = new Vector3(selectedTile.x, selectedTile.y, 0);
                    selectedTileDisplay.SetActive(true);

                    uiManager.DisplayTileActionsPanel(selectedTile);
                }
                else
                {
                    ShowSelection(temp.x, temp.y, temp.x, temp.y);
                    selected.Add(temp);
                    SelectedFunctions(selected);
                }
            }
        }
    }
    // Keeps the shown area while the mouse is held, so a drag only redraws when it changes
    void ClearSelection()
    {
        selected.Clear();

        if (Input.GetMouseButton(0) == true)
        {
            return;
        }

        HideSelection();
    }
    void HideSelection()
    {
        if (_IsSelectionShown == false || _SelectionLayer == null)
        {
            return;
        }

        _SelectionLayer.ClearAll();
        _IsSelectionShown = false;
    }
    void ShowSelection(int fromX, int fromY, int toX, int toY)
    {
        if (_SelectionLayer == null)
        {
            return;
        }

        int maxIndex = grid.mapSize - 1;
        int minX = Mathf.Min(fromX, toX);
        int maxX = Mathf.Max(fromX, toX);
        int minY = Mathf.Min(fromY, toY);
        int maxY = Mathf.Max(fromY, toY);

        if (maxX < 0 || maxY < 0 || minX > maxIndex || minY > maxIndex)
        {
            HideSelection();
            return;
        }

        minX = Mathf.Max(minX, 0);
        minY = Mathf.Max(minY, 0);
        maxX = Mathf.Min(maxX, maxIndex);
        maxY = Mathf.Min(maxY, maxIndex);

        RectInt area = new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);

        if (_IsSelectionShown == true && area.Equals(_ShownSelection) == true)
        {
            return;
        }

        _SelectionLayer.ClearAll();
        _SelectionLayer.SetArea(area, _SelectionColour);

        _ShownSelection = area;
        _IsSelectionShown = true;
    }
    void SelectedFunctions(HashSet<Tile> temp)
    {
        if (temp != null)
        {
            switch (buildMode)
            {
                case BuildMode.CLEAR_FLOOR:
                    buildModeController.ClearFloor(temp);
                    break;

                case BuildMode.ZONE:

                    if (toAdd == true)
                    {
                        foreach (Tile tile in temp)
                        {
                            GameManager.GetZoneManager().AddTile(tile, zoneType);
                        }
                    }
                    else
                    {
                        foreach (Tile tile in temp)
                        {
                            GameManager.GetZoneManager().RemoveTile(tile, zoneType);
                        }
                    }
                    break;

                case BuildMode.OBJECT:
                    buildModeController.Build(temp, buildMode, buildRotation, toBuild);
                    break;

                case BuildMode.FLOOR:
                    buildModeController.BuildFloor(temp, floorType);
                    break;

                case BuildMode.DESTROY:
                    buildModeController.DestroyObject(temp);
                    break;

                case BuildMode.MINE:
                    buildModeController.MineOre(temp);
                    break;

                case BuildMode.HARVEST:
                    buildModeController.Harvest(temp);
                    break;

                case BuildMode.CANCEL:
                    buildModeController.CancelTask(temp);
                    break;
                case BuildMode.SPAWNCHARACTER:
                    buildModeController.SpawnCharacter(temp);
                    break;
            }
        }
    }
    bool IsMouseOverGameWindow
    {
        get
        {
            Vector3 mp = Input.mousePosition;
            return !(0 > mp.x || 0 > mp.y || Screen.width < mp.x || Screen.height < mp.y);
        }
    }
}
