using Microsoft.AspNetCore.Mvc;
using WebApplication_part1_.Models;
using System;
using System.Collections.Generic;

namespace WebApplication_part1_.Controllers
{
    public class NotesController : Controller
    {
        private static List<Note> _notes = new List<Note>
        {
            new Note
            {
                Id = 1,
                Title = "Список покупок",
                Text = "Купити молоко, хліб та каву.",
                CreatedDate = DateTime.Now.AddDays(-1),
                Tags = new List<string> { "Побут", "Магазин" }
            },
            new Note
            {
                Id = 2,
                Title = "Ідея для стартапу",
                Text = "Зробити додаток для автоматичного поливу квітів.",
                CreatedDate = DateTime.Now,
                Tags = new List<string> { "Робота", "Ідеї", "IT" }
            }
        };

        // Виведення списку
        public IActionResult Index()
        {
            return View(_notes);
        }

        // GET: Форма створення
        public IActionResult Create()
        {
            return View();
        }

        // POST: Обробка створення
        [HttpPost]
        public IActionResult Create(Note note, string tagsString)
        {
            // Генерація ID (беремо максимальний + 1)
            int newId = _notes.Count > 0 ? _notes.Max(n => n.Id) + 1 : 1;
            note.Id = newId;
            note.CreatedDate = DateTime.Now;

            // Обробка тегів (розділяємо рядок за комами)
            if (!string.IsNullOrEmpty(tagsString))
            {
                note.Tags = tagsString.Split(',').Select(t => t.Trim()).ToList();
            }

            _notes.Add(note);
            return RedirectToAction("Index");
        }

        // Видалення
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var note = _notes.FirstOrDefault(n => n.Id == id);
            if (note != null)
            {
                _notes.Remove(note);
            }
            return RedirectToAction("Index");
        }
    }
}
