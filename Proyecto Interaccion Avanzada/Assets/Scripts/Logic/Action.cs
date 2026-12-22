using UnityEngine;

public class Action
{
    private int action = 0;

    public int GetActionIndx(){
        return action;
    }

    public bool IsUp(){
        return action == 1;
    }

    public bool IsRight(){
        return action == 2;
    }

    public bool IsDown(){
        return action == 3;
    }

    public bool IsLeft(){
        return action == 4;
    }

    public bool IsUpArrow(){
        return action == 5;
    }

    public bool IsRightArrow(){
        return action == 6;
    }

    public bool IsDownArrow(){
        return action == 7;
    }

    public bool IsLeftArrow(){
        return action == 8;
    }

    public void SetUp(){
        action = 1;
    }

    public void SetRight(){
        action = 2;
    }

    public void SetDown(){
        action = 3;
    }

    public void SetLeft(){
        action = 4;
    }

    public void SetUpArrow(){
        action = 5;
    }

    public void SetRightArrow(){
        action = 6;
    }

    public void SetDownArrow(){
        action = 7;
    }

    public void SetLeftArrow(){
        action = 8;
    }

    public Action ReverseAction(){
        Action newAction = new Action();

        switch (action){
            case 1:
                newAction.SetDown();
                break;
            case 2:
                newAction.SetLeft();
                break;
            case 3:
                newAction.SetUp();
                break;
            case 4:
                newAction.SetRight();
                break;
        }

        return newAction;
    }

    public override string ToString()
    {
        return action switch
        {
            1 => "UP",
            2 => "RIGHT",
            3 => "DOWN",
            4 => "LEFT",
            5 => "UP_ARROW",
            6 => "RIGHT_ARROW",
            7 => "DOWN_ARROW",
            8 => "LEFT_ARROW",
            _ => ""
        };
    }
}
