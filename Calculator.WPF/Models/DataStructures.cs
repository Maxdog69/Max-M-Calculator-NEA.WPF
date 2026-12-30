using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace Calculator.WPF.Models
{
    // files includes: nodes, stacks, priority queue

    public class MyNode<T>
    {
        public T data;
        public MyNode<T>? Next;

        public MyNode(T value)
        {
            data = value;
            Next = null;
        }

    }


    public class MyStack<T>
    {
        private MyNode<T>? Top;

        public void Push(T item)
        {
            if (Top == null)
            {
                Top = new MyNode<T>(item);
            }
            else
            {
                MyNode<T> temp = Top;
                Top = new MyNode<T>(item);
                Top.Next = temp;

            }
        }

        public T Pop()
        {

            if (Top == null)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            var temp = Top;
            Top = Top.Next;
            return temp.data;
        }

        public void displayStack()
        {
            if (Top == null)
            {
                Console.WriteLine("null");
            }
            else
            {
                var current = Top;
                while (current.Next != null)
                {

                    Console.WriteLine(current.data.ToString());
                    current = current.Next;
                }
                Console.WriteLine(current.data.ToString());

            }

        }

        public T Peek()
        {
            if (Top == null)
            {
                throw new InvalidOperationException("Stack is empty");
            }

            return Top.data;
        }

        public bool isEmpty()
        {
            return Top == null;
        }

    }



    // these queues are also always going to be permanent so might change methods to write to a file?
    public class MyPriorityQueue<T> // store [expression latex, result latex] and display it. easy
    {
        private class QueueItem
        {
            public T Value { get; set; }
            public bool IsPinned { get; set; }

            public QueueItem(T value)
            {
                Value = value;
                IsPinned = false;
            }
        }

        private readonly List<QueueItem> items = new();

        public int Capacity { get; } // maximum number of items

        public T this[int index] => items[index].Value;

        public int Count => items.Count;

        public MyPriorityQueue(int capacity)
        {
            Capacity = capacity;
        }

        public void Add(T item)
        {
            if (items.Count >= Capacity)
            {
                int index = items.FindIndex(x => !x.IsPinned);

                if (index == -1)
                {
                    throw new InvalidOperationException("all queue items are pinned cannot add item");
                }

                items.RemoveAt(index);
            }

            items.Add(new QueueItem(item));
        }

        public void RemoveAt(int index)
        {
            items.RemoveAt(index);
        }

        public void PinAt(int index)
        {
            items[index].IsPinned = true;
        }

        public void UnpinAt(int index)
        {
            items[index].IsPinned = false;
        }

        public bool IsPinned(int index)
        {
            return items[index].IsPinned;
        }
    }


}
