using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    private Animator da_animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        da_animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Idle()
    {
        da_animator.SetBool("do_idle", true);
    }

    public void Run()
    {
        da_animator.SetBool("do_idle", false);
    }
    public void Jump()
    {
        da_animator.SetTrigger("do_jump");
    }

    public void Airborn()
    {
        da_animator.SetBool("do_falling", true);
    }

    public void Landed()
    {
        da_animator.SetBool("do_falling", false);
    }
}
