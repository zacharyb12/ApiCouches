using BLL.Repository;
using Models;

namespace API.Repository
{
    public class TestService(ITestServiceBLL _service) : ITestService
    {
        public int GetInfos()
        {
            return _service.GetInfos();
        }

        private void privateMethode()
        {

        }

        public static UserApi2 UserToUser2(UserApi1 user)
        {
            UserApi2 userToReturn =new()
            {
                  Name = user.Name,
                  Surname = user.Surname
            };

            return userToReturn;
        }

        //UserApi1 u1 = new();

        //UserApi2 u2 = TestService.UserToUser2(u1);

        Bateau b = new();

    }

    public class UserApi1
    {
        public string Name { get; set; }
        public string Surname { get; set; }

    }

    public class UserApi2
    {
        public string Name { get; set; }
        public string Surname { get; set; }

    }


}
