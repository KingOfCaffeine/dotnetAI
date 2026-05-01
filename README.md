# .NET SMS Text Message Application

A .NET 8 console application for sending SMS text messages using **Azure Communication Services**.

## Features

- ✓ Send SMS messages via Azure Communication Services
- ✓ Batch SMS sending with retry logic
- ✓ Exponential backoff for transient failures
- ✓ Secure configuration management with user secrets
- ✓ Structured logging
- ✓ Error handling and resilience

## Prerequisites

Before you begin, ensure you have:

1. **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download)
2. **Azure Subscription** - [Create free account](https://azure.microsoft.com/free/)
3. **Azure Communication Services Resource** - Created in Azure Portal
4. **Phone Numbers** - SMS-enabled phone number from Azure Communication Services

## Setup Instructions

### 1. Create Azure Communication Services Resource

```bash
# Using Azure CLI
az communication create --name my-communication-service --resource-group my-resource-group
```

### 2. Get Connection String

```bash
# Get the connection string from your Communication Services resource
az communication key list --name my-communication-service --resource-group my-resource-group
```

### 3. Configure the Application

#### Option A: Using User Secrets (Recommended)

```bash
# Navigate to project directory
cd /Users/pucklc01/Desktop/Code/dotnetAI

# Initialize user secrets (first time only)
dotnet user-secrets init

# Set the connection string
dotnet user-secrets set "AzureCommunicationService:ConnectionString" "your-connection-string"

# Set your sender phone number
dotnet user-secrets set "AzureCommunicationService:FromPhoneNumber" "+1YOUR_PHONE_NUMBER"
```

#### Option B: Using appsettings.json (Development Only)

Edit `appsettings.json`:

```json
{
  "AzureCommunicationService": {
    "ConnectionString": "your-connection-string-here",
    "FromPhoneNumber": "+1YOUR_PHONE_NUMBER"
  }
}
```

**⚠️ Warning:** Never commit sensitive information to version control!

### 4. Update Recipient Phone Number

In `Program.cs`, replace the placeholder phone number:

```csharp
const string toPhoneNumber = "+1555123456"; // Replace with recipient's phone number
```

Phone numbers must be in **E.164 format** (e.g., `+1555123456`)

## Running the Application

### Restore Dependencies

```bash
dotnet restore
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

## Code Structure

### Main Components

- **Program.cs** - Application entry point with SMS sending logic
- **SmsBatchSender** - Helper class for batch SMS operations
- **appsettings.json** - Configuration file (for development)

### Key Features

#### Single SMS Send

```csharp
var result = await smsClient.SendAsync(
    from: fromPhoneNumber,
    to: toPhoneNumber,
    message: messageContent
);
```

#### Batch SMS with Retry Logic

```csharp
await SmsBatchSender.SendBatchSmsAsync(
    smsClient,
    fromPhoneNumber,
    recipients,
    messageContent,
    logger
);
```

## Configuration

### Environment Variables / User Secrets

| Key | Description | Example |
|-----|-------------|---------|
| `AzureCommunicationService:ConnectionString` | Azure Communication Services connection string | `endpoint=https://...` |
| `AzureCommunicationService:FromPhoneNumber` | Sender's phone number in E.164 format | `+1555123456` |

## Error Handling

The application includes:

- ✓ **Retry Logic** - Exponential backoff for transient failures (up to 3 attempts)
- ✓ **Error Logging** - Comprehensive logging for debugging
- ✓ **Exception Handling** - Graceful error messages
- ✓ **Validation** - Configuration validation on startup

## Phone Number Format

All phone numbers must use **E.164 format**:

```
+[Country Code][Area Code][Phone Number]
```

Examples:
- United States: `+11234567890`
- United Kingdom: `+441234567890`
- Australia: `+61234567890`

## Azure Communication Services Pricing

For pricing information, visit:
https://azure.microsoft.com/pricing/details/communication-services/

## Security Best Practices

1. ✓ Never commit credentials to version control
2. ✓ Use Azure Key Vault for production secrets
3. ✓ Use managed identity in production environments
4. ✓ Enable logging for audit trails
5. ✓ Implement rate limiting for bulk sends

## Common Issues

### Issue: "ConnectionString is not configured"

**Solution:** Ensure user secrets are set:
```bash
dotnet user-secrets list
```

### Issue: "SMS delivery failed"

**Possible causes:**
- Invalid phone number format (must be E.164)
- Phone number not verified in Azure Communication Services
- Insufficient Azure credits

### Issue: "Transient error" messages

**Solution:** Application automatically retries with exponential backoff. These are normal for temporary network issues.

## References

- [Azure Communication Services Documentation](https://docs.microsoft.com/azure/communication-services/)
- [Azure SDK for .NET - Communication Services](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/communication/Azure.Communication.Sms/)
- [E.164 Phone Number Format](https://en.wikipedia.org/wiki/E.164)

## License

This project is provided as-is for demonstration purposes.

## Next Steps

1. ✓ Set up Azure Communication Services resource
2. ✓ Configure connection string and phone number
3. ✓ Update recipient phone number in Program.cs
4. ✓ Run the application
5. ✓ Verify SMS was received
6. ✓ Expand functionality as needed (batch sending, message templates, etc.)
