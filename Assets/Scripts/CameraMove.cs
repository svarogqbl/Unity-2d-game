using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraMove : MonoBehaviour
{
    public CinemachineVirtualCamera m_OrthographicCamera;
    public float m_scaleZoom = 2.0f;

    void Update()
    {
        //Перемещение камеры
        if (Input.GetMouseButton(1))
        {
            transform.position += new Vector3(-Input.GetAxis("Mouse X"), -Input.GetAxis("Mouse Y"), 0);
        }
        float ortSize = Camera.main.orthographicSize;
        //Ограничение зума
        if ((ortSize >= 10 && Input.GetAxis("Mouse ScrollWheel") > 0) || (ortSize <= 30 && Input.GetAxis("Mouse ScrollWheel") < 0))
        {
            m_OrthographicCamera.m_Lens.OrthographicSize -= Input.GetAxis("Mouse ScrollWheel") * m_scaleZoom;
        }
    }
}
