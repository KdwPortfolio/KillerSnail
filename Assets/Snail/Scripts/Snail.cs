using UnityEngine;
using System.Collections;

public class Snail : MonoBehaviour {
    public Animator snail;
    public SkinnedMeshRenderer body;
    private IEnumerator coroutine;
    // Use this for initialization
    void Start () {

	}
	
	// Update is called once per frame
	void Update () {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            snail.SetBool("Idle", true);
            snail.SetBool("Slow", false);
            snail.SetBool("Exit", false);
            snail.SetBool("Eat", false);
            snail.SetBool("Hit", false);
        }
        if (Input.GetKey(KeyCode.Alpha2))
        {
            snail.SetBool("Slow", true);
            snail.SetBool("Idle", false);
            snail.SetBool("Fast", false);
            snail.SetBool("Right", false);
            snail.SetBool("Left", false);
        }
        if (Input.GetKey(KeyCode.Alpha3))
        {
            snail.SetBool("Fast", true);
            snail.SetBool("Slow", false);
        }
        if (Input.GetKey(KeyCode.Alpha4))
        {
            snail.SetBool("Left", true);
            snail.SetBool("Slow", false);
            snail.SetBool("Fast", false);
            snail.SetBool("Idle", false);
            StartCoroutine("idle");
            idle();
        }
        if (Input.GetKey(KeyCode.Alpha5))
        {
            snail.SetBool("Right", true);
            snail.SetBool("Slow", false);
            snail.SetBool("Fast", false);
            snail.SetBool("Left", false);
            snail.SetBool("Idle", false);
            StartCoroutine("idle");
            idle();
        }
        if (Input.GetKey(KeyCode.Alpha6))
        {
            snail.SetBool("Enter", true);
            snail.SetBool("Idle", false);
            StartCoroutine("hidebody");
            hidebody();
        }
        if (Input.GetKey(KeyCode.Alpha7))
        {
            snail.SetBool("Idle2", true);
            snail.SetBool("Enter", false);
        }
        if (Input.GetKey(KeyCode.Alpha8))
        {
            snail.SetBool("Back", true);
            snail.SetBool("Idle2", false);
        }
        if (Input.GetKey(KeyCode.Alpha9))
        {
            snail.SetBool("Idle3", true);
            snail.SetBool("Back", false);
        }
        if (Input.GetKey(KeyCode.Alpha0))
        {
            snail.SetBool("Front", true);
            snail.SetBool("Idle3", false);
        }
        if (Input.GetKey(KeyCode.Keypad0))
        {
            snail.SetBool("Idle2", true);
            snail.SetBool("Front", false);
        }
        if (Input.GetKey(KeyCode.Keypad1))
        {
            snail.SetBool("Exit", true);
            snail.SetBool("Idle2", false);
            StartCoroutine("unhidebody");
            unhidebody();
        }
        if (Input.GetKey(KeyCode.Keypad2))
        {
            snail.SetBool("Eat", true);
            snail.SetBool("Exit", false);
            snail.SetBool("Idle", false);
        }
        if (Input.GetKey(KeyCode.Keypad3))
        {
            snail.SetBool("Hit", true);
            snail.SetBool("Eat", false);
            snail.SetBool("Idle", false);
        }
        if (Input.GetKey(KeyCode.Keypad4))
        {
            snail.SetBool("Die", true);
            snail.SetBool("Hit", false);
        }
    }
    IEnumerator hidebody()
    {
        yield return new WaitForSeconds(0.4f);
        body.GetComponent<Renderer>().enabled = false;
    }
    IEnumerator unhidebody()
    {
        yield return new WaitForSeconds(0.1f);
        body.GetComponent<Renderer>().enabled = true;

    }
    IEnumerator idle()
    {
        yield return new WaitForSeconds(0.5f);
        snail.SetBool("Left", false);
        snail.SetBool("Right", false);
        snail.SetBool("Idle", true);
    }
    
}
