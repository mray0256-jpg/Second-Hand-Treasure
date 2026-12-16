using System;
using System.Collections.Generic;
using UnityEngine;


public class PriorityQueue<T>
{
    private struct Node
    {
        public T Item;
        public float Priority;
        public long InsertionOrder;

        public Node(T item, float priority, long insertionOrder)
        {
            Item = item;
            Priority = priority;
            InsertionOrder = insertionOrder;
        }
    }

    private readonly List<Node> heap = new List<Node>();
    private long nextInsertionOrder;

    public int Count => heap.Count;

    public void Enqueue(T item, float priority)
    {
        if (float.IsNaN(priority))
            throw new ArgumentException("Priority cannot be NaN.", nameof(priority));

        Node node = new Node(item, priority, nextInsertionOrder++);
        heap.Add(node);

        HeapifyUp(heap.Count - 1);
    }

    public T Dequeue()
    {
        if (heap.Count == 0)
            throw new InvalidOperationException("The priority queue is empty.");

        T item = heap[0].Item;
        RemoveRoot();

        return item;
    }

    public bool TryDequeue(out T item)
    {
        if (heap.Count == 0)
        {
            item = default;
            return false;
        }

        item = heap[0].Item;
        RemoveRoot();

        return true;
    }

    public T Peek()
    {
        if (heap.Count == 0)
            throw new InvalidOperationException("The priority queue is empty.");

        return heap[0].Item;
    }

    public bool TryPeek(out T item)
    {
        if (heap.Count == 0)
        {
            item = default;
            return false;
        }

        item = heap[0].Item;
        return true;
    }

    public void Clear()
    {
        heap.Clear();
        nextInsertionOrder = 0;
    }

    private void RemoveRoot()
    {
        int lastIndex = heap.Count - 1;

        heap[0] = heap[lastIndex];
        heap.RemoveAt(lastIndex);

        if (heap.Count > 0)
            HeapifyDown(0);
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;

            if (!HasHigherPriority(heap[index], heap[parentIndex]))
                break;

            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void HeapifyDown(int index)
    {
        while (true)
        {
            int leftChild = index * 2 + 1;
            int rightChild = index * 2 + 2;
            int bestIndex = index;

            if (leftChild < heap.Count &&
                HasHigherPriority(heap[leftChild], heap[bestIndex]))
            {
                bestIndex = leftChild;
            }

            if (rightChild < heap.Count &&
                HasHigherPriority(heap[rightChild], heap[bestIndex]))
            {
                bestIndex = rightChild;
            }

            if (bestIndex == index)
                break;

            Swap(index, bestIndex);
            index = bestIndex;
        }
    }

    private static bool HasHigherPriority(Node a, Node b)
    {
        if (a.Priority < b.Priority)
            return true;

        if (a.Priority > b.Priority)
            return false;

        // Earlier items win when priorities are equal.
        return a.InsertionOrder < b.InsertionOrder;
    }

    private void Swap(int a, int b)
    {
        Node temporary = heap[a];
        heap[a] = heap[b];
        heap[b] = temporary;
    }
}
public class VoxelPathfinder : MonoBehaviour
{
    [SerializeField] public float movementSpeed = 4f;
    //could add accel and angular based params

    private Vector3Int[] adjacencies = {
        new Vector3Int(1, 0, 0), new Vector3Int(1, 1, 0), new Vector3Int(1, -1, 0),
        new Vector3Int(-1, 0, 0), new Vector3Int(-1, 1, 0), new Vector3Int(-1, -1, 0),
        new Vector3Int(0, 0, 1), new Vector3Int(0, 1, 1), new Vector3Int(0, -1, 1),
        new Vector3Int(0, 0, -1), new Vector3Int(0, 1, -1), new Vector3Int(0, -1, -1)
    };

    public List<Vector3Int> currentPath;
    public Vector3 direction = Vector3.back;
    private Vector3 Pos;
    public Vector3 targetPosition;
    private int pathIndex;

    public bool isDynamicBox = false;
    public bool movingVertically = false;

    public bool isFollowingPath;
    public bool isPushingBox;
    int maxCellScore;
    public void QueuePath(List<Vector3Int> path, bool movingBox = false)
    {
        if (path == null || path.Count == 0)
        {
            EndPath();
            return;
        }

        if (movingBox) isPushingBox = true;
        else isPushingBox = false;

        currentPath = path;

        //skip starting cell
        pathIndex = path.Count > 1 ? 1 : 0;
        isFollowingPath = true;
    }

    public void EndPath()
    {
        currentPath = null;
        pathIndex = 0;
        isFollowingPath = false;
    }

