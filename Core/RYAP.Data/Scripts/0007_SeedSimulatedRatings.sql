-- Simulated ratings, so the site doesn't open with every joke unrated. Written by
-- tools/seed-ratings.cs (run it again to change them; it always writes the same thing).
--
-- A crowd of 499 made-up voters, "sim-000" to "sim-498", each with a taste of their own:
-- generous chucklers, pun purists, groaners, kids, old salts, contrarians and drive-by
-- voters who only give 1s and 5s. Every joke has a hidden hilarity, and each voter turns it
-- into 1 to 5 stars their own way, so the averages spread out like real ones.
--
-- Each row is a joke's setup, the first voter, and one digit per vote: voter i of a joke
-- is (first + 7 i) mod 499. Rated at made-up times over 10 to 14 December 2026.
-- Real voters' ids are 32 hex digits, so none can clash. To take every simulated vote away:
--   DELETE FROM Ratings WHERE VoterId LIKE 'sim-%';
--
-- The second statement gives any other approved joke still without a rating (one a visitor
-- sent in) a handful of middling votes, at random.

WITH RECURSIVE
seed (Question, FirstVoter, Stars) AS (VALUES
    ('Why did the pirate drop anchor in the bay?', 29, '44445423244122543434135'),
    ('Where did the pirate hide his boat?', 9, '44434354334544443554445533544'),
    ('Why did the pirate turn his boat and make a run for it?', 36, '44444241445345433443354'),
    ('Why did the pirate run away?', 188, '333433221524532535522412332343241242141444523412411224344'),
    ('Why did the islanders fear the pirate’s Jolly Roger flag?', 56, '43442355435423'),
    ('Why did the pirate want to go to the Middle East?', 4, '2313113'),
    ('Why did the pirate want to go to R–rabia?', 113, '3334233353513323354353432'),
    ('Why did the pirate go to Yale?', 357, '43344554545535545545444'),
    ('Why did the pirate want to go to R–vard?', 279, '3212332135334235323124213134432'),
    ('What was his second major?', 418, '4413453543533432343'),
    ('Why did the pirate fail out of college?', 105, '4544554154434455445'),
    ('Why did the pirate sail to the North Pole?', 263, '45555534334534453443344454433555'),
    ('After the North Pole, where did the pirate sail?', 494, '23433252311'),
    ('Why did the pirate take a break after his journey?', 382, '3442332122313314334223'),
    ('Why couldn’t the pirate go to the party?', 37, '42114442454534'),
    ('Who was the pirate’s favorite Star Wars character?', 454, '5345235553513424343323434551434355453453432545'),
    ('Why did the pirate join forces with Jason to seek the golden fleece?', 47, '555545555555555555555'),
    ('Why was the pirate afraid of spiders?', 490, '33343343133355414334'),
    ('Why did the pirate study opera?', 429, '3234432443454444343344453544343424543'),
    ('Why did the pirate lose his boat?', 426, '43154444143454555345344521335541255353445152422543'),
    ('Why did the pirate have swollen joints?', 461, '5442243525515343534134335552443'),
    ('Why did the pirate buy deodorant for his crew?', 253, '44553334353215544555334354444345443'),
    ('Why did the pirate save up his coins?', 48, '51411422331331113112241313234121231'),
    ('Why did the pirate hate Captain Crook?', 239, '4533423423'),
    ('What was it about Crook that annoyed the pirate?', 141, '22431331335231443'),
    ('How did the Captian Crook try to poison the pirate?', 86, '34335155433544444555425'),
    ('How did Crook get the pirate to eat the R–senic?', 2, '45544545555444'),
    ('After the pirate ate the R–senic, how was he saved?', 394, '254434334553534'),
    ('Who was the pirate’s favorite folk singer?', 384, '5555544555355515555453155'),
    ('How did the pirate accompany himself on the guitar?', 175, '224535433413344224153343542444334432'),
    ('Was playing the R- monica easy for the pirate?', 237, '51541453133113334344443235343335444224452442'),
    ('What was the pirate’s favorite Elvis song?', 363, '133342433421514333333134534342'),
    ('What was the pirate’s favorite Christmas carol?', 225, '4545343434544533154233554545345'),
    ('How as the pirate conceived?', 81, '55425345553354513455434445445535435334'),
    ('Who was the pirate’s favorite television curmudgeon?', 497, '333335334551421523412253234422554421345332455'),
    ('Why did the pirate become a pirate?', 127, '5522441241324'),
    ('In what branch of the R– my did the pirate serve?', 160, '5545555535555545555555345555434455545553555555155553551455555432'),
    ('If the pirate had stayed in the R–my, where would he have been buried when he died?', 226, '434245444432432'),
    ('What kind of animal did the pirate have for a pet?', 193, '3555534553244534224442222532321554'),
    ('Where did the pirate find an R–dvark?', 244, '343154311312'),
    ('How did the pirate study the heavens?', 229, '423211332251544'),
    ('What production did the pirate attend at the Rep?', 373, '231433332122'),
    ('What did the pirate say when he left Italy?', 171, '1425235413143345'),
    ('What did the pirate say when he left France?', 287, '3513444214143455435335353'),
    ('What did the pirate say when he left Japan?', 153, '454435254244443455335445245'),
    ('Who was the pirate''s favorite person in history?', 169, '43143344334533451'),
    ('Who was history''s first pirate?', 327, '344533'),
    ('What will the final battle that pits pirates against the world be called?', 98, '53452543354'),
    ('Who was the famous Greek mathema-pirate?', 137, '5533455545555354244455453445545255'),
    ('Where do pirates go to have fun?', 466, '4415142344325114354434335534554454433535324143232445444'),
    ('What was the name of the pirate''s parot?', 465, '544111211313232341'),
    ('Who is the pirate''s favorite American author?', 139, '43455344335255544435441'),
    ('Why did the pirate get kicked out of the barbershop quartet?', 452, '31331213223'),
    ('Why can''t the pirate eat spicy foods?', 448, '244352443344241334435335231133233433235411545534'),
    ('Where did the pirate go when he visited Eastern Europe?', 306, '5554554515554555545253555452451355454'),
    ('What train does the Pirate take when he visits Flushing, Queens?', 350, '235344544124123342'),
    ('What''s the pirates favorite stop on the N & W line to Queens?', 101, '555444353545'),
    ('Why couldn''t the young pirate get into the movie?', 292, '35344444442454354354'),
    ('What state did the "Whitewater" pirates come from?', 420, '35555554433434445444541'),
    ('What do pirates fear most in the sea?', 2, '454525311543545544455451445545'),
    ('Where does the pirate shop for a suit?', 348, '552555555555335345444345312542441544445544351545334454355545'),
    ('Why did he shop there?', 377, '3333442421512351424'),
    ('Where was the pirate born?', 215, '3342443133332135424134255554353132134545423231242432'),
    ('What''s the latest brilliant design by pirate costumer Marie Anne Chiment?', 164, '4353545442545544453555513535444'),
    ('Who was the pirate''s favorite comedia character?', 42, '1322343442131421'),
    ('Why did the pirate keep getting his feelings hurt?', 464, '3142512211232'),
    ('Who was the pirate''s favorite Musketeer?', 353, '1333233342333223123532143332333142243351522445311223223353322332431213'),
    ('What''s a pirate''s favorite holiday?', 103, '434454344445343555335'),
    ('Quel est le légume préféré d''un pirate?', 463, '33432344'),
    ('Which naked wet guy said "Eureka!" to the pirate?', 23, '4553353355545455554'),
    ('What kind of socks did the pirate like to wear?', 190, '12132234334423324311234242511335534'),
    ('What''s the pirate''s second most favorite holiday?', 382, '3321431233215313144'),
    ('Where did the pirate keep his guns?', 437, '324312513343424443433335'),
    ('What do you do with a drunken pirate?', 127, '35335353112433353345443343452243452413445515243'),
    ('Why was the pirate''s nickname "Moby Dick"?', 72, '4445545451534553444355525244354442'),
    ('Where does a pirate go for a roast beef sandwich?', 2, '555544345'),
    ('What’s a pirate’s favorite kind of music?', 346, '3555'),
    ('What’s a pirate’s favorite letter?', 37, '21111322'),
    ('What’s a pirate’s favorite subject in school?', 71, '4544554135545'),
    ('How do you save a dying pirate?', 472, '24122214'),
    ('What is a pirate’s favorite musical instrument?', 97, '3432333335'),
    ('Where do pirates keep their valuables?', 40, '33353555545545545234555'),
    ('What is a pirate’s favorite element?', 120, '214'),
    ('What does a vegan pirate do in jail?', 274, '5255554441551545'),
    ('What’s a pirate’s favorite kind of food?', 40, '355553'),
    ('What are pirates afraid of?', 55, '231'),
    ('What’s a pirate’s favorite cheese?', 194, '4115432'),
    ('Why did the pirate go to school?', 320, '4435344444'),
    ('When ashore, where does a pirate put his automobile?', 430, '544555'),
    ('Which planet is the favorite of pirates?', 201, '4554311445454'),
    ('Why do pirates like the game of golf?', 14, '2313142123223'),
    ('How does a pirate declutter his vessel?', 272, '43314'),
    ('What’s a pirate’s favorite drink?', 118, '534555'),
    ('What is a pirate’s favorite comic book company?', 407, '345441345'),
    ('What did the pirate get his daughter for Christmas?', 354, '2112131144132213414213343122'),
    ('What did the pirate use to get to the top of the Empire State Building?', 207, '515443'),
    ('What type of wrestling matches do pirates like the most?', 329, '535535554354535533'),
    ('What do you call a selfish pirate?', 120, '45434543531'),
    ('What is a pirate’s favorite dessert?', 278, '3343334444444344154345122'),
    ('Where do pirates store their computer data?', 349, '4253344351452141455343'),
    ('Who is the best pirate actress?', 368, '32321354'),
    ('What is a pirate’s preferred lodging on vacation?', 227, '345534'),
    ('What is a pirate’s favorite article of clothing?', 487, '545344545'),
    ('What’s a pirate’s least favourite drink?', 454, '34353'),
    ('Where do pirates live?', 207, '355'),
    ('Who do pirates call if they break a leg?', 245, '533453255144325'),
    ('What does a pirate chef add to a plate to make it look nice?', 256, '54445341455452245554325533554'),
    ('What do pirates usually order at Italian restaurants?', 434, '343444335324534454541455432'),
    ('Which kind of handcrafted loaves are pirate bakers famous for?', 250, '3532432'),
    ('Where can a pirate get a haircut?', 220, '544145344115'),
    ('Why is Donkey Kong still a pirate’s favorite video game?', 280, '33511424'),
    ('Which street does a pirate travel when in town on shore leave?', 272, '45554453455455455544534353'),
    ('Why couldn’t the pirate eat c–R–rot cake?', 63, '1244344223321333'),
    ('How do pirate chefs cook their pasta?', 93, '5441553535335554'),
    ('What does a dapper pirate wear when there’s a chill in the air?', 214, '5355'),
    ('What kind of animal does a pirate keep as a pet?', 82, '441142434'),
    ('Why did one pirate move to Russia?', 395, '3342'),
    ('Why did the pirate go to acting school?', 312, '344433'),
    ('Why couldn’t the pirate play cards?', 219, '1414'),
    ('How much does it cost for a pirate to get his ears pierced?', 22, '3443344252441'),
    ('How much did the pirate pay for his peg and hook?', 251, '45353555553555'),
    ('What did the pirate say when he turned 80?', 25, '514'),
    ('When should a pirate buy a ship?', 208, '15243133433'),
    ('How do you make a pirate furious?', 91, '2533313'),
    ('How do pirates prefer to communicate?', 66, '414355455454515'),
    ('Why don’t you ever see a pirate cry?', 242, '4335444442444'),
    ('Who did the ghost pirate hire to repair his boat?', 215, '5531131523'),
    ('What do you call 3.14 men out at sea?', 315, '43331')
),
vote (Question, FirstVoter, Stars, I) AS (
    SELECT Question, FirstVoter, Stars, 0 FROM seed
    UNION ALL
    SELECT Question, FirstVoter, Stars, I + 1 FROM vote WHERE I + 1 < length(Stars)
)
INSERT INTO Ratings (JokeId, VoterId, NetworkId, Stars, RatedOnUtc)
SELECT j.Id,
       printf('sim-%03d', (v.FirstVoter + v.I * 7) % 499),
       NULL,
       CAST(substr(v.Stars, v.I + 1, 1) AS INTEGER),
       strftime('%Y-%m-%dT%H:%M:%SZ', '2026-12-10', '+' || ((v.FirstVoter * 7919 + v.I * 104729) % 432000) || ' seconds')
