---
title: Connect your devices
description: Connect an iPhone, iPad, Apple TV, Mac, Android phone or tablet, Android TV or another browser to your Flexarr server with a short code, and manage the devices signed in to it.
---

Every device signs in to your server with a code. The device shows the code, and you allow it: on a phone that's already signed in to Flexarr as the main profile, which asks you by itself, or on the computer where you [set up Flexarr](first-setup.md). Each device then gets a sign-in of its own, which you can rename or sign out at any time.

## Allow it from your phone

When a device asks to connect, every iPhone and Android phone signed in as the main profile asks **Connect “Living room”?**, with the device's code. Check the code matches the one on the device's screen and tap **Allow**. If settings are locked, **Allow** asks for the admin PIN first. If the device isn't yours, tap **Don't allow**: the device says **Not allowed**, and asks again only if someone there chooses **Try again**.

The phone asks while Flexarr is open on it. When it isn't, a notification says the device wants to connect, if notifications are turned on for that phone. Tap it to get the same question in the app, or press and hold it: **Allow** opens the app to allow it there, and **Don't allow** answers without opening it (the phone asks to be unlocked first). The web app asks too, when it's open on the main profile.

To see every device waiting, open **Settings** in the app, or **Settings › Security › Connect a device** on the web. Each one has **Allow** and **Don't allow**.

Turned a device away by mistake? Choose **Try again** on the device, and allow it this time. (An app from before version 0.56 shows a new code by itself instead; you aren't asked about that one, but it's listed in Settings as turned away, with **Allow**.)

## iPhone and iPad

