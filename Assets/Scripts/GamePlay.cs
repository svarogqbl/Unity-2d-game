using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlay : MonoBehaviour
{
    public GameObject armyPref;
    public GameObject m_mesObj;
    public float m_maxDistanceMovement = 35.0f; //дистанция на которой можно перемещаться в замки
    public List<GameObject> SelectedCastles = new List<GameObject>();
    public List<GameObject> m_Castles = new List<GameObject>();
    public bool[] isHold = { false, false };

    ArmyMove army;
    Vector3 direct;
    Text mes;
    string nameLvl = "1-1";

    const float distSpawn = 1.9f;
    public readonly string[] statusConst = new string[] { "neutral", "player", "enemy", "enemy2", "enemy3" };

    private void Awake()
    {
        nameLvl = Scenes.GetParam("lvl");
        GameObject[] maps = GameObject.FindGameObjectsWithTag("Maps");
        foreach (GameObject map in maps)
            if (map.name != nameLvl)
            {
                map.SetActive(false);
            }
        Time.timeScale = 1;
        mes = m_mesObj.GetComponent<Text>();

        GameObject[] castles = GameObject.FindGameObjectsWithTag("Castles");
        foreach (GameObject castle in castles)
            m_Castles.Add(castle);
        DrawLineCastles();
    }

    //Timer
    float timer;

    private void Update()
    {
        //Timer
        timer += Time.deltaTime;
    }

    //очистка уровня
    public void ClearLvl()
    {
        foreach (var item in m_Castles)
        {
            item.GetComponent<CastleController>().units = 10;
            item.GetComponent<CastleController>().ClearStatus();
        }
        //уничтожение всех обьектов армий
        DestroyObj("army");
        //Уничтожение всех путей с постоянной отправкой войск 
        DestroyObj("Traces");
        GameObject[] castles = GameObject.FindGameObjectsWithTag("Castles");
        foreach (GameObject castle in castles)
            castle.GetComponent<CastleController>().DelCon();
    }

    //Перемещение войск
    public void TransitArmy(GameObject first, GameObject trans)
    {
        float dis = Vector3.Distance(first.transform.position, trans.transform.position);
        CastleController other = first.GetComponent<CastleController>(); //select first castle
        if (dis <= m_maxDistanceMovement)
        {
            if (other.units > 0 && first != trans)
            {
                Transform from = other.transform;
                Transform to = trans.transform;
                direct = (from.position.x < to.position.x) ? Vector3.right : Vector3.left; // choose direct of spawn
                GameObject armyObj = Instantiate(armyPref, from.position + direct * distSpawn, Quaternion.identity); // spawn army
                ArmyMove army = armyObj.GetComponent<ArmyMove>();
                army.units = other.units; // army get amount
                army.status = other.m_status;
                other.units = 0; //first castle loose army

                army.CalculateMove(to); //army go another castle
            }
        }
    }

    // вывод сообщения о проигрыше/победе
    public void LoseWin(string st)
    {
        m_mesObj.SetActive(true);
        mes.text = st;
        if (st == "You win")
        {
            GameData.SaveLvl(nameLvl, 1, (int)timer);
        }
        Time.timeScale = 0;
    }

    //ищет ближайщие к цели замки
    public List<GameObject> FindNearCastles(GameObject target)
    {
        List<GameObject> nearCastles = new List<GameObject>();
        foreach (var item in m_Castles)
        {
            float dis = Vector3.Distance(target.transform.position, item.transform.position);
            if (dis <= m_maxDistanceMovement && target != item)
            {
                nearCastles.Add(item);
            }
        }
        return nearCastles;
    }

    //сброс после отпускания кнопки выбора направления
    public void ClearSel()
    {
        if (SelectedCastles.Count > 0)
        {
            DeleteTraces(SelectedCastles[0], Vector3.zero);
            SelectedCastles[0].GetComponent<cakeslice.Outline>().eraseRenderer = true;
            SelectedCastles.Clear();
        }
        isHold[0] = false;
        isHold[1] = false;
    }

    public void DeleteTraces(GameObject first, GameObject trans)
    {
        Vector3 start = first.transform.position;
        Vector3 end = trans.transform.position;
        start.z = 0;
        end.z = 0;
        if (end != Vector3.zero)
        {
            DrawLine(start, end, true);
        }
    }
    public void DeleteTraces(GameObject first, Vector3 end)
    {
        Vector3 start = first.transform.position;
        start.z = 0;
        end.z = 0;
        GameObject[] traces = GameObject.FindGameObjectsWithTag("Traces");

        //удаляет пути для отображении линии
        foreach (GameObject trace in traces)
        {
            Vector3 tr = trace.transform.position;
            tr.z = 0;
            if (tr == start || tr == end)
            {
                GameObject.Destroy(trace);
            }
        }
        if (end != Vector3.zero)
        {
            DrawLine(start, end, true);
        }
    }

    //рисование линий между замками
    void DrawLineCastles()
    {
        foreach (var start in m_Castles)
        {
            foreach (var end in FindNearCastles(start))
            {
                DrawLine(start.transform.position, end.transform.position);
            }
        }
    }

    //рисование линии
    void DrawLine(Vector3 start, Vector3 end, bool con = false)
    {
        GameObject myLine = new GameObject();
        if (con)
        {
            myLine.tag = "Traces";
        }
        start.z = -2;
        end.z = -2;
        myLine.transform.position = start;
        myLine.AddComponent<LineRenderer>();
        LineRenderer lr = myLine.GetComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        //в зависимости от закреплена ли связь менять цвет
        if (con)
        {
            lr.startColor = Color.magenta;
            lr.endColor = Color.cyan;
            lr.sortingOrder = 1;
        }
        else
        {
            lr.startColor = Color.cyan;
            lr.endColor = Color.cyan;
            lr.sortingOrder = 0;
        }

        lr.useWorldSpace = true;
        lr.startWidth = 0.1f;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
    }

    void DestroyObj(string nameTag)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(nameTag);
        foreach (GameObject obj in objs)
            GameObject.Destroy(obj);
    }
}
