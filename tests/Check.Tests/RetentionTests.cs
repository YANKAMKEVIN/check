using System;
using System.Collections.Generic;
using System.Linq;
using Check.Core;
using NUnit.Framework;

namespace Check.Tests
{
    /// <summary>Ce qui fait revenir et ce qui rassure : fins de partie racontées, donne vérifiable, donne du jour, première partie.</summary>
    public class RetentionTests
    {
        static GameEvent E(GameEventKind kind, int count = 0) => new GameEvent { Kind = kind, Count = count };

        // ---------- Bilan de la partie ----------

        [Test]
        public void Recap_CountsOnlyWhatHappensToThePlayer()
        {
            var r = MatchRecap.Start(4);
            r.Record(E(GameEventKind.PenaltyDrawn, 4), mine: false, aliveNow: 4, roundNumber: 1);
            Assert.AreEqual(0, r.PenaltyCards);
            r.Record(E(GameEventKind.PenaltyDrawn, 2), true, 4, 1);
            r.Record(E(GameEventKind.PenaltyDrawn, 6), true, 4, 1);
            r.Record(E(GameEventKind.CheckDeclared), true, 4, 1);
            r.Record(E(GameEventKind.CheckForgotten, 2), true, 4, 1);
            r.Record(E(GameEventKind.Finished), true, 4, 1);
            Assert.AreEqual(10, r.PenaltyCards);
            Assert.AreEqual(6, r.BiggestPenalty);
            Assert.AreEqual(1, r.ChecksSaid);
            Assert.AreEqual(1, r.ChecksForgotten);
            Assert.AreEqual(2, r.ForgottenCheckCards);
            Assert.AreEqual(1, r.RoundsSurvived);
            Assert.IsFalse(r.IsOver);
        }

        [Test]
        public void Recap_RankComesFromPlayersStillAlive()
        {
            var third = MatchRecap.Start(4);
            third.Record(E(GameEventKind.Eliminated), true, aliveNow: 2, roundNumber: 2);
            Assert.AreEqual(3, third.Rank);
            Assert.AreEqual(2, third.EliminatedAtRound);
            Assert.IsFalse(third.Won);
            // Une fois la partie finie pour lui, plus rien ne compte (il regarde la fin).
            third.Record(E(GameEventKind.PenaltyDrawn, 4), true, 2, 3);
            Assert.AreEqual(0, third.PenaltyCards);

            var winner = MatchRecap.Start(4);
            winner.Record(E(GameEventKind.MatchWon), true, 1, 3);
            Assert.IsTrue(winner.Won);
            Assert.AreEqual(1, winner.Rank);
        }

        // ---------- Titres de victoire et défaite expliquée ----------

        static PlayerStats Stats(int won, int streak) => new PlayerStats { WonByLevel = new[] { won, 0, 0, 0 }, CurrentStreak = streak };

        [Test]
        public void Praise_TitleFollowsHowTheGameWasWon()
        {
            var clean = new MatchRecap { Players = 4, Won = true, Rank = 1 };
            Assert.AreEqual(VictoryTitle.FirstWin, MatchPraise.Title(clean, Stats(1, 1)));
            Assert.AreEqual(VictoryTitle.OnFire, MatchPraise.Title(clean, Stats(5, 3)));
            Assert.AreEqual(VictoryTitle.Flawless, MatchPraise.Title(clean, Stats(5, 1)));
            Assert.AreEqual(VictoryTitle.Survivor, MatchPraise.Title(new MatchRecap { Players = 4, PenaltyCards = 9 }, Stats(5, 1)));
            Assert.AreEqual(VictoryTitle.TableBoss, MatchPraise.Title(new MatchRecap { Players = 7, PenaltyCards = 2 }, Stats(5, 1)));
            Assert.AreEqual(VictoryTitle.CheckMaster, MatchPraise.Title(new MatchRecap { Players = 4, PenaltyCards = 2, ChecksSaid = 3 }, Stats(5, 1)));
            Assert.AreEqual(VictoryTitle.Duel, MatchPraise.Title(new MatchRecap { Players = 2, PenaltyCards = 2 }, Stats(5, 1)));
            Assert.AreEqual(VictoryTitle.Classic, MatchPraise.Title(new MatchRecap { Players = 4, PenaltyCards = 2, ChecksForgotten = 1 }, Stats(5, 1)));
        }

        [Test]
        public void Praise_EveryTitleHasItsOwnWordsAndPhrase()
        {
            var titles = (VictoryTitle[])Enum.GetValues(typeof(VictoryTitle));
            Assert.GreaterOrEqual(titles.Length, 8, "au moins huit titres de victoire");
            var recap = new MatchRecap { Players = 5, PenaltyCards = 9, ChecksSaid = 3 };
            var words = titles.Select(MatchPraise.TitleText).ToList();
            var phrases = titles.Select(t => MatchPraise.Phrase(t, recap, Stats(4, 3))).ToList();
            Assert.AreEqual(titles.Length, words.Distinct().Count());
            Assert.AreEqual(titles.Length, phrases.Distinct().Count());
            Assert.IsTrue(words.All(w => w.Length > 0) && phrases.All(p => p.Length > 0));
            StringAssert.Contains("9 cartes", MatchPraise.Phrase(VictoryTitle.Survivor, recap, null));
            StringAssert.Contains("3 victoires", MatchPraise.Phrase(VictoryTitle.OnFire, recap, Stats(4, 3)));
        }

