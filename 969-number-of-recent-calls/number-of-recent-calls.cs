
public class RecentCounter
{
    private Queue<int> queue = new Queue<int>();

    public RecentCounter()
    {
    }

    public int Ping(int t)
    {
        queue.Enqueue(t);

        while (queue.Peek() < t - 3000)
        {
            queue.Dequeue();
        }

        return queue.Count;
    }
}
