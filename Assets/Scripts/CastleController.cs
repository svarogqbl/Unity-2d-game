using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CastleController : MonoBehaviour
{
    private int _units = 10;
    private GamePlay gameScript;

    public int speedBuildArmy = 3;
    public int maxUnits = 99;
    public GameObject gameObj;
    public GameObject unitsAmountObj;
    public int units
    {
        set
        {
            _units = value;
            UpdateUnitsUI();
        }

        get
        {
            return _units;
        }
    }
    public int m_status { get { return status; } }

    private int status = 0; //neutral

    Text unitsAmount;
    bool isContinue = false;
    float timer = 0.0f;
    GameObject[] conArr = new GameObject[2];

    void Awake()
    {
        gameScript = gameObj.GetComponent<GamePlay>();
        unitsAmount = unitsAmountObj.GetComponent<Text>();
        ClearStatus();
    }

    public void ClearStatus()
    {
        switch (this.name)
        {
            case "Player":
                ChangeStatus(1);
                break;
            case "Enemy":
                ChangeStatus(2);
                break;
            case "Enemy2":
                ChangeStatus(3);
                break;
            case "Enemy3":
                ChangeStatus(4);
                break;
            default:
                ChangeStatus(0);
                break;
        }
    }

    void Update()
    {
        if (gameScript.isHold[0] && gameScript.SelectedCastles.Count > 0)
        {
            Vector3 point = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            gameScript.DeleteTraces(gameScript.SelectedCastles[0], point);
        }

        //Перемещение войск
        if (status != 0)//neutral
        {
            timer += Time.deltaTime;
            if ((int)(timer % 60) == speedBuildArmy)
            {
                if (units < maxUnits)
                    units++;
                timer = 0;
                if (isContinue)
                {
                    gameScript.TransitArmy(conArr[0], conArr[1]);
                }
            }
        }
    }

    int holdCount = 0;
    void OnMouseDrag()
    {
        //если кнопку удерживают
        if (holdCount > 50)
        {
            gameScript.isHold[0] = true;
            conArr[0] = this.gameObject;
        }
        else
            holdCount++;
    }

    void OnMouseOver()
    {
        if (gameScript.isHold[0] && gameScript.SelectedCastles.Count > 0) //если кнопка зажата
        {
            gameScript.isHold[1] = true; // то засчитать вход
            gameScript.SelectedCastles[0].GetComponent<CastleController>().conArr[1] = this.gameObject;
        }
    }

    void OnMouseExit()
    {
        if (gameScript.isHold[0] && gameScript.SelectedCastles.Count > 0)
        {
            gameScript.isHold[1] = false;
        }
    }

    void OnMouseUp()
    {
        if (gameScript.isHold[1] && gameScript.isHold[0]) //если вход выполнен
        {
            gameScript.ClearSel();
            isContinue = true;
            gameScript.DeleteTraces(conArr[0], conArr[1]);
        }
        if (!gameScript.isHold[1] && gameScript.isHold[0])
        {
            gameScript.ClearSel();
            isContinue = false;
        }
        holdCount = 0;
    }

    void OnMouseDown()
    {
        // если статус замка не игрока и если количество выбранных замков равно 0
        if (status != 1 && gameScript.SelectedCastles.Count == 0)
            return;

        if (gameScript.SelectedCastles.Contains(this.gameObject))
            gameScript.SelectedCastles.Remove(this.gameObject);
        else
            gameScript.SelectedCastles.Add(this.gameObject);

        Debug.Log("before " + gameScript.SelectedCastles.Count);
        GetComponent<cakeslice.Outline>().eraseRenderer = !GetComponent<cakeslice.Outline>().eraseRenderer;

        if (gameScript.SelectedCastles.Count == 2)
        {
            gameScript.SelectedCastles[0].GetComponent<cakeslice.Outline>().eraseRenderer = true;
            gameScript.SelectedCastles[1].GetComponent<cakeslice.Outline>().eraseRenderer = true;
            gameScript.TransitArmy(gameScript.SelectedCastles[0], this.gameObject); //movement army
            if (!gameScript.isHold[0])
            {
                gameScript.SelectedCastles.Clear();
            }
        }
        // }
    }

    public void ArmyArrival(ArmyMove army)
    {
        if (army.status == status)
            units = Mathf.Clamp(_units + army.units, 0, maxUnits);
        else
        {
            units = Mathf.Clamp(_units - army.units, -100, maxUnits);
            if (units <= 0)
            {
                ChangeStatus(army.status);
                units = -units;
            }
        }
    }

    public void UpdateUnitsUI()
    {
        unitsAmount.text = _units.ToString();
    }

    public void DelCon()
    {
        isContinue = false;
    }

    void ChangeStatus(int st)
    {
        status = st;
        switch (status)
        {
            case 1: //player
                unitsAmount.color = new Color32(44, 34, 236, 255);
                break;
            case 2: //enemy
                unitsAmount.color = new Color32(221, 24, 24, 255);
                break;
            case 3: //enemy2
                unitsAmount.color = new Color32(126, 7, 169, 255);
                break;
            case 4: //enemy3
                unitsAmount.color = new Color32(204, 246, 0, 255);
                break;
            default: //neutral
                unitsAmount.color = new Color32(255, 255, 255, 255);
                break;
        }

    }
}

