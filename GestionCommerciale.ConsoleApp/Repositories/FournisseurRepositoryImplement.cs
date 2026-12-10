
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class FournisseurRepositoryImplement
        : IFournisseurRepository
    {
        private readonly List<Fournisseur> fournisseurs =
            new List<Fournisseur>();

        public void Ajouter(Fournisseur fournisseur)
        {
            if (fournisseur.Id == 0)
            {
                fournisseur.Id = fournisseurs.Count == 0
                    ? 1
                    : fournisseurs.Max(f => f.Id) + 1;
            }

            fournisseurs.Add(fournisseur);
        }

        public void Modifier(Fournisseur fournisseur)
        {
            int index = fournisseurs.FindIndex(
                f => f.Id == fournisseur.Id);

            if (index != -1)
            {
                fournisseurs[index] = fournisseur;
            }
        }

        public void Supprimer(int id)
        {
            Fournisseur? fournisseur = ObtenirParId(id);

            if (fournisseur != null)
            {
                fournisseurs.Remove(fournisseur);
            }
        }

        public Fournisseur? ObtenirParId(int id)
        {
            return fournisseurs.FirstOrDefault(f => f.Id == id);
        }

        public List<Fournisseur> ObtenirTous()
        {
            return fournisseurs.ToList();
        }
    }
}
