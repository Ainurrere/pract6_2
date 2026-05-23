using System;
using System.Collections.Generic;

namespace pract6_2
{
    public class AVLTree<T> : BinarySearchTree<T> where T : IComparable<T>
    {
        private readonly List<string> _rotations = new List<string>();

        public bool PrintRotationMessages { get; set; } = true;

        public override void Insert(T value)
        {
            Root = InsertAvl(Root, value);
        }

        private Node<T> InsertAvl(Node<T>? node, T value)
        {
            if (node == null)
                return new Node<T>(value);

            int cmp = value.CompareTo(node.Value);

            if (cmp < 0)
                node.Left = InsertAvl(node.Left, value);
            else if (cmp > 0)
                node.Right = InsertAvl(node.Right, value);
            else
                return node;

            UpdateHeight(node);
            return Balance(node);
        }

        public override void Delete(T value)
        {
            Root = DeleteAvl(Root, value);
        }

        private Node<T>? DeleteAvl(Node<T>? node, T value)
        {
            if (node == null)
                return null;

            int cmp = value.CompareTo(node.Value);

            if (cmp < 0)
            {
                node.Left = DeleteAvl(node.Left, value);
            }
            else if (cmp > 0)
            {
                node.Right = DeleteAvl(node.Right, value);
            }
            else
            {
                if (node.Left == null)
                    return node.Right;

                if (node.Right == null)
                    return node.Left;

                Node<T> minNode = FindMinNode(node.Right);
                node.Value = minNode.Value;
                node.Right = DeleteAvl(node.Right, minNode.Value);
            }

            UpdateHeight(node);
            return Balance(node);
        }

        public Node<T> Balance(Node<T> node)
        {
            int balance = GetAvlBalance(node);

            if (balance > 1)
            {
                if (GetAvlBalance(node.Left) >= 0)
                    return RotateRight(node);      // LL

                return RotateRightLeft(node);      // LR
            }

            if (balance < -1)
            {
                if (GetAvlBalance(node.Right) <= 0)
                    return RotateLeft(node);       // RR

                return RotateLeftRight(node);      // RL
            }

            return node;
        }

        // Малый левый поворот: RR-ситуация.
        public Node<T> RotateLeft(Node<T> node)
        {
            AddRotation("Выполнен малый левый поворот (RR) на узле " + node.Value);
            return RotateLeftInternal(node);
        }

        // Малый правый поворот: LL-ситуация.
        public Node<T> RotateRight(Node<T> node)
        {
            AddRotation("Выполнен малый правый поворот (LL) на узле " + node.Value);
            return RotateRightInternal(node);
        }

        // Большой левый поворот: RL-ситуация.
        public Node<T> RotateLeftRight(Node<T> node)
        {
            AddRotation("Выполнен большой левый поворот (RL) на узле " + node.Value);

            if (node.Right != null)
                node.Right = RotateRightInternal(node.Right);

            return RotateLeftInternal(node);
        }

        // Большой правый поворот: LR-ситуация.
        public Node<T> RotateRightLeft(Node<T> node)
        {
            AddRotation("Выполнен большой правый поворот (LR) на узле " + node.Value);

            if (node.Left != null)
                node.Left = RotateLeftInternal(node.Left);

            return RotateRightInternal(node);
        }

        public void PrintRotations()
        {
            if (_rotations.Count == 0)
            {
                Console.WriteLine("Поворотов не было.");
                return;
            }

            Console.WriteLine("Список выполненных поворотов:");

            for (int i = 0; i < _rotations.Count; i++)
                Console.WriteLine((i + 1) + ". " + _rotations[i]);
        }

        public void ClearRotations()
        {
            _rotations.Clear();
        }

        private void AddRotation(string text)
        {
            _rotations.Add(text);

            if (PrintRotationMessages)
                Console.WriteLine(text);
        }

        private Node<T> RotateLeftInternal(Node<T> node)
        {
            Node<T>? newRoot = node.Right;

            if (newRoot == null)
                return node;

            Node<T>? movedSubtree = newRoot.Left;

            newRoot.Left = node;
            node.Right = movedSubtree;

            UpdateHeight(node);
            UpdateHeight(newRoot);

            return newRoot;
        }

        private Node<T> RotateRightInternal(Node<T> node)
        {
            Node<T>? newRoot = node.Left;

            if (newRoot == null)
                return node;

            Node<T>? movedSubtree = newRoot.Right;

            newRoot.Right = node;
            node.Left = movedSubtree;

            UpdateHeight(node);
            UpdateHeight(newRoot);

            return newRoot;
        }

        private int GetNodeHeight(Node<T>? node)
        {
            if (node == null)
                return -1;

            return node.Height;
        }

        private void UpdateHeight(Node<T> node)
        {
            int leftHeight = GetNodeHeight(node.Left);
            int rightHeight = GetNodeHeight(node.Right);

            if (leftHeight > rightHeight)
                node.Height = leftHeight + 1;
            else
                node.Height = rightHeight + 1;
        }

        private int GetAvlBalance(Node<T>? node)
        {
            if (node == null)
                return 0;

            return GetNodeHeight(node.Left) - GetNodeHeight(node.Right);
        }
    }
}
