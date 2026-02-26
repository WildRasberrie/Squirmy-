using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;


// LOOK AT WHAT HAPPENS WHEN I PLACED A RB 
//ON MY MOVEMENT COLLIDERS
public class PlayerMovement : MonoBehaviour
{

    [Header ("Sprite Images")]
    public GameObject spriteHead;
    public GameObject[] spriteBody;

    public Sprite[] scaredSprite; 
    public SlapstickInput _playerActions;
    Vector2 move, move2;
    InputAction moveAction, secondMoveAction;
    [Header ("Move Variables")]
    [SerializeField] float speed;
    [SerializeField] Transform movementPoint1;
    [SerializeField] Transform movementPoint2;
    Rigidbody2D movementPointRB1, movementPointRB2;
    [SerializeField] Transform targetPos1,targetPos2;
    [Space]
    [SerializeField] bool isMoving;
    [Header ("Boundaries")]
    [SerializeField] BoxCollider2D playerBoundary;
    [SerializeField] bool isWithinBoundary;

    void Awake(){
        _playerActions = new SlapstickInput();
    }    
    
    private void OnEnable(){
        _playerActions.Enable();

    }

    private void OnDisable(){
        _playerActions.Disable();

    }

    void Start()
    {
        moveAction = _playerActions.Player.Move1;
        secondMoveAction = _playerActions.Player.Move2;
        movementPointRB1 = movementPoint1.GetComponent<Rigidbody2D>();
        movementPointRB2 = movementPoint2.GetComponent<Rigidbody2D>();    
    }

    private void FixedUpdate(){
        move = moveAction.ReadValue<Vector2>();
        move2 = secondMoveAction.ReadValue<Vector2>();

        var buttonLeft = _playerActions.Player.Left.triggered;
        var buttonrRight = _playerActions.Player.Right.triggered;
        var inputRight = move.x > 0 || move2.x > 0;
        var inputLeft = move.x < 0 || move2.x < 0; 
        bool isIdle = move == new Vector2(targetPos1.position.x,targetPos1.position.y) && move2 == new Vector2(targetPos2.position.x,targetPos2.position.y);
       print(isWithinBoundary);

        //if both up buttons are pressed and a left/right button 
        //then move

        //thanks to: Firnox Create 2D Grid Movement tutorial
        // https://www.youtube.com/watch?v=yYqJZqYMEa4&t=2s
        if (!isMoving){
            InputHandler();  

            if (isIdle && inputRight){
                isMoving = true;
                StartCoroutine(moveEnabled());
            } else if (isIdle && inputLeft){
                isMoving = true;
                StartCoroutine(moveEnabled());
            }
        }
        isMoving = false;

        Teleport();
    }

    void InputHandler(){
        var playerCol1 = movementPoint1.GetComponent<CircleCollider2D>();
        var playerCol2 = movementPoint2.GetComponent<CircleCollider2D>();
        var vel = 0.1f/2f;

        if(playerBoundary.IsTouching(playerCol1) && playerBoundary.IsTouching(playerCol2)) isWithinBoundary = true;
        else isWithinBoundary = false;

        if (isWithinBoundary){
                 if (move.y < 0){
                    movementPoint1.position = new Vector3(movementPoint1.position.x, 
                                                          movementPoint1.position.y - vel, 
                                                          movementPoint1.position.z);
                }
                if (move2.y < 0){
                    movementPoint2.position = new Vector3(movementPoint2.position.x,
                                                          movementPoint2.position.y - vel, 
                                                          movementPoint2.position.z);
                }
                if (move.y > 0){
                    movementPoint1.position = new Vector3(movementPoint1.position.x, 
                                                          movementPoint1.position.y + vel, 
                                                          movementPoint1.position.z);
                }
                if (move2.y > 0){
                    movementPoint2.position = new Vector3(movementPoint2.position.x, 
                                                          movementPoint2.position.y + vel, 
                                                          movementPoint2.position.z);
                }
            } else {
                movementPoint1.position = new Vector3(playerBoundary.bounds.ClosestPoint(movementPoint1.position).x, 
                                                      playerBoundary.bounds.ClosestPoint(movementPoint1.position).y, 
                                                      movementPoint1.position.z);
                 movementPoint2.position = new Vector3(playerBoundary.bounds.ClosestPoint(movementPoint2.position).x, 
                                                      playerBoundary.bounds.ClosestPoint(movementPoint2.position).y, 
                                                      movementPoint2.position.z);
        }

    }
    //thank you MadMP (my lovie) for teaching me over and over again how to use IEnumerators 
    IEnumerator moveEnabled(){
        transform.position = new Vector3(
                                        transform.position.x + speed, 
                                        transform.position.y, 
                                        transform.position.z);
        
        yield return null; 
    } 

    IEnumerator moveDown(){
        transform.position = new Vector3 (
                                            transform.position.x, 
                                            transform.position.y - speed, 
                                            transform.position.z);
        yield return null;
    }
    IEnumerator moveUp(){
        transform.position = new Vector3 (
                                            transform.position.x, 
                                            transform.position.y + speed, 
                                            transform.position.z);
        yield return null;
    }
    
    void updateSprite(){
        spriteHead.GetComponent<SpriteRenderer>().sprite = scaredSprite[0];
        for (int i = 0; i < spriteBody.Length; i++){
            spriteBody[i].GetComponent<SpriteRenderer>().sprite = scaredSprite[1];
        }
    }

    void Teleport(){
        //
    }

    // void OnCollisionEnter2D(Collision2D col){
    //     //if component is being collided with
    //         if (col.gameObject.CompareTag("Player")){
    //             isWithinBoundary = true;
    //         } else isWithinBoundary = false;
                
    // }
}


