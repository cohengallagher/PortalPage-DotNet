using Microsoft.AspNetCore.Mvc;
using PortalPage.Models;

namespace PortalPage.Controllers;

public class PortalLinksController : Controller
{
    private PortalPageContext Context { get; set; }

    public PortalLinksController(PortalPageContext ctx) => Context = ctx;

    public IActionResult Index()
    {
        var links = Context.PortalLinks.OrderBy(p => p.Name).ToList();
        return View(links);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PortalLink());
    }

    [HttpPost]
    public IActionResult Create(PortalLink link)
    {
        Context.PortalLinks.Add(link);
        Context.SaveChanges();
        TempData["message"] = $"{link.Name} was added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var link = Context.PortalLinks.Find(id);
        if (link == null)
            return NotFound();
        return View(link);
    }

    [HttpPost]
    public IActionResult Edit(PortalLink link)
    {
        Context.PortalLinks.Update(link);
        Context.SaveChanges();
        TempData["message"] = $"{link.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var link = Context.PortalLinks.Find(id);
        if (link == null)
            return NotFound();
        return View(link);
    }

    [HttpPost]
    public IActionResult Delete(PortalLink link)
    {
        var toDelete = Context.PortalLinks.Find(link.PortalLinkId);
        if (toDelete == null)
            return NotFound();
        var name = toDelete.Name;
        Context.PortalLinks.Remove(toDelete);
        Context.SaveChanges();
        TempData["message"] = $"{name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
