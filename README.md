## Backend API

A demo application which only has a simple Customer API. 

### Overview

The restful API is built on the top of .Net 5. It supports GET, POST, PUT and DELETE methods. The data will be stored into the in-memory storage. The application includes some unit tests. 

There are total 2 projects. One is the API project, another is the test project. 

### Prerequisite

* Install .Net 5 
    * Generate self-signed certificate
            
        `dotnet dev-certs https --trust`
* Install Docker 
* Install Curl (Optional)
* Install Jq (Optional)


> Following are the options which you can choose to build and run the application.


### Getting Started

__Clone the repository from github__
  

### Command Line 

If you have .Net 5 installed, you can simply build and run the app with a few commands.


* Build & Run
  
```shell

cd <the_repository_location>/Backup.Api

## Build the app
dotnet build

## Enable self-signed ssl 
dotnet dev-certs https --trust

## Launch the api in development mode
## You can access the swagger tool after the app is up
dotnet run 

## Launch the api as production env  -- Unix/Linux
ASPNETCORE_ENVIRONMENT=Production dotnet run --no-launch-profile


## Launch the api as production env -- Windows
set ASPNETCORE_ENVIRONMENT=Production
dotnet run --no-launch-profile

```

* Run Unit Test 
  
```shell
cd <the_repository_location>/Backup.Test
## Run some test
## verbosity options: 
##   -v | --verbosity q[uiet], m[inimal], n[ormal], d[etailed]
dotnet test -v -m
```

#### Test with Swagger 

The application comes with Swagger. You can test the API with Swagger   after you launch the api in the development mode as I mentioned above.  

> The swagger can be accessed from https://localhost:5001/swagger/index.html

### Docker 

If you have docker installed, you can build and run the app with docker. 

#### Build an launch the 

```shell

## Navigate to root directory
cd <the_repo_location>/Backup.Api

## Build docker image
docker build --rm --pull -f Dockerfile  -t "backend-api:latest" .

## Run docker container 
docker run -it --rm  --publish 8888:80  --name  bapi backend-api:latest

```

#### Test docker container with Curl & Jq

> The command requires the curl & jq installed

```shell
## Add a new customer
curl -X POST "http://localhost:8888/customers" \
-H  "accept: text/plain" -H  "Content-Type: application/json" \
-d "{\"firstName\":\"john\",\"lastName\":\"doe\"}"

## Search customer by name
curl  -X  GET "http://localhost:8888/customers?name=j"

## Get all customers
curl -X GET "http://localhost:8888/customers"


## Update customer
## Use customer id from previous commands
CID=$(curl -X GET "http://localhost:8888/customers" | jq -r '.[0].id')

curl -X PUT "http://localhost:8888/customers/$CID" \
-H  "accept: text/plain" -H  "Content-Type: application/json" \
-d "{\"firstName\":\"jane\",\"lastName\":\"smith\"}"


## Delete customer 
CID=$(curl -X GET "http://localhost:8888/customers" | jq -r '.[0].id')

curl -I -X DELETE "http://localhost:8888/customers/$CID" 
```

### Test with Postman

You can download the Postman [here](https://www.postman.com/downloads/) and use it to test the API.


