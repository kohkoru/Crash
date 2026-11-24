using UnityEngine;

public class InputController : MonoBehaviour
{
    public Vector2 Movement {  get; private set; }
    public bool Jump {  get; private set; }
    public bool Roll { get; private set; }
    public bool pause { get; private set; }
    private bool isActive = true;
    public bool IsActive { set => isActive = value; }
    private void Update () 
    {
        if (!isActive) return;
        Movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Jump = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton6);
        Roll = Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton2);
        pause = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton8);
    }
}
