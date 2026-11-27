# PostgreSQL and CKAN with Docker

This guide starts two separate services:

- **Project PostgreSQL server** on `localhost:6666`. It is your separate relational database and runs `init.sql` on first initialization.
- **CKAN server** on `https://localhost:7777`. CKAN has its own internal database, separate from the project PostgreSQL server.

The project PostgreSQL server is not used by CKAN. CKAN's Compose setup creates and uses its own database service. The two databases have separate containers, data, and configuration.

## 1. Create the separate PostgreSQL server

Put `init.sql` in a folder on your computer. Open Docker Desktop's terminal in that folder and run the following command. Replace `[username]` and `[password]` with values you choose, without the square brackets.

```powershell
docker run -d --name project-database -p 6666:5432 -e POSTGRES_USER=[username] -e POSTGRES_PASSWORD=[password] -e POSTGRES_DB=projectdb -v project-postgres-data:/var/lib/postgresql/pw2filedata -v "${PWD}/init.sql:/docker-entrypoint-initdb.d/init.sql:ro" postgres:16
```

This starts a PostgreSQL server whose host port is `6666` and whose database is `projectdb`. Its files are stored in the separate Docker volume `project-postgres-data`.

The official PostgreSQL image runs `init.sql` only when it creates an empty data volume. If the named volume already contains a database, the script will not run again automatically.

## 2. Check PostgreSQL in the VS Code extension

1. Install the **PostgreSQL** extension by Microsoft in VS Code.
2. Open its PostgreSQL explorer and choose **Add Connection**.
this connectionstring should work
```
postgresql://[username]:[password]@localhost:6666/projectdb
```
4. check with the **PostgreSQL** if the tables are made.
## 3. Create the separate PostgreSQL server
```powershell
docker run -d --name project-identity-database -p 5555:5432 -e POSTGRES_USER=[username] -e POSTGRES_PASSWORD=[password] -e POSTGRES_DB=projectdb -v project-postgres-data:/var/lib/postgresql/pw2identitydata -v  postgres:16
```
## 4. Check PostgreSQL(for the identity server) in the VS Code extension
1. Open its PostgreSQL explorer and choose **Add Connection**.
this connectionstring should work
```
postgresql://[username]:[password]@localhost:5555/projectdb
```
## 5. populate the identityserver
1. when the connection is made go to backend/HWT.IdentityServer.
2. open the terminal.
3. type this command:
```
dotnet restore
```
4. go into appsettings.json and make sure it contains
``` 
 "ConnectionStrings": {
    "DB_IDENTITY_CONNECTION": [the connectionstring to the server]
  },
```
5.  type this command:
```
dotnet ef migrations add InitAspNetUsers -c ApplicationDbContext -o Data/Migrations/AspNetUsers
dotnet ef database update -c ApplicationDbContext
```
7. type this command:
```
dotnet run /seed
```
## 6. Create the CKAN server

CKAN's official Docker setup uses Docker Compose because it needs several coordinated services. It creates a CKAN server, CKAN's own PostgreSQL database, Redis, Solr, and supporting services. The CKAN database is separate from `project-postgres` above.

In Docker Desktop's terminal, go to a folder where you want the CKAN setup files and run:

```sh
git clone https://github.com/ckan/ckan-docker.git
cd ckan-docker
cp .env.example .env
```

If using Windows PowerShell and `cp` does not work, use:

```powershell
Copy-Item .env.example .env
```

Open the new `.env` file in VS Code. Edit the existing settings to:

```dotenv
NGINX_SSLPORT_HOST=7777
CKAN_SITE_URL=https://localhost:7777
```

The official setup uses HTTPS on this port with a local self-signed certificate. Leave the CKAN database connection settings pointing to the `db` service in this CKAN Compose project; do not change them to `project-postgres` or port `6666`.

Build and start CKAN and its supporting services:

```sh
docker compose up -d --build
```

Wait a few minutes for the first build and initialization. Open <https://localhost:7777>. Your browser may show a certificate warning because the local HTTPS certificate is self-signed.

## 7. Check CKAN in a VS Code extension

1. Install the **REST Client** extension by Huachao Mao in VS Code.
2. Create a file called `ckan-check.http` and add:

   ```http
   GET https://localhost:7777/api/3/action/status_show
   Accept: application/json
   ```

3. Click **Send Request** above the request.

A working CKAN server returns HTTP `200` and JSON containing `"success": true`. CKAN's API check confirms the CKAN server is responding; it does not connect to or check the separate project PostgreSQL server.
