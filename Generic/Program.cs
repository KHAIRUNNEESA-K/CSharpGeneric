public class Generic<T>
{
    List<T> list = new List<T>();
    public void Add(T item)
    {
        list.Add(item);
    }
    public void Remove(T item)
    {
        list.Remove(item);
    }
    public void Display()
    {
        foreach (T item in list)
        {
            Console.WriteLine(item);
        }
    }
}
public class Mainclass
{
    static void Main(string[] args)
    {
        Generic<int> list = new Generic<int>();
        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.Add(4);
        list.Display();

        Generic<String> lists=new Generic<String>();
        lists.Add("a")
    }
}