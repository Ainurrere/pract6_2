using System;
using System.Collections.Generic;

namespace pract6_2
{
    public class BinarySearchTree<T> where T : IComparable<T>
    {
        public Node<T>? Root { get; protected set; }

        public virtual void Insert(T value)
        {
            Root = InsertNode(Root, value);
        }

        protected virtual Node<T> InsertNode(Node<T>? node, T value)
        {
            if (node == null)
                return new Node<T>(value);

            int cmp = value.CompareTo(node.Value);

            if (cmp < 0)
                node.Left = InsertNode(node.Left, value);
            else if (cmp > 0)
                node.Right = InsertNode(node.Right, value);

            return node;
        }

        public bool Search(T value)
        {
            return SearchNode(value) != null;
        }

        public bool Search(T value, out int comparisons)
        {
            comparisons = 0;
            Node<T>? current = Root;

            while (current != null)
            {
                comparisons++;
                int cmp = value.CompareTo(current.Value);

                if (cmp == 0)
                    return true;

                if (cmp < 0)
                    current = current.Left;
                else
                    current = current.Right;
            }

            return false;
        }

        protected Node<T>? SearchNode(T value)
        {
            Node<T>? current = Root;

            while (current != null)
            {
                int cmp = value.CompareTo(current.Value);

                if (cmp == 0)
                    return current;

                if (cmp < 0)
                    current = current.Left;
                else
                    current = current.Right;
            }

            return null;
        }

        public virtual void Delete(T value)
        {
            Root = DeleteNode(Root, value);
        }

        protected virtual Node<T>? DeleteNode(Node<T>? node, T value)
        {
            if (node == null)
                return null;

            int cmp = value.CompareTo(node.Value);

            if (cmp < 0)
            {
                node.Left = DeleteNode(node.Left, value);
            }
            else if (cmp > 0)
            {
                node.Right = DeleteNode(node.Right, value);
            }
            else
            {
                if (node.Left == null)
                    return node.Right;

                if (node.Right == null)
                    return node.Left;

                Node<T> minNode = FindMinNode(node.Right);
                node.Value = minNode.Value;
                node.Right = DeleteNode(node.Right, minNode.Value);
            }

            return node;
        }

        public T Min()
        {
            if (Root == null)
                throw new InvalidOperationException("Дерево пустое.");

            return FindMinNode(Root).Value;
        }

        protected Node<T> FindMinNode(Node<T> node)
        {
            Node<T> current = node;

            while (current.Left != null)
                current = current.Left;

            return current;
        }

        public T Max()
        {
            if (Root == null)
                throw new InvalidOperationException("Дерево пустое.");

            Node<T> current = Root;

            while (current.Right != null)
                current = current.Right;

            return current.Value;
        }

        // PreOrder итеративно.
        public List<T> PreOrder(Node<T>? node)
        {
            List<T> result = new List<T>();

            if (node == null)
                return result;

            Stack<Node<T>> stack = new Stack<Node<T>>();
            stack.Push(node);

            while (stack.Count > 0)
            {
                Node<T> current = stack.Pop();
                result.Add(current.Value);

                if (current.Right != null)
                    stack.Push(current.Right);

                if (current.Left != null)
                    stack.Push(current.Left);
            }

            return result;
        }

        public List<T> InOrderTraversal(Node<T>? node)
        {
            List<T> result = new List<T>();
            InOrder(node, result);
            return result;
        }

        private void InOrder(Node<T>? node, List<T> result)
        {
            if (node == null)
                return;

            InOrder(node.Left, result);
            result.Add(node.Value);
            InOrder(node.Right, result);
        }

        // PostOrder рекурсивно.
        public List<T> PostOrder(Node<T>? node)
        {
            List<T> result = new List<T>();
            PostOrderRec(node, result);
            return result;
        }

        private void PostOrderRec(Node<T>? node, List<T> result)
        {
            if (node == null)
                return;

            PostOrderRec(node.Left, result);
            PostOrderRec(node.Right, result);
            result.Add(node.Value);
        }

        public List<T> LevelOrder(Node<T>? node)
        {
            List<T> result = new List<T>();

            if (node == null)
                return result;

            Queue<Node<T>> queue = new Queue<Node<T>>();
            queue.Enqueue(node);

            while (queue.Count > 0)
            {
                Node<T> current = queue.Dequeue();
                result.Add(current.Value);

                if (current.Left != null)
                    queue.Enqueue(current.Left);

                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }

            return result;
        }

        public void PrintTree()
        {
            PrintTree(false);
        }

        public void PrintTree(bool showBalance)
        {
            if (Root == null)
            {
                Console.WriteLine("Дерево пустое.");
                return;
            }

            Console.WriteLine("Root: " + FormatNode(Root, showBalance));
            PrintNode(Root.Left, "", true, "L", showBalance);
            PrintNode(Root.Right, "", false, "R", showBalance);
        }

        private void PrintNode(Node<T>? node, string indent, bool isLeft, string label, bool showBalance)
        {
            if (node == null)
                return;

            if (isLeft)
                Console.Write(indent + "├── ");
            else
                Console.Write(indent + "└── ");

            ConsoleColor oldColor = Console.ForegroundColor;

            if (label == "L")
                Console.ForegroundColor = ConsoleColor.Green;
            else
                Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(label + ": " + FormatNode(node, showBalance));
            Console.ForegroundColor = oldColor;

            string newIndent;

            if (isLeft)
                newIndent = indent + "│   ";
            else
                newIndent = indent + "    ";

            PrintNode(node.Left, newIndent, true, "L", showBalance);
            PrintNode(node.Right, newIndent, false, "R", showBalance);
        }

        private string FormatNode(Node<T> node, bool showBalance)
        {
            if (!showBalance)
                return node.Value!.ToString()!;

            return node.Value!.ToString() + "(" + BalanceFactor(node) + ")";
        }

        public int Height(T value)
        {
            Node<T>? node = SearchNode(value);

            if (node == null)
                return -1;

            return GetHeight(node);
        }

        protected int GetHeight(Node<T>? node)
        {
            if (node == null)
                return -1;

            int leftHeight = GetHeight(node.Left);
            int rightHeight = GetHeight(node.Right);

            if (leftHeight > rightHeight)
                return leftHeight + 1;

            return rightHeight + 1;
        }

        public int Depth(T value)
        {
            Node<T>? current = Root;
            int depth = 0;

            while (current != null)
            {
                int cmp = value.CompareTo(current.Value);

                if (cmp == 0)
                    return depth;

                if (cmp < 0)
                    current = current.Left;
                else
                    current = current.Right;

                depth++;
            }

            return -1;
        }

        public int BalanceFactor(Node<T>? node)
        {
            if (node == null)
                return 0;

            return GetHeight(node.Left) - GetHeight(node.Right);
        }

        public int BalanceFactor(T value)
        {
            Node<T>? node = SearchNode(value);

            if (node == null)
                return 0;

            return BalanceFactor(node);
        }

        public bool IsBalanced()
        {
            return IsBalancedNode(Root);
        }

        private bool IsBalancedNode(Node<T>? node)
        {
            if (node == null)
                return true;

            int bf = BalanceFactor(node);

            if (bf < -1 || bf > 1)
                return false;

            return IsBalancedNode(node.Left) && IsBalancedNode(node.Right);
        }
    }
}
