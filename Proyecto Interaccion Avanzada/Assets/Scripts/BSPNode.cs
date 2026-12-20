using UnityEngine;

public class BSPNode
{
    public int x;
    public int y;
    public int width;
    public int height;
    public BSPNode childLeft;
    public BSPNode childRight;
    public int[] roomCenter;

    public int roomType;

    public BSPNode(int x, int y, int width, int height, BSPNode childLeft, BSPNode childRight, int[] roomCenter, int roomType){
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
        this.childLeft = childLeft;
        this.childRight = childRight;
        this.roomCenter = roomCenter;
        this.roomType = roomType;
    }

    public bool IsLeaf(){
        return childLeft is null && childRight is null;
    }
}