        [Test]
        public void Praise_DefeatSaysTheRankAndWhatToDoNextTime()
        {
            var forgot = new MatchRecap { Players = 4, Rank = 3, ChecksForgotten = 1, ForgottenCheckCards = 2, PenaltyCards = 2 };
            Assert.AreEqual("3e SUR 4", MatchPraise.DefeatTitle(forgot));
            StringAssert.Contains("1 Check oublié", MatchPraise.DefeatReason(forgot));
            StringAssert.Contains("CHECK !", MatchPraise.DefeatReason(forgot));

            var hit = new MatchRecap { Players = 4, Rank = 4, PenaltyCards = 6, BiggestPenalty = 6 };
            StringAssert.Contains("6 cartes d'un coup", MatchPraise.DefeatReason(hit));
            var nibbled = new MatchRecap { Players = 4, Rank = 4, PenaltyCards = 4, BiggestPenalty = 2 };
            StringAssert.Contains("4 cartes de pénalité", MatchPraise.DefeatReason(nibbled));

            var second = new MatchRecap { Players = 4, Rank = 2 };
            Assert.AreEqual("SI PRÈS DU BUT", MatchPraise.DefeatTitle(second));
            StringAssert.Contains("revanche", MatchPraise.DefeatReason(second));
            StringAssert.Contains("plusieurs cartes", MatchPraise.DefeatReason(new MatchRecap { Players = 4, Rank = 4 }));
        }

        [Test]
        public void Praise_NextGoalIsAnnouncedInAdvance()
        {
            Assert.AreEqual("Encore 2 victoires pour une série de 3.", MatchPraise.NextGoal(Stats(1, 1), 0));
            Assert.AreEqual("Encore 1 victoire pour une série de 3.", MatchPraise.NextGoal(Stats(2, 2), 0));
            Assert.AreEqual("Encore 2 victoires pour une série de 5.", MatchPraise.NextGoal(Stats(3, 3), 0));
            StringAssert.Contains("niveau au-dessus", MatchPraise.NextGoal(Stats(30, 25), 1));
            Assert.IsNull(MatchPraise.NextGoal(Stats(30, 25), PlayerStats.Levels - 1));
            Assert.IsNull(MatchPraise.NextGoal(null, 0));
        }

        // ---------- Hasard vérifiable ----------

        [Test]
        public void DealCode_RoundTripsEverySeed()
        {
            var rng = new Random(7);
            var seeds = new List<int> { 0, 1, -1, int.MaxValue, int.MinValue, 123456789 };
            for (int i = 0; i < 500; i++) seeds.Add(rng.Next(int.MinValue, int.MaxValue));
            foreach (int seed in seeds)
            {
                string code = DealCode.Format(seed);
                Assert.AreEqual(8, code.Length);
                Assert.AreEqual('-', code[4]);
                Assert.IsTrue(DealCode.TryParse(code, out int back), code);
                Assert.AreEqual(seed, back);
            }
        }

        [Test]
        public void DealCode_ForgivesHowPeopleTypeIt()
        {
            string code = DealCode.Format(987654321);
            Assert.IsTrue(DealCode.TryParse(" " + code.ToLowerInvariant().Replace("-", " ") + " ", out int seed));
            Assert.AreEqual(987654321, seed);
            Assert.IsTrue(DealCode.TryParse("OOOO-OIL", out int ambiguous));
            Assert.IsTrue(DealCode.TryParse("0000-011", out int clear));
            Assert.AreEqual(clear, ambiguous);
            foreach (var bad in new[] { null, "", "ABC", "ZZZZ-ZZZZ", "ZZZZ-ZZZ", "AB!D-EFG", "UUUU-UUU" })
                Assert.IsFalse(DealCode.TryParse(bad, out _), bad ?? "null");
        }

        [Test]
        public void DealCode_AnyoneCanRedealTheExactSameCards()
        {
            const int seed = 20261201;
            for (int players = RuleSet.MinPlayers; players <= RuleSet.MaxPlayers; players++)
            {
                // La partie telle que le jeu la lance…
                var match = new Match(RuleSet.Default, players, new SystemRandom(seed), DealCode.FirstDealer(seed, players));
                match.StartRound();
                // … et la donne recalculée à partir du code seul.
                Assert.IsTrue(DealCode.TryParse(DealCode.Format(seed), out int fromCode));
                var deal = DealCode.FirstRound(RuleSet.Default, players, fromCode);
                Assert.AreEqual(players, deal.Hands.Count);
                for (int p = 0; p < players; p++)
                    CollectionAssert.AreEqual(match.Round.Hand(match.Round.SeatOf(p)), deal.Hands[p]);
                Assert.AreEqual(match.Round.Top, deal.StartCard);
                Assert.AreEqual(match.Dealer, deal.Dealer);
                Assert.That(deal.Dealer, Is.InRange(0, players - 1));
                // Chaque carte n'existe qu'une fois : rien n'est dupliqué ni escamoté.
                var all = deal.Hands.SelectMany(h => h).Append(deal.StartCard).ToList();
                Assert.AreEqual(all.Count, all.Distinct().Count());
            }
            var other = DealCode.FirstRound(RuleSet.Default, 4, seed + 1);
            CollectionAssert.AreNotEqual(DealCode.FirstRound(RuleSet.Default, 4, seed).Hands[0], other.Hands[0]);
            StringAssert.StartsWith("Toi : ", DealCode.Describe(other));
            StringAssert.Contains("Carte retournée : ", DealCode.Describe(other));
        }

