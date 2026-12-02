open System.IO

let colors = "roygbv"
let start = 0 // balise rouge

/// Distance pour aller de `from` à la prochaine balise `target` (1 à 6)
let distance from target = (target - from + 5) % 6 + 1

/// Texte -> liste d'indices de couleurs (0 à 5)
let parse =
    Seq.choose (fun (c: char) -> match colors.IndexOf c with -1 -> None | i -> Some i)
    >> Seq.toList

/// Partie 1 : suivre le programme tel quel
let follow =
    List.fold (fun (pos, total) next -> next, total + int64 (distance pos next)) (start, 0L)
    >> snd

/// Nombre d'instructions de chaque couleur
let stock program =
    [ for c in 0..5 -> program |> List.filter ((=) c) |> List.length ]

/// Partie 2 : toujours prendre la couleur disponible la plus lointaine
let rec walk pos (stock: int list) total =
    [0..5]
    |> List.map (fun k -> (pos - k + 6) % 6) // de la plus lointaine (6) à la plus proche (1)
    |> List.tryFind (fun c -> stock.[c] > 0)
    |> function
       | None -> total
       | Some next ->
           walk next (stock |> List.updateAt next (stock.[next] - 1)) (total + int64 (distance pos next))

let greedy = stock >> fun s -> walk start s 0L

let part1 = parse >> follow
let part2 = parse >> greedy

// Vérifications avec les exemples de l'énoncé
assert (part1 "obbvb" = 16L)
assert (part1 "vvvvvv" = 35L)
assert (part2 "rybryb" = 32L)
assert (part2 "roygbvroygbvroygbv" = 103L)

let puzzle = File.ReadAllText "input.txt"
printfn "Partie 1 : %d" (part1 puzzle)
printfn "Partie 2 : %d" (part2 puzzle)