namespace H12
{
    public class Node<T>
    {
        public T? Data { get; set; }
        public Node<T>? Left { get; set; }
        public Node<T>? Right { get; set; }
        public Node(T? data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }
    public class MyBinaryTree<T> where T : IComparable<T>
    {
        public Node<T>? Head;
        public int Count { get; set; }
        public MyBinaryTree()
        {
            Head = null;
            Count = 0;
        }
        public void Add(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Head == null) {
                Head = newNode;
                Count++;
                return;
            }
            Node<T> current = Head;
            while (true)
            {
                if (data.CompareTo(current.Data) < 0)
                {
                    if (current.Left == null)
                    {
                        current.Left = newNode;
                        Count++;
                        return;
                    }
                    current = current.Left;
                }
                else
                {
                    if (current.Right == null)
                    {
                        current.Right = newNode;
                        Count++;
                        return;
                    } current = current.Right;
                }
            }
        }
        public void AddRecursive(T data)
        {
            Head = AddRecursiveHelper(Head, data);
        }
        private Node<T> AddRecursiveHelper(Node<T>? node, T data)
        {
            if (node == null)
            {
                Count++;
                return new Node<T>(data);
            }
            if (data.CompareTo(node.Data) < 0)
            {
                node.Left = AddRecursiveHelper(node.Left, data);
            }
            else
            {
                node.Right = AddRecursiveHelper(node.Right, data);
            }
            return node;
        }
        public bool Find(T value)
        {
            Node<T>? current = Head;
            while (current != null)
            {
                if (value.CompareTo(current.Data) == 0) { return true; }
                if (value.CompareTo(current.Data) < 0) { current = current.Left; }
                else {
                current = current.Right;
                }
            }
            return false;
        }
        public bool FindRecursive(T value)
        {
            return FindRecursiveHelper(Head, value);
        }
        private bool FindRecursiveHelper(Node<T>? node, T value)
        {
            if (node == null)
                return false;
            if (value.CompareTo(node.Data) == 0)
                return true;
            if (value.CompareTo(node.Data) < 0)
                return FindRecursiveHelper(node.Left, value);
            else
                return FindRecursiveHelper(node.Right, value);
        }
        public void PrintMinMax()
        {
            PrintMinMaxHelper(Head);
            Console.WriteLine();
        }
        private void PrintMinMaxHelper(Node<T>? node)
        {
            if (node != null) {
                PrintMinMaxHelper(node.Left);
                Console.Write(node.Data + "\t");
                PrintMinMaxHelper(node.Right);
            }
        }
        public void PrintMaxMin()
        {
            PrintMaxMinHelper(Head);
            Console.WriteLine();
        }
        private void PrintMaxMinHelper(Node<T>? node)
        {
            if (node != null) {
                PrintMaxMinHelper(node.Right);
                Console.Write(node.Data + "\t");
                PrintMaxMinHelper(node.Left);
            }
        }
    }
}
