using System;
using System.Reflection;
namespace exam
{
    class Program
    {
        static void Main(string[] args)
        {
            var mediator = new Mediator();

            var request = new GetUserRequest
            {
                UserId = 10
            };
            
            var response = (GetUserResponse)mediator.Send(request);
            Console.WriteLine(response.UserName);
        }
    }
}
