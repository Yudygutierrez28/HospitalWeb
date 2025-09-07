using System.Collections.Generic;

namespace HospitalWeb.DataStructures
{
    public class HashTable<T>
    {
        private readonly int size;
        private readonly LinkedList<T>[] table;

        public HashTable(int size)
        {
            this.size = size;
            table = new LinkedList<T>[size];
            for (int i = 0; i < size; i++)
                table[i] = new LinkedList<T>();
        }

        private int GetIndex(int key) => key % size;

        public void Insert(T item)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) return;
            int key = (int)prop.GetValue(item);
            int index = GetIndex(key);
            table[index].AddLast(item);
        }

        public List<T> GetAll()
        {
            List<T> lista = new List<T>();
            foreach (var bucket in table)
                foreach (var item in bucket)
                    lista.Add(item);
            return lista;
        }
    }
}
