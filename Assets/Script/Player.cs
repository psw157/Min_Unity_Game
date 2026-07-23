using UnityEngine;

public class Player : MonoBehaviour
{
   Vector3 dir; 

   Animator anim;
   CharacterController cc;

   public AudioClip footstep;
   public float speed;   

   // Start is called before the first frame update
   void Start()
   {
      anim = GetComponent<Animator>();
      cc = GetComponent<CharacterController>();
   }

    float velocityY = 0f;
   // Update is called once per frame
   void Update()
   {   
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("space key down!");
        }
        if (Input.GetKey(KeyCode.T))
        {
            Debug.Log(cc.isGrounded);
        }
        var h = Input.GetAxis("Horizontal");
        var v = Input.GetAxis("Vertical");

        dir = new Vector3(h, 0, v) * speed;

        if (dir != Vector3.zero)
        {
        // 진행 방향으로 캐릭터 회전
        transform.rotation = Quaternion.Euler(0, Mathf.Atan2(h, v) * Mathf.Rad2Deg, 0);
        anim.SetBool("IsMove", true);
        }
        else
        anim.SetBool("IsMove", false);

        // Space 바 누르면 점프

        if (cc.isGrounded)
        {
            velocityY = -0.5f;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log("jump0");
                velocityY = 7.5f;
            }
        }
        else
        {
            velocityY += Physics.gravity.y * Time.deltaTime;
        }
        
        dir.y = velocityY;
        cc.Move(dir * Time.deltaTime);
   }

   void FootStep()
   {
      AudioSource.PlayClipAtPoint(footstep, Camera.main.transform.position);
   }
}