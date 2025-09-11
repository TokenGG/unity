using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mainline : MonoBehaviour
{
    private GameObject LineBody;
    public float speed;
    private Vector3 forward_now, forward_prev;
    public Vector3 forward1, forward2;
    public GameObject prefab;
    // private Vector3 now_pos;
    private GameObject prevLineBody;


    // Start is called before the first frame update
    void Start()
    {
        //tail = Instantiate(prefab, transform.position, transform.rotation);
        Debug.Log("script attached object position: " + transform.position);
        Debug.Log("script attached object localScale: " + transform.localScale);
        Debug.Log("script attached object rotation: " + transform.eulerAngles);
        forward1 = new Vector3(0, 0, 0);
        forward2 = new Vector3(0, 90, 0);
        forward_now = transform.eulerAngles;
        forward_prev = transform.eulerAngles; // initialize forward_now before calling create_LineBody
        createLineBody(); // create the initial LineBody with correct forward_now
        Debug.Log("forward_now: " + forward_now);
        Debug.Log("forward_prev: " + forward_prev);

    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("forward_now: " + forward_now);
        Debug.Log("forward_prev: " + forward_prev);
        if (LineBody == null)
        {
            Debug.Log("LineBody is null");
            return;
        }
        LineBody.transform.localScale += new Vector3(0, 0, speed * Time.deltaTime);

        LineBody.transform.Translate(0, 0, speed * Time.deltaTime / 2); // use local axis for translation

        Debug.Log("LineBody localScale: " + LineBody.transform.localScale);
        Debug.Log("LineBody position: " + LineBody.transform.position);
        Debug.Log("LineBody rotation: " + LineBody.transform.eulerAngles);

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            turn();
        }
    }
    public void turn()
    {
        prevLineBody = LineBody;
        forward_prev = forward_now; // store the previous direction before changing
        if (forward_now == forward1)
        {
            forward_now = forward2;
        }
        else
        {
            forward_now = forward1;
        }
        // transform.eulerAngles = forward_now;
        createLineBody();
    }
    public void createLineBody()
    {
        if (prevLineBody == null) // first time creation
        {
            prevLineBody = this.gameObject;
        }
        Debug.Log("prevLineBody position: " + prevLineBody.transform.position);
        Debug.Log("prevLineBody localScale: " + prevLineBody.transform.localScale);
        Debug.Log("prevLineBody rotation: " + prevLineBody.transform.eulerAngles);

        LineBody = Instantiate(prefab, prevLineBody.transform.position, forward_now == forward1 ? Quaternion.Euler(forward1) : Quaternion.Euler(forward2));
        // additionally adjust position based on previous direction
        if (forward_prev == forward1)
        {
            // add half of the previous line body's length to z position
            LineBody.transform.position = new Vector3(prevLineBody.transform.position.x, prevLineBody.transform.position.y, prevLineBody.transform.position.z + (prevLineBody.transform.localScale.z) / 2);
        }
        else
        {
            // add half of the previous line body's length to x position
            LineBody.transform.position = new Vector3(prevLineBody.transform.position.x + (prevLineBody.transform.localScale.z) / 2, prevLineBody.transform.position.y, prevLineBody.transform.position.z);
        }
        Debug.Log("LineBody localScale: " + LineBody.transform.localScale);
        Debug.Log("LineBody position: " + LineBody.transform.position);
        Debug.Log("LineBody rotation: " + LineBody.transform.eulerAngles);
    }
}