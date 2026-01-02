using Amazon;
using Amazon.Runtime;
using Amazon.SQS;
using Amazon.SQS.Model;
using Common;
using Common.Entities;
using Kuscotopia.Services;
using Newtonsoft.Json;

namespace Worker
{
    internal class Program
    {
        private static BasicAWSCredentials credentials;

        private static AmazonSQSClient sqsClient;

        //Runs the read message program
        static async Task Main(string[] args)
        {
            credentials = new BasicAWSCredentials(Credentials.QueueKeyId, Credentials.QueueKey);
            sqsClient = new AmazonSQSClient(credentials, RegionEndpoint);

            Console.WriteLine("Starting to read messages from the queue.");

            await ReadMessagesAsync();
        }

        public static async Task ReadMessagesAsync()
        {
            //receives requests
            var request = new ReceiveMessageRequest()
            {
                QueueUrl = Credentials.QueueUrl,
                MaxNumberOfMessages = 10,
                WaitTimeSeconds = 10,
            };

            while (true)
            {
                try
                { 
                    //collects request messages
                    var messages = await sqsClient.ReceiveMessageAsync(request);

                    if (messages.Messages == null)
                    {
                        continue;
                    }

                    //runs through each message
                    foreach (var message in messages.Messages)
                    {
                        try
                        {
                            //Gets message JSON
                            var body = JsonConvert.DeserializeObject<WorkEntity>(message.Body);

                            //Carry instrustions
                            if (body.Type == "Carry")
                            {
                                Console.WriteLine((body.Message));
                            }

                            //build instructions
                            if (body.Type == "Build")
                            {
                                if (body.Data != 0)
                                {
                                    Console.WriteLine(body.Message + " (Not done yet, " + body.Data + " steps left)");
                                    await RequeueWorkAsync(body);
                                    //I need to call the QueueService QueueWorkAsync method to resend the same message but with data - 1
                                }

                                else
                                {
                                    Console.WriteLine(body.Message + " All done!");
                                }
                            }

                            //survey instructions
                            if (body.Type == "Survey")
                            {
                                Console.Write(body.Message);
                                await Task.Delay((int)body.Data);
                                Console.WriteLine(" Looks Great!");
                            }

                            //deletes request
                            _ = sqsClient.DeleteMessageAsync(new DeleteMessageRequest()
                            {
                                QueueUrl = Credentials.QueueUrl,
                                ReceiptHandle = message.ReceiptHandle
                            }).ContinueWith(deleteTask =>
                            {
                                Console.WriteLine("Message " + body.Message + " not deleted");
                            }, TaskContinuationOptions.OnlyOnFaulted);
                        }

                        //catches error if message doesn't process
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error processing message");
                        }
                    }
                }
                //Catches error if queue wasn't polled
                catch (Exception ex)
                {
                    Console.WriteLine("Queue Polling Failed");
                }
            }
        }

        //helper function for build to re-add to queue
        private static async Task RequeueWorkAsync(WorkEntity workEntity)
        {
            var newEntity = new WorkEntity
            {
                Type = workEntity.Type,
                Message = workEntity.Message,
                Data = (int)workEntity.Data - 1 // decrement steps
            };

            var newMessage = JsonConvert.SerializeObject(newEntity);

            await sqsClient.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = Credentials.QueueUrl,
                MessageBody = newMessage
            });
        }

    }
}

