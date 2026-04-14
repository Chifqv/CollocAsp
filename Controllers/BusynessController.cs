using System.Diagnostics;
using CollocAsp.Data;
using CollocAsp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CollocAsp.Controllers
{
    public class BusynessController : Controller
    {
		SubjectRepositopy subjectRepositopy;

		public BusynessController(SubjectRepositopy subjectRepositopy)
		{
			this.subjectRepositopy = subjectRepositopy;
		}

		public IActionResult Index()
		{
			return View(subjectRepositopy.GetAll());
		}

		public IActionResult Change()
		{
			yf
			return View();
		}
		public bool Check(Subject sub)
		{
			if(sub.Name.Length <15 && sub.Time<=72 && sub.Time>=6)
				return true;
			return false;
		}

		public IActionResult ChangeType(Guid id)
		{
			var subject = subjectRepositopy.TryGetById(id);
			if(subject?.Type == "очно")
			{
				subject.Type = "заочно";
			}
			else
			{
				subject.Type = "очно";
			}
			return RedirectToAction(nameof(Index));
		}
	}
}
