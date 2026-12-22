/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using System.Text;
using GalacticShrine.IO;
using static GalacticShrine.DossierReference;
using static GalacticShrine.FichierReference;

namespace GalacticShrine.Demo.ConfigIni {

  internal class AutoGenere {

    /**
     * [FR] Classe AutoGenere pour créer un fichier de configuration.
     * [EN] AutoGenere class to create a configuration file.
     **/
    public AutoGenere() : this(Fichier.Extension["Config"][0]) { }

		//private static Format Terminal { get; set; } (using GalacticShrine.Terminal;)
    
    /**
     * [FR] Constructeur de la classe AutoGenere.
     * [EN] Constructor of the AutoGenere class.
     * 
     * @param Extention L'extension du fichier à créer. Par défaut, c'est ".ini".
     * @param Extention The extension of the file to create. By default, it's ".ini".
     **/
		public AutoGenere(string Extention) {

      if(string.IsNullOrEmpty(Extention)) {

        Extention = Fichier.Extension["Config"][0];
			}

			try {

        DateTime date = DateTime.Now;

        string Nom = Chemin.Combiner(Chemin1: $"{GalacticShrine.Repertoire["Config"]}", Chemin2: $"App{Extention}");

        /**
         * [FR] Nous créons le contenu du fichier.
         * [EN] We create the contents of the file.
         **/
        string[] Config = [
          $"# Copyright © 2018 - {date:yyyy}, Galactic-Shrine - Tous droits réservés.",
          "#",
          $"# Fichier Auto-généré le: {date:dddd d MMMM yyyy} à {date:HH:mm K UTC}",
          "",
          "[GeneralConfiguration]",
          "",
          "DataType = MySql",
          "# valeur accepté lumineux ou sombre par défaut sombre",
          "DefaultTemplate = Sombre",
          "",
          "[Database.Users]",
          "",
          "User = Root"
        ];

        /**
         * [FR] On vérifier si le dossier existe.
         * [EN] Check if the folder exists.
         **/
        if(!VerifieSiExiste(Localisation: new DossierReference(Chemins: $"{GalacticShrine.Repertoire["Config"]}"))) {

          /**
           * [FR] Nous créons un nouveau dossier.
           * [EN] We create a new folder.
           **/
          Creer(Localisation: new (Chemins: $"{GalacticShrine.Repertoire["Config"]}")); // Creer(Localisation: new DossierReference(Chemins: "Config"));
        }

        /**
         * [FR] On vérifier si le fichier existe
         * [EN] Check if the file exists. 
         **/
        if(!VerifieSiExiste(Localisation: new FichierReference(Chemins: Nom))) {

          /**
           * [FR] Nous créons un nouveau fichier et ajoutons son contenu.
           * [EN] We create a new file and add its contents. 
           **/
          EcrireToutesLeslignes(Localisation: new (Chemins: Nom), Contenu: Config, Encodage: Encoding.UTF8);
          // EcrireToutesLeslignes(Localisation: new FichierReference(Chemins: Nom), Contenu: Config, Encodage: Encoding.UTF8);
        }
      }
      catch(System.Exception Ex) {

        //Terminal = new Format(Theme: Sombre); (using GalacticShrine.Terminal; using static GalacticShrine.UI.Terminal.Theme;)
        //Terminal.Ecrire(ReserveToutLaLigne: true, Texte: Ex.ToString(), Couleur: Couleurs.Txt.Danger);
        Program.MessageException(Message: Ex.ToString(), Retablir: false);
        // Console.WriteLine(value: Ex.ToString());
      }
    }
  }
}
