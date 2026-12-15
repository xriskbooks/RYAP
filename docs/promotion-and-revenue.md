# Promoting ryouapirate.com, and making it pay its way

*Written 15 December 2026. Fees and free tiers change: check each service's current terms before signing up.*

The site is a small, gentle, kid-friendly joke site with a hand-drawn look, a good origin story
(a six-year-old's "How does a pirate go on vacation? In an R-V!"), 128 jokes, ratings, and now
easter eggs and ranks. It costs little to run. So the aim is **cheap, fun, low-effort reach** and
**money that never gets in a visitor's way**. Below, each idea is marked for effort
(🟢 an hour or two, 🟡 a day, 🔴 more) and for how likely it is to matter.

## The short version

1. **Make each joke shareable first** (🟡). Today every share lands on the home page, which shows a
   random joke. Give each joke its own address (`/jokes/42`) with an Open Graph picture of it on
   the sail, and add a Share button (the phone's own share sheet). Every idea below works better
   once this is done.
2. **Talk Like a Pirate Day, 19 September** (🟢, and it comes round every year). It's the one
   day the whole internet wants pirate jokes. Pitch the site to the day's organisers, kids'
   sites, local news and teachers in late August.
3. **A daily joke on Bluesky and Mastodon, posted by a bot** (🟡 once, then free). A GitHub
   Actions job posts one joke a day, with its picture and link.
4. **Ko-fi for tips, and a Ko-fi shop for printables** (🟢). Nothing on Ko-fi costs anything
   until someone pays.
5. **Printable lunchbox joke cards and pirate-party printables** (🟡) sold on Ko-fi or Etsy, and
   given away as a sampler to grow an email list.
6. **Merch with Marie's drawings** through print-on-demand (🟡). No stock, no shipping.

## Before promoting: what the site needs

| What | Why | Effort |
|---|---|---|
| A page per joke (`/jokes/{id}`) that opens on that joke | Shares, bots and search all need a stable address for one joke | 🟡 |
| An Open Graph picture per joke: the question on the sail, the answer underneath | A link to a joke shows the joke itself in every feed and chat | 🟡 (rendered once per joke, like the email pictures) |
| A Share button (Web Share API, with copy-link as the fallback) | Phones share to whatever app the visitor already uses | 🟢 |
| "Share yer rank" from the captain's log ("I made Quartermaster on R-You A Pirate!") | Gives the easter eggs a reason to be talked about | 🟢 |
| `sitemap.xml` with every joke page, and an RSS feed of new jokes | Search engines and feed readers find the jokes | 🟢 |
| Cookieless visitor counts (Cloudflare Web Analytics, since DNS is already at Cloudflare) | Know which of these ideas worked. It sets no cookies, but the Privacy sheet must say so | 🟢 |

## Cheap, fun ways to reach people

### Seasonal pushes

- **Talk Like a Pirate Day (19 September).** The big one. In late August: email the day's
  organisers, kids' activity sites and parenting blogs, school librarians, and local TV and
  radio morning shows (they love a "joke of the day" with a local angle). Put a banner on the
  site that week; the Talk Like a Pirate Day egg is already in place.
- **Halloween.** Pirate is a top costume every year. Post "jokes to tell while trick-or-treating" in
  early October.
- **Back to school and the holidays.** Lunchbox joke cards (below), and gift merch in November.

### Social media, mostly on autopilot

- **A daily-joke bot on Bluesky and Mastodon.** One GitHub Actions job a day picks a joke,
  posts its picture and link, and stops when it runs out. Both networks welcome clearly labelled
  bots. About a day to build, then free.
- **Pinterest.** Joke cards pin well (parents, teachers, party planners), and a pin keeps
  sending visitors for years. Pin the Open Graph pictures to boards such as "Pirate jokes for
  kids" and "Pirate party ideas".
- **Short videos.** Marie reading a joke in full pirate voice, 10 seconds, the zinger on the
  sail. A dozen filmed in one afternoon, posted one a week to TikTok, Instagram Reels and YouTube
  Shorts.
- **Reddit.** r/dadjokes, r/puns and r/Jokes take good jokes, not links. Post the jokes
  themselves, and mention the site only where a subreddit's rules allow it. Treat this as a test
  of which jokes land best, more than as a source of visitors.

### Communities that need clean, kid-safe jokes

- **Teachers.** "Joke of the day" is a classroom habit. A free printable pack of 30 jokes
  (one a school day, with the site's address on each) is a hit with teachers, and it's cheap to
  list free on Teachers Pay Teachers.
- **Libraries and scout groups.** Pirate story times and pack meetings. A one-page printable and
  a short email to children's librarians.
- **Kids' joke-a-day newsletters and podcasts.** Offer a joke a week, credited with the link.

### Things the site already has

- **The origin story.** "My six-year-old nephew told me a joke in 2004, and it became a website"
  is a story a local paper (around Drexel Hill) or a "good news" segment would run.
- **Visitors' jokes.** When the crew approves a joke, the teller is emailed. Add a line asking
  them to share it ("Yer joke be live! Show yer mateys:" with its link). Tellers are the most
  willing sharers there are.
- **The easter eggs.** A post saying "there are 17 easter eggs hidden on a pirate joke site;
  most people find 3" is a little puzzle people pass round. A leaderboard of ranks would add to
  it (a later step, because ranks are kept only in each visitor's own browser today).

### Embeds and links

- **A "pirate joke of the day" embed** (a small iframe or script) that blogs, school sites and
  party-planning pages can paste in. Each one is a lasting link back.
- **Listings.** Free kids' site directories, "fun websites for kids" lists, and awesome-lists on
  GitHub for the open-source side (it's a tidy .NET 11 Blazor example).

## Making money without spoiling it

The site is for kids and families, so **no display ads**: they earn very little on a site this
size, they need a cookie banner and tracking (which the site proudly avoids), and they can show
things that don't belong beside children's jokes.

### Tips and memberships

| Service | What it costs (December 2026, check before signing up) | Fits because |
|---|---|---|
| **Ko-fi** (recommended) | No fee on one-off tips on the free plan; a small cut on its shop and memberships unless you pay for Gold. Payment processor fees still apply | A single "Buy the crew a grog" button; the shop sells printables too |
| Buy Me a Coffee | A small percentage on everything | Much the same, with the fee on tips too |
| GitHub Sponsors | No fee for personal accounts | Only developers will see it, so it suits the open-source side, not visitors |
| Patreon | A higher cut | Too heavy for a joke site |

Put the Ko-fi link in **Support → Supportin' the ship**, at the foot of the Contribute thank-you
("Enjoyed that? Buy the crew a grog"), and in the captain's log at the top rank. Keep it to one
quiet link: no pop-ups.

### Things to sell

- **Printable lunchbox joke cards** (🟡): 30 or 60 cards on the sail design, sized for
  lunchboxes, with a fold-over answer. Parents buy these; it's a known niche. Sell the PDF on
  Ko-fi's shop or Etsy for a few dollars, and give a 10-card sampler away for an email address.
- **Pirate birthday-party printables** (🟡): invitations, a "walk the plank" joke game, place cards and
  a treasure-hunt clue set (the easter-egg clues are halfway there). Pirate parties are a steady
  seller on Etsy.
- **Merch with Marie's drawings** (🟡): the captain, the ship, "R-You a pirate?". Print-on-demand
  sites such as Redbubble, TeePublic and Spreadshirt carry it with no stock and no shipping, at a
  smaller margin. Printful or Printify with an Etsy shop pays more but needs more setup. Kids'
  T-shirts, mugs, stickers and tote bags. Link a "Ship's store" from the footer.
- **A paperback joke book** (🔴): *R-You a Pirate? 100 Jokes from the Seven Seas*, illustrated by
  Marie, through Amazon KDP's print-on-demand (no cost up front). It's the natural gift, and
  it's something to send to libraries and local press. The ratings show which jokes go in.
  It needs permission from the jokes' tellers, or only Marie's own jokes and new ones.

### Smaller ideas

- **Affiliate links** for pirate costumes and party supplies (Amazon Associates), only on a
  "Pirate party ideas" page, labelled as affiliate links. Earns a little in October.
- **Sponsored jokes**: a local business sponsors a week ("This week's jokes are brought to ye by
  ..."). Only if someone asks.
- **Licensing**: kids' apps, lunchbox-note apps and educational publishers sometimes license
  clean joke sets. Respond if asked; not worth chasing.

## Suggested order

1. Joke pages, Open Graph pictures, the Share button and cookieless counts (one pull request).
2. A Ko-fi page with the "grog" link, and the "share yer joke" line in the approval email.
3. The daily-joke bot on Bluesky and Mastodon.
4. Lunchbox cards and a teachers' pack, then the party printables.
5. Merch through print-on-demand.
6. By August: the Talk Like a Pirate Day push. Afterwards, the counts show what worked.
7. If it's all going well, the book.

## Things for Louis and Marie to decide

- Whether the site should earn money at all, and whose name it goes under (Marie's, or X-Risk
  Books, LLC). Tips and sales have tax and terms consequences for whoever receives them.
- Whether tellers' jokes can be used in paid products (the book, printables). The Terms sheet
  would need a line about it for new jokes; older jokes need each teller's say-so.
- Whether to tell visitors that the first ratings were simulated (see
  `Core/RYAP.Data/Scripts/0007_SeedSimulatedRatings.sql`). As real votes come in they matter less,
  and the simulated votes can be removed in one line whenever you like.
