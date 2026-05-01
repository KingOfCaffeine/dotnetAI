using System;
using System.Net.Http;
using Azure;
using Azure.Communication.Sms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// Configure services and dependency injection
var services = new ServiceCollection();

// Build configuration from appsettings.json and user secrets
var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .Build();

services.AddSingleton(configuration);
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Information);
});

var serviceProvider = services.BuildServiceProvider();
var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

try
{
    // Get configuration values
    var communicationServiceConnectionString = configuration["AzureCommunicationService:ConnectionString"];
    var fromPhoneNumber = configuration["AzureCommunicationService:FromPhoneNumber"];

    if (string.IsNullOrEmpty(communicationServiceConnectionString))
    {
        throw new InvalidOperationException("AzureCommunicationService:ConnectionString is not configured. Please set it in appsettings.json or user secrets.");
    }

    if (string.IsNullOrEmpty(fromPhoneNumber))
    {
        throw new InvalidOperationException("AzureCommunicationService:FromPhoneNumber is not configured. Please set it in appsettings.json or user secrets.");
    }

    // Initialize SMS client
    var smsClient = new SmsClient(communicationServiceConnectionString);
    logger.LogInformation("SMS client initialized successfully");

    // Example: Send SMS message
    // TO SEND: Update the phone number below with the recipient's E.164 formatted phone number (e.g., +1555123456)
    const string toPhoneNumber = "+12605551234"; // Replace with recipient's phone number in E.164 format
    const string messageContent = "Hello! This is a test message from Azure Communication Services.";

    logger.LogInformation("Sending SMS from {FromPhoneNumber} to {ToPhoneNumber}", fromPhoneNumber, toPhoneNumber);

    try
    {
        // Send the SMS
        var sendSmsResponse = await smsClient.SendAsync(
            from: fromPhoneNumber,
            to: toPhoneNumber,
            message: messageContent
        );

        var result = sendSmsResponse.Value;

        // Check if the message was sent successfully
        if (result.Successful)
        {
            logger.LogInformation("SMS sent successfully! Message ID: {MessageId}", result.MessageId);
            Console.WriteLine($"\n✓ SMS sent successfully!");
            Console.WriteLine($"  To: {toPhoneNumber}");
            Console.WriteLine($"  Message ID: {result.MessageId}");
        }
        else
        {
            logger.LogWarning("SMS delivery failed. Error message: {ErrorMessage}", result.ErrorMessage);
            Console.WriteLine($"\n✗ SMS delivery failed!");
            Console.WriteLine($"  Error: {result.ErrorMessage}");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while sending SMS");
        Console.WriteLine($"\n✗ Error sending SMS: {ex.Message}");
        throw;
    }

    Console.WriteLine("\nPress any key to exit...");
    Console.ReadKey();
}
catch (Exception ex)
{
    logger.LogError(ex, "Application error");
    Console.WriteLine($"\nApplication error: {ex.Message}");
    Environment.Exit(1);
}
