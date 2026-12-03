# Changelog

What's changed in Flexarr, newest first. Changes not yet in a version are under **Unreleased**.

## Unreleased

### Requests

- A request now always goes to a library the profile can see. Before, if a profile hadn't chosen where its requests go, a show or film went to Seerr's usual library even when that profile couldn't see it. Now, if the profile can't see that library, the request goes to one it can, such as its own shows library. If there's nowhere it can see to put it, the request isn't sent and you're told why.
- When you edit a profile that can't see some of your TV or movie libraries, **Settings › Profiles** shows where its requests go, even when there's only one place (for example, "New shows go to Claire's Shows").

## 0.69.0 · 2 December 2026

### Home and browsing

- **Coming soon** on Home and on a shows library's Browse gives a show one card when several of its episodes come out the same day ("S1E1–E7, 7 episodes"), so a season arriving at once no longer fills the row.

### Music, audiobooks and podcasts

- A stray tap no longer moves where you are in an audiobook or podcast episode. When you skip to a chapter, scrub, or start a new episode, your place is only saved once you've listened for 30 seconds there. Until then, your old place is kept.
- An audiobook no longer jumps back to the start when its stream drops part way through. The iPhone, iPad and Apple TV apps carry on from where it stopped. If any app reports the end of a book from a place nowhere near the end, your place is kept instead.

## 0.68.0 · 29 November 2026

### Apple TV

- The Apple TV app is on the App Store, on the same page as the iPhone and iPad app. The setup guide's **Watch on all your devices** step links to it, and flexarr.io and the guide no longer send you to Xcode to install it.

### Home and browsing

- **Newest shows** now lists shows by the day they first aired, newest first. Before, shows from the same year came in alphabetical order, so a show from April could sit near the front for months. The same goes for sorting a library or a smart collection by year: titles from the same year now come newest first.

### Sonarr, Radarr and the other apps

- **Open in Sonarr**, **Open in Radarr** and **Needs attention** links on Coming soon now open in every setup: in a browser that reached Flexarr at its Tailscale address, where they ended in "This site can't provide a secure connection", and with Flexarr in Docker, where Sonarr set up by its container name (`http://sonarr:8989`) gave a link nothing outside Docker could open. The same goes for the open icons in Settings › Connections and, on iPhone and iPad, Open in Sonarr on Home's Coming soon.
- Sonarr, Radarr or Lidarr behind a reverse proxy, or anywhere else Flexarr can't work out: give it an **Address in a browser** in Settings › Connections, and links go there.

## 0.67.2 · 26 November 2026

### Apple TV

- When the Apple TV app asks who's watching after it connects, it now starts on the profile it signed in as, rather than the main profile, so one press of the remote goes straight in.

## 0.67.1 · 24 November 2026

### Watching away from home

- After the server's computer restarts, the iPhone, iPad, Apple TV, Mac and Android apps no longer lose your server's Tailscale address. An app opened while Tailscale on the server was still starting used to forget it, and then couldn't reach the server away from home until it was opened again at home.

## 0.67.0 · 24 November 2026

### Family invites

