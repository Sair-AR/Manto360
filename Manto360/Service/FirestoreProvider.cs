using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;
using System;
namespace Manto360.Service
{
    public class FirestoreProvider
    {
        private readonly FirestoreDb _fireStoreDb;

        public FirestoreProvider(IConfiguration configuration)
        {
         
            Environment.SetEnvironmentVariable("GRPC_DNS_RESOLVER", "native");


            string path = AppDomain.CurrentDomain.BaseDirectory + @"firebase_config.json";
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", path);

            string projectId = configuration.GetValue<string>("Firebase:ProjectId");

            _fireStoreDb = FirestoreDb.Create(projectId);
        }

        public FirestoreDb GetDb()
        {
            return _fireStoreDb;
        }
    }
}
