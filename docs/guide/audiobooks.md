---
title: Audiobooks
description: An audiobooks library with chapters, series, authors and narrators, a player with speed, smart rewind, a sleep timer and bookmarks, and books on your phone offline.
---

> **Note**
> Audiobooks arrive in the next release of Flexarr.

Audiobooks are a library like movies, TV and music. Flexarr finds the books in your folders, reads their chapters and details, and plays each book as one, however many files it has. A folder of audiobooks is all it needs.

Books are on the web, iPhone, iPad and the Apple TV. Kids profiles don't see them.

## Adding the library

In **Settings › Libraries**, add a library, choose **Audiobooks**, and pick the folder your books are in.

Flexarr reads these layouts:

```
Author/Title/…                                   a folder of files is one book
Author/Series/1 - Title/…                        series and number from the folders
Author/Series/Vol. 1.5 - 2004 - Title {Narrator}/
Author/Title/CD1/…, CD2/…                        disc folders are parts of one book
Author/Title.m4b                                 single-file books side by side
Author - Title [B0DPXK6Y7B].m4b                  an Audible id in the name
```

- **Files:** m4b, m4a, mp3, aac, flac, ogg, opus and wma. Books protected by Audible (`.aax`, `.aaxc`) can't be played: **Library health** lists them.
- **Order:** files play by disc, then track number, then name, with numbers in names counted as numbers.
- **Details:** Flexarr reads them from files beside the book first (`metadata.opf` from Calibre and other book managers, Audiobookshelf's `metadata.json`, `desc.txt`, `reader.txt`, a cover image), then the files' tags, then the folder names. It never changes your files.
- **Chapters** come from the files themselves, a `.cue` sheet, or one per file. A long book in a single file with none is split into half-hour parts.

## Finding books

The library's front page has **Continue listening**, **Next in series**, **Recently added**, your series and authors, and what you've finished. **All books** lists every book, with filters for what you haven't started, are part way through or have finished, and by narrator, length and language. **Genres** has a tile for each genre with a few of its covers; pick one to see its books. **Series** and **Authors** list those. On the Apple TV, **Browse**, **All books** and **Genres** are at the top, as for movies and shows.

Books you're part way through also show on Home, in **Continue watching or listening** with your movies, shows and podcast episodes. To keep them in their own **Continue listening** row instead, turn off **Books and podcasts in Continue watching** in **Settings › Podcasts & audiobooks** (on the web it's in **Settings › Home & browse**, and on the Apple TV in **Settings › Playback**).

A book's page shows its series ("Book 3 of 7"), authors and narrators, how long it is and how long is left at your speed, its chapters, and more in the series, by the author and read by the narrator. A series' page lists its books in order with the next one to hear picked out. Below them, **Not in your library** shows the books of the series that Audible has and you don't, with their number in it. It's there to know what's missing: books can't be requested.

**Home** can show **Continue listening**, **Next in series** and **New audiobooks**: each profile turns them on or off in **Settings › Home & browse** on the web.

## Listening

- **Speed** goes from 0.5× to 3.5×. Each book remembers its own; new books start at your default.
- **Skip** back and forward by the steps you choose. Headphones, the lock screen and the car use them too.
- **Smart rewind:** after a pause, a book starts a little earlier, more the longer you were away.
- **Sleep timer:** after some minutes or at the end of the chapter. On a phone, shake it to add time.
- **Bookmarks**, with a note if you like, are on the book's page and in the player.
- **Finished:** a book counts as finished in its last two minutes or last 2%, whichever comes first, or when you choose **Mark as finished** on its page. **Start over** goes back to the beginning and keeps the record. Part-way through a book, it asks first. **Mark as unread** forgets your place and that you finished it, as if you'd never started.
- **Across devices:** your place is saved as you listen. After you skip to a chapter or scrub, the new place is saved once you've listened there for 30 seconds, so a tap in your pocket can't lose your place. If another device got further, the player offers to jump there.
- At the end of a book in a series, the player offers the next one.

In the player, the seek bar covers the chapter playing; switch it to **Book** to see the whole book. Time left counts at your speed.

Set your default speed, skip steps and smart rewind in **Settings › Podcasts & audiobooks** on the web, iPhone, iPad or Android, or **Settings › Playback** on the Apple TV. They're your profile's, on every device, and podcasts share them. A book you've set a speed for in the player keeps its own.

## On your phone

**Download** a book on iPhone or iPad to listen without a connection. Your place is sent when you're back online. In **Settings › Downloads**, **Download the next book in a series** fetches the next one when you finish a book, and **Remove books once finished** deletes a book when you've heard it. Both are off to start with. See [Downloads](downloads.md).

The **Continue listening** widget and "Resume listening in Flexarr" with Siri pick up the book you're on. CarPlay will list books too, once Apple approves Flexarr for CarPlay.

## Details from the internet

When a book's files leave gaps, Flexarr fills them from Audible (through the community-run Audnexus service), Apple Books and Open Library. None needs a key. The main profile chooses the **Audible store** (Apple Books uses the same country; it starts from the server's **Country** in **Settings › Overview**) and which sources to use under **Audiobook details** in the web app's **Settings › Libraries**.

Audible's chapters replace guessed ones when they match the book's length. On the web, the main profile can change a book's chapters: open its page, choose **⋯ › Edit chapters…**, rename them or **Shift all by** a few seconds, then **Save**. **Use Audible's** fills them in; **Save** keeps them. **⋯ › Fix match…** finds the right book when Flexarr picked the wrong one.

To fix a book's details yourself, choose **⋯ › Edit…** (it asks for the admin PIN): change its title, authors, narrators, series, genres, description or year. **Locked** keeps your changes when the library is scanned again. Genres that only say it's an audiobook, such as *Audiobook* or *Spoken Word*, are left out.

### Author photos

Each author gets a photo and a short biography. Flexarr looks first for an `author.jpg` or `folder.jpg` in the author's folder, then asks Audible and Open Library, and tries again later for anyone still missing one. A picture in the author's folder wins over anything found online.

If an author has the wrong photo or biography, open their page in the web app and choose **Edit** (it asks for the admin PIN): pick another photo, upload your own, or rewrite the biography. Your changes stay put. Turn off **Locked** to let Flexarr fill in anything that's missing.

## Getting books in

Flexarr doesn't fetch books. Put them in the library's folder, by hand or with whatever app you use, in one of the layouts above. New books show up within a minute of being copied in. On a network share, books added from another computer may wait for the next scan, every 12 hours, or use the library's scan button (⟳) in **Settings › Libraries**.

A `metadata.opf`, `metadata.json` or cover beside a book gives it the details you want. If Flexarr still picks the wrong book, use **⋯ › Fix match…**. Deleting a book in Flexarr deletes its files.
