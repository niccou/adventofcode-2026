open System.IO

let colors = "roygbv"

let position (c: char) = colors.IndexOf c

let length current (nextColor: char) =
    let target = colors.IndexOf nextColor
    (target - current + 5) % 6 + 1

let startPoint = 'r'

let puzzle = File.ReadAllText "input.txt"

let filter = Seq.filter (fun (c: char) -> colors.Contains c)

let fold = Seq.fold (fun (pos, total) next -> position next, total + length pos next ) (position startPoint, 0)

let solver = filter >> fold >> snd

printfn "%A" (puzzle |> solver)

let counts =
    [ for c in colors -> puzzle |> Seq.filter ((=) c) |> Seq.length ]

let rec walk pos (counts: int list) total =
    [0..5]
    |> List.tryFind (fun k -> counts.[(pos - k + 6) % 6] > 0)
    |> function
       | None -> total
       | Some k ->
           let next = (pos - k + 6) % 6
           walk next (counts |> List.updateAt next (counts.[next] - 1)) (total + int64 (6 - k))

let total = walk 0 counts 0L

printfn "%A" total
