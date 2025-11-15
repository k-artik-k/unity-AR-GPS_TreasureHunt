using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;
using System.Collections;

public class TreasureHunt : MonoBehaviour
{
    [System.Serializable]
    public class Treasure
    {
        public string name;
        public double latitude;
        public double longitude;
        public GameObject chestObject;
        public bool found = false;
    }

    public Treasure[] treasures;
    public float triggerDistance = 10f; // meters
    public Text messageText;

    IEnumerator Start()
    {
        // Ask for location permission
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            yield return new WaitForSeconds(1f);
        }

        // Wait until the user enables GPS
        if (!Input.location.isEnabledByUser)
        {
            Debug.Log("Please enable Location Services");
            yield break;
        }

        // Start location service
        Input.location.Start();

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.Log("Unable to get GPS location.");
            yield break;
        }

        Debug.Log("GPS started. Begin hunting...");
        StartCoroutine(CheckProximity());
    }

    IEnumerator CheckProximity()
    {
        while (true)
        {
            var userLat = Input.location.lastData.latitude;
            var userLon = Input.location.lastData.longitude;

            foreach (var t in treasures)
            {
                if (!t.found)
                {
                    float distance = GetDistance(userLat, userLon, t.latitude, t.longitude);

                    Debug.Log($"{t.name} - Distance: {distance:F2} m");

                    if (distance <= triggerDistance)
                    {
                        t.found = true;
                        Debug.Log($"🎉 TREASURE FOUND: {t.name}");

                        // Spawn the chest once, 2m in front of camera
                        Vector3 spawnPos = Camera.main.transform.position + Camera.main.transform.forward * 2f;
                        t.chestObject.transform.position = spawnPos;
                        t.chestObject.SetActive(true);
                    }
                }
            }

            yield return new WaitForSeconds(2f);
        }
    }

    // --- Haversine Distance Formula ---
    float GetDistance(double lat1, double lon1, double lat2, double lon2)
    {
        float R = 6371000f; // Earth radius in meters
        float dLat = Mathf.Deg2Rad * (float)(lat2 - lat1);
        float dLon = Mathf.Deg2Rad * (float)(lon2 - lon1);

        float a =
            Mathf.Sin(dLat / 2f) * Mathf.Sin(dLat / 2f) +
            Mathf.Cos(Mathf.Deg2Rad * (float)lat1) *
            Mathf.Cos(Mathf.Deg2Rad * (float)lat2) *
            Mathf.Sin(dLon / 2f) * Mathf.Sin(dLon / 2f);

        float c = 2f * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1f - a));
        return R * c;
    }
}
