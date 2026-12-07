using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(CharacterController))]

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float WalkSpeed = 5.5f;
    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90.0f;

    private Camera mainCamera;
    private CharacterController characterController;

    private InputAction moveInput;

    //Movement Variables
    private float currentMoveSpeed = 0f;
    private Vector3 moveDirection = Vector3.zero;
    private float lookAngle = 0f;
    
    public int totalClicks = 0;
    //public int correctClicks = 0;
    //public int requiredCorrectClicks = 5;
    public TMP_Text clicksText;
    public TMP_Text overlayText;

    //Win Panel
    public GameObject winPanel;
    public TMP_Text winText;

    //Allows player to decide how many shapes there will be before starting
    public GameObject uiGameManager;
    public Slider sequenceSlider;
    public Slider numShapeSlider;
    public TMP_Text sequenceTxt;
    public TMP_Text numShapesTxt;

    //In order to get the slider values to the game manager when start is clicked
    public LevelTwoManager gameManager;

    //Has the mouse cusor and displays text
    public GameObject overlayForGame;

    //For when the user hovers over a clickable object 
    public Material highlightMaterial;
    private Renderer currentHighlightedRenderer;
    private Material originalMaterial;

    private bool gameWon = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //Obtain the camera(how the player sees), character controler, mouse input
    void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");


        currentMoveSpeed = WalkSpeed;

        //Initially allow the player to move mouse around to set the game up
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Hide Win Panel
        winPanel.SetActive(false);
        overlayForGame.SetActive(false);

        // Reset counters
        totalClicks = 0;
        //correctClicks = 0;

        clicksText.text = "Clicks: 0";
    }

    // Update is called once per frame
    //Updates the player's position and where they are looking
    void Update()
    {
        if (gameWon)
            return;

        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        HandleMovement(moveVector);
        HandleLooking(mouseDelta);

        //Checks for a mouse click or a hover over a clickable object
        CheckMouseClickAndHover();

    }

    private void CheckMouseClickAndHover()
    {
        if (mainCamera == null)
        {
            Debug.LogWarning("No camera is tagged MainCamera.");
            return; 
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);
        
        
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            GameObject hitObject = hit.collider.gameObject;
            
            
            //Makes sure the object it is hovering / clicking is one of the shapes with the clickable tag
            if (hitObject.CompareTag("Clickable"))
            {
                Renderer hitRenderer = hitObject.GetComponent<Renderer>();

                //Highlights the shape currently being hovered over
                if (hitRenderer != null && hitRenderer != currentHighlightedRenderer)
                {
                    ClearHighlight();
                    currentHighlightedRenderer = hitRenderer;
                    originalMaterial  = currentHighlightedRenderer.sharedMaterial;
                    currentHighlightedRenderer.material = highlightMaterial;
                }   

                 //Checks if the shape was clicked
                if (Mouse.current.leftButton.wasPressedThisFrame) {
                    Debug.Log("Clicked: " + hitObject.name);
                    gameManager.CheckClickedShape(hitObject);
                    
                    totalClicks += 1;
                    clicksText.text = "Clicks: " + totalClicks;
                }
                
                //Stops highlight from being cleared too early
                return;
            
                
            }
        }

        //Clears highlight if mouse is not hovering over object
        ClearHighlight();

    }

    //Clears highlight by making the color of the object the original material
    private void ClearHighlight()
    {
        if (currentHighlightedRenderer != null)
        {
            currentHighlightedRenderer.material = originalMaterial;
            currentHighlightedRenderer = null;
            originalMaterial = null;
        }
    }


    // If Player Wins, this is what occurs
    public void PlayerWin()
    {
        gameWon = true;

        winPanel.SetActive(true);
        uiGameManager.SetActive(false);
        overlayForGame.SetActive(false);
        winText.text = "You Win!";

        //Unlocks mouse so that player can use the ui
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    

    // Restart Level 2
    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    // Return to Main Menu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    //Begins the game, spawns the player in and loads the shapes
    public void BeginGame()
    {
        //Adds what the user wants for shape and sequence amount 
        int currentValSequence = (int)sequenceSlider.value;
;       int currentValShape = (int)numShapeSlider.value;
        gameManager.sequenceAmount = currentValSequence;
        gameManager.shapeAmount = currentValShape;

        //Creates shapes and the sequence for the puzzle
        gameManager.ChooseShapes();
        gameManager.SpawnShapes();
        gameManager.CreateSequence();

        //Sets the UIs to be active / not active
        uiGameManager.SetActive(false);
        winPanel.SetActive(false);
        overlayForGame.SetActive(true);

        //Lock the cursor so that the player is in first person mode
        //Make the cursor invisble to make it look better 
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
    }

    // These method will be called by the Slider to display what the user wants
    public void UpdateSequenceText(float value)
    {
        sequenceTxt.text = value.ToString("F0"); 
    }

    //Updates the text of the number next to the slider
    public void UpdateNumShapesTxt(float value){
        numShapesTxt.text = value.ToString("F0");
    }

    //This method will update the overlay to give the user feedback based on what shape they clicked
    public void UpdateOverlay(string updatedText) {
        overlayText.text = updatedText;
    }

    //Decides how the player should move
    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;
        Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed);
        
        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = oldY;
        characterController.Move(moveDirection * Time.deltaTime);
    }

    //Allows the player to look around
    private void HandleLooking(Vector2 mouseDelta) {
        lookAngle += -mouseDelta.y * LookSensitivity;
        //Makes sure the player is unable to do a whole 360 rotaiton while looking down and up
        lookAngle = Mathf.Clamp(lookAngle, -LookAngleLimit, LookAngleLimit);

        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * LookSensitivity, 0);
    }
    

}