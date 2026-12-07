//    The welcome screen catalog: the cards, their states, and the industry index of the examples.
//    Copyright 2026 Daniel Wagner Oliveira de Medeiros
//
//    This file is part of DWSIM.
//
//    DWSIM is free software: you can redistribute it and/or modify
//    it under the terms of the GNU General Public License as published by
//    the Free Software Foundation, either version 3 of the License, or
//    (at your option) any later version.
//
//    DWSIM is distributed in the hope that it will be useful,
//    but WITHOUT ANY WARRANTY; without even the implied warranty of
//    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//    GNU General Public License for more details.
//
//    You should have received a copy of the GNU General Public License
//    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DWSIM.Interfaces;
using DWSIM.SharedClasses;
using DWSIM.SharedClasses.Welcome;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.Engine.SmokeTests
{
    [TestFixture]
    public class WelcomeCatalogTests
    {
        // not public, so that the scan of the loaded assemblies doesn't pick it up for the real cards
        private sealed class FakeHandler : IWelcomeCardHandler
        {
            private readonly string _host;
            public FakeHandler(string id, string host) { CardId = id; _host = host; }
            public string CardId { get; }
            public bool Supports(string host) => host == _host;
            public Task RunAsync(IWelcomeContext context) => Task.CompletedTask;
        }

        [Test]
        public void Cards_HaveUniqueIdsKnownGroupsAndLevels()
        {
            var cards = WelcomeCatalog.Cards();
            Assert.That(cards.Count, Is.EqualTo(12));
            Assert.That(cards.Select(c => c.Id).Distinct().Count(), Is.EqualTo(cards.Count), "card ids repeat");
            foreach (var c in cards)
            {
                Assert.That(WelcomeGroup.Order, Does.Contain(c.Group), c.Id);
                Assert.That(c.RequiredLevel, Is.InRange(0, 3), c.Id);
                Assert.That(c.Title, Is.Not.Empty, c.Id);
                Assert.That(c.Description, Is.Not.Empty, c.Id);
                Assert.That(c.Picture, Is.Not.Empty, c.Id);
                // a card that needs a level belongs to the Patreon Edition
                if (c.RequiredLevel > 0) Assert.That(c.PatreonEdition, Is.True, c.Id);
            }
            foreach (var g in WelcomeGroup.Order)
                Assert.That(cards.Any(c => c.Group == g), Is.True, "empty group " + g);
            // the page shows the groups in their order, so the list keeps the cards of a group together
            var groups = cards.Select(c => Array.IndexOf(WelcomeGroup.Order, c.Group)).ToList();
            Assert.That(groups, Is.Ordered);
        }

        [Test]
        public void Pictures_EveryCardFindsBothSizesWhenThePicturesAreThere()
        {
            // the pictures live in the private repository (PlatformFiles/Common/welcome), above this checkout
            if (WelcomeCatalog.PicturesFolder() == null) Assert.Ignore("the folder of the card pictures isn't in this checkout");
            foreach (var c in WelcomeCatalog.Cards())
            {
                var normal = WelcomeCatalog.PicturePath(c, 1.0);
                var big = WelcomeCatalog.PicturePath(c, 2.0);
                Assert.That(normal, Is.Not.Null, c.Id);
                Assert.That(Path.GetFileName(normal), Is.EqualTo(c.Picture + ".jpg"), c.Id);
                Assert.That(Path.GetFileName(big), Is.EqualTo(c.Picture + "@2x.jpg"), c.Id);
            }
        }

        [Test]
        public void State_FollowsTheHandlerAndTheLevel()
        {
            var patreon = new WelcomeCard { Id = "test-patreon-card", RequiredLevel = 3, PatreonEdition = true };
            var open = new WelcomeCard { Id = "test-open-card" };
            var level = Utility.UserAccessLevel;
            try
            {
                Utility.UserAccessLevel = null;
                Assert.That(WelcomeCatalog.GetState(patreon, WelcomeHost.Avalonia), Is.EqualTo(WelcomeCardState.NeedsPatreonEdition));
                Assert.That(WelcomeCatalog.GetState(open, WelcomeHost.Avalonia), Is.EqualTo(WelcomeCardState.Hidden));

                WelcomeCatalog.Register(new FakeHandler(patreon.Id, WelcomeHost.Avalonia));
                WelcomeCatalog.Register(new FakeHandler(open.Id, WelcomeHost.Avalonia));
                // the open edition doesn't give a level and doesn't lock anything
                Assert.That(WelcomeCatalog.GetState(patreon, WelcomeHost.Avalonia), Is.EqualTo(WelcomeCardState.Available));
                // the classic interface doesn't have a handler for it
                Assert.That(WelcomeCatalog.GetState(patreon, WelcomeHost.Classic), Is.EqualTo(WelcomeCardState.NeedsPatreonEdition));

                Utility.UserAccessLevel = () => 2;
                Assert.That(WelcomeCatalog.GetState(patreon, WelcomeHost.Avalonia), Is.EqualTo(WelcomeCardState.Locked));
                Assert.That(WelcomeCatalog.GetState(open, WelcomeHost.Avalonia), Is.EqualTo(WelcomeCardState.Available));
                Utility.UserAccessLevel = () => 3;
                Assert.That(WelcomeCatalog.GetState(patreon, WelcomeHost.Avalonia), Is.EqualTo(WelcomeCardState.Available));
            }
            finally
            {
                Utility.UserAccessLevel = level;
            }
        }

        [Test]
        public void ExamplesIndex_CoversEverySampleWithKnownIndustriesAndStudies()
        {
            // the samples of the repository (PlatformFiles\Common\samples of DWSIM_Private, when the core is its submodule)
            string folder = null;
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null && folder == null; dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, "PlatformFiles", "Common", "samples");
                if (File.Exists(Path.Combine(candidate, WelcomeExamples.IndexFileName))) folder = candidate;
            }
            if (folder == null) Assert.Ignore("the samples folder with its examples index isn't above this build");
            var indexFile = Path.Combine(folder, WelcomeExamples.IndexFileName);
            WelcomeExamples.SamplesFolder = folder;
            WelcomeExamples.Reload();

            var index = JObject.Parse(File.ReadAllText(indexFile));
            var samples = (JObject)index["samples"];
            var hidden = ((JArray)index["hidden"]).Select(t => t.ToString()).ToList();

            foreach (var file in Directory.GetFiles(folder).Select(Path.GetFileName)
                         .Where(f => WelcomeExamples.ListedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant())))
                Assert.That(samples[file] != null || hidden.Contains(file), Is.True, "the examples index doesn't list " + file);
            foreach (var h in hidden)
                Assert.That(File.Exists(Path.Combine(folder, h)), Is.True, "hidden file not found: " + h);
            Assert.That(WelcomeExamples.ListSamples().Select(Path.GetFileName), Is.EquivalentTo(samples.Properties().Select(p => p.Name)));

            foreach (var section in new[] { "samples", "cases", "categories" })
                foreach (var p in ((JObject)index[section]).Properties())
                {
                    var industry = (string)p.Value["industry"];
                    Assert.That(industry == "" || PaletteIndustry.Order.Contains(industry), Is.True, section + " " + p.Name + ": " + industry);
                    Assert.That(StudyType.Order, Does.Contain((string)p.Value["study"]), section + " " + p.Name);
                }

            Assert.That(WelcomeExamples.ForSample("Tutorial 09 - Ammonia Synthesis.dwxmz").Industry, Is.EqualTo(PaletteIndustry.FertilizersInorganics));
            Assert.That(WelcomeExamples.ForCase("cases/other/raw-sugar-mill/raw-sugar-mill.dwxmz").Industry, Is.EqualTo(PaletteIndustry.SugarEthanol));
            // a case that the index doesn't know takes the index of its category
            Assert.That(WelcomeExamples.ForCase("cases/crude-distillation/a-new-case/a-new-case.dwxmz").Industry, Is.EqualTo(PaletteIndustry.OilGasRefining));
            // a general example shows under every industry
            Assert.That(WelcomeExamples.ForSample("Tutorial 01 - Mixer Basics.dwxmz").IsIn(PaletteIndustry.PulpPaper), Is.True);
            WelcomeExamples.SamplesFolder = null;
            WelcomeExamples.Reload();
        }
    }
}
