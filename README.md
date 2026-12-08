# IIS Hub

**IIS Hub** is an **ASP.NET Core MVC** management panel built to monitor and manage IIS applications and Application Pools on Windows servers from a single web interface.

It eliminates the need to open an RDP connection to servers for routine status checks, pool restarts, or log inspections.

---

## Key Features

- **Application Pool Management:** Lists the status of running and stopped pools and performs **Start**, **Stop**, and **Recycle** actions. Includes **Self-Pool protection** to prevent accidentally stopping the pool hosting the panel itself.
- **Permission & UI Controls:** Allows toggling the visibility of action buttons per environment using the `RecycleIsVisible` and `ToggleIsVisible` settings in `appsettings.json`.
- **Configuration & Directory Inspection:** Displays `web.config`, `appsettings.json`, and `log4net.config` files using the built-in **Monaco Editor**. Lists site-level **Authentication** statuses, **HTTP Response Headers**, pool **Advanced Settings**, and files inside the `bin/` directory.
- **Live Log Monitoring:** Automatically resolves log directories from each application's `log4net.config` file and tails the latest log entries live in the browser.
- **Windows Authentication & Audit Logs:** Uses Windows Authentication and logs all Start, Stop, and Recycle actions along with the user identity (`DOMAIN\User`) via `log4net`.

---

## Screenshots

![Dashboard](images/home.png)

![web.config](images/webconfig.png)

![appsettings.json](images/appsettings.png)

![log4net.config](images/log4net.png)

![Audit Logs](images/appselflog.png)

![Advanced Settings](images/advencedsettings.png)

![Authentication](images/authentication.png)

![HTTP Response Headers](images/httpresponseheader.png)

![bin Directory](images/bin.png)
