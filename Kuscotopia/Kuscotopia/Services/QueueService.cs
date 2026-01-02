using Amazon;
using Amazon.Runtime;
using Amazon.SQS;
using Amazon.SQS.Model;
using Common;
using Common.Entities;
using Newtonsoft.Json;
using System;

namespace Kuscotopia.Services
{
    public class QueueService
    {
        private static BasicAWSCredentials credentials;

        private static AmazonSQSClient sqsClient;

        Random random = new Random();

        //Sets up QueueService
        public QueueService()
        {
            credentials = new BasicAWSCredentials(Credentials.QueueKeyId, Credentials.QueueKey);
            sqsClient = new AmazonSQSClient(credentials, RegionEndpoint);
        }

        //Takes in a workCount and posts that many requests to AWS
        public async Task QueueWorkAsync(int workCount)
        {
            for (var i = 0; i < workCount; i++)
            {
                var messageObj = GenerateRandomWorkMessage();

                var sendMessageRequest = new SendMessageRequest()
                {
                    QueueUrl = Credentials.QueueUrl,
                    MessageBody = JsonConvert.SerializeObject(messageObj)
                };

                await sqsClient.SendMessageAsync(sendMessageRequest);
            }
        }

        //Generates a random type and returns that work entity
        private object GenerateRandomWorkMessage()
        {
            string[] types = { "Carry", "Build", "Survey" };
            string type = types[random.Next(types.Length)];

            switch (type)
            {
                //Carry case
                case "Carry":
                    return new
                    {
                        type,
                        message = "Carrying stone, wood, and iron to the builders.",
                        data = (int?)null
                    };

                //build case
                case "Build":
                    return new
                    {
                        type,
                        message = "Building a sturdy watchtower",
                        data = random.Next(1, 6) // 1–5 steps
                    };
                
                //survey case
                case "Survey":
                    return new
                    {
                        type,
                        message = "Surveying the work...",
                        data = random.Next(500, 1001) // 500–1000
                    };

                default:
                    throw new InvalidOperationException("Unknown work type.");
            }
        }
    }
}
