using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;

public class BotController : Agent
{
    public GameObject m_armyPref;
    //public GameObject m_Map;
    public GameObject m_gamePlay;
    public int m_statusName;
    public int m_minActDur = 1;
    public int m_maxBranchSize1;
    public int m_maxBranchSize2;

    List<GameObject> Castles;
    List<GameObject> PropertyCastles = new List<GameObject>();
    int actDur = 1;
    bool action = false;

    private GamePlay gameScript;

    void Awake()
    {
        gameScript = m_gamePlay.GetComponent<GamePlay>();
        Castles = gameScript.m_Castles;
    }

    //для замедления бота
    float timer = 0.0f;
    void Update()
    {
        timer += Time.deltaTime;
        int sec = (int)(timer % 60);
        if (sec == actDur)
        {
            action = true;
            timer = 0.0f;
            sec = 0;
        }
    }

    public override void OnEpisodeBegin()
    {
        PropertyCastles.Clear();
        gameScript.ClearLvl();
        CheckProperties();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(PropertyCastles.Count);
        sensor.AddObservation(Castles.Count);
        int size = 2;
        foreach (var item in Castles)
        {
            sensor.AddObservation(item.GetComponent<CastleController>().m_status);
            sensor.AddObservation(item.GetComponent<CastleController>().units);
            size += 2;
        }
        for (int i = size; i < sensor.GetObservationShape()[0]; i++)
        {
            sensor.AddObservation(0);
        }
    }

    public override void OnActionReceived(float[] act)
    {
        if (action)
        {
            actDur = Mathf.FloorToInt(act[2] < m_minActDur ? m_minActDur : act[2]); //Выбор интервала между действиями
            int propNum = matchNum(act[0], PropertyCastles.Count, m_maxBranchSize1);//замки в подчинении

            List<GameObject> nearCastles = gameScript.FindNearCastles(PropertyCastles[propNum]);
            int allNum = matchNum(act[1], nearCastles.Count, m_maxBranchSize2); //все ближайщие замки

            //если замок отправления не свой, то поощрять
            if (nearCastles[allNum].GetComponent<CastleController>().m_status != m_statusName)
                AddReward(+0.05f);
            else
                AddReward(-0.01f);

            gameScript.TransitArmy(PropertyCastles[propNum], nearCastles[allNum]);
            CheckProperties();
            action = false;
        }
    }

    //оптимизация чисел
    int matchNum(float target, float count, int maxB)
    {
        int num = Mathf.RoundToInt(target * ((count - 1) / (maxB - 1)));
        return num;
    }

    void CheckProperties()
    {
        foreach (var item in Castles)
        {
            int k = item.GetComponent<CastleController>().m_status;
            if ( k == m_statusName)
            {
                if (!PropertyCastles.Contains(item))
                {
                    if (PropertyCastles.Count != 0)
                        AddReward(0.1f);
                    PropertyCastles.Add(item);
                }
            }
            else
            {
                if (PropertyCastles.Contains(item))
                {
                    PropertyCastles.Remove(item);
                    AddReward(-0.1f);
                }
            }
        }
        if (PropertyCastles.Count == 0)
        {
            if (m_statusName == 1) //Player
            {
              //  gameScript.LoseWin("You lose");
            }
            EndEpisode();
        }
        else if (PropertyCastles.Count == Castles.Count)
        {
            SetReward(1.0f);
            if (m_statusName == 1) //Player
            {
               // gameScript.LoseWin("You win");
            }
            EndEpisode();
        }
    }
}
