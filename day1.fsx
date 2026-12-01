open System.IO

let lines = File.ReadAllLines "input-day1.txt"

let group = Array.groupBy (fun l -> l)
let sortAsc = Array.sortBy (fun (_, arr: string array) -> arr.Length)
let sortDesc = Array.sortByDescending (fun (_, arr: string array) -> arr.Length)
let take3 = Array.take 3
let toInt = Array.map (fun (l, arr) -> l |> int)
let response = Array.fold (fun s l -> s * l) 1

let part1Solver = group >> sortDesc >> take3 >> toInt >> response
let part1 = lines |> part1Solver

printfn "%A" part1

let part2Solver = group >> sortAsc >> take3 >> toInt >> response

let part2 = lines |> part2Solver

printfn "%A" part2
0
