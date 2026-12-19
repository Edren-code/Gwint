using Gwint.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Gwint.Controllers
{ 

    public class HomeController : Controller
    {
        private static int _totalScore = 0;
        private static List<string> _playedCards = new List<string>();
        private static List<Card> _currentDeck = new List<Card>();
        private static int _enemyScore = 0;

        private static List<Card> _deck = new List<Card>
        {
            new Card { Name = "Геральт", Points = 15, Image="Геральт.webp", Faction = "North"},
            new Card { Name = "Лютик", Points = 2, Image="Лютик.webp", Faction = "North" },
            new Card { Name = "Катапульта", Points = 8, Image="Катапульта.webp", Faction = "North" },
            new Card { Name = "Золтан", Points = 5, Image="Золтан.webp", Faction = "Nilfgaard" }
        };

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Score = _totalScore;
            ViewBag.PlayCards = _playedCards;
            ViewBag.Deck = _currentDeck;
            return View();
        }

        [HttpPost]
        public IActionResult PlayCard(int points, string cardName)
        {
            _totalScore += points;
            ViewBag.Score = _totalScore;
            ViewBag.LastDrop = points;
            ViewBag.Deck = _currentDeck;
            _playedCards.Add(cardName);
            ViewBag.PlayedCards = _playedCards;
            return View("Index");
        }

        [HttpPost]
        public IActionResult NewRound(int points)
        {
            _totalScore = 0;
            _playedCards.Clear();
            ViewBag.Score = _totalScore;
            ViewBag.LastDrop = points;
            ViewBag.Deck = _deck;
            return View("Index");
        }

        /* [HttpPost]
         public IActionResult SelectFaction(string faction)
         {
             // Фильтруем общую колоду _deck, оставляя только карты нужной фракции
             _currentDeck = _deck.Where(c => c.Faction == faction).ToList();

             // Очищаем счёт и сыгранные карты при смене колоды
             _totalScore = 0;
             _playedCards.Clear();

             ViewBag.Score = _totalScore;
             ViewBag.PlayedCards = _playedCards;
             ViewBag.Deck = _currentDeck; // Передаём отфильтрованные карты на экран

             return View("Index");
         }
        */
        [HttpPost]
        public IActionResult SelectFactionsis(string faction)
        {
            // Сбрасываем старый счёт и сыгранные карты перед сборкой новой колоды
            _totalScore = 0;
            _enemyScore = 0;
            _playedCards.Clear();

            // Направляем игрока на уникальную страницу выбранной фракции
            if (faction == "North")
            {
                return RedirectToAction("North");
            }
            else if (faction == "Nilfgaard")
            {
                return RedirectToAction("Nilfgaard");
            }
            else if (faction == "Monsters")
            {
                return RedirectToAction("Monsters");
            }
            else if (faction == "Scoiatael") // Без апострофа!
            {
                return RedirectToAction("Scoiatael");
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult North()
        {
            ViewBag.Cards = _deck.Where(c => c.Faction == "North").ToList();
            return View();
        }


        // Страница самого игрового стола (создай файл Views/Home/GameBoard.cshtml)
        [HttpGet]
        public IActionResult GameBoard()
        {
            ViewBag.Score = _totalScore;
            ViewBag.EnemyScore = _enemyScore;
            ViewBag.PlayedCards = _playedCards;
            ViewBag.Deck = _currentDeck;

            return View();
        }

        [HttpGet]
        public IActionResult Faction()
        {
            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
