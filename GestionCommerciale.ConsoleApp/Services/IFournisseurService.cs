
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IFournisseurService
    {
        void Ajouter(Fournisseur fournisseur);

        void Modifier(Fournisseur fournisseur);

        void Supprimer(int id);

        Fournisseur ObtenirParId(int id);

        List<Fournisseur> ObtenirTous();

        List<Fournisseur> Rechercher(string nom);

        List<Fournisseur> TrierParNom();
    }
}
