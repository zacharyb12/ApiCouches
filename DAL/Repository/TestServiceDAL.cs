using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class TestServiceDAL : ITestServiceDal
    {
        // Data Access Layer : Couche d'accès aux données :
        // C'est la couche qui communique avec la base de données , les fichiers , les API externes , etc
        public int GetInfos()
        {
            // communication DB
            return 42;
        }
    }
}
