using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace pract6_2
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            AVLTree<int> avl = new AVLTree<int>();
            bool run = true;

            while (run)
            {
                Console.WriteLine();
                Console.WriteLine("===== Практическая 06, часть 2. AVL-дерево =====");
                Console.WriteLine("1. Добавить элемент в AVL");
                Console.WriteLine("2. Удалить элемент из AVL");
                Console.WriteLine("3. Найти элемент в AVL");
                Console.WriteLine("4. Вывести AVL-дерево");
                Console.WriteLine("5. Обходы AVL-дерева");
                Console.WriteLine("6. Min / Max AVL");
                Console.WriteLine("7. Показать список поворотов");
                Console.WriteLine("8. Сравнить BST и AVL на 1000 упорядоченных элементах");
                Console.WriteLine("9. Демо данных варианта 2");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddToAvl(avl);
                        break;

                    case "2":
                        DeleteFromAvl(avl);
                        break;

                    case "3":
                        SearchInTree(avl);
                        break;

                    case "4":
                        avl.PrintTree(true);
                        break;

                    case "5":
                        ShowTraversals(avl);
                        break;

                    case "6":
                        ShowMinMax(avl);
                        break;

                    case "7":
                        avl.PrintRotations();
                        break;

                    case "8":
                        CompareBstAndAvl();
                        break;

                    case "9":
                        Variant2Demo();
                        break;

                    case "0":
                        run = false;
                        break;

                    default:
                        Console.WriteLine("Нет такого пункта.");
                        break;
                }
            }
        }

        static int ReadInt(string text)
        {
            while (true)
            {
                Console.Write(text);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Ошибка: введите целое число.");
            }
        }

        static void AddToAvl(AVLTree<int> tree)
        {
            int value = ReadInt("Введите число: ");

            tree.Insert(value);

            Console.WriteLine("После вставки:");
            tree.PrintTree(true);
        }

        static void DeleteFromAvl(AVLTree<int> tree)
        {
            int value = ReadInt("Введите число для удаления: ");

            tree.Delete(value);

            Console.WriteLine("После удаления:");
            tree.PrintTree(true);
        }

        static void SearchInTree(BinarySearchTree<int> tree)
        {
            int value = ReadInt("Введите число для поиска: ");

            bool found = tree.Search(value, out int comparisons);

            if (found)
                Console.WriteLine("Элемент найден.");
            else
                Console.WriteLine("Элемент не найден.");

            Console.WriteLine("Сравнений: " + comparisons);
        }

        static void ShowTraversals(BinarySearchTree<int> tree)
        {
            Console.WriteLine("PreOrder:   " + ListToString(tree.PreOrder(tree.Root)));
            Console.WriteLine("InOrder:    " + ListToString(tree.InOrderTraversal(tree.Root)));
            Console.WriteLine("PostOrder:  " + ListToString(tree.PostOrder(tree.Root)));
            Console.WriteLine("LevelOrder: " + ListToString(tree.LevelOrder(tree.Root)));
        }

        static string ListToString(List<int> list)
        {
            string result = "";

            for (int i = 0; i < list.Count; i++)
                result += list[i] + " ";

            return result;
        }

        static void ShowMinMax(BinarySearchTree<int> tree)
        {
            try
            {
                Console.WriteLine("Min: " + tree.Min());
                Console.WriteLine("Max: " + tree.Max());
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void CompareBstAndAvl()
        {
            const int n = 1000;

            BinarySearchTree<int> bst = new BinarySearchTree<int>();
            AVLTree<int> avl = new AVLTree<int>();
            avl.PrintRotationMessages = false;

            Stopwatch sw = new Stopwatch();

            sw.Start();
            for (int i = 1; i <= n; i++)
                bst.Insert(i);
            sw.Stop();
            double bstInsertTime = TicksToMicroseconds(sw.ElapsedTicks);

            sw.Reset();
            sw.Start();
            for (int i = 1; i <= n; i++)
                avl.Insert(i);
            sw.Stop();
            double avlInsertTime = TicksToMicroseconds(sw.ElapsedTicks);

            double bstSearchTime = AverageSearchTime(bst, n, 1000);
            double avlSearchTime = AverageSearchTime(avl, n, 1000);

            Console.WriteLine();
            Console.WriteLine("Сравнение при вставке 1000 упорядоченных элементов:");
            Console.WriteLine("BST вставка: " + bstInsertTime.ToString("F2") + " мкс");
            Console.WriteLine("AVL вставка: " + avlInsertTime.ToString("F2") + " мкс");
            Console.WriteLine();
            Console.WriteLine("Среднее время поиска элемента 1000 по 1000 попыткам:");
            Console.WriteLine("BST поиск: " + bstSearchTime.ToString("F4") + " мкс");
            Console.WriteLine("AVL поиск: " + avlSearchTime.ToString("F4") + " мкс");
            Console.WriteLine();
            Console.WriteLine("Высота BST: " + bst.Height(1));
            Console.WriteLine("Высота AVL: " + avl.Height(avl.Root == null ? 0 : avl.Root.Value));
            Console.WriteLine();
            Console.WriteLine("Вывод: при упорядоченной вставке BST вырождается в цепочку, а AVL остается сбалансированным.");
        }

        static double AverageSearchTime(BinarySearchTree<int> tree, int target, int repeats)
        {
            long totalTicks = 0;

            for (int i = 0; i < repeats; i++)
            {
                long start = Stopwatch.GetTimestamp();
                tree.Search(target);
                long end = Stopwatch.GetTimestamp();

                totalTicks += end - start;
            }

            double avgTicks = totalTicks / (double)repeats;
            return avgTicks * 1000000.0 / Stopwatch.Frequency;
        }

        static double TicksToMicroseconds(long ticks)
        {
            return ticks * 1000000.0 / Stopwatch.Frequency;
        }

        static void Variant2Demo()
        {
            Console.WriteLine();
            Console.WriteLine("===== Данные варианта 2 =====");

            int[] bstA = { 100, 60, 140, 40, 80, 120, 160, 30, 50, 70, 45 };
            int[] bstB = { 30, 40, 50, 60, 70, 80, 120, 140, 160, 45 };
            int[] avlInsert = { 60, 30, 90, 20, 50, 80, 100, 10, 40, 70, 55, 57 };

            BinarySearchTree<int> treeA = new BinarySearchTree<int>();
            BinarySearchTree<int> treeB = new BinarySearchTree<int>();

            FillTree(treeA, bstA);
            FillTree(treeB, bstB);

            Console.WriteLine();
            Console.WriteLine("BST, последовательность а:");
            treeA.PrintTree(true);

            Console.WriteLine();
            Console.WriteLine("BST, последовательность б:");
            treeB.PrintTree(true);

            Console.WriteLine();
            Console.WriteLine("Поиск в дереве а:");
            PrintSearchPath(treeA, 120);
            PrintSearchPath(treeA, 35);

            Console.WriteLine();
            Console.WriteLine("Обходы дерева а:");
            ShowTraversals(treeA);

            Console.WriteLine();
            Console.WriteLine("Характеристики дерева а:");
            PrintNodeInfo(treeA, 80);
            PrintNodeInfo(treeA, 60);
            if (treeA.Root != null)
                PrintNodeInfo(treeA, treeA.Root.Value);

            Console.WriteLine();
            Console.WriteLine("AVL-вставка варианта 2:");
            AVLTree<int> avl = new AVLTree<int>();

            for (int i = 0; i < avlInsert.Length; i++)
            {
                Console.WriteLine();
                Console.WriteLine("Вставляем: " + avlInsert[i]);
                avl.Insert(avlInsert[i]);
                avl.PrintTree(true);
            }
        }

        static void FillTree(BinarySearchTree<int> tree, int[] values)
        {
            for (int i = 0; i < values.Length; i++)
                tree.Insert(values[i]);
        }

        static void PrintNodeInfo(BinarySearchTree<int> tree, int value)
        {
            Console.WriteLine(
                "Узел " + value +
                ": глубина = " + tree.Depth(value) +
                ", высота = " + tree.Height(value) +
                ", баланс = " + tree.BalanceFactor(value)
            );
        }

        static void PrintSearchPath(BinarySearchTree<int> tree, int value)
        {
            Console.Write("Поиск " + value + ": ");

            Node<int>? current = tree.Root;

            while (current != null)
            {
                Console.Write(current.Value);

                int cmp = value.CompareTo(current.Value);

                if (cmp == 0)
                {
                    Console.WriteLine(" — найдено");
                    return;
                }

                if (cmp < 0)
                {
                    Console.Write(" -> ");
                    current = current.Left;
                }
                else
                {
                    Console.Write(" -> ");
                    current = current.Right;
                }
            }

            Console.WriteLine("null — не найдено");
        }
    }
}
