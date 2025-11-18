using DAL;
using DAL.Interfaces;
using DAL.Providers;


namespace BLL
{
    public static class ProviderFactory
    {
        public static EntityService CreateService(string serializationType)
        {
            DataProvider<BasePerson> provider;

            switch (serializationType)
            {
                case "1":
                    provider = new JsonProvider<BasePerson>();
                    break;
                case "2": 
                    provider = new BinaryProvider<BasePerson>();
                    break;
                default: 
                    provider = new JsonProvider<BasePerson>();
                    break;
            }

            var context = new EntityContext<BasePerson>(provider);
            return new EntityService(context);
        }
    }
}