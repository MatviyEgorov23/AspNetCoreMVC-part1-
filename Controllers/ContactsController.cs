using Microsoft.AspNetCore.Mvc;
using WebApplication_part1_.Models;
using System.Collections.Generic;

namespace WebApplication_part1_.Controllers
{
    public class ContactsController : Controller
    {
        private static List<Contact> _contacts = new List<Contact>
        {

        };

        public IActionResult Index()
        {
            return View(_contacts);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        public IActionResult Create(Contact contact)
        {
            int newId = _contacts.Count > 0 ? _contacts.Max(c => c.Id) + 1 : 1;
            contact.Id = newId;
            _contacts.Add(contact);
            return RedirectToAction("Index");
        }

        // Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var contact = _contacts.FirstOrDefault(c => c.Id == id);
            if (contact != null)
            {
                _contacts.Remove(contact);
            }
            return RedirectToAction("Index");
        }
    }
}