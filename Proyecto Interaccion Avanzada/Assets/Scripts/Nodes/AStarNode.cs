using UnityEngine;

public class AStarNode
{
    public int row;
    public int col;
    public AStarNode parent;
    public float g;
    public float h;
    public float f;
    public Action action;

    public AStarNode(int row, int col, AStarNode parent, float g, float h, Action action){
        this.row = row;
        this.col = col;
        this.parent = parent;
        this.g = g;
        this.h = h;
        this.f = this.g + this.h;
        this.action = action;
    }
}
