using DAL.Repository;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Repository
{
    public class TestServiceBLL(ITestServiceDal _service) : ITestServiceBLL
    {
        // BLL : Business Logic Layer
        // La couche logique qui permet d'appliquer la logique metier : Generation de token , Hashage de mot de passe , etc
        public int GetInfos()
        {
            return _service.GetInfos();
        }

        Bateau b = new();
    }
}
