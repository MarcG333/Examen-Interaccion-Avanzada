using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Dungeon : MonoBehaviour
{
    [Header("Tiles + Camera")]
    public Tilemap tilemap;
    public TileBase[] tiles;
    public CameraMovement camera;

    [Header("Objects")]
    public GameObject coin;
    public GameObject enemy;

    private int[,] cell = {};

    private int[,] lastSolution;
    private int[,] solution;

    [Header("Maze size")]
    public int numberRows = 50;
    public int numberCols = 50;

    [Header("Room size")]
    public int minLeafSize = 12;
    public int minRoomSize = 5;
    public int marginLeafRoom = 1;

    private BSPNode root;
    private System.Random rng;
    private int numberRooms;

    public int totalCoins;
    public int totalEnemies;
    public List<Enemy> enemies;

    public void GenerateDungeon(){
        cell = Generate();
    }

    public int[,] GetDungeonCells()
    {
        return cell;
    }

    //================================================
    //Significado números casillas
    //  0 - Suelo
    //  1 - Inicio
    //  2 - Oro
    //  3 - Pared
    //  4 - Enemigos
    //================================================

    //================================================
    //Significado tipo de habitación
    //  0 - Vacío
    //  1 - Inicio
    //  2 - Oro
    //  4 - Enemigos
    //================================================

    //================================================
    //
    //FUNCIONES AUXILIARES
    //
    //================================================

    public int GetCell(int row, int col){
        return cell[row, col];
    }

    public bool IsEmpty(int row, int col){
        return cell[row, col] == 0;
    }

    public bool IsStart(int row, int col){
        return cell[row, col] == 1;
    }

    public bool IsWall(int row, int col){
        return cell[row, col] == 3;
    }
    
    public bool IsIntoDungeon(int row, int col){
        return row >= 0 && row < numberRows && col >= 0 && col < numberCols;
    }

    public bool IsValidPosition(int row, int col){
        return IsIntoDungeon(row,col) && !IsWall(row,col);
    }

    public Vector3 GetWorldPosition(int row, int column)
    {
        Vector3Int cellPosition = new Vector3Int(column, -row, 0);

        return tilemap.GetCellCenterWorld(cellPosition);
    }

    //================================================
    //PRINT DUNGEON
    //================================================
    public void PrintDungeon(){
        for (int y = 0; y < cell.GetLength(0); y++)
        {
            for (int x = 0; x < cell.GetLength(1); x++)
            {
                int id = cell[y, x];

                if (id >= 0 && id < tiles.Length && tiles[id] != null)
                {
                    tilemap.SetTile(new Vector3Int(x, -y, 0), tiles[id]);

                    if(id == 2)
                    {
                        Vector3 position = GetWorldPosition(y, x);
                        position = new Vector3(position.x, position.y, -1);

                        Instantiate(
                            coin,
                            position,
                            Quaternion.identity
                        );
                    }
                    else if(id == 4)
                    {
                        Vector3 position = GetWorldPosition(y, x);
                        position = new Vector3(position.x, position.y, -1);

                        GameObject enemyObj = Instantiate(
                            enemy,
                            position,
                            Quaternion.identity
                        );

                        Enemy enemyInst = enemyObj.GetComponent<Enemy>();

                        enemyInst.SetPosition(y,x);
                        enemies.Add(enemyInst);
                    }

                }
            }
        }

        camera.FitCameraToMaze();
    }

    //================================================
    //
    //GENERACION
    //
    //================================================

    private int[,] Generate(){
        //Inicializar variables
        numberRooms = 0;
        rng = new System.Random();
        totalCoins = 0;
        totalEnemies = 0;
        enemies = new List<Enemy> {};
        
        solution = new int[numberRows, numberCols];
        for (int y = 0; y < numberRows; y++)
        {
            for (int x = 0; x < numberCols; x++)
            {
                solution[y, x] = 3;
            }
        }

        root = new BSPNode(0,0,numberCols,numberRows,null,null,null,0);
        //================
        
        //Llamar a funciones
        Split(root);
        CreateRooms(root);
        ConnectRooms(root);
        CreateRoomTypes(root);
        //================

        lastSolution = solution;
        return lastSolution;
    }

    //================================================
    //SPLIT
    //================================================
    private void Split(BSPNode node){
        //Comprobar si se puede splitear
        bool canSplitX = node.width >= 2*minLeafSize;
        bool canSplitY = node.height >= 2*minLeafSize;
        if(!canSplitX && !canSplitY){
            return;
        }

        //Seleccion del eje a splitear
        bool splitX = false;
        if(canSplitX && canSplitY){
            if(rng.NextDouble() < 0.5){
                if(rng.NextDouble() < 0.5){
                    splitX = true;
                }else{
                    splitX = false;
                }
            }else{
                if(node.width > node.height*1.25){
                    splitX = true;
                }else if(node.width*1.25 < node.height){
                    splitX = false;
                }else{
                    if(rng.NextDouble() < 0.5){
                        splitX = true;
                    }else{
                        splitX = false;
                    }
                }
            }
        }else{
            splitX = canSplitX;
        }

        //Spliteacion del eje
        if(splitX){
            int splitPos = rng.Next(minLeafSize, node.width - minLeafSize);
            node.childLeft = new BSPNode(node.x, node.y, splitPos, node.height, null, null, null, 0);
            node.childRight = new BSPNode(node.x + splitPos, node.y, node.width - splitPos, node.height, null, null, null, 0);
        }else{
            int splitPos = rng.Next(minLeafSize, node.height - minLeafSize);
            node.childLeft = new BSPNode(node.x, node.y, node.width, splitPos, null, null, null, 0);
            node.childRight = new BSPNode(node.x, node.y + splitPos, node.width, node.height - splitPos, null, null, null, 0);
        }

        Split(node.childLeft);
        Split(node.childRight);
    }

    //================================================
    //CREATE ROOMS
    //================================================
    private void CreateRooms(BSPNode node){
        //Comprobar si es hoja
        if(!node.IsLeaf()){
            CreateRooms(node.childLeft);
            CreateRooms(node.childRight);
            return;
        }

        //Crear el tamaño aleatori0 de la habitacion
        int availableWidth = node.width - 2*marginLeafRoom;
        int availableHeight = node.height - 2*marginLeafRoom;
        if(availableWidth < minRoomSize || availableHeight < minRoomSize){
            return;
        }
        int roomWidth = rng.Next(minRoomSize, availableWidth);
        int roomHeight = rng.Next(minRoomSize, availableHeight);

        //Posicionar la sala
        int roomX = rng.Next(node.x + marginLeafRoom, node.x + node.width - marginLeafRoom - roomWidth);
        int roomY = rng.Next(node.y + marginLeafRoom, node.y + node.height - marginLeafRoom - roomHeight);

        //Pintar la sala de 0
        for(int y = roomY; y < roomY+roomHeight; y++){
            for(int x = roomX; x < roomX+roomWidth; x++){
                solution[y,x] = 0;
            }
        }

        //Guardar posiciones de cada nodo y asignarles tipo
        node.x = roomX;
        node.y = roomY;
        node.width = roomWidth;
        node.height = roomHeight;
        node.roomCenter = new int[] {roomX+roomWidth/2, roomY+roomHeight/2};
        if (numberRooms == 0)
        {
            node.roomType = 1;
        }
        else if (numberRooms == 1)
        {
            node.roomType = 4;
        }
        else if (numberRooms == 2)
        {          
            node.roomType = 2; 
        }
        else if (rng.NextDouble() < 0.4){                    
            node.roomType = 2;                   
        }
        else
        {
            node.roomType = 4;
        }
        numberRooms += 1;
    }

    //================================================
    //CONNECT ROOMS
    //================================================
    private void ConnectRooms(BSPNode node){
        //Comprobar si es hoja
        if(node.IsLeaf()){
            return;
        }

        //Conectar los hijos
        ConnectRooms(node.childLeft);
        ConnectRooms(node.childRight);

        //Conectar las salas
        BSPNode startNode = GetRoomNode(node.childLeft);
        BSPNode endNode = GetRoomNode(node.childRight);
        ConnectRoomSides(startNode,endNode);
    }

    private BSPNode GetRoomNode(BSPNode node){
        //Obtener el centro del nodo (o de uno de sus hijos)
        if(node.IsLeaf()){
            return node;
        }

        BSPNode childNode;
        if(rng.NextDouble() < 0.5){
            childNode = GetRoomNode(node.childLeft);
        }else{
            childNode = GetRoomNode(node.childRight);
        }
        return childNode;
    }

    private void ConnectRoomSides(BSPNode startNode, BSPNode endNode)
    {
        // Límites de las habitaciones
        int startNodeLeft = startNode.x;
        int startNodeRight = startNode.x + startNode.width - 1;
        int startNodeTop = startNode.y;
        int startNodeBottom = startNode.y + startNode.height - 1;

        int endNodeLeft = endNode.x;
        int endNodeRight = endNode.x + endNode.width - 1;
        int endNodeTop = endNode.y;
        int endNodeBottom = endNode.y + endNode.height - 1;

        // Distancia horizontal y vertical entre las dos habitaciones desde los bordes
        int dx = Mathf.Max(
            0,
            Mathf.Max(startNodeLeft - endNodeRight - 1, endNodeLeft - startNodeRight - 1)
        );

        int dy = Mathf.Max(
            0,
            Mathf.Max(startNodeTop - endNodeBottom - 1, endNodeTop - startNodeBottom - 1)
        );

        int startX, startY;
        int endX, endY;

        if (dx <= dy)
        {
            // Conectar por los laterales izquierdo/derecho

            int minY = Mathf.Max(startNodeTop, endNodeTop);
            int maxY = Mathf.Min(startNodeBottom, endNodeBottom);

            if (startNodeRight < endNodeLeft)
            {
                startX = startNodeRight;
                endX = endNodeLeft;
            }
            else
            {
                startX = startNodeLeft;
                endX = endNodeRight;
            }

            if (minY <= maxY)
            {
                startY = endY = rng.Next(minY, maxY + 1);
            }
            else
            {
                startY = Mathf.Clamp(
                    endNodeTop > startNodeBottom ? startNodeBottom : startNodeTop,
                    startNodeTop, startNodeBottom
                );

                endY = Mathf.Clamp(startY, endNodeTop, endNodeBottom);
            }
        }
        else
        {
            // Conectar por los laterales superior/inferior

            int minX = Mathf.Max(startNodeLeft, endNodeLeft);
            int maxX = Mathf.Min(startNodeRight, endNodeRight);

            if (startNodeBottom < endNodeTop)
            {
                startY = startNodeBottom;
                endY = endNodeTop;
            }
            else
            {
                startY = startNodeTop;
                endY = endNodeBottom;
            }

            if (minX <= maxX)
            {
                startX = endX = rng.Next(minX, maxX + 1);
            }
            else
            {
                startX = Mathf.Clamp(
                    endNodeLeft > startNodeRight ? startNodeRight : startNodeLeft,
                    startNodeLeft, startNodeRight
                );

                endX = Mathf.Clamp(startX, endNodeLeft, endNodeRight);
            }
        }

        int[] start = new int[] {startX, startY};
        int[] end = new int[] {endX, endY};

        CreateCorridor(start, end);
    }

    private void CreateCorridor(int[] start, int[] end){
        //inicializar
        int startX = start[0];
        int startY = start[1];
        int endX = end[0];
        int endY = end[1];

        //Crear pasillos
        CreateCorridorHorizontal(startX, endX, startY);
        CreateCorridorVertical(startY, endY, endX);
    }

    private void CreateCorridorHorizontal(int start, int end, int y){
        int minPos = Mathf.Min(start,end);
        int maxPos = Mathf.Max(start,end);
        for(int x = minPos; x <= maxPos; x++){
            solution[y,x] = 0;
        }
    }

    private void CreateCorridorVertical(int start, int end, int x){
        int minPos = Mathf.Min(start,end);
        int maxPos = Mathf.Max(start,end);
        for(int y = minPos; y <= maxPos; y++){
            solution[y,x] = 0;
        }
    }

    //================================================
    //CREATE ROOM TYPES
    //================================================
    private void CreateRoomTypes(BSPNode node){
        if(node.IsLeaf()){
            if(node.roomCenter is null){
                return;
            }

            if(node.roomType == 1){
                solution[node.roomCenter[1],node.roomCenter[0]] = 1;
            }
            else if (node.roomType == 2)
            {
                int randomNumber = rng.Next(2,4);
                totalCoins += randomNumber;
                ChangeNCells(node,randomNumber,node.roomType);
            }
            else if (node.roomType == 4)
            {
                int randomNumber = rng.Next(2,4);
                totalEnemies += randomNumber;
                ChangeNCells(node,randomNumber,node.roomType);
            }

            return;
        }

        CreateRoomTypes(node.childLeft);
        CreateRoomTypes(node.childRight);
    }

    private void ChangeNCells(BSPNode node, int n, int type)
    {
        int x;
        int y;

        for (int i = 0; i < n; i++)
        {
            while (true)
            {
                x = rng.Next(node.x, node.x + node.width);
                y = rng.Next(node.y, node.y + node.height);
                if (solution[y,x] == 0)
                {
                    break;
                }
            }
            solution[y,x] = type;
        }
    }
}
