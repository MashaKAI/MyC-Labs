using System.Runtime.Serialization.Formatters.Binary;

#pragma warning disable SYSLIB0011 // скажеш викладачу шо він сам просив цю хуйню робить
namespace DAL.Providers
{
    public class BinaryProvider<T> : DataProvider<T>
    {
        public override void Serialize(string filePath, List<T> data)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(fs, data);
            }
        }

        public override List<T> Deserialize(string filePath)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {                
                return (List<T>)formatter.Deserialize(fs);
            }
        }
    }
}