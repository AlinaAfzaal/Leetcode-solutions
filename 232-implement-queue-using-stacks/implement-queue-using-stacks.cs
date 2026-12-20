
public class MyQueue
{
    private Stack<int> input = new Stack<int>();
    private Stack<int> output = new Stack<int>();

    public MyQueue()
    {
    }

    public void Push(int x)
    {
        input.Push(x);
    }

    private void Move()
    {
        if (output.Count == 0)
        {
            while (input.Count > 0)
            {
                output.Push(input.Pop());
            }
        }
    }

    public int Pop()
    {
        Move();
        return output.Pop();
    }

    public int Peek()
    {
        Move();
        return output.Peek();
    }

    public bool Empty()
    {
        return input.Count == 0 && output.Count == 0;
    }
}
