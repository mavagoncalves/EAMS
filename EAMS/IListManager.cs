using System.Collections.Generic;

namespace EAMS
{
    /// <summary>
    /// A generic interface for managing a collection of objects.
    /// </summary>
    public interface IListManager<T>
    {
        int Count { get; }
        bool Add(T type);
        bool ChangeAt(T type, int index);
        bool CheckIndex(int index);
        void DeleteAll();
        bool DeleteAt(int index);
        T GetAt(int index);
        string[] ToStringArray();
        List<string> ToStringList();
        bool JsonSerialize(string fileName);
        bool JsonDeserialize(string fileName);
        bool XMLSerialize(string fileName);
    }
}
