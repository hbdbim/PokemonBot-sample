# Uchiha-Madara Pokémon Bot Deployment Guide

This guide will walk you through the steps to get your Pokémon WhatsApp bot up and running.

The bot has two main parts:
1.  **The Bot Server (this C# project):** This is the "brain" of the bot that contains all the game logic.
2.  **The WppConnect Server:** This is a separate application that connects to WhatsApp and relays messages to and from the Bot Server.

You will need to run both of these for the bot to work.

## Step 1: Set up the WppConnect Server

The Bot Server needs to connect to a WppConnect Server. We recommend using the official server.

1.  **Follow the installation guide:** Go to the [WppConnect Server GitHub repository](https://github.com/wppconnect-team/wppconnect-server) and follow their instructions to install and run the server. The easiest way is often using Docker.
2.  **Configure the server:** When you run the server, you will need to set a `TOKEN` for security. This token must match the one you set in the Bot Server's `appsettings.json`.
3.  **Keep it running:** The WppConnect server must be running at all times for the bot to function.

## Step 2: Configure the Bot Server

1.  **Open `appsettings.json`:** This file contains the configuration for the bot.
2.  **Set the WppConnect URL:** Change the `"Url"` property under `"WppConnect"` to the address of your running WppConnect server (e.g., `"http://localhost:21465/api"` if it's running on the same machine).
3.  **Set the Token:** Change the `"Token"` property to match the secret token you configured for your WppConnect server.
4.  **Set the Webhook URL:** This is the most important step. The `"HostUrl"` property must be set to the **publicly accessible URL** of this Bot Server. When the WppConnect server receives a message from WhatsApp, it will send it to this URL.
    *   If you are running this bot on a cloud server (like AWS, Azure, Heroku), this will be your server's public IP address or domain name, followed by `/pokedex`. For example: `"http://your-server-ip.com/pokedex"`.
    *   If you are running this locally for testing, you will need to use a tunneling service like **ngrok** to expose your local server to the internet.

## Step 3: Run the Bot Server

1.  **Build the project:**
    ```bash
    dotnet build --configuration Release
    ```
2.  **Run the project:**
    ```bash
    dotnet run --configuration Release
    ```
The bot server will start and automatically try to connect to the WppConnect server.

## Step 4: Link to WhatsApp

1.  **Scan the QR Code:** When the WppConnect server starts for the first time, it will generate a QR code in its terminal.
2.  Open WhatsApp on your phone, go to `Settings > Linked Devices`, and scan the QR code.
3.  The phone number of the WhatsApp account you use to scan the code will become an Owner of the bot automatically.

Once linked, your bot is ready to go!
