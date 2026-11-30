using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP2.ViewModels;

namespace TP2GESTIONDESARTICLES.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        // Gère les opérations liées aux rôles (Création, Suppression, Modification)
        private readonly RoleManager<IdentityRole> roleManager;
        
        // Gère les opérations liées aux utilisateurs (Recherche, Vérification de rôle, Ajout/Retrait de rôle)
        private readonly UserManager<IdentityUser> userManager;

        // Injection de dépendances pour récupérer le RoleManager et le UserManager
        public AdminController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        // ==========================================
        // 1. GESTION DES RÔLES (Création et Liste)
        // ==========================================

        [HttpGet]
        public IActionResult CreateRole() => View();

        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await roleManager.CreateAsync(new IdentityRole { Name = model.RoleName });
                
                if (result.Succeeded) 
                    return RedirectToAction("ListRoles");

                foreach (var error in result.Errors) 
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ListRoles() => View(roleManager.Roles);

        // ==========================================
        // 2. MODIFICATION D'UN RÔLE
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> EditRole(string id)
        {
            var role = await roleManager.FindByIdAsync(id);
            if (role == null) 
            { 
                ViewBag.ErrorMessage = $"Rôle ID {id} introuvable."; 
                return View("NotFound"); 
            }

            var model = new EditRoleViewModel { Id = role.Id, RoleName = role.Name };
            
            // CORRECTION : .ToList() pour fermer le DataReader avant la boucle asynchrone
            var users = userManager.Users.ToList();
            foreach (var user in users)
            {
                if (await userManager.IsInRoleAsync(user, role.Name)) 
                    model.Users.Add(user.UserName);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditRole(EditRoleViewModel model)
        {
            var role = await roleManager.FindByIdAsync(model.Id);
            if (role == null) 
            { 
                ViewBag.ErrorMessage = $"Rôle ID {model.Id} introuvable."; 
                return View("NotFound"); 
            }

            role.Name = model.RoleName;
            var result = await roleManager.UpdateAsync(role);
            
            if (result.Succeeded) 
                return RedirectToAction("ListRoles");

            foreach (var error in result.Errors) 
                ModelState.AddModelError(string.Empty, error.Description);
            
            return View(model);
        }

        // ==========================================
        // 3. ASSIGNATION DES UTILISATEURS À UN RÔLE
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> EditUsersInRole(string roleId)
        {
            ViewBag.roleId = roleId;
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null) 
            { 
                ViewBag.ErrorMessage = $"Rôle ID {roleId} introuvable."; 
                return View("NotFound"); 
            }

            var model = new List<UserRoleViewModel>();
            
            // CORRECTION : .ToList() appliqué ici aussi par sécurité
            var users = userManager.Users.ToList();
            foreach (var user in users)
            {
                model.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    IsSelected = await userManager.IsInRoleAsync(user, role.Name)
                });
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUsersInRole(List<UserRoleViewModel> model, string roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null) 
            { 
                ViewBag.ErrorMessage = $"Rôle ID {roleId} introuvable."; 
                return View("NotFound"); 
            }

            for (int i = 0; i < model.Count; i++)
            {
                var user = await userManager.FindByIdAsync(model[i].UserId);

                if (model[i].IsSelected && !await userManager.IsInRoleAsync(user, role.Name))
                {
                    await userManager.AddToRoleAsync(user, role.Name);
                }
                else if (!model[i].IsSelected && await userManager.IsInRoleAsync(user, role.Name))
                {
                    await userManager.RemoveFromRoleAsync(user, role.Name);
                }
            }
            return RedirectToAction("EditRole", new { Id = roleId });
        }
    }
}