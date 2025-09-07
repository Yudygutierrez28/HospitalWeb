using System.Collections.Generic;

namespace HospitalWeb.DataStructures
{
    public class DoublyLinkedList<T>
    {
        private class Node
        {
            public T Data;
            public Node Next;
            public Node Prev;
            public Node(T data) { Data = data; }
        }

        private Node head;
        private Node tail;

        public void AddLast(T data)
        {
            Node node = new Node(data);
            if (head == null)
            {
                head = tail = node;
            }
            else
            {
                tail.Next = node;
                node.Prev = tail;
                tail = node;
            }
        }

        public List<T> ToList()
        {
            List<T> list = new List<T>();
            Node current = head;
            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }
            return list;
        }
    }
}