Get the app [from the App Store](https://apps.apple.com/app/flexarr/id6826618084).

The first time you open it, three short cards explain what Flexarr is, that it plays from your own Flexarr server at home, and how it finds that server on your Wi-Fi. If you haven't set up a server yet, **Set up at flexarr.io** brings you to this guide. If you have, choose **Skip**, or **Next** through to **Find my server**.

1. When iOS asks whether Flexarr can find devices on your local network, choose **Allow**. Without it, the app can't see your server.
2. Under **Servers on your network**, choose your server. It's listed by its name: the computer's name, unless you've renamed it (see [The server's name](first-setup.md#the-server-s-name)).
3. The app shows **Connect this iPhone** (or iPad) with a code of six letters and numbers, like `H7KM2P`.
4. On another phone signed in to Flexarr, tap **Allow** when it asks (see [Allow it from your phone](#allow-it-from-your-phone)). Or, on your computer, open the server's address in a browser, go to **Settings › Security › Connect a device**, type in the code and choose **Continue**.
5. Check that the code matches the one on your phone, and choose **Allow**.

The app moves on by itself a moment later. If your household has several profiles, it asks who's watching.

If Safari on the same phone is already signed in to Flexarr, **Approve in Safari instead** opens the approval page there, so you don't need the computer.

![Settings › Security › Connect a device, with devices waiting to connect and a box for the code](../../site/guide/img/connect-device.webp "Settings › Security › Connect a device, where you type the code")

## Apple TV

The Apple TV app isn't on the App Store yet. Until it is, [install it with Xcode](apple-tv-xcode.md).

1. Open Flexarr on the Apple TV. It lists **Servers on your network**; choose yours.
2. The TV shows **Connect this Apple TV** and a code.
3. On your phone, tap **Allow** when it asks, checking the code matches. Or, on your computer, go to **Settings › Security › Connect a device**, type in the code, then choose **Continue** and **Allow**.

The TV also shows a QR code. Scan it with a phone that's already signed in to Flexarr in its browser, and the approval page opens with the code filled in.

## Mac

The Flexarr app for the Mac plays from your server the way the iPad app does: your libraries in the sidebar, movies and shows in the window, which becomes the player when you press **Play**. It's for a Mac with Apple silicon and macOS 15.2 or later, and it's in development; it will come on the same App Store page as the iPhone and Apple TV app. It's a different app from [Flexarr Server](install-macos.md): you don't need the server on the Mac you watch on.

1. Open Flexarr on the Mac. When macOS asks whether it can find devices on your local network, choose **Allow**.
2. Under **Servers on your network**, choose your server (a server on the same Mac is listed too).
3. Allow the code it shows from your phone, or in **Settings › Security › Connect a device** in a browser, as for an iPhone.

## Android phones and tablets

Get the app [from Google Play](https://play.google.com/store/apps/details?id=com.danleach.flexarr). It's for Android 8 or later.

1. Open Flexarr. Under **Servers on your network**, choose your server.
2. The app shows **Connect this device** with a code.
3. On another phone signed in to Flexarr, tap **Allow** when it asks, checking the code matches. Or, on your computer, go to **Settings › Security › Connect a device**, type in the code, then choose **Continue** and **Allow**.

The app moves on by itself a moment later. If the phone's browser is already signed in to Flexarr, **Approve in the browser instead** opens the approval page there.

## Android TV and Google TV

The same app, [from Google Play](https://play.google.com/store/apps/details?id=com.danleach.flexarr), runs on TVs and streaming sticks with Google TV or Android TV. Search for Flexarr in the TV's own store, or install it from Google Play in a browser and choose the TV.

1. Open Flexarr on the TV. It lists **Servers on your network**; choose yours.
2. The TV shows **Connect this TV** and a code.
3. On your phone, tap **Allow** when it asks, checking the code matches. Or, on your computer, go to **Settings › Security › Connect a device**, type in the code, then choose **Continue** and **Allow**.

The TV also shows a QR code, for a phone that's already signed in to Flexarr in its browser.

> **Note** A code lasts as long as the device keeps showing it. If you go back and choose the server again, the device gets a new code.

## Other browsers

Browsers don't get a code. Open the server's address in the new browser and it asks for the **API key**: type it in once, and the browser gets a sign-in of its own, so it doesn't keep the key. The key is in **Settings › Security** on the browser you set up with (see [The API key](first-setup.md#the-api-key)).

Over [Tailscale](away-from-home.md), browsers sign in by your Tailscale account instead, with no key.

## Who can approve a device

Only the **main profile** can connect devices. If the browser you're using is on another profile, the **Connect a device** page says so and offers **Switch to the main profile** (asking for its PIN, if it has one).

When the approval page says the request **didn't come from your home network**, be careful: only allow it if your own device is showing that code and you started it a moment ago. If someone sent you a link to approve, choose **Don't allow**.

## If the app can't find your server

The apps find the server by asking the network for it. When **Looking for Flexarr…** doesn't turn into your server, work through these.

### Same Wi-Fi

The device and the server must be on the same network. Phones on mobile data, or on a **guest network**, can't see it. Many routers keep guest Wi-Fi apart from everything else on purpose, and some mesh systems and access points have a setting called **client isolation** or **AP isolation** that does the same on the main network. Connect to your main Wi-Fi, or turn isolation off.

### Local network permission (iPhone and iPad)

If you chose **Don't Allow** when iOS asked, the app can't look for servers. Open the iPhone's **Settings › Privacy & Security › Local Network** and turn **Flexarr** on.

### Firewall

The server's firewall must let other devices reach port **8383**. On a Mac with the firewall turned on (**System Settings › Network › Firewall**), check it isn't blocking incoming connections. Check you can open `http://<server>:8383` from another computer at home; if a browser can't reach it, the apps can't either.

### Servers that don't announce themselves

Flexarr announces itself to the network wherever it runs, but in Docker, including on a Synology or Unraid server, only when the container shares the computer's network. Docker's own network (the usual `-p 8383:8383`) doesn't pass the announcement on, so the app won't list the server. Run the container on the host's network (see [Install with Docker](install-docker.md#found-on-your-network)), or enter the address instead (below).

The announcement uses UDP port **5353** (mDNS). A firewall on the server needs to let it through as well as port 8383.

## Enter an address instead

Every app has **Enter an address instead** under the list of servers.

- **iPhone and iPad:** type the server's address, such as `http://192.168.1.20:8383`, and choose **Connect**. You get a code to approve, as above. Away from home, **Connecting from outside your home? Use an API key** asks for the [API key](first-setup.md#the-api-key) instead.
- **Android phones, tablets and TVs:** the same as iPhone: type the address and choose **Connect** to get a code, or **Connecting from outside your home? Use an API key** away from home.
- **Apple TV:** the same as iPhone: type the address and choose **Connect** to get a code, or **Connecting from outside your home? Use an API key** away from home.

Use the server's IP address and port. You'll find the IP address in your router's list of devices, or on the server itself.

## Manage and remove devices

Signed in as the main profile, go to **Settings › Security**. Under **Signed-in browsers and TVs** you'll see every browser, iPhone, iPad and Apple TV with a sign-in of its own, and when it was last used.

- **Rename** gives a device a name you'll recognise.
- **Sign out** signs out one device. It'll need a new code to come back.
- **Sign out every other browser and TV** signs out everything but the browser you're using.

If you think your API key has got out, **Make a new key** under **API key** replaces it, and can sign every other device out at the same time.

> **Tip** Each phone gets notifications for one profile, the one it was on when you turned them on. See [Notifications and widgets](notifications-and-widgets.md).