FROM vote v
JOIN Jokes j ON j.Question = v.Question AND j.Status = 2
WHERE true
ON CONFLICT (JokeId, VoterId) DO NOTHING;

WITH RECURSIVE
n (I) AS (SELECT 0 UNION ALL SELECT I + 1 FROM n WHERE I < 11),
unrated (Id) AS MATERIALIZED (
    SELECT j.Id FROM Jokes j
    WHERE j.Status = 2 AND NOT EXISTS (SELECT 1 FROM Ratings r WHERE r.JokeId = j.Id)
)
INSERT INTO Ratings (JokeId, VoterId, NetworkId, Stars, RatedOnUtc)
SELECT u.Id,
       printf('sim-%03d', (u.Id * 13 + n.I * 7) % 499),
       NULL,
       CASE abs(random()) % 10 WHEN 0 THEN 1 WHEN 1 THEN 2 WHEN 2 THEN 2 WHEN 3 THEN 3 WHEN 4 THEN 3
                               WHEN 5 THEN 3 WHEN 6 THEN 4 WHEN 7 THEN 4 WHEN 8 THEN 4 ELSE 5 END,
       strftime('%Y-%m-%dT%H:%M:%SZ', '2026-12-10', '+' || ((u.Id * 7919 + n.I * 104729) % 432000) || ' seconds')
FROM unrated u
JOIN n ON n.I < 4 + (u.Id % 6)
WHERE true
ON CONFLICT (JokeId, VoterId) DO NOTHING;