        [Test]
        public void DealCode_FirstDealerIsSpreadOverTheTable()
        {
            var seen = new HashSet<int>();
            for (int seed = 0; seed < 200; seed++) seen.Add(DealCode.FirstDealer(seed, 4));
            Assert.AreEqual(4, seen.Count);
            Assert.AreEqual(0, DealCode.FirstDealer(5, 0));
        }

        // ---------- Donne du jour et série ----------

        [Test]
        public void DailyDeal_IsTheSameForEveryoneOnAGivenDay()
        {
            int first = DailyDeal.DayOf(DailyDeal.FirstDate);
            Assert.AreEqual(first, DailyDeal.DayOf(DailyDeal.FirstDate.AddHours(23.9)));
            Assert.AreEqual(first + 1, DailyDeal.DayOf(DailyDeal.FirstDate.AddHours(24)));
            Assert.AreEqual(1, DailyDeal.Number(first));
            Assert.AreEqual(13, DailyDeal.Number(first + 12));
            Assert.AreEqual(1, DailyDeal.Number(first - 40), "avant le lancement, le compteur ne descend pas sous 1");
            Assert.AreEqual(DailyDeal.Seed(first), DailyDeal.Seed(first));
            // Une année de donnes : toutes différentes.
            var seeds = Enumerable.Range(first, 365).Select(DailyDeal.Seed).ToList();
            Assert.AreEqual(365, seeds.Distinct().Count());
            var hands = seeds.Take(30).Select(s => string.Join(" ", DealCode.FirstRound(RuleSet.Default, DailyDeal.Players, s).Hands[0])).ToList();
            Assert.AreEqual(30, hands.Distinct().Count());
        }

        [Test]
        public void DailyLog_StreakGrowsOncePerDayAndDropsAfterAMiss()
        {
            var log = new DailyLog();
            Assert.AreEqual(0, log.Current(100));
            Assert.AreEqual("Commence ta série aujourd'hui", log.Describe(100));
            Assert.IsTrue(log.Record(100, won: false));
            Assert.IsFalse(log.Record(100, won: true), "une seule donne du jour par jour");
            Assert.IsTrue(log.DoneToday(100));
            Assert.IsFalse(log.LastWon);
            Assert.AreEqual("Série : 1 jour · prochain palier : 3", log.Describe(100));
            Assert.IsTrue(log.Record(101, true));
            Assert.IsTrue(log.Record(102, true));
            Assert.AreEqual(3, log.Current(102));
            Assert.AreEqual(3, log.Current(103), "la série tient jusqu'au lendemain soir");
            Assert.AreEqual("Série : 3 jours · prochain palier : 7", log.Describe(103));
            Assert.AreEqual(0, log.Current(104));
            Assert.IsTrue(log.Record(105, true));
            Assert.AreEqual(1, log.Streak);
            Assert.AreEqual(3, log.BestStreak);
            Assert.AreEqual(4, log.Played);
            Assert.AreEqual(3, log.Won);
            Assert.AreEqual(0, log.Current(99), "une horloge reculée ne ressuscite pas la série");
        }

        [Test]
        public void DailyLog_MilestonesAreKnownInAdvance()
        {
            Assert.AreEqual(3, DailyLog.NextMilestone(0));
            Assert.AreEqual(7, DailyLog.NextMilestone(3));
            Assert.AreEqual(100, DailyLog.NextMilestone(60));
            Assert.AreEqual(0, DailyLog.NextMilestone(100));
            var log = new DailyLog { LastDay = 10, Streak = 100 };
            Assert.AreEqual("Série : 100 jours", log.Describe(10));
        }

        // ---------- Première partie ----------

        [Test]
        public void FirstGame_IsADuelAgainstTheEasiestOpponentOnlyOnce()
        {
            Assert.IsTrue(FirstGamePlan.Applies(new PlayerStats(), hasSavedGame: false));
            Assert.IsTrue(FirstGamePlan.Applies(null, false));
            Assert.IsFalse(FirstGamePlan.Applies(new PlayerStats(), hasSavedGame: true));
            var played = new PlayerStats();
            played.RecordMatch(0, 2, false);
            Assert.IsFalse(FirstGamePlan.Applies(played, false));
            Assert.AreEqual(RuleSet.MinPlayers, FirstGamePlan.Players);
            Assert.AreEqual(0, FirstGamePlan.Level);
        }
    }
}
