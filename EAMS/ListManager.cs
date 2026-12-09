using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace EAMS
{
    public class ListManager<T> : IListManager<T>
    {
        private List<T> list;

        public ListManager()
        {
            list = new List<T>();
        }

        public int Count => list.Count;

        public bool Add(T type)
        {
            if (type == null) return false;
            list.Add(type);
            return true;
        }

        public bool ChangeAt(T type, int index)
        {
            if (type != null && CheckIndex(index))
            {
                list[index] = type;
                return true;
            }
            return false;
        }

        public bool CheckIndex(int index)
        {
            return index >= 0 && index < list.Count;
        }

        public void DeleteAll()
        {
            list.Clear();
        }

        public bool DeleteAt(int index)
        {
            if (CheckIndex(index))
            {
                list.RemoveAt(index);
                return true;
            }
            return false;
        }

        public T GetAt(int index)
        {
            if (CheckIndex(index))
                return list[index];
            return default(T);
        }

        public string[] ToStringArray()
        {
            string[] strArray = new string[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                strArray[i] = list[i].ToString();
            }
            return strArray;
        }

        public List<string> ToStringList()
        {
            List<string> strList = new List<string>();
            foreach (T item in list)
            {
                strList.Add(item.ToString());
            }
            return strList;
        }

        /// <summary>
        /// Serializes the generic list into a JSON file
        /// </summary>
        /// <returns>True if successful.</returns>
        public bool JsonSerialize(string fileName)
        {
            try
            {
                // TypeNameHandling.All forces JSON to remember specific subclasses 
                var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
                string jsonString = JsonConvert.SerializeObject(list, Formatting.Indented, settings);

               // using statement automatically closes the stream even if it fails
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    writer.Write(jsonString);
                }
                return true;
            }
            catch (Exception ex)
            {
                // Throw the exception up to the GUI layer to be handled
                throw new Exception($"Failed to serialize to JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deserializes a JSON file back into the generic list
        /// </summary>
        /// <returns>True if successful, false if the file does not exist.</returns>
        public bool JsonDeserialize(string fileName)
        {
            try
            {
                if (!File.Exists(fileName)) return false;

                using (StreamReader reader = new StreamReader(fileName))
                {
                    string jsonString = reader.ReadToEnd();
                    var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };

                    // Overwrite current list with loaded data
                    list = JsonConvert.DeserializeObject<List<T>>(jsonString, settings);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to deserialize from JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Serializes the generic list into an XML file for Grade B
        /// </summary>
        /// <returns>True if successful.</returns>
        public bool XMLSerialize(string fileName)
        {
            try
            {
                // XML Serializer requires the exact type it is serializing
                XmlSerializer serializer = new XmlSerializer(typeof(List<T>));

                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    serializer.Serialize(writer, list);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to serialize to XML: {ex.Message}", ex);
            }
        }
    }
}