- Family can watch your Flexarr from their own homes without installing Tailscale, making an account or signing in. Set it up once in **Settings › Remote access**, then under **Guests** choose **Add new guest**. On their iPhone, iPad, Apple TV, Mac or Android device they choose **Join someone’s Flexarr**, which shows a code, and you type it in. A guest has a profile of their own and can reach Flexarr and nothing else on your network. See [Share with family](https://flexarr.io/guide/share-with-family).
- Someone who lives with you can watch away from home without installing Tailscale too. In **Settings › Remote access**, under **Your household**, choose **+ Add device** under their name and type the code their app shows. Their device then watches as their own profile, with nothing taken away, and signing it out keeps their profile and what they've watched.
- Each guest's card says which libraries they see, and **Change** opens their profile to pick them.
- Someone you invited as a guest who lives with you can move to **Your household** from their card, keeping their profile and what they've watched.
- A household device now switches by itself between your home network and the app's own connection, with no signing out. At home, AirPlay, Chromecast, Top Shelf, Watch Next and background downloads work, and a download carries on when it leaves. **Your household** shows whether each device is at home or away.

### Watching away from home

- Connecting the iPhone, iPad, Apple TV or Mac app to your server's address from outside your home now goes straight on to the API key, with the address already filled in. It used to stop on a message with only a Back button.
- The iPhone, iPad, Apple TV and Mac apps no longer close by themselves when a stream over a family invite or remote connection drops part-way.
- Over a family invite or a household device away from home, the apps now reconnect by themselves after the device has been asleep, and **Try again** works, instead of needing the app closed and opened again.
- Downloads over a family invite or a household device away from home keep the iPhone or iPad screen on until they finish, so the device going to sleep doesn't stop them.
- Away from home, films and episodes start straight away and stop buffering. Each app checks your connection when it opens away from home and remembers it. When your connection easily carries a file, it plays as it is; otherwise it comes in 1080p, 720p and 480p at once, starts on a light one, and the player moves between them every few seconds to suit your connection.
- If a stream still keeps stopping, the player steps down a quality by itself and says *Lowered quality for your connection*, and steps back up once things have been steady for a few minutes. Switching keeps the picture on screen rather than going black.
- The players on iPhone, iPad, Apple TV, the Mac, Android phones and Android TV have a Quality menu: Automatic, Original, 1080p, 720p or 480p. The web player's menu gains Original. Away from home, each device remembers its choice.
- A stream converted to a lower bitrate also lowers its resolution to suit, so it looks sharper.
- On a very slow connection (under about 3 Mbps, such as a hotel's or one far from home), films and episodes also come in 360p, so they play soft rather than not at all.
- With 480p picked in the Quality menu on a connection too slow even for that, the player now switches to Automatic by itself (which can go down to 360p) instead of buffering, and keeps Automatic for next time.
- If a connection is too slow even for that, the player says *Your connection is too slow to play this right now* after 40 seconds, with Try again, instead of spinning.
- Settings › Remote access says when the best speed your remote devices have measured is less than your busiest files need, so you know it's your home internet's upload.

### Libraries

- A title logo kept beside your files (clearlogo.png) now keeps its transparent background, rather than showing on a black box.

### Apps

- On iPhone, iPad, the Mac and Android, a download that failed can be tried again straight from Downloads: each failed film, episode, show, album, playlist, audiobook or podcast episode has a small Try again button at the end of its row (and Try again in its swipe or long-press menu beside Delete), asking for it again at the same size, as on its own page. When more than one has failed, Try all again in the top bar asks for them all.
- On iPhone, iPad and Android, watching a download, online or offline, now reaches your watch history: Continue watching, the resume point and the watched mark catch up as soon as the server is back in reach (or the app comes to the front), on that device and the others. Plays not yet sent survive signing out and go once you sign in to the same server and profile again.
- On iPhone and iPad, a download that won't play over AirPlay (on some TVs' own AirPlay) plays as a stream from your server instead, from the same place, when the server is in reach.
- On iPhone, iPad and Android, choosing another profile no longer breaks the first profile's downloads: what's still coming waits and carries on when that profile is chosen again, rather than failing with "The server doesn't have this download any more". The next episode always comes as the right profile, and two profiles can each keep the same audiobook on one device.
- On iPhone, iPad and Android, podcast episodes the app removes by itself (keeping only the newest few, once played, signing out, Delete all, or trying a failed download again) can come back by themselves later; only an episode you remove is left out for good. Trying a failed download again no longer ends up with a download that's already gone on the server.
- Signed in to a server older than 0.59, the apps' list of devices waiting to connect, recent searches and language list show as empty rather than as an error.
- On iPad, the profile picture on Home is bigger and sits at the top right in line with the tabs, staying there as you scroll.
- On iPad, the Offline notice no longer covers the back button in Downloads: it's now a small pill at the bottom of the page.
- On iPhone, the mini player no longer hides the bottom of a page: Sign out, an album's last track and each list's last rows stay in reach.
- On iPhone, a show's page and a downloaded album fit the screen at the largest text sizes.
- On Apple TV, playing music with the visualiser on no longer closes the app.
- On Apple TV, focus goes back to the poster or episode you were on after closing its menu or coming back from a title, and Search's field is no longer covered by the sidebar's label.
- On Apple TV, Up from any title in a grid's top row reaches the switch and sort buttons above it.
- On Apple TV, in the player, Right from skip forward no longer jumps back to Play when there's no Next.
- On Apple TV, opening a library from the sidebar lands on its first title (or the hero's Play), not on the Browse and All switch, however long you stayed on it in the sidebar.
- On Apple TV, long titles can be read in full: a title's page and the Home hero give the name three lines and more width, and a focused poster, album, artist, playlist or book shows its whole name over two lines.
- On Apple TV, Settings › Playback opens on its first row, and Settings › Server on Check again, in view.
- On Apple TV, pressing Stop in Now Playing puts you back on the album (or page) you played from, not on the sidebar where Menu would leave the app.
- On Apple TV, an episode with no picture yet lights up and gains a ring when focused, so you can see which one you're on.
- On Apple TV, long profile names on "Who's watching?" wrap onto two lines instead of being cut short.
- On Apple TV, Down from the server address lands on Connect, not Back.
- On Apple TV, See all at the end of a row of albums is square, like the covers beside it.
- On Apple TV, the sidebar's dividing line no longer ends in "…".
- On Apple TV, home videos go by their names: a video is no longer labelled "Episode 1", and a folder with only one folder inside no longer shows a pill with its own name.
- On Apple TV, the player darkens the picture while its Audio, Subtitles, Speed or Sleep timer menu is open, so the menu is easy to read over a bright scene.
- On Apple TV, a part-watched title's menu no longer offers "Mark as watched" and "Mark as unwatched" together: the second is now Remove in Continue watching, and Clear progress elsewhere.
- On Apple TV, an episode's page shows Go to show as a button of its own instead of a ⋯ menu holding only that.
- On Apple TV, the name of a focused round button on a title's page (Mark as watched, Watchlist…) sits under that button, not at the start of the row.
- On Apple TV, Settings › Sidebar says "Between Home and Discover", as the Sidebar row does, and Settings › Libraries lists Books and Music only when the server has such a library.
- On Apple TV, every Settings page's title starts at the same height, clear of "‹ Settings", and the Watchlist tab no longer repeats its name under the sidebar's label.
- On Apple TV, Down from an artist's Play lands on their first (newest) album, not the one nearest Play.
- On Apple TV, Home scrolls back to the top when its hero takes focus from the sidebar or the rows below, so the picture and title aren't left half off the screen.
- On Android, Download Season fetches that season and one episode ahead, no longer the whole show.
- On Android, pages no longer scroll up through the clock and status icons, and Settings pages keep their title and Back in view.
- On Android, a show's season pills are all readable: Download Season sits on its own line under them.
- On Android, a title's page no longer opens a ⋯ menu holding a single thing: Play on another screen (now with its own icon), Go to show, Version, subtitles or Shuffle shows as a button of its own instead. On Android TV, a ⋯ holding only Version, subtitles or Go to show does the same.
- An iPhone, iPad, Apple TV or Android device that signed in at home with Tailscale off now reaches your server away from home once Tailscale is on. Settings › Server says when it hasn't yet.
- On iPhone, a full swipe no longer deletes a recording or stops a series by itself: tap the button the swipe shows. One that can't be taken off or deleted now says why.
- On iPhone, iPad, Apple TV and Android, a season whose episodes fail to load says so with Try again, instead of a spinner that never ends.
- On iPhone, when your server can't be reached Home says so (rather than "You're offline") and has Try again.
- On iPhone and Apple TV, Search no longer flashes "The request was cancelled" while you type, and a search that fails says so instead of showing the last results. On Apple TV, what's in your library shows without waiting for Seerr.
- Once signed in, the iPhone, iPad, Apple TV and Mac apps say "Can't reach" your server when it doesn't answer, rather than advice about ports, and never show the system's own error text.
- On iPhone, a PIN can be entered with the phone held sideways or at large text sizes: the screen scrolls, and Continue sits above the number pad.
- Mark as watched, following a podcast, and Download from Now Playing or a podcast episode's swipe now say when they didn't work.
- On Apple TV and Android, "Update your Flexarr server" stays until you dismiss it.
- On iPhone, tapping an episode in Search opens its page, as on Apple TV.
- The video player on iPhone, iPad and Apple TV works with VoiceOver: the timeline reads "32:10 of 1:56:00" and moves with a swipe up or down, the controls stay up, every button says what it does, and a two-finger double tap plays or pauses. On iPhone and iPad the two-finger scrub closes the player.
- On Apple TV, the guide's programme times are larger and brighter, and VoiceOver reads each programme's times and whether it's recording.
- On iPad, Search keeps the tab bar while you search, and has a Cancel that clears it.
- On iPad, Now Playing opens full size with a close button, nothing cut off: in landscape the queue sits beside the cover and controls, and the mini player steps aside while it's open.
- On iPad, a page you open from a tab (Films, Watchlist, Settings › Playback, a downloaded show) keeps a small title at the top instead of jumping to a large one when you touch it.
- On iPhone, tab names in longer languages are drawn a little smaller so they no longer run into each other.
- On iPhone, iPad and Apple TV, a show's page asks for its season once, and sooner. On iPhone, Download show on a show with many seasons asks its question sooner, coming back to the app after Control Centre no longer sends a burst of requests, and Downloads › Music scrolls smoothly while its covers load.
- On iPhone, iPad and Apple TV, subtitle choices name their language (German, Dutch) instead of the file's own codes like "GER (srt)".
- On iPhone and Apple TV, an episode's long-press menu says "Mark show as watched", so a long show name no longer cuts off what it does.
- On iPhone and iPad, a long title without a logo gets up to four lines on its own page and three on Home (wider on iPad), and a downloaded show's page shows its whole name.
- On iPhone, a Home with no featured titles starts its rows below the profile picture, so the first See all can be tapped.
- On iPhone and iPad, a title's page and Home fade in a band under the clock and the back button once you scroll, so headings and buttons no longer show through them.
- On iPad held sideways, Home's and a library's featured titles take a little over half the screen, so the first row shows beneath them.
- On iPhone and iPad, a sign-in that fails on the connect form says why above Connect and puts the keyboard away, so the message is never hidden behind it.
- On iPhone and iPad, a link, widget or notification for a title that's gone from your server says "This isn't in your library any more." instead of an HTTP error with a Try again that can't work.
- On iPhone, the mini player steps aside while the keyboard is up, so it no longer shows through Search's field.
- On iPhone held sideways, a title's backdrop and Home's featured titles reach both edges of the screen, with no dark bands beside them.
- On a large iPhone held sideways, grids, Downloads and Now Playing keep the phone's sizes instead of the iPad's, so posters and rows fit, and Now Playing puts the cover beside its controls.
- On iPhone and iPad at the largest text sizes, words no longer break in the middle: Home's featured buttons go one a line, a title's actions two a line, Downloads puts the words under the picture, Settings puts each setting under its name, and icons and round buttons grow with the text only so far.
- On iPhone and iPad, See all on a row of a library's Browse switches that page to All movies (or All shows) in the row's order, instead of opening a second copy of the library.
- On iPhone and iPad, a long profile name takes two lines instead of being cut short, and the switch sheet on iPad keeps its profiles in the middle.
- On iPad held sideways, Settings, Downloads and Libraries keep their rows to a readable width in the middle of the screen, rather than a setting's name at one edge and its value at the other.
- On iPhone and iPad, Podcasts with nothing followed yet puts its message and Browse podcasts in the middle of the page, as other empty pages do.
- On iPhone and iPad at the accessibility text sizes, a library's grid has fewer, wider posters with two-line titles, its Browse / All / Genres switch becomes a menu as large as the rest of the page, long track names take two lines, and Play and Shuffle get room above and below their words.
- On iPhone and iPad, Music's Browse / Artists / Albums / Genres switch sits at the same height as Films' and TV Shows', so it no longer hops between libraries.
- On iPhone, swiping to delete a download or a recording shows Delete in the delete colour, not the app's silver-blue.
- On iPhone and iPad, the clock and battery stay readable over a pale backdrop on a title's page.
- On iPhone, Now Playing's Shuffle, Previous, Next and Repeat, and each row's See all, are easier to tap: the whole button takes the tap, not just its icon or word.
- On iPhone and iPad, Home's featured show says Play S1E2 when its next episode hasn't been started, and Resume S1E2 once it has, as the show's page does.
- On iPhone and iPad, a title's Video line says 1080p for a wide-screen film, as its facts do, not the file's cropped height (818p).
- On iPhone and iPad, a genre card's name and count stay readable on pale artwork: the shade behind them is deeper and the count is in white.
- On iPhone, iPad, Apple TV and the Mac, an empty size reads "0 bytes" (Downloads' "0 bytes used on this iPhone"), not "Zero kB".
- On iPhone and iPad, Downloads lines up every name at one edge (films, shows, music, books and podcasts), and a picture that hasn't come shows as a dark box rather than an icon floating on the row.
- On iPhone and iPad, a title's page no longer has a More button with just one thing in it: Shuffle, Go to show, Version or Subtitles sits on the row instead.
- On iPhone, page titles keep one size: a library, Watchlist, Coming soon and Settings › Library order have a large title however you reach them, and a tab's first page keeps its large title after the phone is turned sideways and back.
- On iPhone and iPad, Search's "Nothing matches" line sits at the top of the page, so it shows above the search field when the phone is held sideways, and the search field's hint now mentions music.
- On iPhone and iPad, a downloaded album or playlist shows the same filled green arrow as a downloaded film, instead of a tick that looked like Watched.
- On iPhone and iPad, the Connect button on the page for entering a server's address is green.
- Everywhere, a track's, album's or artist's menu says Add to Up next rather than Add to queue, matching the Up next list it adds to and the same choice on podcast episodes.
- On iPhone and iPad, a home videos library counts its folders ("2 folders") rather than calling them titles.
- On iPhone and iPad, connecting with a code from a computer points to the server's /link page instead of an address ending in settings/tv.
- On iPhone held sideways, the welcome cards' words stay clear of the page dots (scrolling if they need more room), and the Offline pill floats above the bottom bars instead of pressing against the page title.
- On iPhone and iPad, Settings › Server puts a value that's too long for one line (a long list of libraries) under its name, rather than a second line pushed to the right edge.

### Downloads

- A film or episode being converted for a download no longer starts again from the beginning when someone starts watching on a server that converts without a hardware encoder: it pauses, keeping what it's done, and carries on from there when they stop.
- A film or episode watched from a download now counts as watched by the same rule as streaming (past the credits or most of the way), so it no longer stays in Continue Watching at 93%.
- A podcast episode heard offline keeps its place however short, and a phone whose clock runs fast no longer holds back what other devices watched offline.
- On iPhone and Android, a downloaded film or episode now starts from where you got to on another device (an hour watched on the TV, say), rather than from the beginning or an old place, and no longer puts the old place back afterwards. One finished elsewhere starts from the beginning.
- On iPhone and Android, marking a whole show or season watched also finishes its downloaded episodes, so none resumes part way.
- A podcast episode fetched by itself that you'd only part-heard on another device now makes way for newer ones, as it should.
- On iPhone, a download the server no longer has now says so, instead of showing "Getting ready" for ever.
- On iPhone and Android, Download the next episode keeps one episode ahead: it no longer works its way through the whole show, and an episode you delete by hand isn't fetched again (download it yourself and it can come again).
- On iPhone, one track the server can't offer no longer stops the rest of an album or playlist from downloading.
- On iPhone, a download deleted just as it finished no longer leaves its file behind, and space taken by such files is freed when the app next opens.
- On Android, a download that stopped part way only carries on if the server's file is still the same one; otherwise it starts again.
- A podcast host that stops answering no longer holds up every download on the server: the episode's download gives up after a minute of silence (or an hour in all) and says why, and the films and episodes behind it get ready again.
- A podcast episode whose download goes wrong on the server now says it failed, with **Try again**, instead of staying at **Getting ready** for good.
- A download whose file was replaced on the server (Sonarr or Radarr upgraded it, say) now says so, so it can be downloaded again, instead of failing to fetch for a week.
- Deleting a download while it's being converted now stops the conversion within seconds, even for a file whose length isn't known.
- A phone and a tablet of one profile downloading the same title (a podcast's newest episodes, say) now both get it: the server keeps its copy until each has it, instead of the second failing with "This download ran out on the server".
- On Android, posters and artwork already seen at home aren't downloaded again away from home over Tailscale, or again once you're back.
- On Android phones and TVs, going back to a page (Home, a library, Settings) shows it straight away instead of loading it again behind a spinner.
- On Android phones, going back from a film or show to its library's All grid keeps your place, however far down you'd scrolled.
- On Android phones and TVs, a tab or sidebar name too long to fit (in a language that runs long) is drawn a little smaller instead of being cut short.
- On Android TV, “Who’s watching?” scrolls when a household has more than five profiles, so everyone can be chosen.
- On Android TV, holding OK on a kids profile in “Who’s watching?” turns child lock on, as on Apple TV; holding it again turns it off with the admin PIN.
- On Android TV, the Watchlist takes focus when you open it and when you come back from a title.
- On Android TV, the Home banner no longer moves on to another title by itself with TalkBack on or animations turned off, and TalkBack reads the new title when you move to it.
- On Android TV, TalkBack reads the player’s timeline and where it’s up to.
- On Android TV, small captions are a little bigger to read across the room, and the sidebar sits clear of the screen’s edge.
- On Android phones, deleting a finished recording or stopping a series recording asks first, and a recording change the server refuses says why.
- On Android, a podcast download that can’t start, marking an episode (or a whole show) played, and changing a show’s episode order now say when they didn’t work, and put back what was shown.
- On Android phones and TVs, Search shows a spinner while a first search is on its way, and a failed search no longer leaves the results for the words before it on screen.
- On Android phones and TVs, the line under the player’s title saying how a stream is converted is in your language.
- On Android phones and tablets, rotating or unfolding while connecting to a server keeps your place, the address you typed and the code on screen.
- On Android, the button to watch a channel when a recording is in the way, “Playing on” when casting, and the player’s skip amounts are in your language.
- On Android phones, a library’s title count and the Live TV guide’s rows grow with large text instead of being cut off.
- On Android tablets, the mini player sits above the gesture bar and beside the side tabs instead of under them.
- On Android phones, Search finds songs: a Tracks row plays the one you tap, and the hint mentions music when you have a music library.
- On Android phones and tablets, a long film or show name without a logo is shown in full on its page and on Home, set smaller and across the width instead of cut short. On Android TV, long names are set a little smaller too.
- On Android phones and tablets, scrolling a film or show page fades in a bar with Back and the title, so the title no longer slides under the Back button.
- On Android phones and tablets, a Settings choice (subtitle size, speakers, a notification’s time and the like) opens its menu under the value, not at the far side of the screen.
- On Android phones and TVs, opening a title that’s no longer on the server (from an old link, notification or widget) says “This isn’t in your library any more.” instead of an HTTP error and Try again, and a page that fails for a reason other than the network no longer shows the Wi-Fi-off mark.
- On Android phones and TVs, two audio tracks with the same name (or no language) are told apart in the player’s Audio menu by their format and channels, such as “Unknown (MP3 Stereo)”.
- On Android phones, at the largest text sizes a film or show page’s round actions (Start over, Watched, Download, More) wrap onto a second line instead of running off the screen’s edge.
- On Android phones, at large text sizes a Settings row puts its value under its name when both don’t fit, instead of breaking a word, sizes such as “276 MB” stay on one line, and Home’s row names (“Latest unwatched home videos”) can take two lines.
- On Android phones and tablets, a long page title (Settings › Podcasts and audiobooks, a downloaded show’s name) is set a little smaller and, if it must, on two lines, instead of being cut short.
- On Android tablets, Settings, Libraries, Downloads and a library’s Browse | All switch keep to a comfortable width instead of stretching across the whole screen.
- On Android tablets, Downloads, Settings and the player say “this tablet” instead of “this phone”, and on Android TV the player’s errors say “this TV”.
- On Android phones and tablets, a profile name too long for its tile in “Who’s watching?” ends in “…” instead of stopping mid-word.
- On Android, the profiles in Settings › Switch line up: the current one’s ring no longer sets its picture and name lower than the others.
- On Android phones and tablets, a player menu too tall for the screen (Subtitles with several tracks, in landscape) fades at the edge where there’s more to scroll to, so Size and Position are easy to find.
- On Android phones and tablets, the Cast chooser is dark with rounded corners in the app’s colours, instead of a white box when the phone is in light mode.
- On Android phones and tablets, Now Playing for music, audiobooks and podcasts is lit right to the bottom of the screen, with no paler strip behind the gesture bar or across the first song in Up next.
- On Android phones and tablets, the last line of the Play on sheet has room under it instead of sitting on the gesture bar.
- On Android phones, tablets and TVs, the time left in music, audiobooks and podcasts starts with a minus sign (−), as it does in the video player.
- On Android phones and tablets, the message when notifications can’t reach Google’s service is in your language.
- On Android phones and tablets, TalkBack reads how far a download has got as it comes, the same percentage the Download button shows.
- On Android phones and tablets, a downloaded show whose episodes have no picture of their own shows the show’s picture in Downloads instead of a blank box.
- On Android phones and tablets, Back on every connect screen (a code to approve, a server that can’t be reached, a guest code) is the same button as beside Connect.
- On Android phones, tablets and TVs, a film’s Video detail names its picture as the line under the title does (“1080p H264”), not by a wide picture’s height (“818p”).

### Trakt

- Trakt works out of the box: Settings › Trakt lets anyone sign in with their Trakt account and a code shown on screen, with no Trakt app of your own to set up.
- Signing in to Trakt now goes from your server straight to Trakt, with nothing passing through flexarr.io.
- Using your own Trakt app needs only its Client ID: Trakt no longer needs a Client secret.

### Podcasts

- On iPhone, downloading an episode you're part-way through keeps your place: the download carries on from where you left it, here or on another device, instead of starting again.

### Security

- The API key in an address (`?apikey=`) will stop working in a coming release. Send it as the `X-Api-Key` header instead, or, for Sonarr, Radarr and Lidarr webhooks, use the webhook address with the webhook secret from **Settings › Connections**. Until then the server's log warns about each use, and **Settings › Security** shows where it was last used.
- The main profile's own PIN, when it has one, is now asked for on every app and browser that hasn't been given it, older apps and other programs included. An app too old to ask who's watching says to update it.
- A damaged or hostile `.nfo` or `.opf` file in a library folder can no longer crash the server during a scan.
- Family guests can no longer set or see the household's recordings by asking through an assistant.
- Family guests can no longer search for, download or re-sync subtitles: what's found is saved beside the household's own files.
- Signing a device out now also stops anything it was playing, and a stream's link stops working after a day (or twice the length of a long audiobook), however often it's used.
- Wrong guesses at the admin PIN are now counted per address at home (and per Tailscale login), so signing a browser in again no longer earns fresh guesses.
- A subtitle or lyrics file that is really a link to some other kind of file is no longer read.
- A private podcast feed's full address, which carries its key, is now shown only to profiles that follow it and to the main profile.
- A Tailscale account linked to a profile other than the main one no longer sees the household's devices and what they're playing.
- On iPhone, iPad and Apple TV, a link into the app is only followed when it names a title plainly, so a crafted link can't make the app ask the server for something else.
- Every profile's PIN now has a daily limit on wrong guesses from devices that aren't signed in, as the admin PIN does. Signed-in devices, and a browser that has given that PIN before, still get in.
- A request from a Tailscale address is only treated as one of your devices when it really came in over Tailscale. In Docker, with **Only away from home**, a request handed over by the container's own gateway (as Docker Desktop does with everyone's) now needs a key, since it could come from anywhere.
- Before an iPhone, iPad, Apple TV or Android device sends its sign-in to your server's home address, the server now shows it holds that device's key, not just its name. Once your server has done so, something else answering at the same address on another network gets nothing.
- A settings file now carries only whether notifications are on. Where they're sent stays as each server has it, so importing someone else's file can't redirect your notifications.
- Keeping backups in a folder other than the data folder now asks for the admin PIN (or a yes, when there's none), as downloading a backup does: every backup holds the server's keys.
- Each profile can now add up to 60 new podcasts an hour and follow up to 1,000, and pulling to refresh a show that was checked moments ago no longer fetches it again. A profile watches up to four Live TV channels at once: starting a fifth stops the one it started longest ago, and that screen says why.
- The Live TV guide and channel list, a book's description files, fonts inside a video and uploaded pictures now each have a size limit, so an oversized or malformed one can't tie up the server. Trying teletext page after page no longer holds up subtitles for everyone else.
- Through an assistant, a kids profile has no watchlist or Live TV, as in the apps, and a profile with an age limit no longer looks up films and shows outside the library.
- Error reports, when they're on, now leave out server names given with a port (`sonarr.example.net:8989`), not only full addresses.
- A Live TV programme with a very long title, or one in a script that takes more room on disk, now records: its file name is kept short enough, and a recording that can't be saved no longer leaves its pieces behind.
- A TV waiting for a family invite by its code now keeps its secret out of the relay's request logs, and on Android, **Open in Flexarr** on an invite's page hands the invite only to Flexarr.
- On Android, a notification the phone can't open (one not meant for it) is no longer shown as "Something new is ready."
- On iPhone, iPad, Apple TV and Mac, the profile chosen on the device is now kept in the Keychain on that device only, so it no longer travels in backups.
- On the web, the profile chosen in a browser is now kept in a cookie the page's scripts can't read, rather than in the browser's storage.
- Importing a settings file no longer changes where the server finds ffmpeg and ffprobe: those stay as each server has them.
- On iPhone, iPad, Apple TV and Mac, a `flexarr://` link from another app, a web page, a shortcut or an NFC tag opens the title's page rather than starting it, and a profile it names is asked about first, as on Android. Flexarr's own Top Shelf, widgets and Siri still play straight away.

### iPad

- **Who's watching?** now sits in the middle of the screen on iPad, instead of starting from the top left.
- The app no longer crashes when an iPad or iPhone goes to sleep with a film or show page open.

### Web

- The web app opens in its own lettering straight away, rather than showing a stand-in font for a moment first.
- On a phone, naming a new playlist (or renaming one) puts the name on its own row, with Create and Cancel together under it.
- In the web player, a long show or episode title keeps to two lines, with Back beside its first line.
- In the web player and Live TV, Space pauses and plays after you've clicked a button such as Full screen, rather than pressing that button again.
- Settings › About shows file names in the changelog as code, without backticks, and on a phone its folder paths sit on their own line under the label.
- Removing a library in Settings asks with a short heading, with the note that the files stay underneath.
- A card's ⋯ in Continue watching says **Remove from Continue watching**, not just **Remove**.
- Search clears with the app's own button, gives a shorter hint on a phone, shows **Searching…** while it looks, and no longer leaves an empty strip under the field.
- On a phone, Podcasts › Browse's search box spans the screen, so its hint isn't cut short.
- On a phone, Settings' row of pages shows the page you're on and fades at its edges, so it's plain there's more to scroll to.
- On a tablet held upright, the player's Audio menu stays on screen, with both audio sync buttons in reach.
- On a phone, a playlist's tracks show their titles: each row keeps its ⋯ menu, which now holds Move up, Move down and Remove.
- The setup guide now asks before removing a profile, as Settings does.
- **Coming soon** now shows that it's loading, and says so with **Try again** when it can't load, instead of an empty page.
- In a big music or audiobooks library, jumping to a letter in Albums or All books is now quick: only the albums or books at that letter load, with **Show earlier** above them.
- Live TV's **On now** stays quick with thousands of channels: starring one or the minute's update redraws only the channels that changed.
- Back on Home or a library's Browse, after watching something, the rows you left show at once and catch up a moment later, instead of a blank page while they load.
- Picking another season on a show's page shows that it's loading, or **Try again**, instead of the last season's episodes under the new season's tab.
- Discover shows that it's loading, says so with **Try again** when it can't load, and notes when Seerr isn't answering, instead of an empty page.
- Watchlist, Playlists, Collections, Podcasts and Settings › Layout say what went wrong in plain words, with **Try again**, when they can't load.
- When the server can't be reached, the web app now has a **Try again** button.
- The watched tick and a channel's star say so when the change didn't go through, and the tick is easier to tap on a touch screen.
- With no libraries yet, a profile that can't add one is told who can, and an empty Watchlist says how to add a title.
- In the web player on a phone or tablet, tapping the picture while the controls are hidden brings them back instead of pausing, and double-clicking for full screen no longer pauses and resumes on the way.
- The web player's Subtitles, Audio, Speed, Quality and Sleep menus work from the keyboard or a TV remote: they open on the current choice, the arrows move through them, and closing one goes back to its button. Seasons and Live TV's views move with the left and right arrows.
- The web player's full screen button uses the iPhone's own full screen, and is left out where the browser can't go full screen.
- The search button is read out as Search on phones, shows Ctrl K rather than ⌘K off Apple devices, and the seek bar shows where the keyboard is.
- Live TV's Recordings asks before stopping a recording that's under way or a series, as it does before deleting one.
- Profiles other than the main one see plain words on **Coming soon** and Discover in place of Sonarr, Radarr, Lidarr and Seerr's names. A season dropping at once reads S1E3–E5, one title reads 1 title, and Watchlist sorts A–Z like the libraries.
- On a phone, **Fix match** fits the screen: a long file path no longer pushes it, and its Search and Choose one buttons, past the right edge.
- On a phone, Settings › Backup & restore fits the screen: the backups folder's box gets narrower instead of pushing the page sideways.
- On a phone, the music bar keeps its **Stop and close** button, so music, a podcast or an audiobook can be stopped and the bar put away, as on the iPhone.
- Discover on a server without Seerr says what it needs, with **Set up Seerr** for the main profile, instead of a search that always finds nothing. Your library's genres stay, under their own heading.
- Home's featured slide for a title with no backdrop no longer shows a broken-image mark.
- An old link to a removed film, person, playlist or collection now says it isn't in your library any more, with a **Home** button, instead of "404 Not Found"; the player says the same and offers only **Go back**.
- On a phone, Settings › Libraries › Library health shows each title and its reason in full, with the buttons on a line under them.
- A home-videos folder's page speaks of folders and videos rather than seasons and episodes (**Mark folder as watched**), and a folder with just one inside shows no tab for it.
- A long title on Home's featured slide takes a smaller size and at most three lines, so the rows below stay in sight.
- On a phone, Watchlist's sort box lines up with the chips beside it, the two rows of chips sit closer, and a ready title's bookmark sits on its poster's corner.
- On a phone, Settings › Connections, Security and Remote access lay every row out the same way: icon and name on one line, the buttons on a line under them.
- On a tablet, the music bar gives the track's title and artist more room, instead of cutting them after a few letters.
- On a tablet held upright, the player's time and the stream's note at the top each stay on one line.
- An episode's **⋯** now offers **Go to show**, as in the apps, so it's no longer a menu of just **Delete…**.
- Settings no longer offers **Lock settings** before an admin PIN has been chosen to lock them with.
- On a phone, the keyboard's focus ring shows whole around a page in Settings' row of pages.
- Live TV's title is the same size as every other page's, with the same room under it.

### Playback

- Episodes and films with HE-AAC sound now play over AirPlay. Before, the TV could sit on a black screen with a still spinner, often when moving on to the next episode, while the iPhone looked as if it was playing. And if anything stops a title playing while the iPhone is locked, its lock screen now says *Couldn’t play this* instead of looking as if it’s still playing.
- Converting a 4K HDR film for a screen that can't show HDR is several times lighter on the server's processor: the picture is shrunk before its colours are converted, not after.
- The limit on videos converted at once now counts only streams whose picture is converted: films played as they are and music no longer fill it, so nobody is told Flexarr is busy while the server is barely working.
- With Intel Quick Sync, a converted picture is now shrunk on the graphics chip rather than the processor, so a low-power Intel NAS can convert 4K to 1080p.
- With VA-API, HDR films converted for an SDR screen are mapped from their full 10-bit picture, which stops the conversion failing over to the much slower processor.
- A 4K HDR film with burned-in subtitles is shrunk before its colours are converted, like one without, so it's several times lighter on the processor.
- Looking at a title's page gets its stream ready more gently: at low priority with only the opening made, and not at all on a server converting in software while someone is watching a converted stream.
- MP4 and MOV films that can be played as they are now are from their very first play, instead of being converted the first time while Flexarr reads the whole file; and a film watched now and then isn't read end to end again every few months.
- When the disk holding Flexarr's cache is nearly full, streams nobody is watching give up their space first, and a new stream says the disk is nearly full instead of every stream failing once it fills.
- Starting a film with subtitles off no longer reads the whole file in the background for its subtitles, and scrubbing previews and keyframe scans take turns reading files, so a big film on a network drive streams more smoothly on its first play.
- Finding intros and credits for a new episode now listens to that episode only, rather than the whole season again.
- A podcast episode heard to the end, or an episode left with **Play now** on Next Episode, now stays played: the player's closing report no longer marks it unplayed again and leaves it in Continue at the very end.
- On iPhone, iPad and Apple TV, moving on to the next episode on a slow connection no longer leaves the last one unwatched.
- Scrubbing past the credits and back no longer counts a play or tells Trakt it was watched: landing there counts once the player is still there at its next report.
- Opening an episode you've already watched for a few seconds no longer drops its show from Continue Watching, and **Mark season as watched** leaves the next season's first episode up next.
- Linking two copies of a title (4K and 1080p) keeps one you're part way through in Continue Watching, at your place, instead of marking it watched.
- With a hardware encoder, preparing a download keeps going while someone watches a converted stream, as long as the server has a conversion to spare, instead of starting again from nothing each time.
- On Linux (Docker, a NAS), hardware acceleration left on Auto now finds a working NVIDIA, VA-API or Quick Sync encoder by itself when the server starts. Converting in software, a picture is made no larger than 1080p, and fewer conversions run at once on a machine with few cores unless you set the limit yourself.
- Away from home, **Automatic** quality now converts a film or episode that would keep buffering on a connection that swings: the apps judge the connection by a typical reading rather than its best moments, and the server allows for the file's busiest stretches, not just its average.

### Live TV

- Live TV logins stay inside Flexarr: a channel whose address holds the login (every Dispatcharr channel does) is now fetched by Flexarr itself and handed to its video converter on this computer only, so the password no longer shows in the list of running programs. Channels play, reconnect and record as before.
- A channel's rewind window no longer fills the server's disk: each channel keeps at most 8 GB (about four hours of HD), so a 4K channel can be rewound less far, and when the disk is nearly full the oldest part of the window goes first.

### Server

- Home opens faster while someone else in the household is watching: their progress no longer makes every other profile's Home be worked out again.
- Home and Coming soon no longer stall while Sonarr or Radarr is asleep or slow: the last answer is shown while a fresh one is fetched, and one that's down is asked again less and less often in the background.
- Home's **Latest unwatched shows** row and its featured titles are worked out much faster in a big TV library, without checking every episode against what you've watched.
- Search answers faster as you type in a library with many cast and crew: people are matched by name in memory, and only the best few have their titles counted.
- In a big library, Collections, a music library's Genres and a long playlist open faster, a new episode arriving no longer makes the server go over the whole library, and scans and forced refreshes use far less memory.
- An older version of Flexarr now refuses to start on a database a newer version has upgraded, saying so in its log, rather than starting and failing later. Start the newer version again or restore its pre-upgrade backup.

### Libraries

- Scanning new films and episodes reads each video file once rather than twice, so big imports finish sooner.
- Deleting a film, show or episode through Radarr or Sonarr first checks that their record is really that title, so a record that has come to point at another one (after Radarr's database was rebuilt, say) can no longer take that title's files with it.
- Deleting an artist through Lidarr is refused when their folder there also holds music filed under another artist, which Lidarr would delete too.
- Deleting a file that holds two episodes stops Sonarr wanting both, so the second isn't downloaded again.
- Taking back a show request with two Sonarrs stops the right seasons in each.
- Changing a library's folders no longer throws away what was in them. A folder swapped for one holding the same files keeps every title as it was, with its plays, playlists, progress, bookmarks and hand edits; titles in a folder taken out are hidden for a day before they go, so putting it back in time brings them back.
- Removing a library keeps its films' and shows' watch history for a while, so adding its folders again brings it back.
- Renaming an artist's or album's folder keeps its tracks' plays and places in playlists, whichever folder is scanned first.
- A film or show that comes back under a new folder keeps its Fix match, edited details and chosen poster along with its watch history, and one matched by hand is found again by its folder's name.
- While a library folder is held because most of it seemed to vanish, a scan of one title in it (after a download) no longer hides that title, and scanning one folder no longer touches another whose name differs only in capital letters.
- A music folder holding tracks from several albums, such as a Singles folder, now shows each album on its own, instead of filing every track under the first one's album and artist.
- Episodes numbered 1000 or more (S01E1071) and shows whose seasons are years (S2024E05, Season 2024) are now added to the library as the right episode, and "Show S01E05 24 Hours" is no longer read as episodes 5 to 24.
- A show matched by hand to a TVmaze result with no TVDB id keeps that match once a Sonarr is added.
- A new episode that arrives before its description or picture now gets them within an hour of Sonarr having them, instead of staying blank for up to a week.

### Music, audiobooks and podcasts

- On iPhone, iPad, Apple TV and Mac, a track, book or episode that can't start now says why, instead of the spinner stopping with nothing playing.
- In the web player, a book left playing or paused for days carries on when you press Play, rather than stopping on the second time its playback has to be started again.

## 0.66.0 · 13 November 2026

### Apple TV

- On a film or show from Discover, moving up from **If you like this** goes back to **Request** again, rather than leaving you stuck in the row.

### Downloads

- **Download show** now says roughly how much space it needs, and warns when that's more than the phone has free. A download that runs out of space says **Not enough space** rather than just stopping.
- On Android, downloading a whole show runs three episodes at a time, with the rest shown as **Queued**, instead of one notification per episode.
- The server now takes turns between people when preparing downloads, so one person's whole show no longer holds up everyone else's film. Watching something that doesn't need converting no longer restarts a download being prepared, and one that's nearly done finishes first.
- With 4K and 1080p copies linked, a downloaded show is listed once, and an episode already coming through the other copy isn't downloaded again.
- On iPhone, switching profile part-way through **Download show** no longer downloads the rest into the new profile; removing a show from Downloads stops its download; a show with one failed episode still shows its progress and **Stop**; and **Download Season** sits on its own line under the season pills.
- Prepared download files the server no longer needs are now cleaned up.
- **Download show** and **Download season** stop after a few episodes in a row can't reach the server, and say so, instead of trying for hours.
- On Android, opening a show page no longer pops up "Couldn't download this" on its own, and removing a downloaded show is quicker.
- On iPhone, Downloads › Shows scrolls more smoothly with many episodes.

### Web

- When the server doesn't answer, pages and dialogs say so in your language rather than showing "Failed to fetch", and an action that fails now says why instead of doing nothing.
- Search says when the server didn't answer, with **Try again**, rather than "Nothing in your library matches".
- Settings › Overview no longer says nobody's watching right above something that's getting ready to play.
- The player's controls fit a phone: speed, quality, sleep timer, picture in picture and AirPlay sit together under ⋯.
- **Skip intro** no longer takes over the space bar, and keyboard focus lands where it should after choosing a version, closing the phone menu or removing from the queue. Clearing the queue can be undone.
- On phones, the film and show page's buttons sit on one row with labels under the icons, and the library tabs show when there are more to scroll to.
- The PIN pad has a visible **Back**, notices stay longer and can be closed, sign-in errors are read out by screen readers, and removing a profile or disconnecting asks in Flexarr's own dialog.
- ⋯ › Version says which version is chosen, and **Watched** keeps its name when pressed.
- The TV guide moves forward with the time and redraws less.
- When one title fails to play its original picture, only that title falls back for a week, rather than the browser turning it off for good.
- The stream badge in the player now shows in your language.

### Libraries

- Deleting one of two linked copies always goes through the app that holds it, and is refused rather than guessed when that can't be told.
- Daily shows named by date in one library and by episode number in the other now link.
- Cast photos from TVmaze that sometimes came up blank now load.
- Scans of a few new episodes, and deletes, no longer recheck every title in the library, and an unreadable album cover is retried once a day rather than on every scan.

### Apple apps

- A failed version choice shows its own message rather than appearing in the subtitles banner, and VoiceOver says which choice is selected.
- Live TV and the guide stop checking for updates while they're off screen.

### Privacy and security

- On iPhone, a download only resumes against your home server's address once that server has confirmed it's yours.
- Family guests' iPhone and Apple TV apps now lock their private connection to the app itself, as Android already does.
- The Mac app's Reset admin PIN link can't be reused.

## 0.65.0 · 11 November 2026

### Trakt

- Settings › Trakt now says Flexarr uses Trakt but isn't endorsed or certified by it, and flexarr.io/privacy explains what Flexarr keeps when you connect Trakt and how Disconnect removes it.

### Playback

- On Android TV, holding left, right, fast-forward or rewind while the controls are hidden now moves through the film with the picture shown above the timeline, faster the longer you hold; OK goes there. A single press still jumps.
- On Android and Android TV, Dolby Digital and Dolby Digital Plus sound is now decoded on the device whenever **Lossless surround** is off or dialogue boost, night mode or a speaker setting is on, so those settings work for Dolby sound too, rather than it going to your receiver untouched.
- On Android, pressing Home while a film or channel is still opening no longer leaves it playing in the background.
- On Android, playback that's still buffering 20 seconds after a jump now opens the stream again from that point, rather than waiting until the connection times out.
- On Android phones, the status bar no longer comes back during playback after picture in picture, the channel list or another app, and the move into picture in picture grows from the picture itself, without the controls.
- On Android, the **Ends** time for audiobooks and podcasts is shown in the app's language.
- Siri can now skip forward or back by 15 or 30 seconds, a minute, 90 seconds or 2 minutes: "Skip forward 30 seconds in Flexarr".

### Downloads

- On iPhone, a download paused when Wi‑Fi dropped now carries on over mobile data once **Wi‑Fi only** is off, rather than waiting for Wi‑Fi.
- On iPhone, iPad, Android and the Mac, a show's page now has **Download show**, which downloads every episode, a **Download Season 2** link at the end of the season pills, and a download button on each episode. Pressing either again stops or removes those downloads.
- Downloads now lists each show once with how many episodes are here; open it to see them by season.
- On iPad and the Mac, a film's or show's buttons all stay beside Play rather than some moving to ⋯.

## 0.64.0 · 9 November 2026

### Versions

- A film or show you have in two libraries, a 4K one and a 1080p one say, is now one title: listed once, with one page and one place to carry on from, whichever you open. A show's page brings its seasons and episodes together.
- Play now picks the best version your device can play without converting, so a phone gets the 1080p copy rather than a converted 4K one.
- **Version** in a film's or episode's **⋯** menu lets you choose one, and your profile remembers it on every device. **Automatic** goes back to the best pick.
- **Delete** on a title you have in more than one library now deletes every copy, and the dialog names each library first. A copy in a library hidden from your profile takes the admin PIN.
- **Library health** counts only files that are truly alike as spare copies. Different versions get their own list, showing the space they take.

### Profiles

- Age limits now use the US's names on a server set to the US: **G**, **PG**, **PG-13**, **TV-14** and **R**. Everywhere else they stay **U**, **PG**, **12**, **15** and **18**.
- **Country** is now its own setting in **Settings › Overview**, moved from Podcasts, and the setup guide asks for it. It sets the names of age limits, whose ratings titles show first (now including titles from Discover), podcast charts, and the Audible store unless you've chosen one.
- A film looked up on TMDB now counts towards age limits by the strictest of your country's, the UK's and the US's ratings, whichever it shows, so moving between the UK and the US can't let more through. Some films may go over a profile's limit when their details next refresh; **Allow for kids** on a film's page lets one through.
- On the web, **Country** reads **Automatic** with the country it found, fits on a phone, says when it’s saved, and tells you if a save failed after you’d moved on.

### Live TV

- **Refresh guide** is now on the Live TV page on the web, iPhone, iPad, Mac, Apple TV, Android and Android TV, for the main profile.
- The main profile can see how many channels have no listings, and the [guide](https://flexarr.io/guide/live-tv#channels-with-no-listings) explains how to fix them.
- While a channel has nothing listed, Flexarr checks for a fuller guide sooner than the usual six hours: after one hour at first, then less often while the guide stays the same.
- You can add an optional Dispatcharr admin API key in **Settings › Connections**, so that Refresh has Dispatcharr download its guides first. Your guide sources are contacted at most once every 15 minutes.
- While **Refresh guide** runs on the web, it says **Refreshing…**. A slow refresh is a quiet note, and the guide updates when it ends, even if you left the page or the server stopped answering for a while.
- If you leave Live TV during a refresh on iPhone, iPad, Apple TV, Android or Android TV, the result is waiting when you come back within two minutes. A red refresh error goes once the problem has.
- If you refresh again within 15 minutes, Live TV says its sources weren’t asked again, so an old failure doesn’t look like a new one.
- A Dispatcharr admin key that’s refused is turned down when you save it, and **Test** only says a key was accepted if it tried that key. A saved key isn’t sent to a changed address.
- The usual Live TV connection errors now appear in your language.
- **On now** on the web keeps its channels when a load fails, and offers **Try again**.
- When the guide can’t load, on the web, iPhone, iPad, Android, or Android TV and over the picture on Apple TV, it says so and offers **Try again** instead of spinning.
- On Apple TV, the guide over the picture opens on the channel you’re watching, even with nothing listed for it right now.
- On Apple TV, the Live TV sidebar scrolls when there are many groups, and channels with no listings can be reached in the guide and played from there.
- On the web, iPhone, iPad, Apple TV, Android and Android TV, Live TV goes back to its usual view if the group you chose disappears.

### Music

- On iPhone and iPad, pulling down to refresh a music library no longer leaves only **Your artists**: the hero and the other rows stay.
- **New albums** now shows the albums that reached your library most recently, even when their files carry old dates, so a download no longer goes missing from the row. Its See all page and the Music page's hero follow the same order.
- **Discover › Music** has a new row, **Albums you might like**: the best-known album by each of the artists like the ones you play.
- **Top albums** now shows the albums behind the tracks people are playing most, so it's far more familiar and has fewer obscure picks.
- An album you request by an artist new to Lidarr now stays on Lidarr's wanted list, so it keeps being looked for if the first search finds nothing. Albums already stuck this way are put back on the list and searched for.
- An album you request is now searched for within about five minutes. Before, some waited for Lidarr's daily refresh, up to a day.
- A requested album that downloads but can't be imported now says **Couldn't import** instead of waiting forever. If the download was missing tracks, Flexarr rejects it and looks for another copy, up to three times.
- A **Couldn’t import** album someone asked for has **Try again** on the web, and a **Why?** link to the [guide](https://flexarr.io/guide/requests#couldn-t-import). It keeps a complete copy for you to import by hand, says when an album isn’t stuck or was only just tried, and counts towards the daily limit.
- A cover that won’t load in **Requested** shows the album’s title.
- A request shows **Downloading** when a new copy is on its way, even if an earlier copy couldn’t import, and a stalled download says **Downloading** and how far it got rather than **Importing**. This goes for films and shows too.

### iPhone, iPad and Apple TV

- Pictures already on screen, such as Continue watching's, no longer turn into blank placeholders after a while.
- **Request album** and **Follow** change to **Requested** and **Following** the moment you press them, and so does taking them back. If it doesn't go through, the button changes back and says why.
- On Apple TV, a music request that fails tells you, even if you’ve left the page.

### Libraries

- New files show up within a minute of being copied in, whoever put them there. Your server watches your library folders and scans just the title that changed, once it has finished copying. A cover or `.nfo` file you replace shows up too. To turn it off, use **Notice new files straight away** in **Settings › Libraries**.
- Watched folders are read through in full once a week instead of every 12 hours, and after a restart, so your drives are woken less. Network shares keep the 12-hour scan, because they often don't report files added from other computers. A folder that can't be watched says why in **Settings › Libraries**.
- The **Fine for kids** switches on **Settings › Libraries** now line up, and a folder that can’t be watched links to how to fix it.
- Music libraries without Lidarr no longer run black-and-white covers through FFmpeg again at every scan, or have apps download them again.
- A scan interrupted by a share or drive that stops answering is tried again, never removes titles, and doesn’t hold up other folders.
- New home videos in a library’s main folder no longer create a duplicate season.

### Home Assistant

- The events stream sends **added** for each film, episode, album or book new to your library, with its details, so an automation can announce a new episode as it arrives. A big import (more than 25 at once) sends none.

### Android

- **Request album** and **Follow** change the moment you press them, and change back if it doesn’t go through. A second press does nothing while the first is being sent.
- A slow Live TV guide refresh now says how it ended.
- Phones limited to 1440p now play 1440p files without converting them.

### Android TV

- What you're part way through, your shows' next episodes and albums you've played lately show in **Continue watching** on the Google TV and Android TV home screen. Choose a movie or episode to carry on playing, or an album to open its page; remove it there and it leaves Flexarr's Continue Watching too. It stays empty while a profile with a PIN is watching.
- Movies ask the TV for their own frame rate, so 24-frame movies play without judder when the TV's **Match content frame rate** setting allows.
- **Lossless surround** in **Settings › Playback** sends Dolby Digital, Dolby Atmos, DTS, DTS-HD and TrueHD to your receiver or soundbar as they are. Movies with DTS or TrueHD sound now play without the server converting them. While Dialogue boost, Night mode or Speakers is on, the sound is decoded first so they apply: Dolby on the TV, DTS and TrueHD by the server.
- The TV tells your server what it really shows (HDR10, HLG or Dolby Vision, and whether it plays 4K), and **Settings › Diagnostics** lists it, with the TV's refresh rates and the surround formats your equipment takes.
- The Continue watching row empties when the profile watching is given a PIN.
- Pausing while the TV changes frame rate stays paused.
- Live TV opens on the category it’s showing rather than an empty Favourites, and its rows stay put after a refresh.
- **Settings › Diagnostics** has its own row for 4K, and TalkBack reads each row in full. **Lossless surround** says when your equipment takes none of them.


## 0.63.0 · 8 November 2026

### Shows

- **Not in your library** on a show's page is one row of seasons: a season you have none of, and a season you have part of, saying how many episodes it's missing. Each has **Request** under it, or **Requested** once it's on its way, including when Sonarr is already looking for the missing episodes. It no longer lists every missing episode or offers a separate **Search**. On every app and the web.
- Missing seasons without their own poster show the show's poster instead of a blank tile.
- On iPhone and iPad, **Requested** under a missing season stays on one line.

### iPhone, iPad and Apple TV

- **Next Episode** starts the next one sooner: the app no longer waits for your server to end the old episode before asking for the new one. On shuffle, the next episode is also got ready half a minute into each one, not only once the credits start.
- While an episode plays, the lock screen and Control Center show the show's poster instead of the episode's still.

### CarPlay

- Lists appear as soon as your server answers, with covers filling in as they arrive, instead of staying on "Nothing here yet." until every cover had loaded one by one. The four tabs load together.

### iPhone, iPad, Apple TV and Mac

- Tapping a title or **Play** straight after a fast scroll no longer waits behind the posters still loading: the app's requests to your server have connections of their own.
- After you watch or mark something, only the library grid on screen fetches its titles again. Grids left open behind other pages or tabs used to do so every time, and now catch up once, when you go back to them.
- In a long library, watching or marking something fetches again only the titles around where you are in the grid, rather than every title you've scrolled past.
- Flexarr opens a little sooner on a slow connection: it asks your server for its languages once rather than twice before the first screen, asks for podcasts, Live TV and the watchlist alongside your libraries rather than one after another, and reuses the server's version it already knows.
- Scrubbing through a film or episode no longer fills the app's memory with preview sheets and pushes out the posters, which used to load again after the film. Only the few sheets around where you're scrubbing are kept.
- A book's page no longer redraws all of itself twice a second while that book plays: only Resume, the time left and the chapters follow the clock, so it does less while it's open.

### iPhone, iPad and Mac

- Away from home, Flexarr opens a couple of seconds sooner: it starts with your server's away-from-home address when that's the one that answered last time, instead of waiting on the home address first.
- Scrolling no longer stutters while a big album or playlist downloads: the list of downloads is saved in the background, every couple of seconds at most, instead of in full at every step of every track.
- Signing out sends only what the profile signing out watched from downloads and hadn't sent yet. Another profile's unsent viewing no longer turns up in that profile's history and Continue watching.
- Now Playing no longer redraws its whole sheet (cover, queue and notes) as the clock moves: only the scrubber, the times, the chapter and the lyrics follow it, so it does less while it's open.
- While something downloads, posters and album covers on screen no longer redraw at every step of its progress: progress shows a few times a second at most, and a title's downloaded mark changes only when it arrives or goes.
- Posters and covers you've already seen at home aren't downloaded again over mobile data when you leave, and pictures on screen no longer blank and reload as the app moves between your server's home and away-from-home addresses. Each picture is kept once, whichever address it came from.
- Siri is taught the names of about 150 titles rather than up to 600: the podcasts you follow, what you're part way through, then the newest films and shows. Teaching it hundreds every day was heavy on the phone's memory. **Play something in Flexarr** still finds any other title.

### Mac

- **Reset Admin PIN** in the Flexarr Server menu no longer sends the server's API key. The new PIN goes sealed so only the app's own server can read it, so no other program on the Mac can pick up the key or the PIN.
- Clicking back into Flexarr's window no longer sends your server four or five requests every time: what it brings up to date (Up Next, downloads, the server's status) is checked once a minute at most.

### Live TV

- On iPhone, iPad and Mac, the guide opens and scrolls smoothly with hundreds of channels: it lays out only the channels near the screen, and tapping a channel's logo no longer redraws the whole grid.
- The apps on iPhone, iPad, Mac and Apple TV download the guide again every half hour instead of every two to five minutes, which saves data away from home. Setting or cancelling a recording still updates it at once, and a recording starting or finishing still shows within a few minutes.
- On iPhone, iPad, Mac and Apple TV, the guide downloads without each programme's description, so it's much smaller; the description is fetched when you open a programme. With a server before this release, the guide comes as before.
- On Apple TV, the guide downloads the next few hours rather than the whole day, and more as you page on through it; on iPhone, iPad, Mac and Apple TV, Favourites downloads only your favourite channels' guide, and a guide that hasn't changed isn't downloaded again.
- While you watch a channel on iPhone, iPad, Mac or Apple TV, the title over the picture no longer downloads the whole channel list every minute: it moves on to the next programme by itself, and asks your server only when it doesn't know what comes next.
- When the guide your Live TV source sends hasn't changed since the last refresh, your server no longer rewrites it all, so saving watch progress and library scans no longer wait behind the refresh on a big line-up.
- When the Live TV source stops sending the guide part-way (its machine sleeps, or the network drops), the refresh gives up after two minutes and says so in Settings, instead of waiting until the server is restarted with no more guide or channel updates.
- On the web, the guide opens sooner on Favourites: it downloads only your favourite channels while that's what's shown, leaves out programme descriptions until you open one, and an unchanged guide isn't downloaded again.

### Music

- A long playlist's page no longer stutters as it plays or downloads, on iPhone, iPad, Mac and Apple TV, and on iPhone, iPad and Mac it opens without building every row first.
- On Apple TV, the visualiser's light comes to rest a few seconds after you pause, and moves again when the music does. Paused music left on Now Playing no longer keeps the Apple TV drawing 30 times a second.
- Music, podcasts and books use a little less battery while they play on iPhone, iPad, Mac and Apple TV: the app no longer hands the lock screen its playing time every second, only when it has changed from what the lock screen counts by itself.
- **Play** and **Shuffle** on an artist or an album start sooner on a big library, most of all on a slower server: gathering the tracks no longer reads through every title you have.
- A song's volume levelling (ReplayGain) is read when the library scans the file, not the first time the song is played, so a song's first play starts a touch sooner, most of all from a drive that was asleep. Music already in your library has it read a few songs at a time in the background, while nothing is playing.
- Home, a music library's Browse and the playlists page open sooner when you have long playlists: a playlist's track count, length and covers are worked out by the server's database instead of reading every song in every playlist each time.
- Moving or removing a song in a long playlist is quicker: only the songs between its old place and its new one are renumbered, instead of every song in the playlist.

### Home

- Opening Home again within a minute is near-instant on every app and the web: your server keeps each profile's Home for up to a minute instead of working it all out afresh each time. Anything that changes it (watching, marking something watched, a new title, a change to your layout or watchlist) shows straight away.

### Libraries

- Restarting the server no longer reads through every library again when it already did in the last 12 hours: each library is still looked through every 12 hours, counted from when it last was, so the drives your media is on are woken less after a restart or an update.
- New episodes, films and albums no longer wait behind a whole library's weekly refresh of details. Titles that are out of date are refreshed in the background, 25 at a time every ten minutes, the longest due first; a scan only fetches details for new titles and for the folder it was told about.
- A library scan holds much less in the server's memory: of the files it already knows, it keeps only the ones that changed, not every file of the library, and it no longer keeps every season and episode of a TV library either, which matters on a NAS or a small Docker host.
- The Apple TV's Top Shelf cards for titles whose artwork is kept beside the media no longer wake a sleeping drive once the server has made them, as covers already didn't, and a cover the server already has a copy of is served without looking at the drive again when the title is looked up afresh.
- Posters and other artwork are no longer downloaded again by every app and browser after each weekly look-up of your library: a picture keeps its address until it actually changes (a new poster, a cover you replaced), so screens of posters come from the device's own cache, which matters most away from home. Each picture is fetched once more after this update.
- Rows and grids of titles load much faster on a server with audiobooks. Once a library held a few thousand books in series, every list (films, shows and episodes too, and each row of Home) took several times longer than it needed to.
- **Fix match** answers sooner as you change what you're searching for: with a few thousand films or shows in Radarr or Sonarr, every search after the first no longer waits several seconds for their whole list again.
- Covers kept beside your media (a cover.jpg, the artwork inside an album's or a book's files) no longer wake a sleeping drive each time a page shows them: once the server has a copy, it serves it without looking at the original. A cover you replace is picked up at the next library scan.
- On the web, jumping to a letter in a big library is quick: it loads just the titles from that letter on, instead of every title before it, which could hold the page up for seconds. **Show earlier** above them brings in the ones before, a page at a time.
- On the web, Settings opens sooner on a big library: its overview, and Settings › Libraries, ask the server for library health's score alone instead of building the whole report each time.

### Playback

- In the web player, styled subtitles for a file with many attached fonts (as anime releases often have) appear sooner: the server reads all of its fonts out in one go instead of one at a time, and the browser keeps them for the rest of the film or episode.
- Reading the closed captions out of a recording no longer competes with the stream you've just started: it runs in the background and gives way to playback.
- Subtitles inside a very large file (a 60 GB film on a network share, say) are given up to an hour to be read instead of ten minutes, so they arrive rather than never turning up.
- When a file's subtitles or captions can't be read, the server remembers it instead of reading the whole file again at every play; choosing the track tries it again. One bad subtitle track no longer stops a file's other tracks from working.
- In the web player, a film or episode in a file your browser can't open as it is (an MKV, say) keeps its own H.264 picture instead of having it converted, so it looks as sharp as the original and the server does far less work. The sound is as before, and HEVC pictures are still converted. If your browser can't play such a stream, the player switches to a converted one from where it got to, and uses converted streams from then on.
- Watching a show at 1.5× or 2× no longer freezes every few seconds when the server is converting it: the stream is made as fast as you're watching. For films this works on iPhone, iPad, Apple TV and the web.
- Finding intros and credits gives way to people watching: it pauses before each episode while anything is playing, and holds off while the server is converting a stream for someone (the season you've just started is still done first). It used to work through a whole season at a time whatever else was going on.
- Finding intros and credits no longer goes through a season again when its episodes were just done (after you change the audio track or quality, or start it on a second screen), and an episode that makes it hang no longer has the same season tried over and over: it moves on to the rest of the library and comes back to that season a day later.
- On Android phones and Android TV, a film the server is converting no longer freezes every few seconds at 1.5× or 2× either: the app tells the server the speed you chose.
- Styled subtitles (the signs and songs of anime, say) appear sooner in the web player for a file with many fonts attached: the server lists a file's fonts once instead of once for every font the player asks for.
- In the web player, styled subtitles only download the fonts their own lines use, not every font attached to the file, so they show sooner and get less in the way of the picture away from home.
- In the web player, styled subtitles start showing as soon as their lines are here, in a plainer face, and each line takes on its own font when that font arrives, instead of showing nothing until every font had downloaded.
- On iPhone, iPad and Apple TV, the first play of a film or episode after the server restarts starts a moment sooner when its stream is sent as it is: when its sound begins is remembered with the rest of what the server knows about the file, instead of being read from the file again.
- Pressing Play on an episode gets its answer from the server a little sooner: the show, the season and the episodes either side are looked up together instead of one after another, and on iPhone, iPad and Apple TV the two quick checks of a file sent as it is run side by side.
- On iPhone, iPad and Apple TV, just opening the page of a film or episode whose picture is sent as it is no longer copies minutes of it (gigabytes for a 4K film) into the server's cache: it gets the first half-minute ready, and the rest once you press Play.

### Backups

- On the web, downloading a backup with a passphrase goes straight to your downloads as it's protected, as one without a passphrase already did, instead of the whole file being held in the page first, which could fail on a phone or with a big library.
- Backups no longer carry the Live TV guide, which a big channel list makes most of the database: they're smaller and quicker to make. A server restored from one fetches its guide again as it starts. Channels, favourites and recordings are kept as before.

### Security

- On iPhone, iPad, Apple TV and Mac, away from home, your sign-in goes to your server's home address only after it has shown it's your server, so another network using the same address never receives it and can't sign the app out.
- The code an Apple TV or iPhone shows to join someone's Flexarr is now made from that device's own key, so the invite it brings can only be opened by the device showing it, whatever happens at Flexarr's relay on the way.
- On iPhone, iPad and Mac, a film, episode, song, podcast episode or book downloaded before a parent blocked it, lowered the profile's age limit or hid its library is taken off the device the next time the app reaches your server, as is one the server no longer has. A title whose drive is just offline stays.
- On iPhone, iPad, Apple TV and Mac, what your server tells the app (profiles, Home's rows, what each profile is part way through) is no longer kept in the app's picture cache on disk, where it could outlast a change of profile. Updating empties that cache once, to clear what earlier versions kept there, and so does signing out.
- On iPhone, iPad, Apple TV and Mac, a language downloaded from a server is only kept when it's the language the app asked for, under that language's own name, so a server you've joined as a guest can't use it to damage the app's other saved files.
- On iPhone, iPad, Apple TV and Mac, when your server's away-from-home address changes, the app only takes the new one once the server there shows it's the server this device signed in to. Before, something on your home network that altered one answer could point the app at a Tailscale address of its own.
- On a locked iPhone or iPad, **Play on Apple TV** and **Download** on a Flexarr notification, and asking Siri to add a title to your watchlist, now ask for Face ID or your passcode first.
- On iPhone, iPad and Mac, **Copy code and open Trakt** only opens a web page. Whatever else a server's answer gives there, such as another app's link or a phone number, is no longer opened.
- On iPhone, iPad, Apple TV and Mac, signing in to a different server empties the app's own log and the warnings still waiting to be sent, so what you played on one server never goes to the next one's log or its **Send diagnostics**.
- Downloading a subtitle you picked from **Search for subtitles…** only sends Bazarr a result it found itself. With Bazarr 1.5.6 or older, a made-up result could have run code on the machine Bazarr runs on; Bazarr 1.6.0 and newer wasn't affected.
- Telling a device to play something as another profile no longer tells you how far that profile is into it, or which episode they're up to. The device still plays their next episode, and you're told all of it when the profile is your own.
- Getting downloads ready for phones can no longer fill the server's disk. A converted copy isn't made, and a podcast episode isn't fetched, unless the drive would still have room to spare; the download says the server is short of space instead, and can be tried again later.
- With kids profiles in the house, a browser that comes in over Tailscale on your own account without being signed in starts on a kids profile, and choosing the main profile there takes the admin PIN, as it already did at home. Before, any device logged in to your Tailscale account was the main profile straight away.
- Wrong guesses at the admin PIN can no longer lock you out of it for the rest of the day. The day's limit on wrong guesses now only holds off callers with no sign-in; your signed-in devices, and a browser that has given the right PIN before, still get in. Each of them keeps its own lockout after a few wrong PINs.
- A podcast episode a phone downloads is only converted when it really is a sound file (MP3, M4A, Ogg, Opus, FLAC, WAV and the like). A feed could have dressed something else up as an episode to have the server hand back sound from a library the profile can't see.
- A podcast feed written to be slow to read can no longer keep the server busy for hours, stop it, or hold up podcast updates. Show notes are read in time that keeps step with their length, only their first 200,000 characters count, and a feed's newest 20,000 episodes are kept.
- One request can no longer fill the server's memory or disk by adding the same artist to a playlist thousands of times. A playlist holds up to 10,000 tracks, a book keeps up to 1,000 bookmarks for each profile, and a collection's description and rules have a length.
- Other accounts on the server's machine can no longer read Flexarr's database, logs or cache. The server keeps them to its own account from the next start, as it already did its settings file, and a Mac install's `~/.flexarr` folder is closed to everyone else whole. The data folder itself (Docker's `/config` too) is now closed the same way, and so are log and cache folders the server makes elsewhere; one you pointed it at that was already there is left as it is.
- With a PIN on the main profile, a browser at home or on your Tailscale account that isn't signed in now asks who's watching, and being the main profile there takes its PIN. Before, it was the main profile straight away, with its watch history and where you'd got to. The apps will ask the same of a newly connected TV or phone once they're updated.
- With a PIN on the main profile, a newly connected Apple TV, iPhone, iPad or Mac asks who's watching, and being the main profile there takes its PIN, even when the main profile is the only one. So does one that had never chosen, when the main profile is given a PIN.
- With a PIN on the main profile, removing another profile signs out the TVs, phones and browsers that were on it. They used to carry on as the main profile, without being asked for its PIN; connect them again to choose who's watching. Without a PIN on the main profile, nothing changes.
- Behind an HTTPS reverse proxy that isn't listed in `trustedProxies`, a browser's sign-in is now only ever sent over HTTPS, and the browser is told to keep to HTTPS. Before, it could cross your network unencrypted the first time that browser asked for the `http://` address.
- Backups can no longer be kept in the folder the web app is served from, where one could have been fetched without signing in or giving the admin PIN. Settings refuses that folder, and no backup is made there.
- A kids profile can no longer control the household's other screens or follow what they're playing. It's shown no other devices, and can't pause, stop or start anything on them. A parent can still play something on a child's device.
- Only the main profile is told where things are on the server. Other profiles, guests and kids included, no longer receive the folder and file paths of titles, libraries and recordings, the address of Sonarr or Radarr with **Coming soon** and **Downloads**, or Bazarr's own words when a subtitle search fails (those go to the log). On the web they see the same pages without those lines.
- Film and show requests have a daily limit, as music's already had: a profile can ask for up to 50 a day, counting titles its watchlist requests for it, so one profile or a guest's device can't have Radarr and Sonarr fill the disk. The main profile isn't limited.
- A profile can no longer cancel a film or show request that's headed for a library hidden from it. Its **Requested** list already left those out; now undoing one does nothing, as music's undo already did.
- When someone listens to an audiobook in a library hidden from another profile, that profile is no longer told the name of the chapter being heard. It already saw only "Something private" in place of the title.
- Family guests no longer see the household's Live TV recordings, and can't schedule, stop or delete them. A profile the Recordings library is hidden from no longer sees the list of what's recorded.
- A Live TV source can no longer redirect a channel logo to somewhere else, such as a device on your home network, and have the server hand back what it found there. Logos only follow redirects that stay on the source.
- Asking for a language the server hasn't downloaded yet no longer starts a new download every time while flexarr.io can't be reached. A pack downloads once at a time, and one that failed waits an hour before it's tried again.
- One app or browser can no longer push the server's own record of what happened out of its log by reporting long messages over and over. Each device's reports may add up to 1 MB to the log an hour.
- On a server without an admin PIN yet, only a browser you signed in with the API key can choose the first one. A paired TV or tablet could choose the main profile without a PIN and set one itself, locking you out of the settings.
- A device asking to connect over and over keeps the code it's showing, and your phones are told about it once rather than every time it asks. Phones hear about at most 20 devices asking to connect in an hour; any more still wait to be allowed in Flexarr itself.
- One device can now hold at most two of the ten places for devices waiting to connect, and your phones hear about a new one from it at most once a minute, so a few devices can't fill every place or keep prompting you.
- An audiobook whose title or grouping tag is absurdly long can no longer hold up library scans for hours. Titles that long are kept as they are, without looking for a series number in them.
- A broken language pack can no longer stop the server when it's downloaded. Messages nested too deeply are left out, and the English is shown for them.
- Artwork of more than 40 million pixels (a podcast cover made enormous, say) is left out instead of being drawn, so a feed of them can no longer use up the server's memory. Real covers and posters are far smaller.
- Downloads for phones, and subtitles burned into a stream, read a subtitle file beside a film strictly as a subtitle, as streaming already did. One that's really something else is no longer opened as what it is.
- The log and the diagnostics bundle no longer keep the key of a private podcast feed, or a password written into an address (`https://user:password@host`). A podcast that can't be refreshed is logged by its title and host.
- Family guests can no longer move a title's sound earlier or later. Audio sync is kept on the file for the whole household, so only the household's own profiles change it.
- On a home network with IPv6, a podcast feed or its artwork can no longer point the server at the router, a NAS or the server itself by their IPv6 addresses. Anything on the networks the server is connected to counts as home, not the internet.
- A device that guesses at a profile's PIN slowly, waiting out each lockout, now gets 20 wrong guesses at that profile a day, then can't try it again until the day is out. A right PIN clears the count, and other devices aren't held up.
- Devices that aren't signed in and come from the same IPv6 network now share one count of wrong PINs, so a device can no longer earn fresh guesses by switching to a new IPv6 address.
- On the web, a link someone sends you can no longer make your browser change anything on your server just by being opened. A link to a channel, title or playlist only ever asks for that one thing.
- The page a device's QR code opens before you've signed in shows a device code and nothing else: a link can no longer put words of its sender's choosing there.
- On the web, switching profile in a browser forgets the audiobook places and the music or podcast queue the last profile left there, so the next profile (a child, say) can't find which books and tracks they were. Each profile's places are still on the server.
- **Sign out of this browser** also forgets what was played in it: each audiobook's place and the play queue. A browser keeps a book's place for a month after it was last played there rather than for good; after that the book starts from the place your server has.
- Switching straight to another profile while something plays no longer leaves the queue in the other profile's player, or your place in an audiobook for that profile to start from.
- The Tailscale connection built into the apps for family invites takes in a fix for a fault that could crash an app while it's connected that way.

### Apple TV

- On an Apple TV set to **Ask who's watching**, the Home screen's Top Shelf no longer shows a profile's titles when that profile asks for a PIN, and Play on the Top Shelf waits for **Who's watching?** rather than starting as whoever watched last.
- A show's page opens with **Play** in focus, not **Shuffle**. Play is there from the start and fills in the episode once it's known.
- Pressing down from a row of buttons onto **Play** (on Browse, say) lands on Play wherever you were along the row, rather than skipping to the row of titles below. Up from far along a row comes back to a page's buttons the same way.
- Moving around a big library's grid feels less sticky after jumping to a late letter: the A to Z rail is no longer worked out again from every loaded title at each press of the remote.

### Downloads

- Downloading an album or a playlist no longer leaves it at **Getting ready** for three seconds a song (a minute for 20 songs, a quarter of an hour for 300). Files that are sent as they are, which is most music and any film your phone already plays, are all ready within a few seconds, even while a film is being converted for download or someone is watching.

### Discover

- Discover opens sooner: Seerr's four lists are asked for together instead of one after another, and coming back to Discover within a few minutes (from a title's page, say) doesn't ask for them again. What's in your library, on your watchlist or just requested is still marked afresh every time. A list Seerr is slow to answer is left out rather than failing the page.
- Discover, searching everything and the page of a title you don't have are a little quicker on a big library, most of all while you type a search: marking what you already have looks up just the titles on screen instead of every film and show.

### Requests

- A library's **Requested** view opens sooner when many titles are waiting: Radarr and Sonarr are asked about four at a time instead of one after another, and only the requested titles are looked up in your library rather than every film and show.
- Opening a library's **Requested** view again is quicker while titles wait: what Radarr and Sonarr say about each title is kept for ten minutes instead of half a minute (download progress still updates as before), and is asked again as soon as Radarr or Sonarr tells Flexarr something has arrived.
- When Seerr's machine is off or asleep, the pages that offer requests (libraries, search, Discover on the apps) no longer wait fifteen seconds for it and then get an error. Seerr gets five seconds to answer, counts as away if it doesn't, and is asked again half a minute later.

### Watchlist

- Your watchlist opens straight away however many titles on it aren't in your library yet. It shows what Flexarr already knows about each one and asks Seerr about the rest in the background, so where a title has got to (or where it streams) can take until the next time you open the list to show. What Seerr says is kept for a few hours, and asking for a title through Flexarr shows straight away.

### Search

- Search answers sooner when what you've typed is part of someone's name ("tom", "ann"): finding the people in titles you can see took most of a second on a large library at every letter, and is now several times quicker.
- Search finds episodes, albums, songs and audiobooks by reading just their names instead of going through your whole library four times, so results keep up with your typing on a big library or a slow server, from the first letter and with very common words too. The same search always lists them in the same order.

### Notifications

- **Your request is ready** is sent for films and shows asked for within the last year. One asked for longer ago that finally arrives is announced like any other new title, so requests that never come in no longer add to your server's work every minute.
- A server nobody is using no longer writes to its database three times a minute to note that there was nothing to tell phones about, so the drive it's on (a NAS's, say) can sleep. It notes it every quarter of an hour instead, and straight away whenever something is sent.

### Web

- Closing the tab or window while a film or episode plays ends its stream straight away, rather than leaving your server converting it for nobody for another two minutes.
- The label at the top of the player says **Original H.264, repackaged** on its own for a film whose picture is copied as it is, rather than calling it **Converting**.
- In a library's grid after jumping to a letter, **Show earlier** moves keyboard focus to the first of the titles it brings, so Tab carries on among them, instead of dropping focus back to the top of the page. The page stays where it was, with the new titles under the button.
- Dragging a track into a new place in a long playlist or the queue keeps up with the pointer: each step redraws only the rows it passes over, and the playlist no longer redraws every row as the music moves on or pauses.
- Music, podcasts and books paused or stopped in a browser tab let go of the computer's sound after a few seconds, so a tab that played something hours ago no longer costs battery or keeps a laptop from sleeping. Signing out or switching profile lets it go at once.
- Now Playing's light costs your computer much less: the browser no longer blurs the whole window at every frame, and a few seconds after you pause, the light comes to rest and stops being drawn until the music plays again.
- The first page has less style to download too: the player's, Settings' and Live TV's styles come with them the first time you open one.
- In an audiobook library of more than a few hundred books, jumping to a letter no longer leaves books out of the grid.
- On a podcast's page, **Show more episodes** carries on past 200 episodes, and each press loads just the next ones rather than the whole list again.
- The Live TV guide opens and responds to a click more quickly when it has hundreds of channels.
- Flexarr opens a little sooner in a browser: it asks the server for everything the first screen needs at once, and a server that's slow to say which languages it has no longer holds the screen at **Connecting…**.
- The first page has less to download: Now Playing, playlists, audiobook pages and the main profile's editors are fetched the first time you open them.
- With music, a podcast or a book playing, a long grid of posters no longer redraws every card each time the track changes or pauses.
- Search asks your server once you pause typing rather than at nearly every letter, and no longer says nothing matches before it has looked.
- Reloading the page with a long music queue brings the queue back at once, rather than asking your server for every album in it ahead of the page itself.
- A film or episode whose styled subtitles come with dozens of fonts no longer fetches them all at once, so the picture isn't kept waiting behind them.
- For the main profile, going back to Home from a title shows it at once, as it does for everyone else, rather than after one more answer from your server.
- On a phone or a small window, the page of a film, show, episode or collection (in your library or in Discover) downloads its backdrop at a size that fits the screen, as Home already did, rather than always the largest.

### Android

- On Android TV, pressing up from the top of the sidebar now reaches who's watching, instead of closing the sidebar.
- With a PIN on the main profile, a newly connected Android phone or TV starts on **Who’s watching?**, even with only one profile, and being the main profile there takes its PIN. Before, it was the main profile straight away, with its watch history and where you’d got to.
- Away from home, the Android app checks that it's your server answering at its home address before it listens for commands from other devices or carries on a download there, as it already did for everything else. Until then it uses the server's remote address, or waits.
- A paused film, episode or Live TV channel no longer keeps the screen on for ever: the phone's screen times out as usual, and an Android TV's screensaver starts. The screen still stays on while something plays or loads.
- On Android TV sticks and phones that give an app little memory, the player holds less of a high-bitrate film or Live TV channel in memory at once, so it's less likely to stutter or close the app. Other devices buffer as before.
- Opening a title or pressing **Play** no longer waits behind posters that are still loading, which showed after scrolling a long grid on a slow connection.
- Downloading a long playlist no longer makes its page and the Downloads tab stutter while the tracks come in.
- Live TV's guide on the phone uses less data: it's fetched again every five minutes rather than every two, and the channel list behind it as often. The line for now still moves each minute. An Android TV no longer holds the whole guide in memory after you've left Live TV.
- With an up-to-date server, Live TV's guide on the phone and on Android TV asks only for the channels on screen (just your favourites, say) and the hours it shows, and isn't sent again when nothing in it has changed. On the phone and Android TV the guide comes without each programme's description, which arrives when you open the programme, so a big channel line-up is a fraction of the download.
- While downloads wait for the server to convert them (a season at 720p can take hours), the phone asks after each one far less often than every three seconds, which is easier on the battery and on mobile data. A download still starts within half a minute of being ready.
- A download still waiting its turn on the server after a minute no longer keeps the phone awake: the phone lets it be and looks again every few minutes, so it starts within about five minutes of being ready. This is for the episodes the phone fetches by itself, and for every download on Android 11 and older; one you start yourself on Android 12 and later is followed as before.
- The Android app takes about 18 MB less space on each phone and TV.
- After you watch something, a long library grid on the phone or Android TV fetches again only the titles near the screen and the one you played, instead of every title it had loaded. Coming back to a grid on Android TV from a title shows it straight away rather than loading it all again; the rest catches up when you next open the library.
- Opening the Android app, or coming back to it, asks the server the same small questions once rather than several times, so Home has less to wait behind on mobile data.
- A phone or tablet left on **Who’s watching?** no longer opens the last profile’s downloads when it goes offline, if that profile has a PIN. A child’s profile takes over if there is one; otherwise **Who’s watching?** stays until the server can be reached again.
- While the app is on **Who’s watching?**, the Continue Watching, Continue listening and Up Next widgets ask you to open Flexarr and choose, rather than go on showing the last profile’s titles. The Watchlist widget already did.
- While the app is on **Who’s watching?**, Android Auto, “Hey Google, play … on Flexarr”, the headset’s play button and requests to play from other devices no longer act as the profile used last: there’s nothing to browse or resume until someone is chosen, and a title sent from another device plays once they are. Going back to **Who’s watching?** also stops what that profile was casting.
- When a phone its server signed out connects to a different server, the audiobooks downloaded from the old one are deleted with the other downloads, instead of staying on the phone and showing up in Downloads.
- Connecting with an API key to an address on the internet typed without `http://` or `https://` only ever uses https. The Android app used to fall back to plain http when https didn’t answer, which sent the key unencrypted; now it says so, and you can type `http://` yourself if your server really has no https. Home, `.local` and Tailscale addresses connect as before.
- On phones with Android 11 or older, a notification about a device asking to connect no longer has an **Allow** button, which worked without unlocking the phone. Tap the notification to allow it in the app; **Don’t allow** is still there.
- On Android 12 and later, **Download** on a new-episode notification asks for the phone to be unlocked first, as **Allow** on a device asking to connect already did.
- When the Android app signs in to a different server, the log it keeps on the phone, and the warnings waiting to be sent, are cleared first, so the new server never gets the old one’s titles or address, by itself or in **Send diagnostics**.
- The first title you look at or play after opening the Android app no longer pauses the screen while the app works out which formats the device can play: it finds out as the app opens, in the background.
- Watching a Live TV channel uses less data: the player fetches what’s on when the programme on screen ends (and every ten minutes in case the guide changes), rather than the whole channel list every minute.
- An audiobook with hundreds of chapters no longer makes its chapter list stutter while it plays, and the list opens straight away.
- **Copy code and open Trakt** only ever opens a page on trakt.tv. If the server names anywhere else, the Android app opens trakt.tv/activate instead.
- On Android TV, a kids profile no longer has **Settings** in the sidebar (so no **Sign out** either), as on the phone. A kids profile that's the only one on the server keeps it.
- An Android TV or phone with child lock on no longer signs out, online or offline: it says child lock must be turned off first. It used to forget its sign-in anyway, leaving the TV disconnected until a parent connected it again, and without child lock.
- When a parent blocks a title, lowers a profile's age limit or hides a library, the Android app takes the downloads that profile may no longer watch or hear (books too) off the phone the next time it reaches your server, and so it does for titles deleted from the server. A title whose drive is only unplugged for now stays.
- The Android app checks each language pack a server sends before keeping it, and forgets the packs it kept when it signs out, so another server's words don't follow it to the next one.
- On phones and tablets without Google's apps, another app can no longer pass itself off as Android Auto or the Assistant to browse your podcasts, music and audiobooks or start something playing: the Android app checks that it's the real one, built into the device or signed by Google, not just its name.
- On an Android phone or TV, a family guest's connection to their host's server takes only the Flexarr app's own requests: other apps on the same device can no longer reach the server through it.
- The code an Android TV or phone shows for a family invite is now made from its own key, so your server can tell the invite is sealed for the device showing the code and no one else, even if Flexarr's relay were tampered with.

## 0.62.1 · 5 November 2026

### Apple TV
- Back leaves the player again with the controls showing. In 0.62.0 it only brought the controls back, so the only way out was the Home button.

## 0.62.0 · 5 November 2026

### Player
- With **Skip intros** or **Skip recaps** on, the player no longer jumps without warning. A **Skip intro in 3** button (**Skip recap in 5** for a recap) counts down just before, and the skip lands as the intro begins. Press it to skip now, or press **✕** to watch the intro this time. On every app and the web.
- The **Next episode** countdown fills its button as it counts, and so does the skip countdown.
- On Apple TV and Android TV, press Up during either countdown to stop it and keep the button to press, or Back to put it away.

### Apple TV
- The Apple TV no longer wakes to a black screen that won't respond. Flexarr was teaching the Apple TV's Siri every title in your library, which used up so much of its memory that the whole box stalled until tvOS freed some. The TV app no longer does this, so "Play … in Flexarr" is for Siri on your iPhone, iPad or Mac.

### iPhone and iPad
- Siri relearns your library's titles once a day, or when you switch server or profile, rather than each time Flexarr opens.

### Website
- flexarr.io/apps is split into **Flexarr Server**, what you run at home, and **Flexarr Player**, the apps you watch on, with Home Assistant under **Works with**. Each card links to its guide, and the server and players say they're free.

## 0.61.0 · 4 November 2026

### Server name
- Your server has a name. It starts as the computer's name (just "Flexarr" in Docker), and you can change it in **Settings › Overview** on the web, or on the first card of the setup guide.
- Phones and TVs list the server by its name under **Servers on your network**, and their **Settings › Server** shows it, even while the server can't be reached. The Mac app's menu shows it too.
- Once you've named it, family guests see the server's name rather than "Dan's Flexarr", and so does the invite page at flexarr.io/join.
- The browser tab says the name ("Smith House – Flexarr"), and so do Siri, AI assistants connected to Flexarr, and the connection the setup guide adds to Sonarr, Radarr and Lidarr.

### Every app and the web
- Words read the same on every screen and app: "Add to favourites", "Go to podcast", "Remove download", "Now playing" on the TV, "TV shows" and "Home videos", and curly apostrophes throughout, where some said "Add to Favourites" or "Couldn't". The live player says "Live" on every app.

### Android
- Counts read properly for one of something: "1 track", "1 season" and "1 episode" where some said "1 tracks" or "1 songs".
- Dates, times, numbers and file sizes follow your phone's or TV's own way of writing them everywhere.

### iPhone and Apple TV
- Counts read properly for one of something: "1 track", "1 season" and "1 episode" where some said "1 tracks".
- Dates, times, numbers and file sizes follow your device's own way of writing them everywhere, including the live TV guide and recordings.
- On the Apple TV, skipping through AV1 films and episodes brings the picture back in well under a second, and Skip Intro still lands exactly at the intro's end.
- A film that switches the TV's frame rate no longer flashes coloured noise before it starts.
- Picture subtitles no longer go missing after skipping forward and then back.
- On the iPhone, Settings shows Devices waiting to connect only while a device is waiting.
- On the iPhone and iPad, Who's watching? says under each kids profile to hold it for child lock.
- On iPad, a title's buttons sit beside Play, episodes are wide rows with their overview beside the picture, Coming soon shows each day as cards, and downloads have bigger artwork.

### iPhone and Android
- **Mark as unplayed** on a podcast episode you'd started now starts it again from the beginning, and its ring empties, even when it's still in the player. **Mark as played** takes it out of the player. Audiobooks do the same with **Mark as unread** and **Mark as finished**.
- A download follows what you mark: marked played or finished anywhere, its downloaded copy is too, and marked unplayed or unread, the copy starts from the beginning.

### Web
- Counts read properly for one of something: "1 track", "1 season" and "1 channel" where some said "1 tracks".
- Dates and numbers follow your browser's own way of writing them everywhere, including the live TV guide and recordings.
- Going from page to page in the newest Chrome no longer shows "Something went wrong".
- Settings › Security lists a Mac running the coming Flexarr app for Mac as a Mac, with a computer beside it, as do family invites and devices asking to connect.

### Website
- flexarr.io/apps and the guide introduce the Flexarr app for Mac, in development: your libraries in a Mac window, a full-screen player, and downloads, on the same App Store page as the iPhone and Apple TV app.
- The Flexarr app for Mac will come as a download from flexarr.io as well as from the App Store. The downloaded copy says when a newer version is out, with a button to get it.
- flexarr.io/why is now linked from every page: how Flexarr compares with Plex, Jellyfin and Emby and with the Infuse, Plezy, Swiftfin and Rivulet apps, brought up to 0.60.0 with music requests, scores, fixing matches, what a show is missing and audiobooks.

## 0.60.0 · 3 November 2026

### Playback
- The picture no longer pauses when **Next Episode** counts down. The episode keeps playing under a 10-second countdown, on every app and the web. With **Skip credits** on, the countdown starts just before the credits, so the next episode begins as they do. With it off, the credits play in full and the next episode follows straight on.
- For shows with no credits found, **Next Episode** appears a minute before the end.
- Pausing holds the countdown. The **✕** beside **Next Episode** lets the episode play to the end, then the player closes. On a TV, Back does the same.
- The countdown keeps still as it counts, rather than changing width with each number.
- Skipping ahead into the credits plays them on, rather than jumping to the next episode.

### iPhone and Android
- A film's or show's page fits its buttons on one row, like an episode's: Trailer and Watchlist before you start, Start over and Watched once you have, with the rest in More. Watched keeps its name and fills its tick, like Download.

### Android
- The More button now shows the same three dots in a row everywhere (Podcasts, Downloads, Recordings and music downloads), and Download shows the same circled arrow as the rest of the app.
- Connecting a game controller or keyboard while something plays no longer restarts the film or channel.
- Google Play's update prompt no longer comes back after you turn the phone or change the font size or dark mode.
- Notifications with artwork always show, even when the picture is slow to arrive.
- A TV left on the connect screen stops asking to connect while Flexarr is in the background.
- Download notifications open Downloads when tapped, have a Stop download button, and your first download asks to show them, so you can see progress.
- Albums play without a gap between tracks: the next track is got ready a few seconds before the current one ends, so music also no longer stalls between tracks with the screen off.
- After Flexarr has been closed, your headset's play button and Android's recent media controls pick up your last audiobook or podcast episode where you left off.
- If your Flexarr server is older than 0.50.0, the phone and TV apps now say "Update your Flexarr server" when you try to connect, and show the same message after you sign in.

### Apple TV
- Resting or rolling your thumb on the remote's clickpad no longer moves your place in a film: the timeline only moves once you clearly swipe. Clicking to play from pause just plays, slow swipes move a few seconds at a time and fast ones cover the whole film, and clicking after a swipe jumps there and plays.

### iPhone and Apple TV
- Long-press menus on posters use the same icons as a title's page, and Mark as watched and Mark as unwatched no longer look the same.
- Downloads no longer freeze at a percentage after the app is swiped away mid-download: they carry on from where they got to.
- Your place in music, podcasts and audiobooks is saved even when you pause from the lock screen or take your AirPods out.
- Changing subtitle size or position while watching no longer turns back autoplay or skip settings you changed on another device.
- The podcast and audiobook widget clears when you sign out or switch profiles, so it no longer shows the last person's episode.
- If your Flexarr server is older than 0.50.0, the app now says "Update your Flexarr server" when you try to connect, and shows the same message after you sign in.

### Mac app
- The Live TV recordings folder, the backups folder and the server side of a path mapping are now chosen in macOS's folder window, so they're folders the Mac app can actually use.
- A library folder on a USB drive or NAS that wasn't mounted when the app started is no longer forgotten: it opens as soon as the drive mounts.
- The Mac app announces the server on your network itself, so the Flexarr apps can find it.
- Bringing Plex profile pictures over now says it can't be done in the Mac app, instead of saying Plex isn't signed in.

### Live TV
- Settings now refuses a recordings folder Flexarr can't write to and says why, instead of saving it and letting every recording fail later. Its folder can also be picked by browsing.
- Leaving a channel while it's still starting now lets the provider's stream go, so the next channel isn't refused. The channel list loads logos as you scroll and shows the channel's initials when a logo fails.
- Stopping a recording just after the server restarts now stops it and saves what was recorded.
- Live TV and films starting at the same moment can no longer go over the server's limit on playback at once.

### Web
- Settings › Backups lets you browse for the backups folder as well as typing it.
- If Update now or Delete backup fails, the dialog now says why, instead of just re-enabling its buttons.
- The search palette and Now Playing keep keyboard focus inside them. In the search palette, Enter on a Play or Remove button does what the button says, and the highlighted result scrolls into view as you arrow through it.
- Film and show titles and summaries are easier to read over bright backdrops.
- On a phone, a library's views (like All movies) stay on one line, genres scroll in a single row so the posters come sooner, and switches in Settings stay at the end of their row.
- A browser that's been signed out while open (the API key changed, or Sign out every other browser was used) now goes back to the sign-in form instead of showing "API key required" on every page.
- An audiobook's place saved in the browser, and the music queue, now belong to the profile that made them, so another profile on the same computer no longer starts at someone else's place or finds their queue after Switch profile.
- Closing the tab partway through a podcast episode now saves where you got to.
- When the browser can't play a file directly after all and Flexarr converts it instead, the audio track and subtitles you chose stay selected.
- On touch screens, the seek bar no longer gets stuck mid-drag when the drag turns into a scroll.
- The web app opens faster: pages people visit less often (Podcasts, Discover, Collections, playlists and others) load when they're opened, and going Back while something plays no longer reloads everything.

### Security
- The setup guide hides Radarr, Sonarr and Lidarr API keys as you type them, like Settings › Connections does, and a kids profile no longer briefly opens adult-only pages before going Home.
- On Android, away from home, your sign-in goes to your server's home address only after it has shown it's your server, so another network using the same address never receives it.
- On Android, a server found on your network is reached only at its home-network address, never at an address somewhere else that it advertises.
- Downloading a backup or exporting settings now asks for the admin PIN, as showing the API key does: both files hold every key.
- Switching "Ask for the API key" to "Only away from home" now asks for the admin PIN.
- Playback events for Home Assistant no longer include anything that could be used to open someone else's stream.
- A phone on a profile with an age limit no longer sees the title or artwork of a film past that limit playing on another screen.
- The assistant's "what's playing" tool tells family guests nothing about the household's screens.
- Podcast artwork can no longer make the server fetch from your home network.
- Guessing the admin PIN from many addresses now runs out of tries for the day; signed-in admins still get in.
- In Docker, Settings warns that "Only away from home" can let visitors from the internet in.

### Playback
- A title got ready ahead of Play now builds its full run-ahead once you press Play, so skipping an intro or jumping ahead soon after starting no longer stalls while the server catches up.
- Looking at a title page no longer keeps the server converting that title for minutes, so browsing doesn't fill the server's playback slots.
- The first moments of an Apple TV stream no longer sometimes fail with "The segment couldn't be converted".
- When the hardware encoder fails after a jump in a film, Apple players now restart the stream cleanly instead of playing a picture that doesn't match.

### Downloads
- A download the hardware encoder can't convert is now converted again in software, instead of failing with "Converting this file didn't work."
- A download whose conversion hits an unexpected error now says it failed, instead of staying at "Preparing 0%" until the server restarts.

### Home
- The big slides at the top of Home show a different set of films and shows each day, drawn from your whole library instead of the same few every time.
- Films you've watched and shows you've finished stay off those slides while there's something you haven't seen, and the genre rows change daily too.

### Library
- The server's cache no longer grows without limit: it now tidies away old scrubbing previews, subtitles and channel logos, and anything left by a crash.
- If Sonarr or Radarr is down or restarting during a metadata refresh, films and shows stay linked to it. They no longer come unlinked for a week, which had let deleting them bypass Sonarr or Radarr.
- Removing a folder from a library now removes everything that came from it, artists and videos straight in the folder included, so adding that folder to another library scans cleanly.
- A folder the scan can't read for a moment (a permissions glitch, a share having trouble) no longer counts as deleted, so its titles and their playlist entries aren't removed a day later.
- If one of several Radarrs can't be reached, franchise collections still sync from the others.

### Music
- When Lidarr upgrades a track (say MP3 to FLAC) or renames it, the track keeps its place in playlists and its play history.

### Podcasts
- One podcast feed that keeps failing no longer stops the others from refreshing.

### Trakt
- A Trakt history import and the regular Trakt sync no longer run at the same time for a profile, so imported plays aren't delayed and the import no longer fails when they overlap.

## 0.59.0 · 3 November 2026

### Playback
- Movies, episodes and audiobooks start sooner, especially away from home: a title gets ready while its page is open (on the Apple TV and Android TV, while **Play** or a **Continue watching** card is selected).
- Away from home, a movie, show or album too big for your connection is converted to fit, so it plays instead of buffering. **Settings › Streaming › Away from home** set to **Original quality** turns this off; at home nothing changes.
- An audiobook in a format some devices can't play is converted before you press **Play**, so it starts without a wait.
- **Settings › Overview** shows what's being got ready ahead of **Play** as well as what's playing.
- After you finish an episode, the page you played it from moves on, in every app: a show's Play offers the next episode, and an episode's page shows the next one.
- On the web, closing the player goes back to the page you pressed Play on, as in the apps.
- On the web with **Skip credits** on, moving on to the next episode no longer marks it watched and jumps straight past it to the one after, and nothing plays while the next-episode countdown runs.

### Libraries
- Every library's genres open the same way, in every app: a page of that genre's titles under its name, with the way back to **Genres** (on the web, **‹ Genres** above the name). A genre's page doesn't offer other genres to filter by.
- On the web, when a library's titles can't load, it says what went wrong, with **Try again**. An empty **Genres** reads the same in every library.
- On the web, artists are round in your library too, as they are in Discover, and **Shuffle** has its icon on albums, artists and collections.
- On iPhone and Android, the downloaded mark sits in the bottom-right corner of every card, and movies and episodes show it too (as do audiobooks on Android).
- On iPhone and Android, an audiobooks library switches between **Browse**, **All books**, **Genres**, **Series** and **Authors** the way the other libraries switch views. On Android, sorting and filtering books share one button, as for movies and shows.

### Audiobooks
- A book's page has the same buttons in the same order in every app: **Play** or **Resume**, **Start over**, **Finished**, then **Download** on the phones. On the web, **Start over** is a button of its own rather than in ⋯. Part way through, **Mark as unread** is offered when you start over (on the Apple TV too, instead of a button of its own).
- On the web, the main profile can **Fix match** a book without its PIN, as it can a movie or show. Editing a book's details or chapters still asks for it.
- An audiobooks library sorts with the same words as the others, in every app: **A–Z**, **Author**, **Series**, **Recently added**, **Year**, **Length** and **Recently listened**.
- On the web, **Play** and **Shuffle** on a collection play a book in the audio player, as its own page does, instead of opening the video player.
- On iPhone, iPad, Android phones and the Apple TV, an audiobooks library's **Genres** are tiles showing a few of each genre's covers, like the genres of movies and TV shows (and as on the web).
- On the Apple TV, an audiobooks library has **Browse**, **All books** and **Genres** at the top, as Movies and TV Shows do. **All books** sorts by title, author, recently added or last listened, and **Settings › Libraries** chooses which one it opens on.
- On iPhone, iPad, the Apple TV and Android phones, the main profile can delete a book from the **⋯** on its page, as on the web. It asks first and says how many files go.
- An audiobooks library's **Browse** opens with a picture across the top, as Movies, TV and Music do: the books you're part way through, then the newest, each cover over a soft blur of itself, with **Resume** or **Play**. On the web, iPhone, iPad, Apple TV and Android phones.
- On the web, **All books** has a search box and the A–Z rail, and Back returns to the same place in it.
- On the Apple TV, an audiobooks library also has **Series** and **Authors**. **All books** sorts all seven ways the iPhone does, filters by progress and length, and has the A–Z rail; shelves end with **See all**. A book's page lists its bookmarks and more books by the same narrator, and a series page plays its next book.
- On the Apple TV, the Top Shelf shows the books you're listening to.
- A series page lists the books of it that Audible has and you don't, under **Not in your library**, with their number in the series.

### Movies and shows
- On the web, the main profile can **Edit…** a movie's or show's details from its **⋯**: its title, how it sorts, original title, year, description, genres and studio or network. Edits are locked so refreshes keep them, and **Back to automatic** hands them back. **Fix match** to a different title replaces them, and says so first.
- A show's page lists what you don't have, under **Not in your library**, in every app: seasons you have none of, with **Request** to ask Seerr for just that season, and the episodes missing from seasons you have, which the main profile can **Search** for with Sonarr. **Coming up** lists the next episodes with the day each airs, and a season that's short says so on its tab (**8 of 10**). Kids profiles don't see it.
- On the web, movie, show, season and episode cards have a play button when you point at them, as albums and books do. A show or season plays its next episode.
- Movie and show pages show their **IMDb** and **Rotten Tomatoes** scores beside each one's logo, with the tomato for Certified Fresh, Fresh or Rotten, in every app. The Home hero and Discover's title pages show them too. Kids profiles don't see scores.
- Movies get both scores from Radarr, and their Rotten Tomatoes score from Seerr when it's connected. With Seerr, shows get their Rotten Tomatoes score too, and the tomato says when a title is Certified Fresh. A title without an IMDb score, as most shows are, keeps the score it had beside the tomato.
- To fetch the scores, the first library scan after updating refreshes every movie and show once, so it takes longer than usual on a big library, and the apps load each poster and backdrop again.
- Discover's title pages show IMDb and Rotten Tomatoes in place of the four scores they had (TMDB, IMDb, critics and audience). TMDB's score stays when there's no IMDb score.
- On Android TV, kids profiles no longer see a score on a title's page, the Home hero or an artist's page.
- Requesting a movie or show works the way requesting music does, in every app. **Requested** is a button now: press it to take the request back. It asks first, and it's for the whole household: Seerr forgets the request, Radarr or Sonarr stop looking for it and cancel its download, and one with nothing downloaded yet leaves them. Nothing on disk is deleted, and a title added straight to Radarr or Sonarr, which nobody requested, is left alone. On a show's page, a requested season can be taken back on its own. Family guests can ask for a title but not take one back.
- Request buttons are greyed while Seerr isn't answering, and a request Seerr can't take says **Can't request**, with why.
- On iPhone and Android, **Not in your library** results in Search can be unrequested from their press-and-hold menu.
- On the web, Movies and TV libraries have **Requested**: every movie or show asked for through Seerr that's on its way to that library, with **Downloading** and how far, **Importing**, **Searching** or when it's out. **Unrequest** takes one back. While something downloads, the page keeps its progress up to date.

### Search
- Search lists movies, shows, artists and albums you don't have under **Not in your library** on the web, the Apple TV and Android TV too, as on the phones. A movie or show opens its own page in every app, with **Request** and **Watchlist** (on the phones it used to open a menu).
- On iPhone, iPad, Android phones, the Apple TV and Android TV, search lists the artists and albums you have under **Artists** and **Albums**, rather than artists among the movies and shows. The Apple TV's search finds audiobooks too.
- On the web, a genre found by search opens that genre in its own library: a music genre's albums, a books genre's page, or the movies or shows of that genre. A genre in more than one library is listed once for each.

### Music
- On the web, the main profile can **Fix match…** an album or artist from its **⋯**, choosing from what Lidarr has or from Deezer (no Lidarr needed), and pick which cover to use. Nothing changes in Lidarr, and refreshes keep the choice. **Edit…** on an album changes its title, year, type and genres.
- **Library health** checks music too: albums without a cover (with **Fix match**), the same album twice, albums with a track twice, and one artist under two spellings. **Merge** makes two copies of an album, or an artist's spellings, one in Flexarr, and new tracks land in the one kept. Merging an artist's spellings also merges an album both of them had, unless both copies have the same tracks: those stay under **Duplicate albums**. No files are moved or deleted. Albums count towards the health score.
- On Android and Android TV, albums and artists in Home's rows look as they do in the music library (square covers, round artists), and pressing and holding one no longer offers *Mark as watched*.
- A music library's page now works like Movies and TV on the web, iPhone, iPad, Apple TV, Android and Android TV. A picture across the top starts with the album you played last, and **Resume** carries on from the next track. Then come artists you play, with **Play** and **Radio**, and the newest albums.
- **Artists**, **Albums** and **Genres** sit beside **Browse** at the top. Albums lists every album, sorted A to Z, by date added or by year. On the web, a genre whose artists have no artwork shows a few of its album covers. Each genre opens its albums, and **Play** or **Shuffle** plays up to 200 of its tracks.
- Browse ends with **Your artists**, and **See all** opens every artist. **See all** on **New albums** opens Albums, newest first.
- On Apple TV, **Settings › Libraries** chooses which of the four views music opens on, and the Top Shelf shows the albums you played last.
- Sorting a library reads the same in every app: **A–Z**, **Recently added**, **Year** and **Rating**.
- Find and add music you don't have, through Lidarr. **Discover** now has **Music**, with **Like artists you play**, **New from your artists**, **Top albums** and genres. Its search finds any artist or album.
- **Request album** downloads just that album. **Follow artist** downloads the artist's latest album now and each new release from then on.
- Albums and artists are matched to Lidarr by the album's barcode, so the right one downloads even when several artists share a name. When Lidarr really can't find one, the card says **Can't request** and why.
- An artist's page ends with the albums of theirs you don't have, under **Not in your library**, and **Fans also like**.
- Whoever asked for an album hears **Your request is ready** when it arrives, and followers hear when a new album turns up.
- On iPhone, iPad and Android phones, **Search** lists artists and albums you don't have under **Not in your library**. The Apple TV and Android TV have **Music** in **Discover**.
- With more than one music library, each profile's **New music goes to** chooses where its requests land. An admin can turn music requests off under Lidarr in **Settings › Connections**.
- An artist you follow joins your library's **Artists** straight away, before any of their music arrives, and fills in as albums come.
- **Following** and **Requested** are buttons now, with an icon (labelled on the web). Press one to stop following an artist (Lidarr stops looking for their new albums) or to unrequest an album (Lidarr stops wanting it and cancels its download). Each asks first, and it's for the whole household (family guests can ask for music but not take it back).
- On the web, a music library has **Requested**: every album Lidarr is waiting for with that library's artists, including new releases by artists you follow, with **Downloading** and how far, **Importing**, **Searching** or when it's out. **Unrequest** takes one back. While something downloads, the page keeps its progress up to date.
- On the web, the main profile can delete an album or an artist from its **⋯** menu. With Lidarr, Lidarr deletes the files; a deleted album stays requestable without downloading again.
- Without Lidarr, Discover › Music, Follow and Request aren't shown. With Lidarr connected but not answering, they're greyed.
- Music libraries without Lidarr get their **Genres** from the files' genre tags, as new albums are scanned.
- An artist's page from outside your library opens sooner, with the usual spinner while it loads. Artist and album pages put their buttons in the same order in every app.
- On the web, **Playlists** is one of a music library's views, beside **Genres**, with **Requested** last. With no playlists yet, **New playlist** waits in the middle of the page.
- On the web, **Add to playlist** is smaller: pick a playlist, or name a new one on a single line.
- On the web, iPhone, iPad and the Apple TV, **Fans also like** (and every artist card) says **Following** for an artist in your library that Lidarr follows, and offers **Follow** for one it doesn't.
- In the apps, press and hold an album, artist, track or playlist for **Play**, **Shuffle**, **Play next**, **Add to queue** and **Go to artist** (and **Download** on phones). Tracks in an album or playlist have the same menu, and album and artist pages have a **⋯** with **Play next** and **Add to queue**.
- On iPhone, iPad and Android phones, **Add to playlist** adds a track, album or artist to one of your playlists, or starts a new one with it.
- On the web, the player bar along the bottom only shows while something is playing.
- On the web, a music library's **Artists** and **Albums** no longer have a row of genre buttons: **Genres** does that. Library pages no longer have **Scan for changes**: it's in **Settings › Libraries**.
- In **Settings › Connections**, adding Lidarr (or Sonarr or Radarr) says whether Flexarr's webhook got added to it, so new music shows up as soon as it's imported. **Webhooks** has an **Add to** button for each connected app, to add it later or after making a new secret.

### Look and feel
- On the Apple TV, the Flexarr name at the foot of the menu shows in full beside the version, rather than cut short.

### Android
- Flexarr on **Android TV and Google TV**: the Android app now has its TV layout in every build, ready for Google Play. It's laid out like the Apple TV app: Home, your libraries, search, live TV and music, all with the remote.
- The Android app offers **Restart to update** once Google Play has downloaded a newer version, on phones and TVs.

## 0.58.0 · 2 November 2026

### Libraries
- On iPhone, iPad and Android phones, Movies, TV Shows and Home videos now open on **Browse**, as they do on the web and the TVs: a featured title at the top, then rows of just that library, such as **Continue watching**, the latest unwatched, its Top 10, the newest releases and genre rows. **All** and **Genres** are at the top, and each keeps its place when you switch back. Pull down to refresh.
- Every movie and TV library's **Browse** has a **Coming soon** row of what Sonarr or Radarr expects for that library over the next few days, in every app. Turn it off or move it in **Settings › Home & browse**.
- Replacing a `cover.jpg` or `poster.jpg` beside your files now shows the new picture in every app after the next scan, instead of the old one staying.
- Adding a library on the web has one button: open its folder in the picker and press **Add library**.
- On the web, **Settings › Libraries** says **Now scanning…** with its scan button turning while a library is scanned, from the moment it's added.

### Look and feel
- Every app now has the same buttons on a movie or show page, in the same order: Play, Start over (once you've started), Shuffle, Trailer, Watched, Watchlist, then ⋯ for the rest. On the web, Start over has moved out of the ⋯ menu.
- The same words everywhere: *Movies* rather than *Films*, *Start over* rather than *Play from the start*, and episodes written *S1E3* or *Season 1, Episode 3*. Details sit side by side without dots between them.
- On the web, a page that couldn't load now says so with a **Try again** button, and pages that are loading all show the same spinner.
- **Trailer** on iPhone, Apple TV, Android phone and Android TV. The phones play it on the page; the TVs open it in the YouTube app, so the button shows only when YouTube is installed. Kids profiles don't have it.
- **Coming soon** in every app: **See all** on the Home row opens the whole list, day by day. A title already in your library opens its page.
- **Watchlist** on Android TV: in the sidebar, on a title's page and in its press-and-hold menu.
- The iPhone, Apple TV and Android apps use Flexarr's marquee type for titles, row headings and Top 10 numbers, as the web does. On iPhone they grow and shrink with your text size.
- The Play button on a title's page and the Home hero takes the title's own colour (silver when it has none). On the TV apps it turns white when it's focused.
- Colours and corners match across the apps: the gold *In library* badge and favourite stars are now green and white, Live TV's recording mark is one red everywhere, switches that are on are green, and posters, buttons and panels have the same corners.
- On iPhone, notices such as *Subtitles saved* show as a banner that goes by itself, rather than a box to dismiss.
- On Android, the back gesture shows the screen you're going back to, and Android TV's settings use switches.
- Android TV gets **Shuffle** on shows and a ⋯ menu on a title's page, like the Apple TV.
- The same icons in every app. Download is an arrow in a circle, and a download that's finished is a green disc with an arrow everywhere, audiobooks included. Something you've watched shows a filled circle with a tick, which is also **Mark as unwatched**. Subtitles are a speech bubble, Trailer and movie libraries a strip of film, and **Go to show** has its own icon so it isn't confused with Collections. On Android, audiobook downloads show their progress as the iPhone does, and press-and-hold menus show an icon beside each choice.

### Audiobooks
- A new kind of library: **Audiobooks**. Add one in **Settings › Libraries** and point it at your books. A folder of files is one book, disc folders are parts of it, and the files play back to back as one book. Series and their numbers, authors and narrators come from the folders, the files' tags, and files beside them (`metadata.opf`, Audiobookshelf's `metadata.json`, `desc.txt`, `reader.txt`, a cover).
- Chapters come from the files, a `.cue` sheet, or one per file. Audible's replace guessed ones when they match, and the main profile can rename, move or shift a book's chapters, or start from Audible's.
- Details your files leave out come from Audible, Apple Books and Open Library, with no keys to set up. Apple Books fills in large covers and descriptions for books Audible doesn't have. **Fix match** finds the right book when the wrong one was picked, with each result's cover. On the web the main profile can also **edit a book** (its title, authors, narrators, series, genres, description and year) and lock it so rescans keep the changes. Genres that only name the format, such as *Audiobook* or *Spoken Word*, are left out.
- On the web, iPhone, iPad, Android and the Apple TV: shelves for **Continue listening**, **Next in series**, series and authors, and views of every book, genre, series and author, where each genre opens a page of its books (on the web, genres are tiles of their books' covers, like the films' and shows'); book, series and author pages; and **Continue listening**, **Next in series** and **New audiobooks** rows on Home.
- The player: speed from 0.5× to 3.5× remembered for each book, skips of your choosing, smart rewind after a pause, a sleep timer that can stop at the end of the chapter and fade out (shake your phone for more), bookmarks with notes, and **Mark finished**, **Mark as unread** and **Start over**. Your place follows you between devices, and the player offers to jump to where another device got to. At the end of a book in a series, the next one is offered.
- On iPhone, iPad and Android: download books to listen offline, with the lock screen showing the chapter, CarPlay and Android Auto, the **Continue listening** widget, and on iPhone, **Resume listening** with Siri. Choose your default speed, skips and smart rewind in **Settings › Podcasts & audiobooks** in any of the apps (in **Settings › Playback** on the Apple TV).
- Every author gets a photo and a biography, from a picture in the author's folder, Audible or Open Library, a book's page shows its authors, and author pages on the Apple TV and Android TV now show the biography too. On the web, the main profile can pick another photo, upload one or rewrite the biography.
- Kids profiles don't see audiobooks. Audible-protected `.aax` files are listed in **Library health**, as they can't be played.
- On the web, **All books** and a genre's page keep just the sort, and **Series** and **Authors** just the grid: no search box or filter menus.
- On Android, a series' Play button names the book it plays, as on the web and iPhone, rather than its number.
- **Fix match** finds more books: when a search comes back empty it tries again without a leading "A" or "The", then without the author, which may be the wrong one.
- On the web, a book's bookmarks show under the chapter they're in, each ready to jump to or remove.
- On iPhone, iPad and Android each bookmark has a × to delete it, and bookmarks are added from the player, no longer from a book's page.
- On the web, the player can bookmark a book while it's paused, and a new bookmark shows on the book's page straight away.
- On iPhone and iPad, a downloaded book's **Downloaded** tick is green, as downloads are everywhere else.

### Podcasts
- Podcast settings are now **Settings › Podcasts & audiobooks** on the web, iPhone, iPad and Android, and cover audiobooks too: one speed, skip steps and smart rewind for both (a book with its own speed keeps it).
- Podcasts now skip by your steps, on the lock screen and headphones too, and **Smart rewind** (on to start with) picks up a little earlier after a pause. Skip back is now 30 seconds, not 15: change either on that page.
- On the web, **Show in the sidebar** for podcasts is now in **Settings › Navigation**, and where book details come from (the store, and which sources) is in **Settings › Libraries**.

### Offline
- On iPhone, iPad and Android, opening the app with no connection (airplane mode, or away with the server out of reach) now takes seconds, not a minute. It opens on your downloads under an **Offline** bar, with Home, Libraries and Search pointing there, and goes back to normal by itself once the server answers. Losing the connection while you're using the app does the same, and a child's profile stays a child's.
- The Apple TV and Android TV say they can't reach the server within seconds, with **Try again** and **Sign out**, and carry on where they were once it's back.

### Discover
- Requesting a show Sonarr can't add (TheTVDB doesn't list it, as with some specials) now says so, rather than looking requested and never arriving.

### Home
- **Continue watching or listening**: books and podcast episodes you're part way through now sit in the same row as your films and shows, on the web, iPhone, iPad and Android (books only on the Apple TV). To keep them apart, turn off **Books and podcasts in Continue watching** in **Settings › Podcasts & audiobooks** (on the web it's in **Settings › Home & browse**, and on the Apple TV in **Settings › Playback**).
- **Coming soon** and **Downloads** no longer show titles from a library hidden from your profile, such as someone else's shows.
- **Coming soon** is now on Home on iPhone, iPad, Android, Android TV and the Apple TV too, where your Home & browse settings put it.

### Settings
- **Home & browse** is now each profile's own: everyone chooses which rows their Home and each library's Browse show, and every app follows. Existing profiles keep the rows they had; new ones start with a shorter Home they can add to. Kids profiles always have the standard Home and menu.
- Home & browse now covers more: **New podcasts** is a Home row you can move or switch off, and music libraries' rows and the audiobooks front page's shelves can be put in order or switched off too.
- **Settings › Sidebar** is now **Navigation**, and you can turn off what you don't use there: **Watchlist**, **Collections**, **Playlists**, **Live TV**, **Discover** and **Coming soon**. They leave the menu on the web, iPhone, iPad, Apple TV, Android and Android TV, for your profile only, and still open from Home and links.
- Where a profile's requests go (shows and films) is set in its editor in **Settings › Profiles**, and the **Requests** page is gone.
- Profiles in **Settings › Profiles** each have a card of their own.

### Playback
- With **Auto-play the next episode** off, the player now closes at the end of an episode and goes back to where you started it, rather than waiting on the **Next Episode** button. With **Skip credits** on too, it closes as the credits start. On every app and the web.

### Music
- A music library's page on iPhone, iPad, Apple TV and Android now shows the same rows as the web, in your order: **Your playlists**, **Recently played**, **Most played**, **More from artists you play** and **New albums**, then every artist. **Made for you** mixes are there and on Home too in every app, and play with one tap.

### Website
- flexarr.io catches up: Trakt, the watchlist, kids profiles, dialogue boost and night mode, the iPhone remote, the new setup guide, and a first look at audiobooks.
- The guide at flexarr.io/guide is up to date with this version, with a new **Finding things** page, fresh screenshots, and search that reads whole pages, troubleshooting questions included.

### Backups
- Restoring a backup now keeps every setting, including error reports, automatic updates and audiobook keys, and the server keeps its identity, so apps carry on without signing in again.

### Siri
- "Resume listening in Flexarr" plays whichever book or podcast episode you listened to last. It takes the place of "Play my Up Next" as a Siri phrase (Apple allows ten), which is still an action in the Shortcuts app.

## 0.57.0 · 31 October 2026

### Trakt
- Connect a profile to your **Trakt** account in **Settings › Trakt**, on the web, iPhone, iPad, Android and the Apple TV: enter the code Flexarr shows at trakt.tv/activate (or scan the QR code on a TV). Each profile connects its own account. Kids profiles don't have Trakt.
- **Bring your Trakt history across** shows what would change before anything does, then marks watched here what you've watched on Trakt, and sends Trakt what you've watched here. Titles you've watched that aren't on your server yet arrive already marked watched. Nothing is ever marked unwatched.
- From then on, what you watch shows on Trakt as you watch it, and counts there when it counts here. **Mark as watched** and downloads watched away from home go to Trakt too, and plays in other apps connected to Trakt come back within a few minutes.
- Stop part way and pick up in another app connected to Trakt, or the other way round.
- Your watchlist stays in step with Trakt's, both ways. Titles from Trakt are never requested by themselves.
- Choose Trakt lists, your own or ones you've liked, to show in **Collections**, just for you, with films you don't have yet ready to request. Choose them in any app; they show in Collections on the web.
- Discover has a new row, **For you, from Trakt**, with Trakt's picks for you (web, Apple TV and Android TV).
- Settings says plainly if Trakt has signed Flexarr out, if a free account's watchlist is full, or if changes are waiting to send. **Disconnect** makes Trakt forget Flexarr; what you've watched stays.
- The main profile can use its own Trakt app instead of Flexarr's, in **Settings › Connections › Trakt**.

### Backups
- Restoring a backup now keeps your TMDB key, and a settings file you export includes it (and your own Trakt app, if you set one up).

### Profiles
- The main profile can have a PIN of its own, apart from the admin PIN. Choosing your profile then asks for it on every device. Add, change or remove it in **Settings › Profiles**, like anyone's. The admin PIN still guards the server's settings and lets a child off a kids profile, and it opens the main profile too.
- Someone on your tailnet with their own account chooses the main profile with the admin PIN only. So does a browser at home that isn't signed in, when there are kids profiles.
- **Forgot PIN?** on a profile's PIN pad takes the PIN off with the admin PIN, on the web, iPhone, iPad, Apple TV and Android.
- PIN pads that want the admin PIN show a padlock, not the main profile's picture.
- Upgrading turns the PIN you had into the admin PIN, and nobody is signed out. Your profile keeps it as its own too only if **Ask for the PIN when someone chooses the main profile** was on (that switch is gone): change it in **Settings › Profiles** if you change the admin PIN.
- Going back to an earlier version after this one needs the backup from before the upgrade. Earlier versions don't know the admin PIN.

### Security
- A new **Settings › Security** page holds the admin PIN, the API key with **Ask for it**, and the signed-in browsers and TVs. Change the admin PIN there with the current one, or with the API key if it's forgotten. **Settings › Access** keeps watching away from home.

### Changed
- For scripts: `PUT /profiles/owner` sets the main profile's own PIN, and sending `currentPin` or `apiKey` there (the old way to change the admin PIN) is refused. Change the admin PIN with `POST /admin/pin` and `currentPin`. Saving `askPinForMainProfile` in `/settings` does nothing; reading it says whether the main profile has a PIN of its own.

### Away from home
- The apps now find a Mac app server over Tailscale away from home by themselves, as they do other servers.

### Settings
- Settings on the web has an icon beside each page.
- **Settings › Access** is now **Remote access**. Old links still work.

### Downloads
- A download on the iPhone or iPad that's cut off part way (the connection drops, the phone locks) carries on from where it got to, rather than starting again.

## 0.56.0 · 31 October 2026

### Watchlist
- Each profile now has a **Watchlist** of films and shows to watch later, whether you have them yet or not. Add titles from their pages, from posters' menus, from Discover and search (on iPhone and Android, Search now finds films and shows you don't have yet, to add or request), with Siri ("Save Severance in Flexarr" for one in your library, or "Add to my watchlist in Flexarr" and then any title), or through an assistant. It's in the web sidebar, at the top of **Libraries** on iPhone, iPad and Android, and in the Apple TV's sidebar.
- Each title says where it's got to: ready to play, on its way, out on a date, or **Request** (on Apple TV too), and which streaming services have the ones you don't. Ones you can play now come first, wait on Home under **Ready from your watchlist** and in a new **Watchlist** widget on iPhone and Android, and your phone tells you **From your watchlist** when one arrives.
- Show only one kind, only films or only shows, and sort by when you added them, when they came out (newest first), or by title, in every app.
- Titles leave by themselves once you've watched the film or started the show.
- The main profile can have a profile request what it adds to its watchlist, in **Settings › Profiles**. It's off to start with.

### Kids profiles
- Give any profile an age limit in **Settings › Profiles**: U, PG, 12, 15 or 18. Titles rated above it are hidden from that profile everywhere, on every device: Home, the libraries, search, Continue Watching, the next episode, collections, Siri and notifications. Ratings from any country count, rounded up to the next UK age, so a show rated TV-14 in the US is a 15 and one rated 16 in Germany an 18.
- Titles without a rating are hidden too, and so are music and home videos, which have none. Choose **Fine for kids** on a library in **Settings › Libraries** to let all of it through, or **Allow for kids** and **Block for kids** in a film's or show's **⋯** menu to decide for one title. Live TV shows only the channels you pick under **Channels for kids** in **Settings › Live TV**.
- Profiles with an age limit don't see Discover or Coming soon, can't make requests and can't add podcasts, since Flexarr can't tell how old a title it hasn't got is for.
- **Child lock** is what keeps a child on kids profiles. Without it, anyone can switch from any profile to any other, kids profiles included, with no PIN but a profile's own.
- Films Flexarr looks up on TMDB itself (not through Radarr) now show the age rating of your server's country, falling back to the UK's.
- Make it a **Kids profile** for a child: no Settings, no scores or score-ranked rows, no marking things watched and no trailers, with a **Watch again** row on Home for their favourites. On the web, the artwork is bigger too. A child with nothing to watch yet sees one line, not the setup screen.
- **Child lock** keeps a TV, phone or browser on kids profiles until the admin PIN turns it off: in the web's profile menu, in Settings on Apple TV, iPhone and Android, and in the profile picker, where each kids profile shows a padlock (even while a kids profile is watching): hold it on the phones, or press and hold the profile on Apple TV. **Settings › Devices** on the web marks devices with **Child lock on**, and **Turn off child lock** there turns it off from afar, which the phone notices the next time its profile picker opens. Turning it on from the main profile takes no PIN; turning it off takes the **admin PIN**, the PIN that also protects the server's settings. A phone's notifications follow it to the kids profile while child lock is on, and come back to the main profile when it's turned off.
- Kids profiles no longer have Podcasts, the Watchlist, Collections, Live TV or subtitle search, in every app. Settings › Profiles no longer shows request settings for a profile with an age limit, since it can't request.

### Getting started
- A new server now welcomes you with a short setup guide after you choose its PIN, one card at a time. It asks your name, then walks you through connecting Sonarr, Radarr and Lidarr, adding your libraries, adding everyone who watches, getting Flexarr on all your devices, and watching away from home. You can skip any step after your name, or choose **Set up later** to leave the guide.
- The guide fills in the address of any Sonarr, Radarr or Lidarr it finds running nearby, so you only paste the API key. It then offers each app's media folders as ready-made libraries (one each for films, TV shows and music), so there's no folder browsing, and warns you if you pick a whole drive. At the end it says what's still being read, and points out a library that came up empty or a folder Flexarr can't see.
- Connecting Sonarr, Radarr or Lidarr, in the guide or in **Settings › Connections**, now adds Flexarr's webhook to the app by itself, so new downloads show up straight away. If the app can't reach Flexarr, the webhook addresses are still under **Webhooks** to add by hand.
- If you leave the guide part way, Home shows **Finish setting up** with what's left. Each one opens the right page in Settings, and **Hide** puts the list away.
- An empty Home now says **Nothing to watch yet**, with **Set up Flexarr** to open the guide.

### Sound
- **Dialogue boost** makes voices easier to follow under music and effects, at Low, Medium or High. **Night mode** quietens loud scenes and lifts quiet ones, so explosions don't wake the house and whispers stay audible. Turn it on, or have it come on by itself between set times (10 pm to 7 am to start with). **Speakers** folds the sound to stereo or 5.1. Choose them in the player's audio menu or in **Settings › Playback**, on the web, iPhone, Apple TV and Android. Each device keeps its own, since it's about the room. On the web and Android they apply to live TV too. When the server converts a film for an Apple TV or iPhone, it shapes the sound itself, so they work there too.
- Say "Turn on night mode in Flexarr" to Siri on iPhone or iPad. It changes the device chosen under **Settings › Siri › Siri plays on**, or the iPhone or iPad itself. The Shortcuts app has **Night mode** and **Dialogue boost** actions for automations, and assistants connected over MCP can change a device's sound too. Another device takes the change while Flexarr is open on it, from this version of its app on.
- On the web, the player has a new **Audio** button (the waveform) for the audio track, audio sync and these sound settings, as the apps do; **CC** is now just subtitles.
- On iPhone and Apple TV they need **Play files directly**. While any of them is on, surround plays as PCM rather than passed straight to the receiver, so Atmos plays without its height channels. With AirPlay, the sound plays as it is, and the audio menu says so. Dolby soundtracks are turned down a little while any of them is on, to match how loud they are when passed through, so switching one on doesn't make everything louder.

### Search
- Search shows your recent searches before you type anything, on the web, iPhone, Apple TV and Android. It shows your last five searches (pressing Search keeps one, as does opening a result), plus the things you opened from them, so you can go back with one tap. They follow your profile across devices, so something you searched for on your phone is waiting on the TV. Remove a single search, or clear them all.
- Search forgives typos, accents and punctuation: "breking bad" finds Breaking Bad, "amelie" finds Amélie and "spiderman" finds Spider-Man. This works for titles, albums, people and genres, including titles you ask for by voice with Siri or Google Assistant.
- A genre with a slash in its name ("Action/Adventure", from a folder's own .nfo files) now opens from Discover on the web, iPhone, Apple TV and Android. Before, its page showed an error or no titles.
- On the web, the search box in the search window no longer draws its own outline into the window's edges.

### Profiles and settings
- Changing the server's settings now takes the admin PIN, even at home. Anyone can still watch as the main profile without it. Open **Settings** on the main profile, enter the PIN, and settings stay unlocked on that browser or device for 15 minutes after your last change, or until someone else is chosen there or you choose **Lock settings**.
- Setting up a new server asks for a PIN to protect its settings along with the setup code. The Mac app opens the welcome page with the code already filled in, and Docker's log gives a link that does the same, so you only choose the PIN. Without the link, the page says in one line where the code is for your kind of install, and takes the whole link pasted in as well as the code. A server set up before this asks for a PIN the first time you open Settings.
- The admin PIN can be changed but no longer removed. Forgotten it? Choose **Forgotten it?** in Settings and enter the API key with a new PIN. The Mac app has **Reset Admin PIN…** in its menu, which needs no key.
- Choosing the main profile no longer asks for its PIN on browsers and devices you signed in, unless you turn on **Ask for the PIN when someone chooses the main profile** in **Settings › Profiles**. Servers whose main profile already had a PIN keep asking, as before.
- When a device asks to connect, the main profile still hears about it while settings are locked, and **Allow** asks for the PIN first.
- Tidying the library doesn't take the PIN: on the main profile, **Delete**, **Fix match**, **Allow for kids** and **Block for kids**, analysing a title, **Scan for changes** and the household's collections work while settings are locked.
- When someone gets the admin PIN wrong too many times, Flexarr notes it in its log and tells the main profile's phones which device it was. Tapping the notification opens Settings in the app.
- After too many wrong PINs, the web's **Settings are locked** page and PIN prompt count the wait down, and **Unlock** comes back when it's over.
- The profile picture at the top of Home on iPhone and Android is bigger, so it's easier to find and tap. On iPhone it scrolls away with the page rather than staying pinned over it.
- Switching to another profile on Android stops the music or podcast that was playing, as on iPhone, and clears Up Next, so what you play next counts for the right person.
- On the web, **Test** in **Settings › Connections** shows a red cross when the test fails, as well as a green tick when it works.

### Playback
- Auto-play now moves on to the next episode even if you've left the Apple TV alone for hours. Before, it could go to sleep during the countdown and stop on the credits.
- For shows with no credits found, Next Episode now appears a little before the end (up to two minutes for an hour-long show), not just in the last 30 seconds. On iPhone and Apple TV, Skip Intro and Next Episode show by themselves, without bringing up the rest of the controls.
- The first time a film is played, it starts as quickly as any other time. Its scrubbing previews are now made a minute later, and in the background, rather than while the player waits for its first seconds.
- On Android, the player's buttons light up as you reach them with a keyboard's arrow keys or Tab, so you can see where you are.
- Films whose sound starts a little after the picture, with a silent opening, now play on Apple TV and iPhone with **Play files directly** off. Before, the player refused them straight away. Their Dolby Digital Plus is converted for these films only, so they play without Atmos.

### Film and show pages
- On the web, Play, Trailer, Watched, Watchlist and **⋯** sit on one row, rather than wrapping onto a second.
- On the web, a long description is cut to four lines, with **More** to read the rest.
- On Apple TV, a title's buttons sit on one tidy row: Play and Start over spelled out, then round buttons for Watched, Watchlist, Go to show and **⋯**, each named underneath as you move onto it. Forgetting your place in something half-watched moved into **⋯**.

### iPhone
- **Sign out**, **Delete all downloads**, removing a download and unfollowing a podcast ask in a normal dialog in the middle of the screen, rather than a bubble pointing at the wrong row.

### Connecting devices
- When a new Apple TV, iPhone or Android phone asks to connect, any iPhone or Android phone on the main profile asks "Connect Living room?", with what kind of device it is and its code. Check the code matches the one on the device's screen and tap **Allow**, with no need to go to a computer. It shows while Flexarr is open, and as a notification when it isn't, on phones with notifications turned on. The notification has **Allow** and **Don't allow** buttons of its own (the phone asks to be unlocked first); on Android they show on the lock screen too, and on iPhone press and hold the notification. The web app asks the same when it's open on the main profile, in a banner across the top of the page. While settings are locked, **Allow** asks for the admin PIN, then connects it, the same way on iPhone, Android and the web.
- Settings on the iPhone and Android apps (right on the Settings page), and **Settings › Access › Connect a device** on the web, list the devices waiting to connect, each with **Allow** and **Don't allow**.
- A device left on its connect screen keeps the same code rather than getting a new one every ten minutes, so the notification on your phone stays right. After **Don't allow**, the device's connect screen (Apple TV, iPhone and Android) says **Not allowed**, with **Try again** to ask your phones once more, with the same code, rather than quietly showing another code. Asking again never ends in "Too many devices are waiting to connect". Apps from before this version still show a new code by themselves, which isn't asked about but is listed in Settings, marked as turned away, with **Allow** in case you changed your mind.
- On iPhone, notifications come back on by themselves after the phone is signed out and connected again, once you choose who's watching; before, they could stay off until you turned them on again in Settings. Devices waiting to connect, in Settings, says when notifications are off, since without them a device only asks while Flexarr is open.
- The connect screens on Apple TV, iPhone and Android now start with approving on your phone, and still explain how to approve from a computer (**Settings › Access › Connect a device**).

### Music
- On Apple TV, the now-playing bar along the bottom goes away a few seconds after the music is paused or finishes, and comes back when you press play. Now Playing has a new **Stop** button, which ends the music and takes the bar and the Now Playing tab away until you play something else.
- On Apple TV, album, artist and playlist pages fill the screen, without the grey strip down the left.
- On the web, **Made for you** mixes are cards the size of albums again, not one blurry mix filling the width of the page.

### Podcasts
- On the iPhone and Android apps, a downloaded episode is deleted as soon as you've heard it to the end, rather than a day later, and leaves Downloads and Home's new episodes there and then, without a refresh. Downloads you made yourself go too, not only ones the app fetched by itself. With no connection, it goes once the phone is back online and has told the server.
- Marking a downloaded episode as played on the phone (or **Mark all as played** on its show) deletes the download straight away. An episode finished or marked played somewhere else, such as on the web, is deleted from the phone the next time the app catches up with the server. An episode you download again after hearing it stays until you've heard it again.
- On the iPhone and Android apps, an episode's download button shows a ring that fills as it downloads, from the moment you tap it, instead of an hourglass while the server fetches it.

### iPhone remote
- When an Apple TV in the house is playing something from Flexarr, the iPhone app shows a **Playing on TV** bar above the tabs, with play/pause. Tap it for a remote: a scrubber you can drag, back and forward 10 seconds, previous and next episode, and **Skip Intro** or **Next Episode** when the TV offers them.
- From the remote you can also change the TV's soundtrack, subtitles and speed, and its dialogue boost, night mode and speakers. Below are the season's other episodes: tap one to play it on the TV.
- **Continue on iPhone** stops the film or episode on the TV and carries on from the same moment on the phone. The TV goes back to the title's page and says **Now playing on iPhone**.
- While the remote is following a TV, the phone shows what's playing on the Lock Screen and in the Dynamic Island (with Flexarr's mark), with back 10 seconds, play/pause and forward 10. Tap it to open the remote. It keeps up while the phone is locked, as long as notifications are on for your server. The title and picture never leave your server: only play/pause and the time pass through Flexarr's notification service.
- The bar and the remote follow the TVs playing for the profile chosen on the phone: a film someone else is watching on the bedroom TV doesn't show on your phone. With more than one of yours playing, switch between them at the top of the remote. For menus and volume, use the Remote in Control Centre as before.
- **Stop** offers **Undo** for a few seconds. The **×** on the bar hides it until that TV plays a different show or film, without stopping anything.

### Siri
- New things to ask on iPhone and iPad: "Skip intro in Flexarr", "Next episode in Flexarr", "Skip back in Flexarr", "Skip forward in Flexarr", and "Flexarr, turn on subtitles" or "Flexarr, turn off subtitles" (said that way round, as Siri answers "Turn on subtitles" itself). They work on the phone or on the Apple TV that Siri plays on. Skips are 10 seconds, as on the remote, and subtitles come on in your language where there are some.

### Android
- The buttons at the bottom of the welcome pages are their proper size on Samsung phones, with a soft glow as on iPhone, rather than sitting on a large pale block.
- Connecting the phone to a server no longer gets stuck on "Too many devices are waiting to connect" when the phone sleeps or the Wi-Fi blinks while it shows its code. It keeps waiting on the same code, so approving it in the browser lets the phone straight in.
- The carousel at the top of Home no longer sometimes stops halfway between two titles when it moves on by itself.
- "Who's watching?" and the podcast sheet open at full height, so every profile shows without dragging the sheet up.
- If the profiles can't be read as the app starts (the network not up yet, say), the app asks again, rather than leaving Home without its profile button until it's restarted.

## 0.55.0 · 29 October 2026

### Music
- Play and Shuffle on an artist, album, playlist or mix go straight to Now Playing, on the web, iPhone and Apple TV. Picking a single song still leaves you on the list. On Apple TV, starting music no longer drops you back on Home, and Menu on Now Playing takes you back to where you pressed Play.
- On Apple TV, the screensaver stays off while the music visualiser is on screen and the music is playing.

### Discover
- Discover's Popular shows row is now Popular new shows: the most popular shows that started in the past year, rather than long-running ones like Grey's Anatomy and Friends.

### Android
- Podcast episodes swipe as on iPhone: swipe toward the end to mark one played (or unplayed) or play it next, and toward the start to add it to Up Next or download it. Swiping all the way across marks it played at once, and in Up Next, swiping the other way takes it off. Unfollowing a show now says its new episodes stop coming to this phone and downloaded ones stay.
- Cast to a Chromecast or Google TV: the Cast button sits beside picture in picture in the player, and in Now Playing for music and podcasts. While casting, the phone shows what's playing with play, pause, skip and a scrubber, and your place is still saved. Stop casting and it carries on on the phone from the same spot. Films and episodes the Chromecast can't play as they are get converted, which needs the server on this version too. Subtitles and Live TV aren't cast yet.
- The Android app only reaches Google's notification service once you turn notifications on, rather than each time it starts. The privacy policy now covers the Android app.
- Settings has Playback and Podcasts pages, as on iPhone: turn auto-play and skipping intros, recaps and credits on or off, set subtitle defaults, choose how far the player jumps back and forward (10, 15 or 30 seconds), and set podcast auto-download, how many episodes to keep and the speed. Settings also links to the privacy policy.
- If the server signs your phone out, its downloads stay, and anything you watched offline is sent once you connect to that server again.
- Back steps back through connecting and entering a PIN rather than closing the app. Player errors say what went wrong in plain words and offer Try again, and a failed download or Mark as watched from a long-press now says so.
- TalkBack can bring back the player's controls (which no longer hide while it's on), reads the timeline as "12:30 of 1:45:00", and announces headings, buttons and errors throughout. Small buttons are easier to tap, large text no longer cuts off the top of Home and title pages, and the Home carousel holds still while you touch it, under TalkBack, or with animations off.
- The Live TV guide opens quickly with hundreds of channels, and the app uses less battery in the background.
- Moving on to the next episode during the credits marks the last one watched, and a "play on this phone" sent for another profile plays on that profile.
- Away from home, the app only uses a secure (https or Tailscale) remote address, and an address you type for a server on the internet is tried over https first.
- When a film or episode's stream drops (the server restarts, or the Wi-Fi blinks), the player picks it up again from where it was, trying for up to 15 seconds, as on iPhone. If someone started watching on another screen and took the stream, it says so and offers Watch here instead.
- Previous episode starts the episode again if you're more than a few seconds in, and goes back through what you've watched in this sitting, shuffled episodes included.
- Live TV plays on in picture in picture when you leave the app, and has the sleep timer, with "Still watching?" before it pauses. Shake the phone to answer "Still watching?" with 15 more minutes, while watching anything. The back and forward buttons in Live TV and in picture in picture jump as far as you chose in Settings › Playback.
- Film and TV libraries have Genres at the top, as on iPhone: a tile for each genre, with a picture from one of its titles, that opens the library's titles in that genre.
- The Libraries tab follows your library order for Podcasts and Live TV too, rather than always putting them last. In Settings › Library order, drag a library by its handle to move it, and Podcasts and Live TV are in the list.
- Home has a New podcasts row after Continue watching: the newest episodes of the shows you follow, each opening its notes with Play.
- A fresh install opens on three welcome pages saying what Flexarr is, how to set up the free server and how the app finds it.
- When Android allows notifications but your phone isn't getting them from this server, Settings offers Turn on notifications.
- Settings has Rate Flexarr, which opens the app's Google Play page, and now and then, after you've watched something to the end, Google Play may ask how you're finding Flexarr.
- Download albums and playlists on Android, as on iPhone: the download button beside Play and Shuffle fetches every track, Downloads has a Music section, downloaded tracks and albums carry a green arrow, and they play from the phone with no connection. What you listen to offline counts once you're back.
- On Android 14 and later, downloads you start (including from a notification's Download button) keep going for hours with the app closed, rather than stalling when Android limits background work. They show in Android's list of running apps, where you can stop them.
- In Android Auto, say "Hey Google, play The Rest Is History on Flexarr" (or an artist, album, song or playlist) and it plays: a podcast you follow picks up at the episode to hear next, "the latest …" plays its newest, and "play my Up Next" plays Up Next. The car's search button finds your podcasts and music too.
- On the phone, the Google Assistant plays from Flexarr as Siri does on iPhone: "play Heat on Flexarr" plays the film, a show's next episode, a podcast or music, and "continue watching on Flexarr" picks up where you left off. "Search Flexarr for Fargo" opens Search with it typed in, and "open Downloads in Flexarr" goes straight there.
- Two podcast widgets for the home screen, as on iPhone: Continue listening (the episode you're on, how long is left, and a play button) and Up Next (the episodes waiting). They keep showing what they last knew when the server can't be reached.
- Teletext subtitles in recorded TV have a Teletext page choice in the subtitles menu, as on iPhone: Automatic, or page 888, 777, 150 or 801, for a recording whose subtitles aren't on the page the broadcast marks. It needs the server on this version too.
- Styled subtitles (the ASS and SSA kind, common with anime) keep their look: signs and captions sit where the file puts them, in its colours, bold and italics, while ordinary lines follow your subtitle position and size.
- Download on a film's or episode's page starts straight away at your size from Settings › Downloads, as on iPhone, rather than first asking which size. Tapping one that's here offers Remove download.
- Downloads the phone starts by itself (the next episode, new podcast episodes) aren't asked of the server until the phone is on Wi-Fi, when Settings keeps them to Wi-Fi, so the server doesn't get ready what can't come yet. They also hold off while Data Saver is on, as on iPhone in Low Data Mode.
- flexarr:// links from other apps and the browser open the Android app, as they do the iPhone app: a title's link opens its page, a Live TV channel's opens the guide, and one naming a profile opens "Who's watching?" (asking for its PIN, if it has one). A link from another app never starts anything playing by itself.
- A library's list keeps up with the server, as on iPhone: when it refreshes after you've watched something or been away a while, titles removed since disappear and new ones appear, rather than only the badges updating.

### iPhone and Apple TV
- Away from home, the apps only use a secure (https or Tailscale) remote address, and only once they've checked the same server answers there.

## 0.54.0 · 29 October 2026

### Podcasts
- Now Playing for a podcast has a fresh look on iPhone, Android and the web. The controls stay put, and a Notes button swaps the cover for the episode's chapters and notes (and, on the phones, Up Next).
- Episodes with chapters show the one playing above the scrubber, with arrows to skip to the next or back to the last. The scrubber marks where each chapter starts, and the list of chapters takes you to any of them. Chapters come from the show's chapters file or, as most shows do it, from the times listed in its notes.
- Times written in an episode's notes ("14:26") jump straight there, and web addresses in them open.
- Now Playing says when the episode will end, at the speed it's playing. Speed, the sleep timer (now a moon) and a new menu sit together in one row. The menu has Go to podcast, Mark as played and Share podcast, plus Download on the phones.
- The glow behind a podcast takes its colour from the show's artwork.
- On iPhone and Android, the scrubber is slimmer and thickens while you drag it, Play or Resume in an episode's notes opens Now Playing, and anything downloaded (episodes, music, films) shows a green download arrow rather than a tick, so a tick only means played. A played episode's tick in its notes is green.
- Home on iPhone and Android no longer says "Nothing to watch yet" above your podcasts when they're all there is.
- On the web, dragging the scrubber no longer stalls a podcast: it jumps once, where you let go.

### Settings
- Settings › Connections lists every app Flexarr works with (Sonarr, Radarr, Lidarr, Seerr, Bazarr, TMDB and Dispatcharr), so you can see at a glance what's connected. Any that isn't has a Connect button. Running a second Sonarr, Radarr or Lidarr is the + beside the one you have.
- Settings is easier to read at a glance. Connect buttons are green, like the dot beside a connected app, and switches that are on are green too. Deleting something turns red when you point at it, and the final Delete is a solid red button. Boxes you type in are darker than the panel around them and have a light border. A row's own buttons (edit, rescan, artwork, delete) stay out of sight until you point at them.
- In Settings › Connections, an app you've connected has Disconnect instead of a bin, because its row stays and you can connect it again. A second Sonarr, Radarr or Lidarr still has Remove, as its row goes.
- Settings has shorter help text throughout. In Connections, setup steps (such as making Dispatcharr's Streamer user) are under How to set it up, and Media folders' saved mappings are under Path mappings, with Edit mappings.

### Libraries
- Film and TV libraries have a Genres view: a tile for each genre, with a picture from one of its titles, that opens the library's titles in that genre. On the web it's beside Browse and All; on the Apple TV it's in the switch at the top of the library (and can be what a library opens on, in Settings › Libraries); on iPhone and iPad, choose Genres at the top of the library.

### Library order
- Put your libraries in the order you like, and every device follows it: the web's sidebar, the Apple TV's sidebar, and the Libraries tab on iPhone and Android. Each profile has its own order.
- On the web it's in Settings › Sidebar (drag a library, or use the arrows); on the Apple TV, Settings › Sidebar as before; on iPhone and Android, Settings › Library order.
- An order you'd already set on the Apple TV carries over to your profile the first time you open the app.
- On the web, Podcasts now takes its place among your libraries in that order, instead of always coming last.

### Settings
- In Settings › Libraries on the web, a library's buttons stay in one row when its folder paths are long.
- Settings › Access shows each phone, tablet and TV with its own icon, and says what it is (an iPhone, an Android TV) when you point at it, once its app is up to date.

### Playback
- A film with a chapter called "Ending" or "Credits" well before its end no longer offers Skip Credits there, or counts as watched from that point. Real end credits, even with a short scene after them, still do.
- On Apple TV and iPhone, scrubbing through a long film no longer keeps every preview picture in memory, which could make older Apple TVs close the player.
- Previous in the player works like it does for music: a few seconds into an episode it starts it again, and a second press goes to the episode before. In a film, or the first episode, it starts it again. On Apple TV, iPhone and the web, which now has a Previous button too.
- Audio sync moves the sound in 10 ms steps, so lips and voices can be lined up exactly. Hold − or + (a long press on the Apple TV remote) to move it 50 ms at a time. On the web, Apple TV, iPhone, iPad and Android.

### Home
- When a library is empty, Home says so in one short line: add files to the library folder, or connect Sonarr or Radarr.
- Latest unwatched shows puts a show up front for a new episode you haven't seen, not because Sonarr upgraded one you've already watched.

### Siri and Shortcuts
- Play a film or show, and Shuffle a show, can play as a chosen profile (the new As setting), so a "kids' bedtime episode" shortcut plays their next episode under their name, whoever used the TV last. The device switches to that profile first, and asks for its PIN if it has one. It works on this device and on another one, such as the Apple TV.
- Links can name a profile too: `flexarr://play/<id>?profile=Sam` switches to Sam, then plays. Handy for NFC tags and Home Assistant. `flexarr://play/` with a show's id plays its next episode.

### Apple TV
- The Top Shelf shows what's been added recently, below Continue Watching, so it's never blank once you've finished everything or on a new profile. It follows your profile's libraries, as Home does.

## 0.53.0 · 29 October 2026

### Music
- In the web app, click the cover in the music bar to open Now Playing across the whole window: a big cover, the controls and what's up next, with soft light in the cover's colours moving in time with the music behind it. Escape closes it. The light can be turned off in Settings › Playback › Music in this browser.
- On Apple TV, the same light moves behind Now Playing in the cover's colours, in time with the music. Settings › Playback › Music visualiser turns it off.
- The Apple TV plays FLAC and MP3 music files as they are, so the server no longer converts them.

### Apple TV and iPhone
- The screensaver no longer comes on in the middle of a film, whatever format it's in. It still comes on when you pause.
- A film that won't open within a minute plays from the server instead of leaving the spinner up for ever.
- Subtitles follow your caption style from the system's Accessibility settings (font, size, colours and background), as Apple's own player does, on top of your profile's subtitle size.
- A subtitle line no longer shows twice after you rewind.
- On Apple TV, the sidebar no longer stops responding when music starts or stops while you're browsing.
- Coming back to the Apple TV app after leaving it mid-film picks up where you were, playing if it was playing, instead of a black screen.
- Skipping or scrubbing to the very end of a film counts as finishing it: it's marked watched and the next episode comes up.
- The spinner stays until the picture is actually on screen, so a film no longer starts on a black screen.
- The next episode starts sooner, as its opening is fetched during the credits.
- Lossless surround is on by itself when the Apple TV is connected to a receiver or soundbar that takes it, which keeps 4K films with TrueHD sound from stuttering. Settings › Playback still turns it off.
- HLG videos that the Apple TV can't draw itself play from the server instead of showing black.
- The player's controls no longer sometimes stay on screen while a film plays; they fade away a few seconds after you stop using the remote, as they should.
- On iPhone, notifications come back on by themselves when you sign in to a server again, if you had them on before.
- If your iPhone allows Flexarr notifications but isn't getting them from this server, Settings says so, with a button to turn them on.

### HDR10+
- Films and episodes with HDR10+ say so: **HDR10+** (or **Dolby Vision, HDR10+**) in their details on the web, iPhone and Apple TV, and in the player's stream info. Files already in your libraries are checked on the next scan.
- When the server repackages a stream for Apple TV, the HDR10+ scene-by-scene metadata goes with the picture, for televisions that use it.

### Subtitles
- Search for subtitles from the player, on Apple TV, iPhone and the web, or from a title's page in the web app, when a film or episode has none in your language. Flexarr asks Bazarr, which searches OpenSubtitles and the other subtitle sites it's set up for, and lists what it finds, best match first, marking those made for your exact file. Choose one, or let Flexarr pick, and it's saved beside the video and switched on where you were. Connect Bazarr in Settings › Connections; it works for what Sonarr and Radarr manage.
- Subtitles beside a video that drift out of time can be re-synced to the soundtrack from the same menu.
- Hearing-impaired subtitle files named the way Bazarr names them (`Film.en.hi.srt`) are labelled SDH.
- Styled subtitles (ASS and SSA, as most anime has) play in the web player as they were made: their own fonts (those attached to the file), colours, positions, signs and karaoke, rather than plain white text. On Apple TV, iPhone and iPad they now go where they were placed, such as signs at the top of the picture.
- Choose where subtitles sit: **Bottom**, **Raised**, **Higher** or **Top**, in Settings › Playback or the player's subtitles menu, on every device.
- **Subtitles in the black bars**: in films wider than the screen, subtitles go in the black bar below the picture instead of over it. Turn it on in Settings › Playback or the player's subtitles menu.
- Closed captions carried inside the video, as American TV recordings have them, can be turned on like any other subtitles, on every device. Files already in your libraries are checked on the next scan.
- Teletext subtitles, as European TV recordings carry them, show on Apple TV, iPhone and iPad, where the subtitles menu also lets you choose the teletext page. In a web browser they show when the server's FFmpeg can read teletext, as the Docker image's can.
- In the web player, the “Preparing subtitles” note now goes away as soon as the subtitles appear.

### Home
- Every show or film in the header at the top of Home (and of a library's page) that you've started says **Resume** and picks up where you left off, on the web, iPhone and Apple TV. Before, only the first one did, and on iPhone and Apple TV a show always said Play.

### Requests
- Each profile can choose which library the shows and films it requests are added to, in Settings › Requests. When two people have a TV library each, the shows each of them asks for land in their own. It's there when you have two TV or film libraries Seerr can add to, applies to requests from every device, and the main profile can set it for anyone in Settings › Profiles.

### Settings
- In Settings › Connections, Add a connection offers Seerr, Bazarr, TMDB and Dispatcharr as well as Sonarr, Radarr and Lidarr, and only what you've set up is listed. In an open connection, Remove is shown in red.
- Profiles other than the main one see only their own settings: the server's section is gone from their Settings, rather than listed with a note about the main profile.

### Playback
- When you've chosen a language, the soundtrack in it is picked over a commentary or audio description track, and the file's default track wins among the rest.
- **Audio sync:** when a file's sound and picture drift apart, move the sound earlier or later in 50 ms steps from the player's audio menu, on the web, Apple TV, iPhone and iPad. It's fixed for everyone in the household.
- **Sleep timer for films and episodes:** stop in 15, 30, 45 or 60 minutes, or at the end of this episode. In the last minute the picture dims and asks "Still watching?", and any button adds 15 minutes (on iPhone, a tap or a shake). Otherwise the sound fades out and playback pauses.
- **Speed in the web player,** from half speed to double. The speed you choose for a show's episode is kept for its other episodes, on every device.

## 0.52.0 · 28 October 2026

### Playback
- Live TV channels that need converting share the server's limit on conversions with films and episodes, so a busy evening can't overload it. A channel played as it is doesn't count.
- A download being converted for your phone stops when someone starts watching, and carries on once they've finished, instead of competing with them.
- HDR films converted for an SDR screen no longer look grey and washed out on Docker and Linux servers, on NVIDIA and Intel Quick Sync graphics, or with subtitles burned in.
- When the graphics card won't convert a video (busy, or not passed in to Docker), Flexarr converts it in software instead of failing every time you press Play. The log says when it does. (The Mac app has no software converter, so there it still fails.)
- Burned-in picture subtitles (Blu-ray PGS, DVD) fit the picture: they stay in frame on films cropped to widescreen, and are full size in 4K instead of small in a corner.
- Dolby Vision films are only sent as they are to screens that show Dolby Vision. Elsewhere they're repackaged or converted, instead of showing purple and green. Safari on an HDR Mac now says it shows Dolby Vision, so it keeps playing them directly.
- Films and episodes in 10-bit H.264, and other formats players can't decode (4:2:2 and 4:4:4 video, 12-bit HEVC), are converted instead of failing to play.
- HDR10 and HLG are only sent as they are when the Apple TV says it's showing them right now.

### Server
- The Docker image has a health check, so Docker, Compose and NAS apps show when the server has stopped answering.
- **Coming soon**, requests and notifications find titles faster in big libraries.
- Very large Sonarr and Radarr libraries over a slow connection no longer time out while Flexarr reads them.
- A live TV channel whose stream stopped while nobody was watching starts afresh for the next viewer, instead of opening frozen.
- Big library scans finish sooner and use less memory once the files have been read and the details are being fetched.
- Download progress shows for everything Sonarr and Radarr are fetching, not just the first 200.
- Episodes in **Coming soon** that Sonarr gives only a date for now show on the right day wherever you are.
- Finding intros and credits carries on when one file can't be read, such as one on a network share that stopped answering, instead of stopping for good.
- A title or its show being removed by a scan while you open it no longer shows an error.
- Watching a long film no longer fills the disk: the server keeps the last 10 minutes of what's been converted for rewinding and deletes the rest as playback moves on. Films whose video is copied rather than converted also take half the space they did.
- A podcast folder Flexarr isn't allowed to read no longer stops the server from starting.

### iPhone and Apple TV
- The app's sign-in and notification key stay on the device they were made on. Restoring a backup to a new iPhone or iPad asks you to connect it again, so the old and new devices don't share one sign-in.
- Where you got to in a film or episode is saved even when you leave the app straight after stopping.
- Signing out of the iPhone app sends anything watched offline that hadn't reached the server yet before the downloads are removed.
- On iPhone, tapping an episode in Home's **New podcasts** opens it (its notes, Play and download) instead of playing it straight away.
- On iPhone, an episode's page shows **Pause** while that episode is playing, and **Resume** carries on from where it is.
- On iPhone, the playing bar above the tabs has a close button on its left. It stops what's playing, keeps a podcast episode's place, and takes the bar away.
- Playing a podcast episode that's already playing or paused carries on from where it is, instead of going back to where it was when the screen opened.
- Downloads on your iPhone are kept through app updates: if the app can't read one saved download, it keeps the rest instead of starting with an empty list.
- Discover and downloads keep working when a newer server reports a request state or download quality the app doesn't know yet.

### Web
- Dialogs (Fix match, Delete, Add to playlist or collection, the collection editor, trailers) keep the keyboard inside them while they're open, and put it back where it was when they close.
- **Settings › Logs** stays smooth while lines arrive quickly in the live view.
- A song or podcast episode that won't play is tried once more from where it stopped. If it still won't play, Flexarr says so in the player bar and moves on to the next one, instead of stopping silently.
- A video that keeps failing to decode now says so, instead of trying again for ever.
- Going from one title to another (a Similar title, say) no longer briefly shows the previous title's details and Play button.
- Space and Enter on a focused player button (Subtitles, Quality) now use that button, instead of pausing.
- Flexarr starts in browsers that block storage, such as some private windows.
- When error reports are switched on, the web app's reports now reach Flexarr's developer. The browser was blocking them before. They now go through your server, so Sentry no longer sees the address of whoever's watching.

### Privacy and security
- A Mac server only installs an update by itself when the update is signed by Flexarr's release key, so a release slipped onto GitHub by someone else can't install itself overnight. Updating with the install script still works as before.
- A profile kept out of a library no longer sees what's playing from it on the household's other screens. The device shows as playing **Something private**, with no title or artwork, in the device list, Home Assistant events and the AI assistant.
- A phone, tablet or TV that hasn't been used for a year is signed out, so one that was lost, sold or given away stops working. Signing it in again takes a new code.
- Phones signed in with the server's API key can't change or test each other's notifications when more than one of them is set up.
- One podcast import (OPML) runs at a time on a server.
- If a Sonarr, Radarr or Seerr address redirects to another site, Flexarr no longer follows it, so their API keys aren't passed along. Redirects on the same server (to https, say) still work.
- Podcast feeds can no longer reach your home network through IPv6 addresses that carry a home network address inside them (NAT64, 6to4).
- A device can send diagnostics six times an hour, and diagnostics have their own 100 MB of space, so they can't crowd out the server's own log.
- **A new server asks for its setup code.** Setting up Flexarr in a browser now needs the eight-character code the server writes in its log as it starts (`docker logs flexarr` with Docker; the Mac app shows it in its menu). Behind some reverse proxies and Docker Desktop, visitors from the internet can look as though they're on your home network, and the code makes sure only whoever has the server can claim it. After ten wrong tries the code changes. The iPhone and Apple TV apps say to type it in when the server asks for one.
- An AI assistant connected to Flexarr (MCP) no longer sees titles from libraries hidden from its profile.
- When Flexarr plays, downloads or scans a video, it only reads the file itself. A file that's really a playlist in disguise can no longer make it fetch addresses on your network.

## 0.51.1 · 28 October 2026

### Web
- Right after a library's first scan, Home shows what it found instead of saying the library is empty, and the rows under that message no longer overlap its buttons.
- Adding your first library no longer shows an empty box under the form.

## 0.51.0 · 28 October 2026

### Libraries
- **Films and shows without Sonarr or Radarr get artwork and details** from the files beside them. Flexarr reads the `.nfo` files that Kodi, Jellyfin, Emby and tinyMediaManager write (title, year, plot, genres, rating, age rating), and artwork such as `poster.jpg`, `folder.jpg`, `fanart.jpg`, `clearlogo.png`, `season01-poster.jpg` and an episode's `-thumb.jpg`. Folders kept for Plex or Jellyfin show up in Flexarr looking the same.
- **What's in your folders wins**: a poster or `.nfo` you've put beside a film or show is used over Sonarr's and Radarr's. The IDs in a `.nfo` also help Flexarr find the right title in them. Flexarr only reads these files and never changes them.
- **Shows Sonarr doesn't know are looked up on TVmaze**, with no account or key: posters, backgrounds, overviews, genres, ratings and cast, and episode titles, descriptions and stills.
- **Films Radarr doesn't know can come from TMDB**: paste a free TMDB key under **Settings › Connections › TMDB** and films that weren't matched are looked up straight away, with posters, logos, overviews, genres, age ratings, trailers and cast.
- **Fix match works without Sonarr and Radarr**: it searches TVmaze for shows and TMDB for films (with a key), and keeps your choice in Flexarr. Titles matched by a TVmaze or TMDB search are listed under **Check these matches** in Library health.
- **Home videos**: a new kind of library for videos of your own, arranged by folder and never looked up online. Each folder shows like a show, the folders in it as its seasons, and each video as an episode named after its file, in name order. Videos get a still from a little way in, unless there's a `-thumb.jpg` or a `poster.jpg` beside them. Home videos don't get Skip intro, so videos in a folder aren't mistaken for episodes with a shared opening. They show on the web, iPhone, iPad and Apple TV.
- The guide has a new page, **Without Sonarr and Radarr**.

### Connections
- **Media folders** replaces Path mappings in **Settings › Connections**. Each of Sonarr, Radarr and Lidarr's folders has a line saying where it is on this server. When the apps run in Docker and see your media under other paths, Flexarr usually works out where it is by comparing the titles both sides have, and saves it on the next library scan, so there's nothing to type.
- When Flexarr isn't sure, the folder's line suggests one (**Use this**) or lets you pick it with **Choose folder**. The app's own line says when one of its folders hasn't been found.
- Saving a mapping or a connection gives titles that weren't linked to Sonarr, Radarr or Lidarr another try. You can still write mappings yourself with **Edit by hand**.

### Home
- **One Latest unwatched row for each kind**: with more than one film or TV library (say **TV** and **Anime**, or **Films** and **Films in 4K**), Home now shows one **Latest unwatched films** row and one **Latest unwatched shows** row covering all of them, instead of a row for each library. A title in two libraries shows once. This is on by default, on the web, iPhone, iPad and Apple TV. To give each library its own row again, turn off **Combine libraries of the same kind** in **Settings › Home and Browse**.
- **An empty library says so**: when you've added a library but Flexarr hasn't found anything in its folders, Home now says **Your library is empty**, shows the folders it looked in, and suggests adding films or shows there or connecting Sonarr or Radarr. Before, Home was just blank. During a library's first scan it says Flexarr is still looking through the files instead. This is on the web, iPhone, iPad and Apple TV.

### Continue Watching
- **Mark as unwatched** works on anything you're part way through, on the web, iPhone, iPad and Apple TV: it forgets your place without marking it watched, so it leaves Continue Watching and starts from the beginning next time. **Mark as watched** is still there beside it.
- **Remove from Continue Watching** on a show's next episode in that row takes the show out of it until you play another episode. An episode you were part way through and marked unwatched does the same, so the show doesn't come straight back.
- **Podcasts**: **Mark as unplayed** on an episode you're part way through forgets your place and takes it off the listening list, on the web and iPhone. It stays in Up Next. A downloaded episode on the iPhone starts from the beginning too.
- **Mark [show] as watched** on an episode's long-press menu on iPhone, iPad and Apple TV marks every episode of the show, as the web's card menu already could.
- On Apple TV, when a title leaves a Home row (marked watched or unwatched, or removed), focus moves to the one that takes its place instead of jumping back to the start of the row.
- Assistants connected over MCP can do both: `mark_watched` with unwatched forgets the place, and `remove_from_continue_watching` is new.

### Updates
- **Settings › Updates** shows the version your server runs and whether there's a newer one, with what's changed in it. Flexarr checks for one once a day, and Settings shows a dot when an update is waiting.
- **On a Mac**, choose **Update now** to download and install a new version without the install script. It brings the .NET runtime up to its latest patch too, as the install script does. If the new version doesn't start, the one you had is put back, with your database as it was. **Install updates automatically** (off unless you turn it on) does it between 4 and 5 in the morning, when nothing is playing, being watched live or recording.
- **In Docker**, the page shows the commands to update the container, since a container can't replace itself.

### Mac
- On a Mac with the Tailscale app but not its command-line tool, the web app no longer says it can't reach the server. Settings › Access says to install Tailscale's command line (Tailscale › Settings › Install CLI) for remote access.

### Docker
- **Found on your network**: Flexarr now announces itself without any extra software, so the iPhone, iPad and Apple TV apps list a Docker install by themselves. Run the container on the host's network (`network_mode: host`) for this; Docker's own network doesn't pass the announcement on.
- **`PUID` and `PGID`** pick the user Flexarr runs as, as with Sonarr, Radarr and Lidarr. A settings folder Docker created as root is handed over when Flexarr starts, so it no longer fails to write there. `--user` still works as before.
- **Intel and AMD graphics** can convert video: the image now includes the VA-API drivers, and Intel's Quick Sync ones on 64-bit Intel/AMD machines. Pass `/dev/dri` into the container. Settings › Streaming only offers VA-API and Quick Sync when the container has a graphics device.
- Settings › Access says Tailscale isn't available in Docker, with what to do instead, rather than asking you to install it on the server.

### Apple TV
- **Enter an address instead** connects with a code, like a server found on your network, so there's no API key to type with the remote. The key is still there behind **Connecting from outside your home? Use an API key**.
- The app opens on Home with the sidebar closed and **Play** on the featured title ready to press, rather than in the sidebar.

### iPhone and iPad
- Settings › Server and the sign-in error point to **Settings › Access** on the web, where remote access and the API key are now.

### Website
- **[flexarr.io/apps](https://flexarr.io/apps)** lists every Flexarr app and platform with its version and status, from what you can download today to the Android apps on the way, with a link to get each one.
- **flexarr.io on a phone** is under a third of the length: get the iPhone app and set up the server, right under the headline, with a button that sends the setup steps to your computer, then a swipe through what Flexarr does. **[flexarr.io/install](https://flexarr.io/install)** goes straight to the setup steps.

### Web
- A new server's settings read **Main profile**, not "Main profile's profile".

## 0.50.0 · 28 October 2026

Not released on its own: its changes are in the next version, under Unreleased above.

## 0.49.3 · 27 October 2026

### iPhone, iPad and Apple TV
- When Flexarr asks to use your local network, it now says why: to find your Flexarr server at home so you can connect without typing an address, with an example.

## 0.49.2 · 27 October 2026

### Website and guide
- **A guide at [flexarr.io/guide](https://flexarr.io/guide)**: 31 step-by-step articles, from installing on a Mac, Synology, Unraid, Linux or Windows to connecting your devices and \*arrs, live TV, podcasts, Siri, Home Assistant, backups and troubleshooting, with search. The source is in `docs/guide`, so corrections are a pull request away.
- flexarr.io has been redone around Apple TV and iPhone, with every feature, a "Just got the iPhone app?" starting point for anyone new to running a server, setup steps for each kind of computer, and answers to common questions.
- The quick start keeps Flexarr's settings in a Docker volume, so it works without setting folder permissions first.
- The README is shorter and points to the guide for the details.

## 0.49.1 · 27 October 2026

### Error reports
- Reports sent while Flexarr is being developed or tested are now kept apart from reports from real use, so problems you hit show up clearly.

## 0.49.0 · 27 October 2026

### Setting up
- A new server needs no API key: open it in a browser on your home network and choose **Set up Flexarr**, and that browser becomes its owner. Phones, tablets and TVs then connect with a code you enter there. If the iPhone app finds a server nobody has set up yet, it says to do that first, with the address to open. Servers that already exist aren't affected.

### iPhone
- A fresh install opens with three short cards: what Flexarr is, that it needs your own Flexarr server running at home (completely free, and set up in less than a minute at flexarr.io), and how the app finds it on your Wi-Fi. Skip them if you already have a server.
- While the connect screen hasn't found a server, it says what Flexarr needs and links to the setup guide, and its "can't see your server?" hint comes up sooner.
- **Enter an address instead** connects with a code too; the API key is only offered for connecting from outside your home.
- Connecting by code is a short numbered list: open the server's address on your computer, go to Settings › Access › Connect a device, and type in the code shown large underneath. Approve in Safari is a quiet link for when Safari on the phone is already signed in.
- On a server with nothing added yet, Home says where to add your movies, shows and music instead of staying blank.

### Apple TV
- Connecting by code shows the same short numbered steps as the iPhone: open the server's address on your computer, go to Settings › Access › Connect a device, and type in the code. On a server nobody has set up yet, it says to do that first. The QR code is still there, smaller, for a phone that's already signed in.

### Web
- **Settings › Access › Connect a TV** is now **Connect a device**, since iPhones and iPads connect there too.
- Approving a device by its code talks about the device, not "your TV", since iPhones and iPads connect the same way. Opened on a browser that isn't signed in, the page says to enter the code on the computer where you set up Flexarr, instead of asking for the API key.

## 0.48.0 · 27 October 2026

### iPhone
- After you've finished a few films or episodes on more than one day, the iPhone app may ask whether you're enjoying Flexarr, using Apple's own star-rating box. It asks at most once a version, never during playback, and iOS limits it to three times a year.
- **Settings › Rate Flexarr** opens the App Store so you can rate or review Flexarr whenever you like.

## 0.47.1 · 27 October 2026

### Logs
- What the apps and browsers report is kept to one line per entry, so a report can't pass itself off as a line from the server. Errors they report keep their full stack trace (up to 8 KB, not cut at 200 characters as before), still shown line by line in Settings › Logs.

## 0.47.0 · 27 October 2026

### Logs
- Error reports in Settings › Logs show a green or red dot for on and off, and what's sent folds away under the switch; your browser remembers whether it's open.

## 0.46.0 · 27 October 2026

### Home Assistant
- The Home Assistant integration has its own home: [flexarr-home-assistant](https://github.com/danleach-glitch/flexarr-home-assistant). Install it through HACS (add that address under Custom repositories), so Home Assistant offers its updates. Copied in by hand before, it keeps working; remove the old copy and install it through HACS to get updates.

### Logs
- New **Settings › Server › Logs**: the server's log, newest first, filtered by level and area, searchable, and **Live** to watch it as it happens. **Download diagnostics** makes a zip to attach to a bug report.
- Turn up the detail for one area (Playback, Library scans, Live TV…) while you chase a problem; it applies at once, no restart.
- Every playback has a short id that shows on the server's lines and in what the apps report, so you can follow one from start to finish.
- The Apple TV and iPhone apps send their warnings and errors to your server, and the web app its errors. **Send diagnostics** in an app's settings sends its full recent log.
- Keys, passwords and tokens are taken out of everything logged. Logs never leave your server.
- **Error reports**, off unless you turn them on in Settings › Logs: errors and crashes from the server and its apps are sent to Flexarr's developer (through Sentry) to get bugs fixed sooner. Titles, file names, what you watch, names, addresses and keys are removed before anything is sent; the setting lists exactly what goes and what doesn't.
- Logs now have timestamps, start a new file each day, and are kept for 14 days up to 100 MB (both adjustable). Routine chatter is gone: the old log was mostly lines about every call to Sonarr and Radarr.

## 0.45.0 · 27 October 2026

### Home Assistant
- Flexarr has a Home Assistant integration (in `clients/home-assistant`; copy it into Home Assistant's `custom_components` folder). Set it up with the server's address and the API key from Settings › Access.
- Each Apple TV, iPhone and iPad becomes a media player: see what it's playing, with artwork and position, and play, pause or stop it. `media_player.play_media` with a title's id plays it there; a show plays the episode that device's profile is up to.
- Automations can follow what's playing: each device has triggers for started, paused, resumed, credits, ended and stopped, so the lights can dim when a film starts and come up at the credits. The `flexarr_playback` event covers browsers too, with the title, kind (film, episode, music or podcast) and profile.
- For other automation tools, the server streams the same events at `GET /api/v1/events`.
- Resuming on the Apple TV, iPhone or iPad is reported straight away, so a paused film shows as playing again at once rather than up to ten seconds later.

## 0.44.0 · 27 October 2026

### Backup and restore
- Settings › Backup and restore keeps backups of everything Flexarr can't rebuild from your media: profiles, what everyone's watched, playlists, collections, settings and signed-in devices. Artwork and previews are left out; they come back by themselves.
- A backup is made every night at half past three (the last 7 are kept), and always before an upgrade changes the database. Back up now makes one whenever you like.
- Backups can go in a folder of your choosing, such as a share on another drive. If that drive isn't connected, the page says so rather than filling this one.
- Download a backup to keep it elsewhere, protected with a passphrase if you like. Restore one from the list or from a file: Flexarr keeps a copy of the server as it is first, then restarts with the backup.
- A backup is checked before anything is restored. A damaged one, one from a newer Flexarr, or one that isn't Flexarr's own is refused, and one from another server is pointed out. This machine's paths (ffmpeg, the cache) are kept as they are.

### Settings file
- Export the server's settings and libraries to a file, and import them on this server or another. Choose which parts to take. Library folders can be changed to where they are on the new machine.
- Server keys, access settings and this machine's paths start unticked, and taking them from a file asks for the main profile's PIN.

## 0.43.1 · 27 October 2026

### Discover (Apple TV)
- A title you already have is marked with a gold play badge on its poster's top-left corner, in place of "In your library" under it.
- After pressing Request, Menu goes back to Discover. Before, it left the app.

## 0.43.0 · 27 October 2026

### Discover (Apple TV)
- Discover is in the sidebar, above Search, as on the web. It shows what's trending, popular films and shows, and what's coming to cinemas, each marked if it's in your library or already requested.
- Open a title you don't have to see its ratings (TMDB, IMDb, Rotten Tomatoes), cast, director or creator, and more like it, and press Request to ask Seerr for it. One you already have opens as itself.
- Search, at the top of Discover next to Browse, opens straight to the keyboard and finds any film or show, not just what's in your library, so you can request it. Menu comes back to Discover.
- Your library by genre, five across: pick one to see everything in it, best rated first, and narrow it to films or shows.
- Without Seerr connected, Discover shows your library by genre, and says where to connect Seerr to request new titles.

### Settings (Apple TV)
- Watching as shows your profile picture next to your name.

## 0.42.0 · 27 October 2026

### Rename libraries
- Settings › Libraries has a Rename button on each library. The new name shows in the sidebar and on every device straight away.
- Renaming a library no longer rescans it. Adding a folder scans just that folder.
- A library's buttons are now icons (rename, scan, refresh artwork and details, remove), named when you hover over them. Scan keeps spinning while the scan runs.

### Times are right in every time zone
- "Scanned 4 h ago" a moment after a scan, and other times like it, were out by your time zone's difference from UTC. They're now right wherever you are.

### Buttons show they're working
- Across the web app, a button that has to wait on the server (save, refresh channels, test a connection, delete and so on) now shows a spinner until it's done, instead of looking as though nothing happened.
- Edit, remove, rename, delete and test are icons now, in Settings, on playlists and collections, and on recordings. Hover over one to see what it does.

### Connections and Live TV settings
- Each app's Open link is now an icon beside its name, and goes to the server by name (http://your-server:8989) rather than localhost, so it works from any computer at home.
- Live TV has its own page in Settings for rewinding and recording. Connections keeps just Dispatcharr's address and login.
- Changing a Live TV setting no longer fetches every channel and the whole guide again. That only happens when Dispatcharr's address or login changes.

## 0.41.0 · 27 October 2026

### Sidebar (Apple TV)
- The tabs along the top are now a sidebar down the left, like the Apple TV app's, so any number of libraries fits. Before, with more than five or six, the tab bar ran off the screen and took Search and Settings with it.
- Who's watching is at the top, with your profile picture: select it to switch. Then Home, your libraries and Live TV, and a line before Search and Settings at the bottom.
- Press left, or Menu, to bring the sidebar back from a screen. Moving through it doesn't change the screen until you select.
- Selecting a library puts you on Play, or on its first title in All, rather than on the Browse · All switch at the top. Up from there still reaches the switch.
- The Flexarr logo and version are at the foot of the sidebar on tvOS 27. The version is still in Settings too.
- Settings › Tab bar is now Settings › Sidebar.
- A title opened from the Top Shelf, or a link, while Flexarr is already open gets focus on its Play button. Before, focus could stay in the sidebar, where Menu left the app instead of going back.

### Live TV (Apple TV)
- Recordings is now right under Favourites, above All channels and the source's groups.

### Settings (Apple TV)
- Settings › Home screen lists Posters, the default for the Top Shelf, above Wide artwork.

## 0.40.0 · 27 October 2026

### Notifications (iPhone and iPad)
- Get a notification when something new is ready: a film or show you haven't seen, new episodes, a podcast episode from a show you follow, or a recording that's finished. Turn them on, and choose which, in Settings › Notifications.
- Several episodes of a show arriving together are one notification, and a big batch is summed up in one, so a season pack or a new library doesn't flood your phone. Upgrades and replacements of things already in the library don't count as new.
- "Your request is ready": whoever asked for a film or show from Flexarr is told when it arrives.
- Upcoming (off to start with): each morning at the hour you choose, what's airing or out today from the shows you watch and the films you asked for.
- Buttons on the notification: Play, Download, and Play on Apple TV. Podcasts have Play and Download.
- Each phone gets notifications for one profile, the one it was on when they were turned on, so a phone the household shares gets one set, not one for each profile.
- Notifications travel through a relay at flexarr.io to reach Apple, sealed so that only your phone can read them: the relay never sees what's in them. A server can turn them off with `Flexarr:Notifications:Enabled=false`.
- These replace the podcast-only notifications: turn on Settings › Notifications to keep getting new episodes.
## 0.39.0 · 27 October 2026

### Licence
- Flexarr is now licensed under the PolyForm Noncommercial License 1.0.0 instead of the GPL-3.0. It stays free to use, change and share for any noncommercial purpose, but it can't be sold or used in a commercial product without a separate licence.
- New ACKNOWLEDGEMENTS.md credits the projects, libraries, fonts and data sources Flexarr is built on.
- The repository has a Sponsor button.

## 0.38.1 · 27 October 2026

### Navigation (web, iPhone and iPad)
- Live TV has a broadcast antenna for its icon, as on the Apple TV, so it's no longer mistaken for a TV Shows library.
- Discover's icon is now sparkles instead of a compass.
- Playlists have their own icon on the web, a list with a note, as on iPhone and iPad, instead of the Music library's note. Empty playlist covers use it too.

### Live TV
- Recordings no longer appear as a library on the web, iPhone, iPad or Apple TV once Live TV is set up: not in the library list, Settings › Libraries or Settings › Profiles, and with no "Latest unwatched" row on Home. They're in Live TV › Recordings. Without Live TV, they stay a library so they can still be found.
- A new TV library can't be called Recordings, which is the name Live TV's recordings library uses.

## 0.38.0 · 26 October 2026

### Libraries (Apple TV)
- Movies and TV Shows open on Browse, as on the web: a hero of the library's own titles, then Continue watching, the latest, the best not yet watched and a row for each of its biggest genres. "All films" (or "All shows") at the top switches to every title.
- A row's See all opens every title already sorted or filtered to match, including a genre's row. Menu comes back to the rows.
- Every title, sorted A to Z, has a letter rail down the right: press right from the posters, pick a letter, and the grid jumps to it.
- Choose which view a library opens on in Settings › Libraries.
- Put your libraries and Live TV in the order you like in the tab bar (Settings › Tab bar): select one, move it up or down, and select again. Home stays first, and Search and Settings last.
- The Music and Live TV tabs no longer repeat their name at the top; the tab bar already shows where you are.
- Search in the tab bar is a magnifying glass, like the Settings gear, so the bar stays short.
- Recordings has no tab of its own once Live TV is set up: they're in Live TV › Recordings.
- On Home, a long-press's Go to opens the title on its library's tab, so Home stays Home: what you play from it, and Menu afterwards, no longer leaves Home showing the title.

## 0.37.1 · 26 October 2026

### Top Shelf (Apple TV)
- A title opened from the Top Shelf opens on its library's tab (an episode on TV Shows, a film on Movies), with that tab lit in the bar, so Home stays Home: choosing Home in the bar takes you there. Menu from the title goes back to the library. Leaving the app and coming back no longer finds the title still open. Before, the title took Home's place and Home couldn't be reached again without closing the app.

## 0.37.0 · 26 October 2026

### Settings (Apple TV)
- Settings is back in the tab bar, as a gear at its end. The profile picture in the corner opens Who's watching? straight away again, rather than a menu.
- Settings on the Apple TV is a short list of pages, like the Apple TV's own Settings: Playback, Home screen, Profiles and Server. Each row says how it's set now, and what the row you're on does shows on the left.
- Your profile's playback settings can be changed on the Apple TV: auto-play the next episode, skip intros, recaps and credits, and subtitle size. They're the same ones as on the web and iPhone, so a change follows you everywhere.
- Choose how far a click on the left or right of the remote skips: 10, 15 or 30 seconds.
- An Apple TV everyone shares can ask who's watching each time Flexarr opens, instead of opening as whoever watched last (Settings › Profiles).

## 0.36.0 · 26 October 2026

### Top Shelf (Apple TV)
- The Top Shelf can show Continue Watching as wide artwork with each title's logo on it, instead of posters. Choose it in Settings › Home screen on the Apple TV. Titles without a logo show their artwork alone.
- Opening a title from the Top Shelf no longer traps Home on that title. Menu now goes back to Home, even from the tab bar, where before it left the app and Home kept showing the title until the app was closed.

## 0.35.1 · 26 October 2026

### Siri
- Siri is back to films, shows and podcasts. Its Live TV phrases from 0.35.0 ("Put on BBC One", "What's on BBC One") clashed with the film and show phrases and didn't find channels, so they're gone. Putting a channel on another device, and assistants' Live TV and recording tools, stay.

## 0.35.0 · 26 October 2026

### Live TV with Siri (iPhone, iPad and Apple TV)
- "Put on BBC One in Flexarr" puts the channel on: here, or on the TV chosen in Settings › Siri plays on (iPhone and iPad). "Watch", "Switch to" and "Turn on" work too. Siri knows your channels by name, favourites first, and hears "BBC 1", "Channel four" or "Film four" as well.
- "What's on BBC One in Flexarr" says what's on now and what's next, without opening anything.
- Recording what's next on a channel is an action in the Shortcuts app, to give a phrase of your own (Siri's own phrases for Flexarr are all in use).
- Other devices and assistants can put a channel on an Apple TV, iPhone or iPad with Flexarr open, as they can play a film or show.

### Assistants (MCP)
- An assistant connected to Flexarr can see what's on every channel, put a channel on a device, set a programme or a series to record, and see what's recording and what's been recorded.

## 0.34.2 · 26 October 2026

### Live TV (iPhone and iPad)
- Tapping a programme in the guide now opens that programme. Before, a tap could land on the last programme in the row, often one off the edge of the screen, so Record set the wrong one and nothing seemed to change.

## 0.34.1 · 26 October 2026

### Recording (DVR)
- What's set to record now shows everywhere you'd look: a red dot on the programme in On now and the iPhone's channel list (now and next), and a REC badge while it's recording. In the guide, a programme set to record is outlined in red as well as dotted, on the web, Apple TV, iPhone and iPad.

## 0.34.0 · 26 October 2026

### Recording (DVR)
- Record from the Live TV guide: choose a programme, then Record, or Record series for every showing of it (on that channel or any, new episodes only if you like). Programmes set to record carry a red dot; ones a series covers, two dots.
- Flexarr records the channel as it comes, picture and every sound track (5.1 included), nothing converted, into a DVR folder on the drive your TV library is on (Settings › Connections › Dispatcharr to choose another). Recordings start a minute early and run five minutes on, as broadcasts drift; both can be changed.
- Recordings appear in a Recordings library, named like TV episodes, and play like anything else, with resume and Continue watching.
- Live TV › Recordings lists what's coming up, the series being recorded (keep all or only the latest few), and what's been recorded, with why anything didn't record.
- Recordings and live viewing share the channels your IPTV login allows (watching and recording the same channel counts once). A recording takes priority: if someone's watching another channel when it's due, that channel stops with a message; and while every stream is recording, trying another channel says what's recording and offers to watch that channel instead, or stop the recording. Two recordings that would need more streams than there are are flagged as clashing when you set them.
- No new recording starts when the recordings drive has less than 100 GB free (changeable), or isn't connected; the Recordings list says why. A recording under way when Flexarr restarts carries on afterwards.

## 0.33.1 · 26 October 2026

### Playback (iPhone and iPad)
- Picture in Picture works for films and TV shows again. The button was there but greyed out, because it was set up before the player had opened the file; it now turns on as soon as playback starts.

## 0.33.0 · 26 October 2026

### Live TV
- Surround sound on Apple TV, iPhone and iPad. Channels that broadcast Dolby Digital or Dolby Digital Plus (Channel 4, 5 and others, for films and big dramas) now come through as they are, so a soundbar or receiver gets the 5.1. Before, it was turned into stereo. The web player and watching away from home stay stereo.

## 0.32.0 · 26 October 2026

### Settings
- Saving settings now waits until the server has taken them up, so what you see straight after saving is what's saved. On a slower machine it could briefly show the old value.

### Live TV (Apple TV, iPhone and iPad)
- Apple TV: Live TV is now a guide: categories down the left, and for the one chosen, channels down and three hours across. Move between programmes with the remote; past either edge it moves on an hour and a half. What's on now plays; anything later shows what it is, with a way to watch that channel now. Press and hold a programme to add its channel to Favourites or take it off; favourites carry a star.
- Apple TV: the guide without leaving the channel. The player has a Guide button that opens the grid over the picture, which carries on behind it, starting on your channel at what's on now. Choose something else on now to change to it; Menu goes back to the channel.
- The guide no longer shows two programmes at once on a channel, and BBC One and ITV2 are at the right times again. The IPTV guide had both channels twice, one copy an hour early from before the clocks went back; Flexarr now drops that copy, and programmes that run into the next by a minute or two end where it starts.
- iPhone and iPad: a Guide button on Live TV turns the list into the guide, channels down the left and six hours across, for the category chosen. Tap what's on now to watch; tap anything later to see what it is; hold a programme to add its channel to Favourites. The List button goes back, and it remembers which you used.
- Home's Live TV row starts with the channel you watched last, so it's one click to get back to it, then your favourites. Each profile has its own.
- Apple TV: while the guide or the channel list is open over the picture, moving up and down in it no longer changes channel behind it.
- The player has a Channels button: every channel over the picture in number order, each with what's on. At the top is Last watched, the channel you were on before, and the list opens on it, so flipping between two channels is one press. On Apple TV it's a panel down the right; on iPhone and iPad a sheet.

## 0.31.0 · 26 October 2026

### Live TV
- Away from home (over Tailscale or the internet), channels come in a reduced version: at most 720p at about 2.5 Mbps with stereo sound, so they keep playing on hotel Wi-Fi or a phone's data. At home they still play as they come. Someone at home and someone away can watch the same channel at once on one provider connection.

## 0.30.1 · 26 October 2026

### Changed
- Live TV: Favourites is always listed first (Apple TV, iPhone, iPad and the web), before All channels, saying how to add some while there are none. It's still where Live TV opens once you have favourites.

### Fixed
- Saving the Live TV source in Settings › Connections brings the channels in straight away; before, the first refresh could run before the new settings were in and find nothing.

## 0.30.0 · 26 October 2026

### Live TV (web)
- Watch TV channels from Dispatcharr: connect it in Settings › Connections (beside Sonarr, Radarr and Seerr) with a Dispatcharr user of Flexarr's own, test the connection, and the channels and guide come in (and are refreshed every six hours). How far back live TV can be rewound is set there too.
- Live TV in the sidebar: On now is a compact list of every channel with what's on, how far through it is and what's next, filtered by group (so hundreds stay quick to scan); the Guide shows the next six hours (or up to a day) as a grid, with details for anything later.
- Favourites: star the channels you watch most. Each profile has its own, and Live TV opens on them; the Guide can show just them, and the player lists them first.
- The player rewinds live TV (by default up to an hour back, while anyone watches the channel), shows how far behind live you are with a Jump to live button, and changes channel with the arrow keys or the channel list.
- Channels that are already H.264 play as they come; interlaced, MPEG-2 and HEVC channels are converted (deinterlaced to smooth 50 frames a second), and Dolby Digital and MP2 sound becomes AAC.
- Channels take current logos from the community collection (tv-logo/tv-logos on GitHub) by default, at their own proportions, matched by name and country; channels it doesn't have keep Dispatcharr's.
- Channels added or removed in Dispatcharr show up within five minutes (Dispatcharr can't tell Flexarr itself, so Flexarr looks); the guide still refreshes every six hours.
- One channel is shared by everyone watching it, so a provider that allows one connection still serves the whole house. Changing channel lets the old one go first, and a channel that can't start says why ("No connection free", "isn't sending this channel at the moment").
- Home has a Live TV row of your favourite channels and what's on them (on the web, Apple TV, iPhone and iPad); it can be moved or switched off in Customise display.

### Live TV (Apple TV, iPhone and iPad)
- Apple TV: a Live TV tab with your categories down the left (Favourites, All channels and the source's groups) and a compact list of channels on the right, each with what's on, how far through, and what's next, so even hundreds stay quick to move through. Select to watch; press and hold to add or remove a favourite.
- iPhone and iPad: Live TV under Libraries, a list of channels with Favourites first; swipe right (or press and hold) to add or remove a favourite.
- The player's timeline is the rewind window: it shows the time of day, LIVE or how far behind you are, and Back to live once you've rewound. Previous and Next change channel, and on the Apple TV so does clicking the top or bottom of the remote's touch surface while the controls are hidden.

## 0.29.0 · 26 October 2026

### Settings on the web
- Settings is in two groups: your profile's own (Playback and Podcasts) and the server's. Every profile can now open Settings and change its own playback and podcast settings; the server's pages stay with the main profile.
- A new Overview page shows who's watching, what the server is working on, and how libraries, health, connections and remote access stand, each a click from its page.
- Pages are regrouped: Library health, Bring over from Plex and the podcast folder and country live under Libraries; video conversion is its own Streaming page; remote access, the API key and signed-in browsers and TVs are together under Access (with Connect a TV); webhooks are under Connections; the version, storage and changelog are under About, showing the latest release with older ones a click away.
- Sonarr, Radarr, Lidarr and Seerr each take one line saying how they are, opened with Edit to change them.
- Settings save as you change them, Home and Browse rows included; forms like a connection's address keep a Save button.
- Home and Browse rows can be dragged into order (the arrows still work from the keyboard and on touch screens).
- Editing a profile is simpler: picture, name and colour together at the top, the PIN fields only once you add or change a PIN, and a switch for each library it sees. Profiles are listed in one panel.
- The main profile, which manages the server, has a crown: beside its name in Settings › Profiles, and on its picture when choosing who's watching.
- A plainer, tighter look: titles in the text face, switches for every on/off setting, one panel per list, and Library health leaves out groups with nothing in them.

## 0.28.1 · 26 October 2026

### Fixed
- With two devices on one profile (an iPhone and an iPad, say), whichever downloaded a podcast episode, film or album second was told it had "run out on the server". Each device now gets its own copy, and new episodes download by themselves on both.

## 0.28.0 · 26 October 2026

### Changed
- iPhone and iPad: Settings is a short list of pages (Playback, Downloads, Podcasts, Siri and Server), each showing how it's set now, such as the space downloads use or where Siri plays. Inside, each page says which settings are your profile's on every device and which are this device's own.

## 0.27.0 · 26 October 2026

### Podcasts
- Up Next: queue episodes with Play next or Add to Up Next, and they play in that order on any device: the web and the phone share one queue. It's on the Podcasts page, where episodes can be moved or taken out; one that starts playing or is played leaves it.
- iPhone and iPad: Up Next too (Play next and Add to Up Next on episodes, a reorderable Up Next on the Podcasts screen, and in Now Playing).
- Siri and Shortcuts: "Play <show> in Flexarr" plays the episode you'd hear next; also "Play the latest <show>", "What's new in my podcasts", "Add <show> to Up Next" and "Play my Up Next".
- Notifications when the shows you follow have new episodes (Settings › Podcasts), with a Play button.
- Widgets: Continue listening (Home Screen and Lock Screen) and Up Next.
- CarPlay: Up Next, New episodes and your podcasts in the car, with speed and skips. It turns on once Apple approves Flexarr for CarPlay.
- Settings › Downloads: "Automatic downloads on Wi-Fi only" can be turned off, to let them use mobile data.
- Assistants (over MCP) can list the podcasts you follow and their new episodes, queue episodes in Up Next, and play a podcast on a device (the episode you'd hear next).

### Changed
- Home's row of new podcast episodes is called New podcasts.

## 0.26.0 · 26 October 2026

### Downloads on iPhone and iPad
- Downloaded things are marked with a green tick everywhere: podcast episodes, tracks, albums and playlists, films and episodes, and the Downloads tab.
- Each stage looks its own: an hourglass while the server gets it ready ("Getting ready"), Wi-Fi while waiting for Wi-Fi, a filling ring only while it's really coming down, and an exclamation if it failed (tap for why, and Try again).

### Fixed
- Podcast episodes the phone fetches by itself wait for Wi-Fi, never mobile data or Low Data Mode, and say so; one you download by hand still comes over mobile data. A transfer that loses Wi-Fi stops and carries on later.
- A podcast episode deleted from a phone is never downloaded to it again by itself (downloading it by hand still works), and the server's copy goes.

## 0.25.0 · 26 October 2026

### Podcasts
- A show can be listed oldest first, for ones heard in order. A followed show remembers its order, on the web and the phone. Play then starts the oldest you haven't heard, and phones keep the next ones to hear rather than the newest.
- Marking an episode played or unplayed moves it at once: off Unplayed, or out of New episodes.
- The row of shows you follow is just their artwork, the most recently updated first.
- iPhone and iPad: a ⋯ menu on a show's page with Newest first, Oldest first and Mark all as played. New episodes rows are shorter: no notes, and Play beside the title.

### Fixed
- iPhone and iPad: downloaded podcast episodes were listed under Films; they're under Podcasts.
- Deploying to a Mac no longer replaces the program that runs Flexarr when .NET updates, which made macOS withdraw its access to an external media drive (scans and downloads stalled until it was given again).

## 0.24.0 · 26 October 2026

### Podcasts
- Podcasts are built in: no library to add. Settings › Podcasts holds their settings, which country's charts to show, and the folder episodes wait in on their way to phones (deleted once the phone has them). Podcasts sit with the libraries in the sidebar, and a profile can leave them out.
- Browse finds shows in Apple's podcast directory: top charts by category, and search. Paste a feed's address to add a show Apple doesn't list. Settings › Podcasts chooses whose charts (the server's country unless you pick another).
- Follow a show and it joins the row of shows you follow under Podcasts, above Continue listening and the newest episodes you haven't heard. A show's page lists unplayed episodes first, and Mark all as played clears a back catalogue in one go. Each profile follows its own shows. Flexarr checks feeds by itself, more often for shows that publish often.
- Episodes play in the music bar, from where you left off on any device, with 15 seconds back and 30 on, a speed from 0.8× to 3×, and a sleep timer. When one ends, the show's next episode plays, or else the newest you haven't heard.
- Home has a New podcast episodes row, after Continue watching: the newest episodes you haven't heard from the shows you follow.
- Podcast settings are each profile's own and cover every show: whether phones download new episodes, how many to keep, and the speed.
- Bring the shows you follow from another podcast app: export them as OPML (Pocket Casts, Overcast and most others can) and use Import on Podcasts. Export gives them back.
- Episodes play through the server, so they work over Tailscale as they do at home, and podcast hosts don't see each listener.
- iPhone and iPad: Podcasts under Libraries, laid out as on the web, with Settings › Podcasts for the same podcast settings. When an episode ends the next plays; with no connection, the show's next downloaded episode. Podcasts under Libraries, with the same Browse, following and player (back 15 and on 30 on the lock screen too, speeds, a sleep timer). Download any episode to listen with no connection. The newest episodes of the shows you follow download by themselves on Wi-Fi only (turn this off in the podcast settings); played ones are cleared away, and what you hear offline counts once you're back online.

## 0.23.0 · 25 October 2026

### Made for you
- Up to four daily mixes for each profile, built from what it plays: artists grouped by the genres they share ("Rock Mix", "Dire Straits, Mark Knopfler & more"), about 40 tracks each, the same all day and fresh tomorrow. A Made for you row on Home and in a music library's Browse (movable or off in Settings › Home), and a page for each mix with Play and Shuffle. Mixes appear once a profile has played twenty or so tracks. On the web for now; the Apple apps follow.
- A New albums row on Home, newest first, when there's a music library.

### Albums on iPhone and iPad, offline
- A Download button on every album and playlist. Tracks the phone plays as they are (AAC, ALAC, MP3, FLAC, WAV, AIFF) are kept as they are; anything else is converted to AAC. Downloads has a Music section, downloaded tracks carry a tick, and they play from the phone with no connection; what you listen to offline counts once you're back.

### Lyrics in the apps, and track artists
- Lyrics on Apple TV, iPhone and iPad, from the same files as the web: a Lyrics button on the Now Playing screen, timed lyrics follow the song with the current line lit, and choosing a line jumps there.
- A track by someone other than the album's artist (a duet, a compilation) shows its own artist under its title, on the web and in the apps, and the player names them. Albums tagged as compilations without an album artist are filed under Various Artists rather than split across their tracks' artists. Tracks already in a library pick this up when their files are next added.

### Added
- Siri: "Shuffle Family Guy in Flexarr" plays a show's episodes in a random order, here or on the Apple TV ("… on the living room TV"); also in the Shortcuts app, and for assistants through the play tool's `shuffle` flag.

### Changed
- Apple TV: Settings has left the tab bar. The profile picture in the corner now opens a small menu with Switch profile and Settings, so the bar stays short as libraries and Now Playing come and go.

### Fixed
- Shows named with a year by TheTVDB and Sonarr ("Archer (2009)") now carry the year in their year field instead of their title, so Siri, search and the shelves say "Archer". Existing titles are put right by a scan with metadata refresh.
- Apple TV: Now Playing's Up next lists the whole queue in a list that scrolls, instead of six rows with the last cut off at the bottom of the screen.

## 0.22.0 · 25 October 2026

### Music on Apple TV, iPhone and iPad
- Music libraries open in the apps: artists (with their pictures), albums, tracks and your playlists, with Play and Shuffle on every artist, album and playlist, and the Home rows for music (Recently played, Most played, More from artists you play, Your playlists).
- A queue player: next and previous, seek, shuffle and repeat; one Now Playing screen on Apple TV (its own tab while music plays, play/pause from anywhere on the remote) and a mini-player above the tab bar on iPhone and iPad that opens the Now Playing sheet with cover, scrubber, controls and the queue.
- The lock screen, Control Center and a watch control the music; AirPlay from the Now Playing sheet; playing a film pauses the music and the remote goes back to it afterwards.

### Albums by kind
- With Lidarr connected, an artist's page shelves albums into Albums, EPs and singles, Live and compilations, and Other, and an album page says "EP" or "Live" before its year.

### Fixed
- Music no longer appears in Continue Watching or as the featured title on Home (a half-played track belongs to music's own Recently played row). On Apple TV, a Play button on an artist or album in a row plays them rather than opening their page.
- Turning subtitles off (or picking a track) in the Apple TV, iPhone and web players is now remembered for the title and its show: the next sitting and the next episode start the way you left them, instead of the server's first choice coming back. Forced subtitles the server puts on by itself no longer count as a preference that turns the full subtitles on next time.
- Subtitles played through the engine on Apple TV and iPhone no longer pile up on screen: each line goes when its time is up, instead of staying under the next ones.

## 0.21.1 · 25 October 2026

### Fixed: the iPhone and iPad apps away from home
- Connected at home, the app only ever knew the server's home address, so away from home it tried that and sat on its spinner, Tailscale or not. The server now tells the apps its Tailscale address (once remote access is on in Settings › Remote access), and the app keeps it beside the home one: when the home address can't be reached, requests go over Tailscale, and while away the home address is tried again every few minutes so the app comes back to it. Nothing to set up on the device beyond having Tailscale connected; Settings › Server shows both addresses and which one is in use. Apps already connected pick the address up on their next launch.

## 0.21.0 · 25 October 2026

### Music on the web: a queue, playlists, lyrics and discovery
- A Spotify-style queue: Play next and Add to queue on tracks and albums, a queue panel above the now-playing bar with drag or arrow reordering, remove, clear and skip-to; the bar stays with you on music pages, links its cover, title and artist to their pages, and the queue, track and position survive a reload (coming back paused).
- Playlists, per profile: a Playlists page and a page for each playlist with Play, Shuffle, drag-to-reorder, rename and delete, a cover, Add to playlist in track, album and artist menus, and a Your playlists row on Home.
- Lyrics: a Lyrics panel under an album's tracklist for the track playing, from .lrc or .txt sidecars or the file's own tags; timed lyrics highlight the line being sung and clicking a line seeks there.
- Discovery: Recently played, Most played and More from artists you play rows on Home (movable or off in Settings, like any row) and in a music library's Browse view, with New albums; Artist radio, a station of about fifty tracks seeded from an artist and the artists sharing their genres; search finds albums and tracks, with a play button on each track.
- A play button appears on an artist's or album's artwork on hover, playing their tracks.
- Near-gapless playback: the next track is loaded into a second player before the current one ends, so the switch takes a few milliseconds; an optional crossfade (2 to 12 seconds) in Settings › Playback.
- Normalise volume (on by default in Settings › Playback): ReplayGain and Opus R128 tags in the files level the loudness between tracks and albums.

### Siri: "Play the next episode of Curb Your Enthusiasm in Flexarr"
- On iPhone and iPad, Siri plays a film or the next episode of a show by name ("play the next *Traitors* in Flexarr", "watch *Heat* in Flexarr"), picks up Continue Watching ("continue watching in Flexarr"), pauses, resumes and stops ("pause Flexarr"), and searches ("search for *Fargo* in Flexarr"). The app's name has to be in the phrase. Siri learns your library's titles when the app signs in.
- Settings › Siri on iPhone and iPad chooses where Siri plays: this device, or an Apple TV with Flexarr open; or name a device as you ask ("… on the living room TV"). An Apple TV that isn't listening gets the command when Flexarr is opened on it within two minutes.
- The same actions are in the Shortcuts app, for automations (wake the Apple TV, open Flexarr on it, play).
- The Apple TV app carries the same intents for the Siri Remote, though whether tvOS passes a third-party app such requests is still to be confirmed on a real Apple TV.

### Play on another device, and an assistant's way in (MCP)
- An Apple TV, iPhone or iPad with Flexarr open can be told what to play from elsewhere: the server lists the devices signed in (`GET /api/v1/devices`, with whether each is listening and what it's playing) and takes `POST /api/v1/devices/{id}/play` with a title's id (a show's plays the episode that device's profile is up to), and `pause`, `resume` and `stop`. A command to a device that isn't listening waits two minutes for Flexarr to be opened on it.
- Flexarr is an MCP server at `/api/v1/mcp` (sign in with the API key as `X-Api-Key`, or `?apikey=`): an assistant such as Claude can search the library, see Continue Watching and what's playing on every screen, play a title on a device, pause, resume and stop it, and mark things watched.

## 0.20.1 · 25 October 2026

### HDR10, HLG and Dolby Vision 7 and 8 play as they are on Apple TV
- A copied HDR stream was refused by the Apple TV at the playlist ("unsupported URL"), so HDR10, HLG and Dolby Vision 7 and 8 were converted to SDR unless Play files directly was on. Two things were wrong on the server's side: the HEVC codec string in the playlist was written from a template rather than read off the file's own configuration record, and that record was copied into the stream with its SEI messages (x265's settings blob among them), which the Apple TV won't take for HDR. The string is now derived from the record (with the declared level capped at 5.1, which the Apple TV also insists on) and the record is cut down to its parameter sets, so a display showing HDR10 or HLG gets the original picture: HDR10 and HLG as they are, Dolby Vision 8.1 with its metadata for a Dolby Vision display or as HDR10 otherwise, and Dolby Vision 7 as its HDR10 base layer.

### Music from Lidarr
- With Lidarr connected (Settings › Connections), artists and albums take their names, years, overviews and artwork from it: the artist's own picture rather than an album cover, and every album's cover even when the files carry none. Tags remain the fallback, and the tags' spelling is kept as the original title.
- On the web, an artist's page has Play and Shuffle for their whole catalogue (albums oldest first, then discs and tracks); the album page's Shuffle is a proper shuffle.

### Settings
- **Play files directly** is on by default on Apple TV, iPhone and iPad (anyone who turned it off stays off). Its wording and the Apple TV Settings page are tidied: a Server card and a Playback card, with each explanation under its control.
- The skip amount is no longer a setting on Apple TV (clicking the remote's edges always skips 30 seconds); iPhone and iPad keep the choice.

### Fixed
- On Apple TV, the ring around the profile picture in the tab bar sat too high on the picture.
- On Apple TV, opening "Who's watching?" from the tab bar with two profiles left the remote nowhere to move, since the profile already watching was disabled; it's a stop again, and choosing it just closes the picker.
- Skipping back or forward moved the picture but the timeline's head waited for the seek to land, and a second click measured from where the picture still was; the head now moves at once and clicks add up.

## 0.20.0 · 25 October 2026

### Our own player on Apple TV, iPhone and iPad
- Flexarr draws its own player now instead of Apple's: previous and next episode buttons (shuffle included), skip back and forward by a chosen amount (30 seconds unless Settings says 10 or 15), play/pause, a timeline with the intro and credits shaded and preview thumbnails while scrubbing, and menus for audio, subtitles (with timing and size inside) and playback speed. The title, episode and what's playing (resolution, sound, original or converted) sit in the corners; the controls sit on clear glass and fade after a few seconds of playing.
- On Apple TV, the timeline takes the remote's swipes, clicking the remote's edges skips, holding an edge scans at 2× (a minute of video a second; each click doubles it to 4, 8 and 16×, the other edge turns it round, Select lands), Menu hides the controls and then closes, and the Skip Intro / Next Episode pill takes focus when it appears. On iPhone and iPad, a tap shows or hides the controls, two taps at the edges skip 10 seconds, AirPlay and Picture in Picture are in the top corner, and the lock screen, Control Center and a paired watch can play, pause, skip and move between episodes.
- The audio track can be changed on a server stream too (the stream restarts where it was with the new track).
- **Play files directly** now plays every file on the device: what the hardware can't decode (AV1, VC-1, MPEG-2, XviD and the like) is decoded in software, with the file's subtitles drawn by Flexarr. It no longer falls back to the server for those.
- The server tells the apps which episode comes before the one playing, for the Previous Episode button.

### Fixed
- The AirPlay button on iPhone and iPad showed the audio AirPlay symbol rather than the video one.
- On the Apple TV Home screen, pressing down from the tab bar went to a poster in Continue Watching rather than Play on the featured title.

## 0.19.0 · 26 October 2026

### Play files directly on Apple TV, iPhone and iPad (experimental)
- A new switch in the app's Settings, **Play files directly**, plays each file as it is on the device instead of a stream from the server: the device demuxes it and decodes in hardware, so every container plays with its picture untouched, HDR10, HLG and Dolby Vision included, and the server does nothing but send bytes. Built on [AetherEngine](https://github.com/superuser404notfound/AetherEngine).
- Apple's player stays over the top: the same scrubbing, menus, Skip Intro, countdown and progress. The file's audio tracks and its picture subtitles (PGS, DVB) get menus of their own in the transport bar on Apple TV, with picture subtitles drawn over the video.
- **Lossless surround**, a second switch, sends TrueHD, DTS-HD and FLAC soundtracks as multichannel PCM over HDMI for a receiver or eARC soundbar that takes it. Off, they're sent as Dolby Digital Plus, which anything plays.
- Files the device can't decode in hardware (AVI, AV1 on older models, interlaced broadcasts) are converted by the server as before, and so is anything the engine can't open. Remote viewing with a quality limit and downloads are unaffected.
- Off by default. The apps are about 11 MB bigger.

### Fixed: AVI and other old formats wouldn't convert on a Mac
- With hardware acceleration on a Mac, converting a file whose video the GPU can't decode (AVI's MPEG-4 and XviD, VC-1, and the like) failed before the first frame, so the player sat on its spinner. Those files are now decoded in software and still encoded in hardware.

## 0.18.1 · 25 October 2026

### Fixed: the next-episode countdown during an episode's opening titles
- An episode whose chapters name its opening titles "Credits" (Peacemaker, Luther) was taken to be ending there, so with Skip credits on, the countdown to the next episode started during the intro. Opening credits early in an episode are now an intro to skip; only credits near the end move on to the next episode. Affected episodes are re-analysed.

## 0.18.0 · 25 October 2026

### Apple TV, iPhone and iPad play the original video
- MKV files with H.264 or HEVC video are no longer re-encoded for Apple devices: the server repackages the original picture into the stream, cut at the file's own keyframes, with almost no work for the machine running Flexarr. Starting and seeking stay instant.
- Dolby Vision profile 5 plays as Dolby Vision on a Dolby Vision display. HDR10, HLG and Dolby Vision profiles 7 and 8 are still converted for now: Apple TV refuses a copied HDR10 stream for a reason still being worked out.
- MKV keyframe indexes are read in milliseconds; other files are indexed in the background and play repackaged from the next time.

### Fixed: streams that wouldn't start while another was paused
- On a Mac, a stream that had got well ahead of its viewer was paused, and while it was, nothing else could start: another screen's stream, the next episode getting ready, a download's conversion, or your own stream after a jump. The player sat on its spinner or said "Couldn't play this". ffmpeg now paces itself (three minutes ahead, then real time) and is never paused.

## 0.17.1 · 25 October 2026

### Changed: Top Shelf on Apple TV
- The Top Shelf shows Continue Watching as a row of posters, the show's for an episode, each with a bar for how far through it you are and the episode underneath. Select one to open it, or press Play to carry on.

## 0.17.0 · 25 October 2026

### Dolby Atmos and lossless sound on Apple TV, iPhone and iPad
- Films with Dolby Atmos in Dolby Digital Plus now reach Apple TV with their Atmos intact and signalled, ready for an Atmos receiver, soundbar or HomePods.
- TrueHD, DTS-HD Master Audio and PCM soundtracks, which Apple TV can't play as they are, now arrive as lossless FLAC, up to 7.1, instead of being squeezed into 5.1 AAC. Plain DTS is decoded with nothing more lost on the way.
- Over a connection with a quality limit (watching away from home, say), the sound is compressed as before.
- This needs the Flexarr 0.17 app; older apps and the web player stream as they did.

### Top Shelf on Apple TV
- With Flexarr in the top row of the Apple TV Home screen, the Top Shelf shows what you're watching: big artwork for each title in Continue Watching, ready to play or open.

## 0.16.0 · 25 October 2026

### Subtitle timing and size
- Subtitles that come too early or too late can be moved to match the speech: in the web player's subtitles menu (a quarter of a second at a time), or on Apple TV from the subtitles button in the player's bar. Each film or episode remembers its own.
- Choose how big subtitles are, **Small**, **Standard**, **Large** or **Extra large**: in Settings › Playback on the web, Settings on iPhone and iPad, or the player on the web and Apple TV. Each profile has its own, on every device.

### Changed on iPhone and iPad
- Opening Search puts you straight in the search field with the keyboard up.

## 0.15.3 · 25 October 2026

### Fixed on iPhone and iPad
- Search shows its search field straight away, without pulling the page down first.

## 0.15.2 · 25 October 2026

### Changed on iPhone and iPad
- **Download** starts straight away, with no question about size. Choose the size once in Settings › Downloads: **Automatic (720p)**, **Original** or **Small (480p)**. A title whose original won't play on the phone comes at 1080p instead.
- While a download's on its way, its button shows how far it's got; tap it to stop or remove the download.
- On a title's page, **Play** or **Resume** has a line to itself, so it no longer squeezes onto two lines. Start over, Download, Watched and Show sit underneath, each with its name.

## 0.15.1 · 25 October 2026

### Fixed: resuming on Apple TV took ages
- Picking up where you left off on Apple TV could sit on the loading spinner for half a minute or more, because the stream was got ready from the beginning first, then again from where you'd got to. It now starts from where you left off straight away (a couple of seconds). iPhone and iPad resume faster too.

## 0.15.0 · 25 October 2026

### Downloads on iPhone and iPad
- Download films and episodes to watch with no connection: tap **Download** on a title's page and choose a size, **Original**, **High (1080p)**, **Medium (720p)** or **Small (480p)**, each with about how much space it takes.
- Your server gets each download ready first, quietly, and never while someone's watching. Downloads carry on with the app closed and pick up where they left off.
- A new **Downloads** tab plays them anywhere, with Skip Intro and the countdown to the next episode. What you watch offline is sent to your server when you're back online.
- Once an episode's downloaded, the next one downloads too, on Wi-Fi. Episodes are deleted a day after you finish them. Turn this off in Settings › Downloads.
- Signing out deletes this device's downloads.

## 0.14.1 · 25 October 2026

### Fixed: Settings stuck on "Loading…"
- When the server couldn't be reached (while it restarts, say), Settings › Playback, Connections and Server sat on "Loading…" for good. They now say what went wrong, with **Try again**.

## 0.14.0 · 25 October 2026

### The next episode starts straight away
- While an episode's credits play, Flexarr gets the next one ready, so when the countdown ends (or you press Next) it starts at once instead of after a few seconds of loading. On the web, iPhone, iPad and Apple TV.
- It never takes a screen away from anyone: if the server is already busy playing elsewhere, the next episode just starts the usual way.

## 0.13.1 · 24 October 2026

### Changed
- The countdown says **Next episode in…** when shuffling too, rather than calling it a random one.

### Fixed: a blank card in Continue Watching
- When an episode's still couldn't be fetched, its card stayed blank. It now shows the show's backdrop instead.

## 0.13.0 · 24 October 2026

### Getting ready for the App Store
- The iPhone and iPad app is on its way to the App Store, with a privacy policy at flexarr.io/privacy: Flexarr collects no data.
- A server that only listens on this computer (for example, one published with Tailscale Funnel) no longer shows up in other devices' lists of servers on the home network, where it couldn't be reached anyway.

## 0.13.0 · 24 October 2026

### Shuffle a show
- **Shuffle** on a show's page plays a random episode, then another, and another, until you stop. On the web and on iPhone and iPad.

### Auto-play, and skipping the boring bits
- When an episode finishes, a five-second countdown starts the next one. **Cancel** stops it.
- New choices for each profile: **Auto-play the next episode** (on to start with), **Skip intros**, **Skip recaps** and **Skip credits**. Skip credits moves on to the next episode as the credits start.
- Change them in **Settings › Playback**, in the player's quality menu on the web, or in **Settings** on iPhone and iPad. They follow the profile to every device, the Apple TV included.

## 0.12.1 · 24 October 2026

### Fixed: subtitles coming back on after skipping ahead
- On iPhone, iPad and Apple TV, subtitles you've turned off stay off when you drag along the timeline. Before, the player turned them back on each time it landed somewhere new, especially with the sound muted.
- Subtitles start the way your profile likes them (or off), rather than however the device guesses from its language. Turning them off carries on to the next episode.

### iPhone and iPad
- The Flexarr icon now stands in for the house on the Home tab, and the logo in the top left corner has gone.

## 0.12.0 · 24 October 2026

### Flexarr for iPhone and iPad
- A new app for iPhone and iPad, alongside the Apple TV app: Home with Continue Watching and the rows you've set up, your libraries, search, title pages with seasons and episodes, and profiles with their PINs.
- Films and episodes resume where you left off, skip intros and recaps with a tap, and move on to the next episode. They keep playing in Picture in Picture, over AirPlay and with the screen locked.
- It finds your server on the network by itself. Approve the code it shows in Safari on the same phone, or in **Settings › Connect a TV** on any device signed in to Flexarr, or type the server's address and API key.
- It installs from Xcode onto your own device for now: see the README.

## 0.11.0 · 24 October 2026

### A tidier Server page in Settings
- **API key:** the key sits in a field as dots, with an eye to show it and **Copy** once it's showing. There's no extra step to confirm first, unless the main profile has a PIN; then the eye asks for it.
- **Signed-in browsers and TVs:** each one gets an icon and a single line saying who, where and when it was last used. The date it signed in and its address are on hover, and an address from the internet is always shown. **Sign out every other browser and TV** sits at the bottom, in red.
- **Webhooks:** one line per app, with its logo, its address cut to fit (Copy still takes all of it) and **Copy**. The Docker tip and **Make a new secret** sit underneath.

## 0.10.0 · 24 October 2026

### Logos and links in Settings
- **Settings › Connections** shows each app's logo (Sonarr, Radarr, Lidarr and Seerr) and an **Open** link that opens the app in a new tab. An app set up as `localhost` opens on the same address you reached Flexarr on.
- **Settings › Libraries** shows each library's icon (films, TV or music) beside its name.
- **Home and Browse** in Settings is now called **Customise display**.

### Tidier buttons
- Buttons always keep their label centred.
- On **Libraries** and **Profiles** in Settings, a card's buttons sit side by side, each as wide as its label, rather than stacked at different widths.

## 0.9.2 · 24 October 2026

### Fixed: a profile shown twice while editing it
- In **Settings › Profiles**, **Edit** now opens the form in place of that profile, rather than above the list while the profile is still listed underneath.

## 0.9.1 · 24 October 2026

### Settings without the main sidebar
- **Settings** no longer shows the main sidebar next to its own list of sections. The Flexarr logo at the top left takes you back home.

### Fixed: cramped spacing
- In **Discover** search results, the posters no longer touch the **Shows** and **Films** headings above them.
- In **Settings › Connections**, the Sonarr and Radarr cards have space between them again.

## 0.9.0 · 24 October 2026

### A sidebar for your libraries
- On the web, your libraries are now listed down a sidebar, under **Home**, on the left instead of across the top, so the bar no longer gets crowded when you have lots of them. **Collections**, **Discover** and **Coming soon** sit under them, and the list scrolls on its own if it gets long.
- **Home** is at the top of the sidebar; the Flexarr logo above it takes you home too.
- **Search**, **Settings** and your profile picture stay at the top right of the page.
- **Collapse sidebar** at the bottom of it shrinks it to a strip of icons (hover one to see its name). The web app remembers your choice, and starts as the strip on narrower windows.
- On phones, the ☰ button at the top left slides the sidebar in, replacing the tab bar along the bottom.

## 0.8.0 · 24 October 2026

### Version numbers
- Flexarr now has version numbers. This is **0.8.0**; earlier changes below are grouped into the versions they arrived in, 0.1.0 to 0.7.0.
- **Settings › Changelog** says which version you're running, and each version is tagged on GitHub.

### Your profile picture on Apple TV
- The current profile's picture sits in the top right corner, level with the tab bar (press right from the last tab to reach it), replacing its name at the end of the tab bar. Open it to switch.

### Fixed: a screen kept a stream that had stopped
- When several screens on one profile started watching at the same moment and the server was full, one could be left with a stream that had already been stopped for another screen, instead of being told why.

### Tidier buttons on a film's or show's page
- The buttons fit on one line again: **Play**, **Trailer** and **Mark as watched**, then **⋯** for the rest: **Play from the start**, **Add to collection**, **Fix match** and **Delete**.

### Fix match
- A wrong match can now be fixed by hand: **Fix match** on a film's or show's page (admins only) searches Sonarr or Radarr. Pick the right one and Flexarr keeps that choice through every refresh.
- Whatever you pick is managed by Sonarr or Radarr. If they don't have it yet, it's added from its existing folder, unmonitored and without a search, so nothing is downloaded. If they already use the folder for a different title, Flexarr says so and leaves it to you to change it there.
- The dialog shows the full path of the film's files (or the show's folder), so you can see what's being matched.
- **Match automatically again** in the same dialog undoes the choice.
- **Settings › Library health** has a new **Check these matches** list: films and shows Sonarr and Radarr don't manage, whose details came from searching for the folder's name. **Missing artwork** rows get **Fix match** too.
- **Ignore** on a row in Check these matches says the match is right: it leaves the list and stays as it is. **Match automatically again** in Fix match undoes it.

### Delete titles Sonarr and Radarr don't manage
- **Delete** used to refuse a film or show that Sonarr or Radarr don't manage. Now Flexarr deletes its video files from disk itself, along with any folders that leaves empty, but never a library's own folder or anything outside it.
- The dialog checks first, says whether Sonarr, Radarr or Flexarr will do the deleting, and lists the files when it's Flexarr.

### Fixed: shows matched to the wrong title by a search
- Shows and films that Sonarr and Radarr didn't have were matched by searching for the folder's name and taking the first result, so *Shōgun* (2024) came up as *Shogun* (1980). The search now prefers a result with exactly the same title, accents included.
- A title found by search was then left alone for a week. Now it's checked against Sonarr and Radarr every day, and straight away when they tell Flexarr they've added it, so it switches to their match.

## 0.7.0 · 24 October 2026

### Fourth pass: clearer screens, and fixes found by a UX review
- **Apple TV:** if it's signed out from the web, it goes back to the connect screen with a new code instead of getting stuck on an error. If it can't find your server it tells you what to check, a replaced connect code is marked **New code**, and posters the server was too busy for appear a few seconds later.
- **Another screen took over:** Flexarr says so plainly and offers **Watch here instead**, which tells you the other screen will stop. When the server is busy, the message says so in plain words and **Try again** no longer stops anyone else.
- **PIN pad:** it has a **Delete** key, Escape takes you back, and on a phone it no longer sits under the phone's keyboard. It shows "Checking…", counts down after too many wrong PINs, and for the main profile offers the API key instead.
- **Profiles:** editing one profile and then another no longer saves the first one's settings (such as hidden libraries) onto the second. The form asks for a new PIN twice, names each colour and gives new profiles a colour of their own.
- **Getting back to the main profile:** Settings on another profile has a **Switch to the main profile** button that brings you back. Any profile can sign a browser out from the profile menu, and the sign-in page explains where to get the key in plain words.
- **Server settings:** making a new key says how many browsers and TVs were signed out, with **Copy** and **Hide**. Signed-in browsers and TVs can be renamed, repeats are grouped, and you can sign out every other one at once.
- **Connecting a TV:** the code is shown large, **Don't allow** makes the TV show a new code, and another profile gets a button to the main profile and back.
- **Library health:** folders on hold use clearer wording ("Remove 4 films from Films?"), Escape closes the dialog, and the score card mentions them. The score no longer drops for missing artwork when Radarr or Sonarr isn't connected.
- **Libraries:** going back puts keyboard focus on the title you opened. The A–Z letters are bigger, grey out letters with no titles and show "Loading…" for a far-off letter, and phones get a **Jump to…** picker.
- **Security:** connecting more TVs or signing in more browsers no longer gives more guesses at the main profile's PIN, at most ten TVs can be connected an hour, and a browser signed in with the main PIN over Tailscale only works for that Tailscale account.
- **Reliability:** an interrupted deploy no longer leaves a server that won't start, one broken artwork download no longer stops a metadata refresh, and posters that can't be found come back straight away.
- On phones the bottom tab bar fades at the edge to show it scrolls, and Home says "Latest unwatched films".

### Third pass: sign-in, streams and libraries
- Away from home over Tailscale, you can now get to Settings by choosing the main profile with its PIN, from **Switch profile** or from the Settings page. That browser then stays signed in, shows under signed-in browsers, can be signed out there, and is signed out after two weeks unused or when the main PIN changes. Browsers no longer keep a reusable key for the main profile; if an earlier version stored one, you'll be asked for the PIN again (or tap **Not now**).
- Changing or removing the main profile's PIN now asks for the current PIN. If you've forgotten it, you can use the API key instead.
- Wrong-PIN lockouts are now per device, so someone else's guesses on a phone or tablet sharing your Tailscale account don't lock you out. Repeated guessing over days is locked out sooner.
- Several screens on the same profile can now watch at once while the server has room. When it's full and someone starts another, the screen that has to give way says why, and screens no longer knock each other off in turn.
- Moving a film or show to a new folder no longer slows scans: its watch history and collections move across once, in a fraction of a second.
- When Radarr or Sonarr delete one title while a library drive looks disconnected, only that title is hidden; the rest of the folder stays on hold. **Confirm removal** only approves the numbers you saw, and asks you to check again if a scan has found something different.
- A newly imported film or show gets its details from Radarr or Sonarr straight away, without fetching the whole library, and Coming soon and Downloads update right after a download finishes.
- Leaving a library's full list before it finished loading, then pressing Back, now loads it again instead of showing a blank page. A small library shows titles added or removed while you were away, a deleted title doesn't come back, and keyboard focus returns to the title you opened.
- On Apple TV, coming back to a library you'd scrolled far into (more than 500 titles) keeps the whole list and your place. Pressing Back while a TV finishes connecting no longer leaves an unused sign-in behind.
- Scrolling quickly past lots of new posters no longer makes the ones you stop on wait behind the rest, and a poster the server was too busy for loads a few seconds later.
- Deploys now keep the server's ASP.NET Core runtime on the latest security patch instead of the version first installed.

### Sign-in and profiles, second pass
- Wrong PIN guesses lock out only the device guessing. Nobody can lock you out of the main profile anymore.
- Over Tailscale, changing settings now takes the main profile's PIN, or signing that browser in with the API key, once. Watching works as before.
- Showing or replacing the API key asks for the main profile's PIN (or a confirmation if it has none). Replacing it can also sign out every other browser and TV, and new sign-ins are marked **New**.
- You can replace the webhook secret from **Settings › Server**.
- If a browser's chosen profile stops being valid (after a key or PIN change), Flexarr asks who's watching again instead of quietly using the main profile.
- Pairing a TV is safer, and the approval screen shows its code and address prominently.
- A damaged or unreadable list of sign-ins no longer stops browsers and TVs signing in, and long-unused browsers are cleaned up.
- The Apple TV keeps its saved key if the Keychain can't be written, and retries connecting right after you approve it.
- Browsers signed in by versions before per-device sign-ins keep working for 30 days, then need to sign in again.
- Settings explains what "Only away from home" trusts, and what a reverse proxy on the Mac must send. A new config option, `loopbackNeedsForwarding`, makes such a proxy safe.
- Artwork for things not in your library (Coming soon, downloads, requests, collections) can now only be loaded through links Flexarr hands out, so nobody else can use your server to download images.

### Library safety, second pass
- **Library health** now lists folders Flexarr is keeping on hold because they looked unmounted or cleared out. If you really emptied a folder, choose **Confirm removal** and its titles go.
- A folder where most files vanished at once now goes through by itself after a day of scans finding the same thing. An empty folder still waits for you to confirm, or for Radarr/Sonarr to say they deleted it.
- Watch history and collections now follow a film or show when Radarr or Sonarr rename its folder, or when it comes back up to 30 days after it was removed.
- Deleting an episode no longer takes a briefly missing sibling episode, and its watch history, with it.
- A film whose file is mid-upgrade no longer drops out of its franchise or shows up as one to request.
- A malformed webhook can no longer stop the server.

### Playback and speed, second pass
- Two TVs or browsers on the same profile can now watch the same title at once without stopping each other.
- When the server is already converting as many videos as it allows, the web player and Apple TV say the server is busy instead of retrying and then reporting a stopped stream. One profile can no longer take every conversion slot: starting another ends its oldest one.
- The Apple TV's Home, library and detail screens pick up changes made elsewhere (watching on the web, a new download) after a minute, or when you come back to the app, and keep your place.
- Going Back from a title to a library's full list returns you to the same spot, even after marking something watched or watching it, and the ticks are up to date. Searching or re-sorting it no longer jumps the page, and letter jumps land on the right row.
- A show's page opens faster, Settings › Libraries no longer reloads every 2 seconds during a scan, and a request the server never answers fails after 30 seconds instead of loading forever.
- A just-downloaded episode or film no longer shows as "on its way" in Coming soon and Downloads for a couple of minutes, and collection suggestions update straight away when a library is hidden from a profile.
- Artwork scrolled past on the Apple TV keeps loading in the background, and a slow artwork site can no longer hold up a metadata refresh.
- Installing on a Mac now checks the .NET runtime download against the checksum Microsoft publishes.

### Sign-ins of your own, for every browser and TV
- Each browser and Apple TV now has a sign-in of its own. **Settings › Server** lists them, with **Sign out** for any one: a lost TV or a shared laptop, without changing the API key. Browsers you're already signed in on stay signed in.
- Apple TVs no longer keep the server's API key. One that connects, or was set up before, swaps it for its own token. Signing out on the TV ends that token on the server too.
- **Make a new key** in Settings › Server replaces the API key without signing out your browsers and TVs.
- Only the main profile can change settings, connect TVs or delete media, even on a browser or TV someone signed in earlier. To change settings again, switch back to the main profile (with its PIN).
- Wrong PINs lock the profile for a while, longer each time.
- TVs can only ask to connect from your home network or over Tailscale. The approval page shows where the request came from and warns if it isn't your home network.
- Sonarr, Radarr and Lidarr webhooks use their own secret instead of the API key (Settings › Server shows the new addresses). Old webhook addresses keep working.
- Other websites can no longer use your browser to change things on Flexarr.
- On a reverse proxy in Docker or on another computer, visitors now have to sign in instead of counting as your home network. List the proxy in `trustedProxies` in config.json.
- Subtitle names taken from inside media files can no longer tamper with a stream.

### Your library and watch history are safer
- If a library drive or network share hasn't mounted when Flexarr scans, nothing is removed: your library and every profile's watch history are kept until it comes back.
- Titles whose files disappear are hidden rather than deleted, and come back with their watch history and collections if the files return within a day.
- Upgrading a film or episode in Radarr or Sonarr no longer resets its watched status.
- Folders with accented names no longer show up as a second copy of a series after a Sonarr import.
- New episodes get their real titles and descriptions as soon as Sonarr imports them.
- A slow or unresponsive Radarr, Sonarr or artwork server can no longer shut Flexarr down.

### Playback
- Resuming a video after a long pause now carries on where you left off, instead of failing.
- On Apple TV, if a stream stops (a server restart, say), playback picks back up where it was instead of closing the player.
- The server converts at most 3 videos at once by default (Transcoding › MaxConcurrentTranscodes). Beyond that, the player says the server is busy instead of slowing everyone down.
- Switching audio tracks or retrying no longer leaves the old conversion running in the background.
- Up Next no longer jumps to the next special after you watch one mid-season; it carries on with the regular episodes. Daily shows with two episodes on the same day no longer skip the second.
- The player loads faster and runs more smoothly, and switching titles quickly can no longer start the wrong one.

### Faster everywhere
- Home and library pages load faster, and a slow or offline Sonarr/Radarr no longer holds Home up for long.
- The Collections page opens much faster with many film series.
- The library's All view keeps your place: scans and marking things watched no longer throw you back to the first 200 titles, and going back to it returns you to where you were scrolled. When a scan adds titles to a big library, a **Refresh** button appears.
- Jumping to a letter in a large library is much faster.
- Pages load faster when you go back and forth, download less data, and Flexarr stops checking the server from tabs you aren't looking at.
- Featured backdrops and posters download at the size your screen needs, and the artwork cache keeps itself under 4 GB.
- Scans after an import are faster, and files that can't be read are no longer re-checked on every scan.
- On Apple TV, returning from a title's page keeps your place in the library instead of jumping back to the top.

## 0.6.0 · 24 October 2026

### Profiles on Apple TV
- When your household has more than one profile, the Apple TV asks **Who's watching?** the first time it connects, and remembers the answer.
- The current profile's name sits at the right end of the tab bar. Open it to switch; with two profiles the other person is already highlighted, so it's one press.
- A profile with a PIN asks for it on an on-screen keypad.

### Collections
- A new **Collections** page. Make your own collections and add films and shows from a card's ⋯ menu or a title's page (**Add to collection**). Drag posters to put them in order.
- **Smart collections** fill themselves from rules (type, genre, years or "this year", rating, watched or not, recently added, words in the title or description) and keep up to date, e.g. *Top 10 shows this year*.
- **Film series** come from Radarr automatically: every series with two or more of its films in your library (James Bond, Back to the Future…), in release order. Films you don't have yet are shown greyed out, with **Request**. Hide a series you don't want and it stays hidden.
- **Suggestions from your library**: directors and actors you have plenty of, genres by decade, the season (Halloween, Christmas) and the year's best. One click adds one.
- Collections are for the whole household (made by the main profile) or just for you. Profiles kept out of a library don't see its titles in any collection.
- **Show on Home** puts a collection on Home as a row, which you can move in **Settings › Home**.

### Fixed: "The stream stopped" after a server restart
- A converted stream lives on the server, so restarting or upgrading the server mid-film ended it, and the next seek (Skip intro, say) showed "The stream stopped". The web player now asks for a fresh stream from the same spot and carries on, retrying for up to 15 seconds while the server comes back. It only says the stream stopped if it stops again within a minute.

## 0.5.0 · 24 October 2026

### Security fixes
- The web app no longer keeps your API key in the browser. Signing in now gets you a session cookie that scripts can't read. A key saved by an earlier version is swapped for one on your next visit, and changing the API key signs every browser out. A wrong key now says so.
- Plex import only reads Plex's own database file (`com.plexapp.plugins.library.db`) when you give it a path, not any file on the server.

### Connect an Apple TV without typing
- The server announces itself on your home network, and the Apple TV lists it: pick it with the remote.
- The TV then shows a QR code and a short code. Scan it with your phone (or enter the code in **Settings › Connect a TV** on any device signed in as the main profile) and tap **Allow**; the TV signs itself in. Codes last ten minutes.
- Typing an address and API key is still there, under **Enter an address instead**.
- A phone that's never signed in to Flexarr, opening a TV's QR code, is told why it's asked for the API key (once), and how to approve from a signed-in computer instead.
- The Apple TV app has the new logo: the icon is the three bars, and the Top Shelf shows them beside the name.

### Apple TV install
- `make apple-install` builds the Apple TV app and installs it on a paired Apple TV in one step (see the README). With a free Apple ID, run it again every 7 days.

## 0.4.0 · 24 October 2026

### Better TV file name reading (thanks, LetMeSleep8h)
- Anime-style absolute episode numbers are understood ("One Piece - 1015", "Cowboy Bebop - 26").
- Scene-style names spelled with dots get readable episode titles, and titles that really contain dots ("S.O.B.s", "WUPHF.com") are no longer dropped.

### Fixed: Discover search only found films
- Search, Discover, Coming soon and requests hid every new show from a profile kept out of *any* TV library (yours hides one). They now hide a kind of title only when the profile can't see any library of that kind.

### Search everything on Discover
- A search box on Discover finds any film or show, not just what you have. Titles in your library are marked and open as usual; anything else opens its details with **Request**.
- Results are split into Shows and Films, and searching waits until you pause typing.
- The profile menu closes when you click anywhere else (or press Escape).

### Quicker profile switching
- With two profiles, the profile menu says **Switch to …** (or whoever) and switches straight away, unless that profile has a PIN.

### Spare copies and phone fixes
- Fixed: Remove spare copies skipped titles whose two copies were identical; the copy Sonarr or Radarr use is now kept and the other removed.
- Each copy of a duplicate has **Delete this copy**, for titles where the best copy and the one Sonarr or Radarr use differ (both are kept automatically). Identical copies are labelled as such.
- The removal summary says when titles kept every copy, and why.
- Fixed: on phones, the tab bar jumped up under the header (behind your profile picture) after scrolling; it stays at the bottom, and scrolls sideways if the tabs don't all fit.

### Smaller fixes
- Cards write episodes out in full: "Season 21 | Episode 08", with the episode's name beneath.
- Library health shows when Sonarr or Radarr are already downloading a new copy ("Downloading 45%"), instead of offering another search.

### Library health, redesigned
- A **health score**: the share of films and episodes with no problems, with a breakdown of what's affecting the rest.
- Every problem is a tidy row: poster, title (show, episode number and name for episodes), the file name and what's wrong, with its action on the right.
- **Remove spare copies**, per title or all at once: deletes extra files from disk, always keeping the best copy and the one Sonarr or Radarr use. It asks first and shows progress.

### Fixed: blank screen when playing after an update
- A tab opened before Flexarr was updated could show a blank page when you pressed Play. Updates now keep the previous version's files for a week, and if a page still can't load, Flexarr reloads itself once.

## 0.3.0 · 24 October 2026

### Changelog
- **Settings › Changelog** lists what's changed, newest first.

### Library health check and smaller fixes
- **Run health check** in Settings › Library health looks at every file: anything no longer on disk, empty files, and files that wouldn't read are listed, each with **Search again**.
- In Latest unwatched rows, a show with one unwatched episode plays it straight from the poster.
- The home banner says "Resume Season 04 | Episode 01", like show pages.

### New logo
- Three stacked bars in white, blue and rose, replacing the marquee F (and the original Plex-like play triangle). It's the favicon, the home-screen icon and the mark beside the wordmark.

### Choose what Home and Browse show
- **Settings › Home and Browse**: switch rows on or off and reorder them, for Home and for film and TV libraries' Browse view. Coming soon can be moved or turned off.

### Subtitles sit higher
- Subtitles are lifted off the bottom edge, and rise above the player controls while they're showing.

### Watched is a toggle
- The tick on a film or episode is a switch: click it to mark watched or unwatched. Unwatched titles show a faint tick on hover.

### Delete titles through Sonarr and Radarr
- **Delete** on a film, show or episode page (main profile only) deletes its files through Radarr or Sonarr, and stops them downloading it again, after asking first.

### Links on cards, like Plex
- The text under a card links to each part: an episode's show, its season and the episode itself.
- A **⋯** menu (or right-click) on every card: play, resume, play from the start, mark watched.
- "New in…" rows are now **Latest unwatched movies** and **Latest unwatched shows**, and leave out what you've seen.
- Show and episode pages say "Season 01 | Episode 10".
- Settings › Connections (was "Sonarr and Radarr") shows whether Seerr is connected.
- Fixed: trailers failed with YouTube error 153.
- Fixed: marking a show watched changed when its already-watched episodes were watched.

### Discover: details for titles you don't have
- Clicking something in Discover opens its page: ratings (TMDB, IMDb, Rotten Tomatoes), trailer, cast, director or creator, studio, and similar titles, with **Request**.
- Fixed: "Highly rated, not yet watched" for TV included shows you'd watched.
- Coming soon starts from yesterday.
- The watched tick is easier to see on any poster.
- Fixed: scrolling with the mouse over a Top 10 row moved the row, not the page.

### Coming soon as a calendar
- A row per day, a show's same-day episodes grouped into one entry.
- Titles you don't have open in Sonarr or Radarr; downloads that need attention say which app and link to its queue.

### Library views
- Libraries open on **Browse** (rows for just that library, led by what you're watching) with **All** one click away.

### Profiles
- Profile pictures, including your Plex Home pictures (Settings › Bring over from Plex).
- Choose which libraries each profile can see. Hidden libraries disappear from that profile everywhere: home, search, Discover, Coming soon and requests.
- The home banner leads with what you were last watching.

### Phones
- Rows scroll on their own, with momentum.

### Apple TV
- A tvOS app: home, libraries, search, show and film pages, and playback with skip intro and next episode.

### Remote access with Tailscale
- Use Flexarr away from home through Tailscale, signed in as your Tailscale account, with no ports opened on your router.
- Only the main profile can change settings.

## 0.2.0 · 24 October 2026

### Profiles for the household
- Everyone gets their own Continue Watching, watched history and Up Next, with optional PINs.

## 0.1.0 · 24 October 2026

### Works with Sonarr and Radarr's built-in connection
- Sonarr and Radarr can tell Flexarr about new downloads using their Emby/Jellyfin connection.

### Discover and requests
- Trending and popular titles from Seerr, with one-click requests.

### Player
- Scrubbing previews, subtitles ready in seconds, skip intro and credits.

### Music
- Music libraries with artists, albums and a player that keeps playing as you browse.

### Coming soon, downloads and library health
- What Sonarr and Radarr expect soon, what's downloading, and a library health page (duplicates, unreadable files, missing artwork, SD films to upgrade).

### Plex import
- Bring your watch history and resume points over from Plex Media Server.

### First version
- Scans your film and TV folders, reads artwork and details from Sonarr and Radarr, streams to the browser (transcoding when needed, using the Mac's hardware), and detects intros.
- Runs natively on macOS, and is reachable from other devices on your home network.
