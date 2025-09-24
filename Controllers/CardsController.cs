using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreedIslandCards.Data;
using GreedIslandCards.Models;
using System.Security.Claims;

namespace GreedIslandCards.Controllers
{
    [Authorize]
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;

        public CardsController(GreedDbContext context)
        {
            _context = context;
        }

        // GET: Cards
        public async Task<IActionResult> Index()
        {
            // TODO: Display all cards for the current user
            // Filter cards by current user ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cards = await _context.Cards
                .Where(c => c.UserId == userId || c.UserId == null)
                .ToListAsync();
            return View(cards);
        }

        // GET: Cards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            // TODO: Show detailed view of a specific card
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

        // GET: Cards/Create
        public IActionResult Create()
        {
            // TODO: Display form to create a new card
            return View();
        }

        // POST: Cards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Rarity,CharacterImageUrl,Description,CardNumber,CardType")] Card card)
        {
            // TODO: Handle card creation logic
            if (ModelState.IsValid)
            {
                card.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                card.DateCreated = DateTime.Now;
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            // TODO: Display form to edit an existing card
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards.FindAsync(id);
            if (card == null)
            {
                return NotFound();
            }

            // Check if user owns this card
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card.UserId != userId && card.UserId != null)
            {
                return Forbid();
            }

            return View(card);
        }

        // POST: Cards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Rarity,CharacterImageUrl,Description,CardNumber,CardType,DateCreated,UserId")] Card card)
        {
            // TODO: Handle card editing logic
            if (id != card.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CardExists(card.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            // TODO: Display confirmation before deleting a card
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            // Check if user owns this card
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card.UserId != userId && card.UserId != null)
            {
                return Forbid();
            }

            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // TODO: Handle card deletion logic
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CardExists(int id)
        {
            return _context.Cards.Any(e => e.Id == id);
        }
    }
}