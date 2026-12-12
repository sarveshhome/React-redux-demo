```
# 1. Create a new directory for your Function App
mkdir BlobValidationFunction
cd BlobValidationFunction

# 2. Initialize a new .NET 8 Isolated Worker Function project
func init --worker-runtime dotnet-isolated --target-framework net8.0

# 3. Create a Blob-triggered function named "BlobValidation"
func new --name BlobValidation --template "Blob trigger"



BlobValidationFunction/
├── BlobValidation.cs          # The Blob-triggered function (edit this)
├── Program.cs                 # Host configuration & DI setup (edit this)
├── local.settings.json        # Local development settings (secrets go here)
├── host.json                  # Host runtime configuration (extension bundle)
├── BlobValidationFunction.csproj
└── .gitignore



BlobValidation.cs: Contains the [Function] method that fires when a new blob is detected.

Program.cs: Where you configure services, logging, and dependency injection.

local.settings.json: Holds connection strings and secrets for local runs (never commit this file).



# Add the Blob Storage extension for isolated worker
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.Storage.Blobs

# Add the SendGrid SDK for sending emails
dotnet add package SendGrid

```

