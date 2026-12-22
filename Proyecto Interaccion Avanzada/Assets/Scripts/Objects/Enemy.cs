using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Enemy : MonoBehaviour
{
    private Heuristic heuristic;
    private List<(AStarNode node, float priority)> openList;
    private int enemyRow;
    private int enemyCol;

    private void Awake(){
        heuristic = new Heuristic();
        openList = new List<(AStarNode node, float priority)>();
    }

    public void SetPosition(int row, int col)
    {
        enemyRow = row;
        enemyCol = col;
    }

    public int[] GetPosition()
    {
        return new int[] {enemyRow, enemyCol};
    }

    //===============================
    //
    //THINK
    //
    //===============================

    public Action Think(Observation obs){
        Action[] listActions = obs.GetListOfActions();
        int numberRows = obs.GetMazeSize()[0];
        int numberCols = obs.GetMazeSize()[1];

        bool[,] closedList = new bool[numberRows,numberCols];
        AStarNode startNode = new AStarNode(enemyRow, enemyCol, null, 0, 0, null);
        openList.Add((startNode, startNode.f));
        openList.Sort((a, b) => a.priority.CompareTo(b.priority));

        while(openList.Count > 0){
            AStarNode node = openList[0].node;
            openList.RemoveAt(0);
            Observation obsClone = new Observation(obs.gameState);

            List<(int row, int col, Action action)> directions = new List<(int, int, Action)>
            {
                (0, 1, listActions[1]),
                (-1, 0, listActions[0]),
                (0, -1, listActions[3]),
                (1, 0, listActions[2])
            };

            foreach((int row, int col, Action action) direction in directions){
                int newRow = node.row + direction.row;
                int newCol = node.col + direction.col;

                if(obsClone.IsValid(newRow,newCol) && !closedList[newRow,newCol]){
                    int[] goal = obs.GetPlyPosition();
                    float g = node.g + 1;
                    float h = heuristic.GetScore(obs,new int[] {enemyRow,enemyCol});
                    AStarNode child = new AStarNode(newRow,newCol,node,g,h,direction.action);

                    if(child.row == goal[0] && child.col == goal[1]){
                        int[] start = new int[] {startNode.row, startNode.col};
                        List<Action> path = TracePath(child, start);
                        return path[0];
                    }

                    bool enter = true;
                    int dupe = -1;
                    for(int i = 0; i < openList.Count; i++){
                        if(openList[i].node.row == child.row && openList[i].node.col == child.col){
                            if(openList[i].node.f < child.f){
                                enter = false;
                                break;
                            }
                            dupe = i;
                        }
                    }

                    if(dupe != -1){
                        openList.RemoveAt(dupe);
                        openList.Sort((a, b) => a.priority.CompareTo(b.priority));
                    }

                    if(enter){
                        openList.Add((child, child.f));
                        openList.Sort((a, b) => a.priority.CompareTo(b.priority));
                    }
                }
            }

            closedList[node.row, node.col] = true;
        }

        return null;
    }

    //===============================
    //
    //TRACE PATH
    //
    //===============================

    private List<Action> TracePath(AStarNode node, int[] start){
        List<Action> path = new List<Action>();
        int row = start[0];
        int col = start[1];

        while(node.parent != null){
            path.Add(node.action);
            node = node.parent;
        }

        path.Reverse();
        return path;
    }
}
