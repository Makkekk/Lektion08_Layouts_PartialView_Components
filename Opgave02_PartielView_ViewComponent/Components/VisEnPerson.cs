using Microsoft.AspNetCore.Mvc;
using Opgave02_PartielView_ViewComponent.Models;

namespace Opgave02_PartielView_ViewComponent.Components;

public class VisEnPerson : ViewComponent {

    public IViewComponentResult Invoke(Person person) {
        // Lav en kopi så vi ikke modificerer den originale person
        var personKopi = new Person {
            Name = person.Name,
            Age = person.Age
        };

        // Anonymiser personer under 18 år
        if (personKopi.Age < 18) {
            personKopi.Name = "Anonymiseret";
        }
        
        return View(personKopi);
    }
}