using DALBase = DAL.Interfaces.BasePerson;
using DAL.Providers;
using System.Collections.Generic;

namespace TestProject
{
    public class MockDataProvider : DataProvider<DALBase>
    {
        public List<DALBase> People { get; set; } = new List<DALBase>();

        public override void Serialize(string filePath, List<DALBase> data)
        {
            People = new List<DALBase>(data);
        }

        public override List<DALBase> Deserialize(string filePath)
        {
            return People;
        }
    }
}




//using DAL.Interfaces;
//using DAL.Providers;
//using DALBase = DAL.Interfaces.BasePerson;
//using System.Collections.Generic;
//// РОЗБЕРИСЬ З ЦИМ СТО ПРОЦ 

//namespace TestProject
//{
//    public class MockDataProvider : DataProvider<BasePerson>
//    {

//        public List<BasePerson> People { get; set; } = new List<BasePerson>();


//        public override void Serialize(string filePath, List<BasePerson> data)
//        {
//            People = new List<BasePerson>(data);
//        }

//        public override List<BasePerson> Deserialize(string filePath)
//        {
//            return People;
//        }
//    }
//}
