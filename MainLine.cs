using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Mainline : MonoBehaviour
{
    public GameObject LineBody;
    public float speed;
    public Vector3 forward_now, forward1, forward2;
    public GameObject prefab;
    private Vector3 now_pos;
    private GameObject prevLineBody;
    // Start is called before the first frame update
    void Start()
    {
        create_LineBody();
        forward_now = transform.eulerAngles;
        LineBody.transform.eulerAngles = transform.eulerAngles;
        LineBody.transform.position = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (LineBody == null)
        {
            Debug.Log("LineBody is null");
            return;
        }
        LineBody.transform.Translate(0, 0, speed * Time.deltaTime);
        LineBody.transform.localScale += new Vector3(0, 0, speed * Time.deltaTime);
        LineBody.transform.Translate(0, 0, -speed / 2 * Time.deltaTime);

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            turn();
            Debug.Log("z_coords: " + LineBody.transform.position.z);
            //now_pos = new Vector3(tail.transform.position.x, tail.transform.position.y, tail.transform.position.z + speed * Time.deltaTime);
        }
    }

    public void turn()
    {
        prevLineBody = LineBody;
        if (forward_now == forward1)
        {
            forward_now = forward2;
        }
        else
        {
            forward_now = forward1;
        }
        transform.eulerAngles = forward_now;
        create_LineBody();
    }

    public void create_LineBody()
    {
        //tail = Instantiate(prefab, transform.position, transform.rotation);
        Debug.Log(transform.position.z);
        Debug.Log(transform.localScale);
        if (prevLineBody == null)
        {
            LineBody = Instantiate(prefab, transform.position, transform.rotation);
        }
        else
        {
            if (forward_now == forward1)
            {
                LineBody = Instantiate(prefab, new Vector3(prevLineBody.transform.position.x + (prevLineBody.transform.localScale.z) / 2, prevLineBody.transform.position.y, prevLineBody.transform.position.z), transform.rotation);
            }
            else
            {
                LineBody = Instantiate(prefab, new Vector3(prevLineBody.transform.position.x, prevLineBody.transform.position.y, prevLineBody.transform.position.z + (prevLineBody.transform.localScale.z - transform.localScale.z) / 2), transform.rotation);
            }
        }
    }
}
