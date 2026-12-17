# language: fr
Fonctionnalité: Objets par matchup
  Pour savoir quoi acheter sans réfléchir pendant la partie,
  je retrouve les objets que je joue le plus contre le champion adverse,
  dans l'ordre où je les achète, avec mes résultats.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Mes trois premiers objets sont montrés comme un enchaînement, dans l'ordre d'achat

    @US-5.1 @smoke
    Scénario: Voir mes enchaînements les plus joués
      Étant donné que "Zephyr#EUW" a joué "Ahri" contre "Zed" en "Mid" avec ces premiers objets :
        | parties | victoires | 1er objet   | 2e objet     | 3e objet          |
        | 6       | 3         | Malfaisance | Flamme-ombre | Coiffe de Rabadon |
        | 4       | 1         | Malfaisance | Flamme-ombre | Sablier de Zhonya |
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors les enchaînements affichés sont :
        | enchaînement                                   | parties | victoires |
        | Malfaisance > Flamme-ombre > Coiffe de Rabadon | 60,0 %  | 50,0 %    |
        | Malfaisance > Flamme-ombre > Sablier de Zhonya | 40,0 %  | 25,0 %    |

    @US-5.1
    Scénario: Distinguer deux enchaînements des mêmes objets achetés dans un autre ordre
      Étant donné que "Zephyr#EUW" a joué "Ahri" contre "Zed" en "Mid" avec ces premiers objets :
        | parties | victoires | 1er objet    | 2e objet     | 3e objet          |
        | 3       | 3         | Malfaisance  | Flamme-ombre | Coiffe de Rabadon |
        | 1       | 0         | Flamme-ombre | Malfaisance  | Coiffe de Rabadon |
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors les enchaînements affichés sont :
        | enchaînement                                   | parties | victoires |
        | Malfaisance > Flamme-ombre > Coiffe de Rabadon | 75,0 %  | 100,0 %   |
        | Flamme-ombre > Malfaisance > Coiffe de Rabadon | 25,0 %  | 0,0 %     |

    @US-5.1
    Scénario: Montrer seulement les trois enchaînements les plus joués
      Étant donné que "Zephyr#EUW" a joué 4 enchaînements différents avec "Ahri" contre "Zed" en "Mid"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors 3 enchaînements sont affichés
      Et l'enchaînement le moins joué n'est pas affiché

    @US-5.1
    Scénario: Ne pas compter dans les enchaînements une partie arrêtée avant le troisième objet
      Étant donné que "Zephyr#EUW" a joué "Ahri" contre "Zed" en "Mid" avec ces premiers objets :
        | parties | victoires | 1er objet   | 2e objet     | 3e objet          |
        | 4       | 2         | Malfaisance | Flamme-ombre | Coiffe de Rabadon |
        | 2       | 0         | Malfaisance | Flamme-ombre |                   |
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors les enchaînements affichés sont :
        | enchaînement                                   | parties | victoires |
        | Malfaisance > Flamme-ombre > Coiffe de Rabadon | 100,0 % | 50,0 %    |

  Règle: Le quatrième et le cinquième objet ont chacun leur top 3

    @US-5.1
    Scénario: Voir mes quatrièmes objets les plus joués
      Étant donné que "Zephyr#EUW" a joué "Ahri" contre "Zed" en "Mid" avec ces quatrièmes objets :
        | parties | victoires | objet               |
        | 5       | 4         | Sablier de Zhonya   |
        | 2       | 1         | Voile de la banshee |
        | 2       | 0         | Bâton du vide       |
        | 1       | 1         | Morellonomicon      |
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors le top 3 du "4e objet" est :
        | objet               | parties | victoires |
        | Sablier de Zhonya   | 50,0 %  | 80,0 %    |
        | Voile de la banshee | 20,0 %  | 50,0 %    |
        | Bâton du vide       | 20,0 %  | 0,0 %     |

    @US-5.1
    Scénario: Calculer le cinquième objet sur les seules parties qui l'ont atteint
      Étant donné que "Zephyr#EUW" a joué 10 parties avec "Ahri" contre "Zed" en "Mid"
      Et que 4 de ces parties ont atteint le 5e objet, toujours "Bâton du vide", dont 3 victoires
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors le top 3 du "5e objet" est :
        | objet         | parties | victoires |
        | Bâton du vide | 100,0 % | 75,0 %    |

  Règle: Les chaussures ont leur propre top 3 et ne comptent pas dans l'ordre des objets

    @US-5.1
    Scénario: Voir mes chaussures les plus jouées
      Étant donné que "Zephyr#EUW" a joué "Ahri" contre "Zed" en "Mid" avec ces chaussures :
        | parties | victoires | chaussures            |
        | 6       | 3         | Chaussures de sorcier |
        | 2       | 2         | Sandales de Mercure   |
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors le top 3 des chaussures est :
        | objet                 | parties | victoires |
        | Chaussures de sorcier | 75,0 %  | 50,0 %    |
        | Sandales de Mercure   | 25,0 %  | 100,0 %   |

    @US-5.1
    Scénario: Ignorer les chaussures dans un enchaînement
      Étant donné que "Zephyr#EUW" a joué une partie avec "Ahri" contre "Zed" en "Mid"
      Et que ses achats ont été, dans l'ordre, "Malfaisance", "Chaussures de sorcier", "Flamme-ombre" et "Coiffe de Rabadon"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors l'enchaînement affiché est "Malfaisance > Flamme-ombre > Coiffe de Rabadon"

  Règle: L'objet de départ est le premier achat de la partie, sans compter les potions

    @US-5.4 @smoke
    Scénario: Voir mes objets de départ les plus joués
      Étant donné que "Zephyr#EUW" a joué "Ahri" contre "Zed" en "Mid" avec ces objets de départ :
        | parties | victoires | objet de départ |
        | 6       | 4         | Anneau de Doran |
        | 4       | 1         | Chapitre perdu  |
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors les objets de départ affichés sont :
        | objet           | parties | victoires |
        | Anneau de Doran | 60,0 %  | 66,7 %    |
        | Chapitre perdu  | 40,0 %  | 25,0 %    |

    @US-5.4
    Scénario: Ne pas prendre une potion pour l'objet de départ
      Étant donné que "Zephyr#EUW" a joué une partie avec "Ahri" contre "Zed" en "Mid"
      Et que ses achats ont été, dans l'ordre, "Élixir de sorcellerie", "Anneau de Doran", "Malfaisance", "Flamme-ombre" et "Coiffe de Rabadon"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors l'objet de départ affiché est "Anneau de Doran"

  Règle: Seuls les objets terminés et vraiment achetés comptent

    @US-5.1
    Plan du scénario: Ignorer ce qui n'est pas un objet terminé
      Étant donné que "Zephyr#EUW" a joué une partie avec "Ahri" contre "Zed" en "Mid"
      Et que ses achats ont été, dans l'ordre, "<achat>", "Malfaisance", "Flamme-ombre" et "Coiffe de Rabadon"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors l'enchaînement affiché est "Malfaisance > Flamme-ombre > Coiffe de Rabadon"

      Exemples:
        | achat                 |
        | Anneau de Doran       |
        | Chapitre perdu        |
        | Élixir de sorcellerie |
        | Bottes                |

    @US-5.1
    Scénario: Ignorer un achat annulé
      Étant donné que "Zephyr#EUW" a joué une partie avec "Ahri" contre "Zed" en "Mid"
      Et que "Zephyr#EUW" a acheté "Sablier de Zhonya" puis annulé cet achat
      Et que ses achats ont ensuite été, dans l'ordre, "Malfaisance", "Flamme-ombre" et "Coiffe de Rabadon"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors l'enchaînement affiché est "Malfaisance > Flamme-ombre > Coiffe de Rabadon"

    @US-5.1
    Scénario: Compter un objet vendu plus tard dans la partie
      Étant donné que "Zephyr#EUW" a joué une partie avec "Ahri" contre "Zed" en "Mid"
      Et que ses achats ont été, dans l'ordre, "Malfaisance", "Flamme-ombre" et "Coiffe de Rabadon"
      Et que "Zephyr#EUW" a vendu "Malfaisance" en fin de partie
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors l'enchaînement affiché est "Malfaisance > Flamme-ombre > Coiffe de Rabadon"

  Règle: Le nombre de parties dit si un pourcentage est fiable

    @US-5.3
    Plan du scénario: Mettre en avant un objet qui repose sur assez de parties
      Étant donné que "Zephyr#EUW" a joué <parties> fois "Ahri" contre "Zed" en "Mid" avec "Chaussures de sorcier"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors "Chaussures de sorcier" est affiché avec "<nombre>"
      Et sa carte est <affichage>

      Exemples:
        | parties | nombre     | affichage     |
        | 9       | 9 parties  | normale       |
        | 10      | 10 parties | mise en avant |

  Règle: Seules mes parties du même matchup comptent, dans le même rôle, toutes files confondues

    @US-5.1
    Plan du scénario: Ignorer les parties d'un autre matchup
      Étant donné que "Zephyr#EUW" a joué une partie avec "<champion>" contre "<adversaire>" en "<rôle>"
      Et que "Zephyr#EUW" n'a jamais joué "Ahri" contre "Zed" en "Mid"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors le texte "Aucun objet connu sur ce matchup" est affiché

      Exemples:
        | champion | adversaire | rôle |
        | Ahri     | Garen      | Mid  |
        | Lux      | Zed        | Mid  |
        | Ahri     | Zed        | Top  |

    @US-5.1
    Scénario: Compter ensemble les parties Solo/Duo, Flex et Normale
      Étant donné que "Zephyr#EUW" a joué une partie "Solo/Duo", une "Flex" et une "Normale" avec "Ahri" contre "Zed" en "Mid"
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors les objets sont calculés sur 3 parties

  Règle: Mes objets sont affichés pendant la partie et sur la page du matchup

    @US-5.1 @smoke
    Scénario: Voir mes objets pendant la partie
      Étant donné que "Malfaisance > Flamme-ombre > Coiffe de Rabadon" est mon enchaînement le plus joué avec "Ahri" contre "Zed" en "Mid"
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors l'écran "Partie en cours" est affiché
      Et l'enchaînement affiché est "Malfaisance > Flamme-ombre > Coiffe de Rabadon"

    @US-5.1
    Scénario: Changer les objets affichés en corrigeant mon adversaire
      Étant donné que le matchup affiché est "Ahri vs Zed"
      Et que "Malfaisance > Sablier de Zhonya > Coiffe de Rabadon" est mon enchaînement le plus joué avec "Ahri" contre "Garen" en "Mid"
      Quand je choisis "Garen" comme adversaire
      Alors l'enchaînement affiché est "Malfaisance > Sablier de Zhonya > Coiffe de Rabadon"
