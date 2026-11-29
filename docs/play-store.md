# Publishing the Android app

One app (`clients/android`) covers Android phones, tablets and TVs (Android TV and Google TV; docs/android-tv.md). It's listed on Google Play as "Flexarr: Personal
Streaming" with the application ID `com.danleach.flexarr`, which can never change once it's on Play.

## Signing

Play App Signing: Google keeps the app's signing key and signs what people download. We sign uploads with an
**upload key**, which Google can replace if it's lost (Play Console › Test and release › App integrity).

The upload key is `~/.flexarr-release/android-upload.jks`, described by `~/.flexarr-release/android-upload.properties`
(`storeFile`, `storePassword`, `keyAlias`, `keyPassword`). Keep both in 1Password too. `FLEXARR_ANDROID_SIGNING` points
at another properties file. Without one, `bundleRelease` builds an unsigned bundle, so forks still build.

## Uploading a build

    make android-bundle                 # the signed bundle, clients/android/app/build/outputs/bundle/release
    make android-upload                 # to the internal testing track
    make android-upload TRACK=alpha     # to the closed test
    make android-listing                # the store listing below

Uploads use Gradle Play Publisher. It signs in to Play Console with a service account's JSON key, at
`~/.flexarr-release/play-service-account.json` (or its contents in `ANDROID_PUBLISHER_CREDENTIALS`), also in 1Password
as "Flexarr Play service account (play-publisher)". The account is `play-publisher` in the Firebase project's Google
Cloud project (`flexarr-e963e`, with the Google Play Android Developer API on). In Play Console › Users and
permissions it can edit the draft app, release to testing tracks, manage testers and edit the store presence, but not
release to production: production rollouts stay in Play Console, by hand. Without a key the plugin stays off, and
`android-bundle` still works; with it, every release build (including `/devices`' `assembleRelease`) asks Play for the
next free version code.

The version is the server's (`Directory.Build.props`): 0.54.0 is versionName `0.54.0`, versionCode 54000. Play refuses
a version code it has seen before, so with the key present a taken one is raised past the highest on Play. Builds from
main between releases pass the next version, as for TestFlight: `make android-upload MARKETING=0.55.0`.

The very first upload has to go through the Play Console website (Test and release › Testing › Internal testing ›
Create release, then drop in the `.aab`). Play only lets the API upload once the app has a build.

## Listing

The listing is in English (UK) and English (US): `listings/en-GB` and `listings/en-US` (movies, color). Graphics live
under en-GB only; Play shows the default language's graphics for the other.

The text and graphics live in `clients/android/app/src/main/play` (Gradle Play Publisher's layout), in English (UK):
`listings/en-GB/title.txt` (30 characters), `short-description.txt` (80), `full-description.txt` (4,000), and
`graphics/icon` (512×512) and `graphics/feature-graphic` (1024×500). `release-notes/en-GB/default.txt` goes with each
upload. As on the App Store, the listing pitches your own streaming service, and the server is put positively.

- **Category:** Entertainment. **Price:** free, in every country Play offers. **Contains ads:** no.
- **Contact:** website https://flexarr.io (`contact-website.txt`). Play needs an email too, and every listing upload
  sends one, but it stays out of this repo: `make android-listing` copies it from
  `~/.flexarr-release/play-contact-email.txt` into `contact-email.txt`, which git ignores.
- **Privacy policy:** https://flexarr.io/privacy.
- **Android TV:** the 1280×720 banner and 1920×1080 screenshots in `graphics/tv-banner` and `graphics/tv-screenshots`,
  from the `Flexarr_Google_TV` emulator on the same Showcase profile.
- **Screenshots:** phone (1080×1920, 9:16; Play refuses anything longer than 2:1, so not a modern phone's full
  screen), 7" tablet (1200×1920) and 10" tablet (1600×2560), in `graphics/phone-screenshots`, `tablet-screenshots`
  and `large-tablet-screenshots`, numbered in the order shown. They're from the real library on the Mini's Showcase
  profile (the maintainer's choice, as for the App Store), taken on emulators made to those sizes
  (`Flexarr_Store_Phone`, `Flexarr_Store_Tab7`, `Flexarr_Store_Tab10`) with the debug launch arguments, `noHistory`,
  and the status bar in demo mode (9:41, full Wi-Fi and battery). Keep out anything an "Everyone" rating or Google's IP
  policy would trip on: rude gestures, suggestive posters, and Live TV's channel list (it shows the household's TV
  source and broadcasters' logos). The player is The Grand Budapest Hotel at about 1:05:00.

## Data safety

What leaves the phone for anyone but the user's own server:

- **Crash logs** and **Diagnostics** (Sentry error reports): collected, not shared, optional, for App functionality,
  encrypted in transit, not linked to the user. "Optional" is the server owner's choice: reports are off unless they
  turn them on for their server, and then every phone signed in to it sends them; household members can't turn them
  off in the app (Settings › Server only shows whether they're on). Say so if Play asks.
- **Device or other IDs**, for two things: the Firebase id for notifications (given only once they're turned on), and
  with Sentry reports, the server's install id, a random id that's the same for every report from phones on that
  server (it groups them; it isn't the device's or the user's). Both collected, not shared, optional (as above),
  for App functionality, encrypted in transit.
- Nothing else. Viewing history, profiles and logs go to the user's own server, which isn't the developer's, so they
  aren't "collected". There's no account, so no account deletion to offer: the answer is that users can't create one.

Keep this in step with `site/privacy.html` and the App Store's App Privacy.

## Other declarations

- **Content rating** (IARC questionnaire): answer no to every content question, as the app contains no media of its own
  (the same reasoning as the App Store's 4+). It lets no users talk to each other and shares no location.
- **Target audience:** 18 and over is the simplest (anything younger brings the Families policy). The app is for
  everyone in a household, but children reach it through a parent's server.
- **App access** (now "Sign-in details"): reviewers need a sign-in. It's the App Review demo server from
  `docs/app-store.md` (keep it on a current release: it ran 0.12.1 until the Play launch moved it to 0.58.0), with
  the same steps: "Enter an address instead", the server's address, "Connecting from outside your home? Use an API
  key", the key, then the "App Review" profile. The address is the username and the key the password.
- **Content rating:** "All other app types", every question No, "online content" included: like VLC or Kodi, the app
  plays only what's on the user's own server. Rated Everyone / PEGI 3.
- **Automatic protection** (Play's installer check) is off, so the Play build still runs when sideloaded, on a Fire TV
  say.
- **Foreground services** (Policy › App content): Play asks why each type is used, with a short video.
  - *Media playback:* podcasts and music play on with the screen off, with controls in the notification and on the
    lock screen. Video: play a podcast episode, lock the phone, show the lock screen controls.
  - *Data sync:* downloads for offline viewing carry on with the app closed, shown as a notification with progress.
    On Android 14 on, a download someone asks for (a title's Download button, an album or playlist, a notification's
    Download button) runs as a user-initiated data transfer job (`RUN_USER_INITIATED_JOBS`, `DownloadJobService`),
    not as a foreground service. dataSync (WorkManager's `SystemForegroundService`) is left for what the phone
    fetches by itself (the next episode, a podcast's newest episodes), for every download before Android 14, and for
    a hand-started one Android wouldn't take as a job (it's only allowed while the app is on screen, or for a few
    seconds after a notification's button). Video: start a film's download, leave the app, show the notification;
    then let the next episode download by itself. If Play questions dataSync for downloads, the answer is that
    user-started transfers already use user-initiated jobs where Android has them, and dataSync covers the automatic
    ones (which Android doesn't allow as user-initiated jobs) and Android 8 to 13.
  - *User-initiated data transfer* isn't a foreground service type, so Play doesn't ask about it, but the job shows in
    the notification and in Android's Task Manager while it runs.
- **Android Auto:** opt in under Test and release › Advanced settings › Form factors. Music and podcasts in the car go
  through Google's own Android Auto review, which can take longer than the app's.
- **News app, health, financial features, government app:** no.

## In-app updates

Builds installed from Play check for a newer one at launch and whenever the app comes back to the front
(`AppUpdates`, Play's flexible flow): it downloads in the background, then the phone shows a snackbar and the TV a
dialog with **Restart to update**. Debug builds and copies installed some other way never ask.

## Testing before production

A personal developer account created since November 2023 must run a **closed test with at least 12 testers, opted in
for 14 days in a row**, before it can apply for production access. Testers join with a Google account, from a Google
Group or an email list, and need the opt-in link. Start it the day the account is approved:

The closed test (`alpha`) is open in every country to the Google Group of **Testers Community**
(testerscommunity.com, a paid service: 15 testers for the 14 days, and answers for Google's production questions).
Its testers sign in to the demo server with their own sign-in, a "Testers" profile (`~/flexarr-demo/testers-key.txt`
on the maintainer's server, made by `testers.py`), so they can be cut off without touching the reviewers'. Feedback
goes to GitHub Discussions.

1. Upload to internal testing first (up to 100 testers, no review) to check the build installs from Play.
2. Create the closed test (`alpha` track), add the testers, and upload to it: `make android-upload TRACK=alpha`.
3. After 14 days with 12 opted in, apply for production in the Dashboard. Google asks a few questions about the test.

The closed test ran on 0.62.1 from 5 November 2026; by 29 November the Dashboard ticked all three criteria, and App
content and Policy status had nothing outstanding. Google answers an application in about 7 days.

## Going to production

1. Once production access is granted, put the newest release's bundle on the closed test
   (`make android-upload TRACK=alpha` from its tag), then in Play Console › Test and release › Production › Create
   release, *Add from library* that build and roll it out by hand (the service account can't release to production).
   A staged rollout, 20% first, is the cautious choice.
2. When the listing is live, land the `android-live` branch, which moves Android to available: `site/apps.json` (then `make apps`),
   the guide's Android sections (`make guide`), `site/why.html`, the roadmap and the changelog.

The closed test isn't advertised on flexarr.io (the maintainer's choice): `site/apps.json` moves Android to available
once it reaches production.

After the first upload, add Play App Signing's SHA-1 (Test and release › App integrity) to the restrictions of the
Firebase API key in `google-services.json` (`gcloud services api-keys update`), or notifications break for Play
installs.
