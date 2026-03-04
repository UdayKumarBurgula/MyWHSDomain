# My Microservices Solution

mkdir MyMicroservices
cd MyMicroservices

dotnet new sln -n MyWHSDomain

dotnet new webapi -n OrderService
dotnet new webapi -n InventoryService

dotnet sln add OrderService/OrderService.csproj
dotnet sln add InventoryService/InventoryService.csproj

dotnet new web -n ApiGateway

dotnet add ApiGateway package Yarp.ReverseProxy

C:\Users\<you>\AppData\Roaming\NuGet\
<Package pattern="Yarp.ReverseProxy" />
error: NU1100: Unable to resolve 'Yarp.ReverseProxy (>= 2.3.0)' for 'net10.0'. PackageSourceMapping is enabled, 
the following source(s) were not considered: Microsoft Visual Studio Offline Packages, nuget.org. error: Package 'Yarp.ReverseProxy' is 
incompatible with 'all' frameworks in project 'MyPracticeMicroservices\ApiGateway\ApiGateway.csproj'.

dotnet sln add ApiGateway/ApiGateway.csproj



MyPracticeMicroservices>curl -X POST http://localhost:5000/orders  -H "Content-Type: application/json" -d "{\"customerId\":\"00000000-0000-0000-0000-000000000001\",\"lines\":[{\"sku\":\"SKU-1\",\"quantity\":2}]}"

MyPracticeMicroservices>curl -X POST http://localhost:5000/inventory/reserve -H "Content-Type: application/json"  -d "{\"sku\":\"SKU-1\",\"quantity\":2}"

MyPracticeMicroservices>docker compose down
[+] Running 4/4
 ✔ Container mypracticemicroservices-gateway-1    Removed                                                          0.4s
 ✔ Container mypracticemicroservices-inventory-1  Removed                                                          0.6s
 ✔ Container mypracticemicroservices-orders-1     Removed                                                          0.7s
 ✔ Network mypracticemicroservices_default        Removed                                                          0.4s

MyPracticeMicroservices>