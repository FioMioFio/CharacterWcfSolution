using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using CharacterWcfService;

namespace CharacterWcfHost
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Uri baseAddress = new Uri("http://localhost:8080/CharacterWcfService/");

                using (ServiceHost host = new ServiceHost(typeof(CharacterService)))
                {
                    host.AddServiceEndpoint(typeof(ICharacterService),
                                             new BasicHttpBinding(),
                                             baseAddress);

                    ServiceMetadataBehavior smb = new ServiceMetadataBehavior();
                    smb.HttpGetEnabled = true;
                    smb.HttpGetUrl = new Uri(baseAddress + "mex");
                    host.Description.Behaviors.Add(smb);

                    ServiceDebugBehavior debug = host.Description.Behaviors.Find<ServiceDebugBehavior>();
                    if (debug == null)
                    {
                        host.Description.Behaviors.Add(new ServiceDebugBehavior { IncludeExceptionDetailInFaults = true });
                    }
                    else
                    {
                        debug.IncludeExceptionDetailInFaults = true;
                    }

                    host.Open();

                    Console.WriteLine("СЕРВЕР WCF ЗАПУЩЕН!");
                    Console.WriteLine($"Адрес сервиса: {baseAddress}");
                    Console.WriteLine($"Метаданные: {baseAddress}mex");
                    Console.WriteLine("Нажмите Enter для остановки сервера.");
                    Console.ReadLine();

                    host.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ОШИБКА ЗАПУСКА:");
                Console.WriteLine(ex.ToString());
                Console.ReadLine();
            }
        }
    }
}