    void Update()
    {
        if (isFollowingPath)
        {
            Vector3Int loc = currentPath[pathIndex];
            if (maxCellScore > 0 && (VoxelMap.validSpot[loc.x, loc.y, loc.z] > maxCellScore || VoxelMap.validSpot[loc.x, loc.y + 1, loc.z] > maxCellScore)) 
            { 
                EndPath(); 
                return; 
            }
            if (!isDynamicBox) targetPosition = VoxelMap.getWSforCharacters(currentPath[pathIndex]) + 0.5f * Vector3.down;
            else targetPosition = VoxelMap.getPositionInWS(currentPath[pathIndex]) + VoxelMap.center;
            //could implement accel or a better system. For now, this is fine.
            direction = (transform.position - targetPosition).normalized;
            if(transform.position.y != targetPosition.y) movingVertically = true;
            else movingVertically = false;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
            {
                //snap to node
                transform.position = targetPosition;
                pathIndex++;

                if (pathIndex >= currentPath.Count) EndPath();
            }
        }
    }

    private static int Heuristic(Vector3Int cell, Vector3Int target)
    {
        //anti pythag theorem >:)
        //in A* pathfanding this is called the heuristic (aka distance guess)
        return Mathf.Abs(target.x - cell.x) + Mathf.Abs(target.y - cell.y) + Mathf.Abs(target.z - cell.z);
    }

    private void generatePath(Dictionary<Vector3Int, Vector3Int> pathNodes, Vector3Int end)
    {
        //Debug.Log("Path found!");
        List<Vector3Int> path = new() { end };

        while (pathNodes.TryGetValue(end, out Vector3Int next))
        {
            end = next;
            path.Add(end);
        }

        path.Reverse();
        QueuePath(path);
    }
    private int movementCost(Vector3Int to, Vector3Int from, bool includeCellAbove = true)
    {
        //high cost for vertical displacement
        //return int must be >= 1
        int baseWeight = VoxelMap.validSpot[to.x, to.y, to.z];
        int weightAbove = to.y < 7 ? VoxelMap.validSpot[to.x, to.y + 1, to.z] : 0;
        if (!includeCellAbove) weightAbove = 0;
        if (to.y == from.y + 1 || to.y == from.y - 1) return baseWeight + weightAbove + 2;
        else return baseWeight + weightAbove;
    }

    public void voxelPathFinding(Vector3 pointWS, bool guaranteedPath = false, int maxCellScore = -1)
    {
        Pos = this.transform.position + Vector3.down;//for 2-tall characters by default position is 1 unit too high
        this.maxCellScore = maxCellScore;
        if (!VoxelMap.getPositionInGrid(Pos, out Vector3Int start)) { Debug.Log("Character is in invalid location!"); return; }
        //Debug.Log("Beginning pathfinding");
        //convert to local space
        if (!VoxelMap.getPositionInGrid(pointWS, out Vector3Int end)) return;

        //Debug.Log($"Character going from {start} to {end}. In WS: {Pos} to {pointWS}.");

        //A* pathfinding
        PriorityQueue<Vector3Int> pq = new();
        HashSet<Vector3Int> processedCells = new();
        Dictionary<Vector3Int, Vector3Int> parentCell = new();

        //parentScore++;
        Dictionary<Vector3Int, int> gScore = new() { [start] = 0 };

        Vector3Int bestCandidate = Vector3Int.zero;
        int bestCost = int.MaxValue;

        //effectively dist(node, end);
        pq.Enqueue(start, Heuristic(start, end));
        while (pq.Count != 0)
        {
            Vector3Int testCell = pq.Dequeue();

            //in case we already processed the cell, we don't want to process it again
            if (!processedCells.Add(testCell)) continue;

            if (testCell == end) { generatePath(parentCell, testCell); return; }

            foreach (Vector3Int adjacentTile in adjacencies)
            {
                Vector3Int adj = adjacentTile + testCell;
                if (!VoxelMap.isCellAir(adj)) continue;

                int movement = movementCost(adj, testCell);
                if (maxCellScore > 0 && movement > maxCellScore) { Debug.Log("Laser! Skipping..."); continue; }//NPC cannot walk on cell type!

                int tentativeGScore = gScore[testCell] + movement;

                bool hasExistingScore = gScore.TryGetValue(adj, out int existingGScore);
                if (hasExistingScore && tentativeGScore >= existingGScore) continue;

                //cheaper route discovered!
                parentCell[adj] = testCell;
                gScore[adj] = tentativeGScore;

                int distanceToEnd = Heuristic(adj, end);
                int estimatedTotalCost = tentativeGScore + distanceToEnd;

                if (estimatedTotalCost < bestCost)
                {
                    bestCost = estimatedTotalCost;
                    bestCandidate = adj;
                }

                pq.Enqueue(adj, estimatedTotalCost);
            }
        }
        if(guaranteedPath && bestCost < 1e7)
        {
            generatePath(parentCell, bestCandidate); return;
        }
        else Debug.Log("No path found.");
    }
}
