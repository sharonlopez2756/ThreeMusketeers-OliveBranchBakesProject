using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;

namespace OliveBranchBakesGroupProject.Branches.JoaoMontgomery
{
    // Reads and writes the json files. The group project is .NET Framework 4.7.2,
    // which does not include System.Text.Json, so this uses the json serializer that comes with it.
    public static class JsonFile
    {
        public static void Save<T>(string filePath, T data)
        {
            // write to memory first, so an error does not leave half a file
            using (MemoryStream memory = new MemoryStream())
            {
                using (XmlDictionaryWriter writer = JsonReaderWriterFactory.CreateJsonWriter(
                    memory, new UTF8Encoding(false), false, true, "  "))
                {
                    GetSerializer<T>().WriteObject(writer, data);
                }
                File.WriteAllBytes(filePath, memory.ToArray());
            }
        }

        public static T Load<T>(string filePath)
        {
            using (MemoryStream memory = new MemoryStream(File.ReadAllBytes(filePath)))
            {
                return (T)GetSerializer<T>().ReadObject(memory);
            }
        }

        private static DataContractJsonSerializer GetSerializer<T>()
        {
            DataContractJsonSerializerSettings settings = new DataContractJsonSerializerSettings();
            settings.DateTimeFormat = new DateTimeFormat("yyyy-MM-dd'T'HH:mm:ss");
            return new DataContractJsonSerializer(typeof(T), settings);
        }
    }
}
