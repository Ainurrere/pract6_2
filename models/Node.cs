namespace pract6_2
{
    public class Node<T>
    {
        public T Value { get; set; }
        public Node<T>? Left { get; set; }
        public Node<T>? Right { get; set; }

        // Используется AVL-деревом для быстрой балансировки.
        public int Height { get; set; }

        public Node(T value)
        {
            Value = value;
            Height = 0;
        }
    }
}
