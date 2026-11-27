# .NET Web App

This project is the ASP.NET Core MVC version of the original Java/Spring MVC hello-world application.

## Run locally

Install the .NET 10 SDK, then run:

```sh
dotnet run
```

Open the URL printed by the application. The home page shows `Hello Docker`; `/hello/{name}` displays a personalized title, for example `/hello/Amina`.

## Run with Docker

```sh
docker build -t dotnet-web-app .
docker run --rm -p 8080:8080 dotnet-web-app
```

Then open `http://localhost:8080` or `http://localhost:8080/hello/Amina`.

## Deploy to Kubernetes

The Helm chart is in `helmchart/`. Update its image repository and tag in `helmchart/values.yaml`, then install it with:

```sh
helm upgrade --install dotnetwebapp ./helmchart
```

The application listens on container port 8080.
