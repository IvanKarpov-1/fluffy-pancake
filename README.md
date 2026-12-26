# FluffyPancake


# How to run

## Prerequisites

- .NET SDK (the version in `FluffyPancake/src/*/*.csproj`)
- Node.js and npm
- A running PostgreSQL server

From the repository root, restore the local .NET tools (installs `dotnet-ef`):

```
dotnet tool restore
```

## Backend

To run this project you need to set up secrets and environment variables.

For this, firstly go to the `FluffyPancake.API`:

```
cd FluffyPancake/src/FluffyPancake.API
```

Here you will see the `secrets.example.txt` file. This file shows you how to initialize dotnet secrets and what secrets needs for working of the backend.

In the `.API` directory execute commands from the txt file with your values for the DB connection and admins email and password.

### SixLabors ImageSharp license

Photo processing uses [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) 4, which checks for a license key when `FluffyPancake.Infrastructure` is built. Without a key, a Debug build only warns, but a Release build (`dotnet publish`, Docker, CI) fails.

The library is under the Six Labors Split License: Apache 2.0 for open-source projects, non-profits and companies or individuals with under 1M USD annual gross revenue; a commercial license otherwise ([pricing](https://sixlabors.com/pricing/)). Get your key from Six Labors, then provide it in one of two ways:

- **File (local development):** save it as `sixlabors.lic` in `FluffyPancake/src/FluffyPancake.Infrastructure/`. The build searches that project's folder for the file.
- **Property (CI, Docker):** pass the key itself as the `SixLaborsLicenseKey` MSBuild property, e.g. `dotnet publish -p:SixLaborsLicenseKey="<key>"`, or set an environment variable with that name. When it is set, the file is not used.

`sixlabors.lic` is in `.gitignore`. Never commit the key.

Next, still in the `.API` directory, apply all migrations to the database:

```
dotnet ef database update --project ../FluffyPancake.Infrastructure/FluffyPancake.Infrastructure.csproj --startup-project . --context FluffyPancake.Infrastructure.Persistence.AppDbContext
```

Lastly, run the backend:

```
dotnet run
```

## Frontend

After this, go to the frontend root directory:

```
cd ../../../fluffy-pancake-web
```

Here you will see the `.env.example` file. It's basically the same idea. You need to rename it or copy to `.env`, and write your values. After the start of the Angular application, the `scripts/generate-env.mjs` will generate `env.generated.ts` in the `src/app` directory.

Install dependencies and start the frontend:

```
npm install
npm run start
```