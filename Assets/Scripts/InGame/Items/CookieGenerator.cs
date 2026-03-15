using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CookiePoint
{
    public Transform transform;
    public GameObject cookieOb = null;
    public bool HasCookie()
    {
        return cookieOb != null;
    }
}

public class CookieGenerator : MonoBehaviour
{
    [SerializeField] private GameObject cookiePref;
    [SerializeField] private List<Transform> cookiePositionList;
    [SerializeField] private CookiePoint[] cookiePoints;

    [SerializeField] private float generateInterval;
    [SerializeField] private float maxCookieNum;

    private float generateTimer;

    private void Start()
    {
        generateTimer = 0;
        cookiePoints = new CookiePoint[cookiePositionList.Count];
        for (int i = 0; i < cookiePositionList.Count; i++)
        {
            cookiePoints[i] = new CookiePoint();
            cookiePoints[i].transform = cookiePositionList[i];
        }
    }

    private void Update()
    {
        foreach (var cookie in cookiePoints)
        {
            GameObject cookieOb = cookie.cookieOb;
            if (cookieOb == null) continue;

            if (!cookieOb.activeSelf)
            {
                cookie.cookieOb = null;
                Destroy(cookieOb);
            }
        }

        if (cookiePoints.Count(x => x.HasCookie()) < maxCookieNum )
        {
            generateTimer += Time.deltaTime;
            if (generateTimer > generateInterval)
            {
                CookiePoint[] generatablePoints = cookiePoints.Where(x => !x.HasCookie())
                                                              .OrderBy(x => UnityEngine.Random.Range(0f, 1f))
                                                              .ToArray();

                GameObject cookieOb = Instantiate(cookiePref);
                cookieOb.transform.SetParent(transform);
                cookieOb.transform.position = generatablePoints[0].transform.position;

                generatablePoints[0].cookieOb = cookieOb;

                generateTimer = 0;
            }
        }
    }
}
